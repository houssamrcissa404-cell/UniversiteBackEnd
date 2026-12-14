using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;
using UniversiteEFDataProvider.Data;

namespace UniversiteEFDataProviderTest;

public class InstallationIdentityTests
{
    [Test]
    public async Task AjouteIdentitySansEffacerLesDonneesNiReinstallerLesTables()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<UniversiteDbContext>().UseSqlite(connection).Options;
        await using var context = new UniversiteDbContext(options);
        await context.Database.ExecuteSqlRawAsync("CREATE TABLE Etudiants (Id INTEGER PRIMARY KEY, Nom TEXT NOT NULL)");
        await context.Database.ExecuteSqlRawAsync("INSERT INTO Etudiants(Id, Nom) VALUES (10, 'Avant Identity')");

        Assert.ThrowsAsync<InvalidOperationException>(async () =>
            await SchemaIdentity.InitialiserAsync(context, false));
        await SchemaIdentity.InitialiserAsync(context, true);
        await SchemaIdentity.InitialiserAsync(context, false);

        await using var cmd = connection.CreateCommand();
        cmd.CommandText = "SELECT Nom FROM Etudiants WHERE Id = 10";
        Assert.That(await cmd.ExecuteScalarAsync(), Is.EqualTo("Avant Identity"));
        Assert.That(await context.Users.CountAsync(), Is.Zero);
        Assert.That(await context.Roles.CountAsync(), Is.Zero);
    }
}
