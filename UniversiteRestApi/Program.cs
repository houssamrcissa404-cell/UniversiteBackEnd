using System.Security.Cryptography;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using UniversiteDomain.DataAdapters.DataAdaptersFactory;
using UniversiteDomain.JeuxDeDonnees;
using UniversiteEFDataProvider.Data;
using UniversiteEFDataProvider.Entities;
using UniversiteEFDataProvider.RepositoryFactories;
using UniversiteRestApi.Securite;

var builder = WebApplication.CreateBuilder(args);
var cfg = builder.Configuration;
var provider = cfg["Database:Provider"] ?? "MySql";
var sqlite = provider.Equals("Sqlite", StringComparison.OrdinalIgnoreCase);
if (sqlite && builder.Environment.IsDevelopment())
{
    var connection = cfg.GetConnectionString("SqliteConnection")
        ?? throw new InvalidOperationException("Indiquez ConnectionStrings:SqliteConnection.");
    builder.Services.AddDbContext<UniversiteDbContext>(o => o.UseSqlite(connection));
}
else if (provider.Equals("MySql", StringComparison.OrdinalIgnoreCase))
{
    var connection = cfg.GetConnectionString("MySqlConnection");
    if (string.IsNullOrWhiteSpace(connection))
        throw new InvalidOperationException("Configurez ConnectionStrings:MySqlConnection hors du dépôt.");
    builder.Services.AddDbContext<UniversiteDbContext>(o => o.UseMySQL(connection));
}
else throw new InvalidOperationException("SQLite est réservé au mode Development.");

var keyInput = cfg["Jwt:SigningKey"];
var key = !string.IsNullOrWhiteSpace(keyInput) ? Convert.FromBase64String(keyInput)
    : builder.Environment.IsDevelopment() ? RandomNumberGenerator.GetBytes(32)
    : throw new InvalidOperationException("Configurez Jwt:SigningKey hors du dépôt.");
if (key.Length < 32) throw new InvalidOperationException("Jwt:SigningKey doit contenir au moins 32 octets.");
var jwt = new JwtOptions(cfg["Jwt:Issuer"] ?? "UniversiteRestApi", cfg["Jwt:Audience"] ?? "UniversiteClients",
    Math.Clamp(cfg.GetValue("Jwt:Minutes", 15), 1, 60), new SymmetricSecurityKey(key));
builder.Services.AddSingleton(jwt);
builder.Services.AddScoped<IRepositoryFactory, RepositoryFactory>();
builder.Services.AddIdentityCore<UniversiteUser>(o =>
{
    o.User.RequireUniqueEmail = true;
    o.Password.RequiredLength = 12;
    o.Lockout.AllowedForNewUsers = true;
    o.Lockout.MaxFailedAccessAttempts = 5;
    o.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
}).AddRoles<UniversiteRole>().AddEntityFrameworkStores<UniversiteDbContext>();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(o =>
{
    o.MapInboundClaims = false;
    o.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true, ValidIssuer = jwt.Issuer,
        ValidateAudience = true, ValidAudience = jwt.Audience,
        ValidateLifetime = true, ClockSkew = TimeSpan.Zero,
        ValidateIssuerSigningKey = true, IssuerSigningKey = jwt.SigningKey,
        ValidAlgorithms = [SecurityAlgorithms.HmacSha256]
    };
});
builder.Services.AddAuthorization(o => o.FallbackPolicy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());
builder.Services.AddRateLimiter(o =>
{
    o.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    o.AddPolicy("login", http => System.Threading.RateLimiting.RateLimitPartition.GetFixedWindowLimiter(
        http.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        _ => new System.Threading.RateLimiting.FixedWindowRateLimiterOptions
        { PermitLimit = 25, Window = TimeSpan.FromMinutes(1), QueueLimit = 0 }));
});
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(o =>
{
    o.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http, Scheme = "bearer", BearerFormat = "JWT",
        Description = "Collez uniquement le jeton de POST /api/Account/login."
    });
    o.AddSecurityRequirement(doc => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", doc)] = []
    });
});

var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
else app.UseHttpsRedirection();

app.UseRouting();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

await using (var scope = app.Services.CreateAsyncScope())
{
    var context = scope.ServiceProvider.GetRequiredService<UniversiteDbContext>();
    await SchemaIdentity.InitialiserAsync(context,
        app.Environment.IsDevelopment() && (sqlite || cfg.GetValue<bool>("Database:InstallIdentityTables")));
    var factory = scope.ServiceProvider.GetRequiredService<IRepositoryFactory>();
    await InitialiserComptes.RolesAsync(factory);
    if (app.Environment.IsDevelopment() && cfg.GetValue<bool>("Database:SeedDemoData"))
    {
        if (!sqlite) throw new InvalidOperationException("Jeu de démonstration réservé à SQLite.");
        await new BasicBdBuilder(factory).BuildUniversiteBdAsync();
        if (cfg["Demo:Password"] is { Length: > 0 } password)
            await InitialiserComptes.DemoAsync(factory, password);
    }

    var emailInitial = cfg["Bootstrap:ResponsableEmail"];
    var mdpInitial = cfg["Bootstrap:ResponsablePassword"];
    if (!string.IsNullOrWhiteSpace(emailInitial) && !string.IsNullOrWhiteSpace(mdpInitial))
        await InitialiserComptes.ResponsableAsync(factory, emailInitial, mdpInitial);
}

await app.RunAsync();
