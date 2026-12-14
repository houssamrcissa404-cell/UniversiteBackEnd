using Microsoft.EntityFrameworkCore;
using UniversiteDomain.DataAdapters.DataAdaptersFactory;
using UniversiteDomain.JeuxDeDonnees;
using UniversiteEFDataProvider.Data;
using UniversiteEFDataProvider.RepositoryFactories;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<IRepositoryFactory, RepositoryFactory>();

var provider = builder.Configuration["Database:Provider"] ?? "MySql";
if (provider.Equals("Sqlite", StringComparison.OrdinalIgnoreCase) && builder.Environment.IsDevelopment())
{
    var sqlite = builder.Configuration.GetConnectionString("SqliteConnection")
        ?? throw new InvalidOperationException("Indiquez ConnectionStrings:SqliteConnection pour la démonstration locale.");
    builder.Services.AddDbContext<UniversiteDbContext>(options => options.UseSqlite(sqlite));
}
else if (provider.Equals("MySql", StringComparison.OrdinalIgnoreCase))
{
    var mysql = builder.Configuration.GetConnectionString("MySqlConnection");
    if (string.IsNullOrWhiteSpace(mysql))
        throw new InvalidOperationException("Configurez ConnectionStrings:MySqlConnection dans les secrets utilisateur ou dans l'environnement.");
    builder.Services.AddDbContext<UniversiteDbContext>(options => options.UseMySQL(mysql));
}
else
{
    throw new InvalidOperationException("Fournisseur non pris en charge. SQLite est réservé au mode Development.");
}

var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

// Crée les tables si nécessaire, sans effacer ni réinitialiser une base existante.
await using (var scope = app.Services.CreateAsyncScope())
{
    var context = scope.ServiceProvider.GetRequiredService<UniversiteDbContext>();
    await context.Database.EnsureCreatedAsync();
    if (app.Environment.IsDevelopment() && app.Configuration.GetValue<bool>("Database:SeedDemoData"))
    {
        if (!context.Database.IsSqlite())
            throw new InvalidOperationException("Le jeu de données de démonstration est réservé au profil SQLite.");
        var repositoryFactory = scope.ServiceProvider.GetRequiredService<IRepositoryFactory>();
        await new BasicBdBuilder(repositoryFactory).BuildUniversiteBdAsync();
        app.Logger.LogInformation("Jeu de données de démonstration chargé.");
    }
}

await app.RunAsync();
