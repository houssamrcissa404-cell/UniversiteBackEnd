using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Migrations.Operations;

namespace UniversiteEFDataProvider.Data;

public static class SchemaIdentity
{
    public static async Task InitialiserAsync(UniversiteDbContext context, bool installerSurBaseExistante)
    {
        await context.Database.EnsureCreatedAsync();
        var model = context.GetService<IDesignTimeModel>().Model;
        var operations = context.GetService<IMigrationsModelDiffer>().GetDifferences(null, model.GetRelationalModel());
        var tables = operations.OfType<CreateTableOperation>().Where(t => t.Name.StartsWith("AspNet", StringComparison.Ordinal)).ToArray();
        var present = new HashSet<string>(StringComparer.Ordinal);
        await context.Database.OpenConnectionAsync();
        try
        {
            await using var read = context.Database.GetDbConnection().CreateCommand();
            read.CommandText = (context.Database.ProviderName == "Microsoft.EntityFrameworkCore.Sqlite")
                ? "SELECT name FROM sqlite_master WHERE type = 'table'"
                : "SELECT table_name FROM information_schema.tables WHERE table_schema = DATABASE() AND table_type = 'BASE TABLE'";
            await using var rows = await read.ExecuteReaderAsync();
            while (await rows.ReadAsync()) present.Add(rows.GetString(0));
        }
        finally { await context.Database.CloseConnectionAsync(); }

        var expected = tables.Select(t => t.Name).ToHashSet(StringComparer.Ordinal);
        if (expected.IsSubsetOf(present)) return;
        if (!installerSurBaseExistante || expected.Overlaps(present) || !present.Contains("Etudiants"))
            throw new InvalidOperationException("Tables Identity absentes ou partielles. Voir le README avant de modifier la base.");

        // Les seules opérations autorisées sont la création des tables et index Identity.
        var addition = operations.Where(o => o switch
        {
            CreateTableOperation t => expected.Contains(t.Name),
            CreateIndexOperation i => expected.Contains(i.Table),
            _ => false
        }).ToArray();
        var sql = context.GetService<IMigrationsSqlGenerator>().Generate(addition, model);
        foreach (var statement in sql)
            await context.Database.ExecuteSqlRawAsync(statement.CommandText);
    }
}
