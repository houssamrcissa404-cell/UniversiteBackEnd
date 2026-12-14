using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;
using UniversiteDomain.Entities;
using UniversiteDomain.JeuxDeDonnees;
using UniversiteEFDataProvider.Data;
using UniversiteEFDataProvider.RepositoryFactories;

namespace UniversiteEFDataProviderTest;

public class JeuDeDonneesTests
{
    [Test]
    public async Task DeuxChargementsNeDupliquentNiNEffacentLesDonnees()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<UniversiteDbContext>().UseSqlite(connection).Options;

        await using (var context = new UniversiteDbContext(options))
        {
            var factory = new RepositoryFactory(context);
            await factory.EnsureCreatedAsync();
            await factory.EtudiantRepository().CreateAsync(new Etudiant
            {
                NumEtud = "EXISTANT", Nom = "Conservé", Prenom = "Alex", Email = "existant@example.test"
            });
            await new BasicBdBuilder(factory).BuildUniversiteBdAsync();
            var note = await context.Notes.OrderBy(n => n.EtudiantId).ThenBy(n => n.UeId).FirstAsync();
            note.Valeur = 19m;
            await factory.SaveChangesAsync();
        }

        await using (var context = new UniversiteDbContext(options))
        {
            var factory = new RepositoryFactory(context);
            await new BasicBdBuilder(factory).BuildUniversiteBdAsync();

            Assert.That(await context.Parcours.CountAsync(), Is.EqualTo(4));
            Assert.That(await context.Ues.CountAsync(), Is.EqualTo(4));
            Assert.That(await context.Etudiants.CountAsync(), Is.EqualTo(7));
            Assert.That(await context.Etudiants.CountAsync(e => e.ParcoursSuivi != null), Is.EqualTo(6));
            Assert.That(await context.Notes.CountAsync(), Is.EqualTo(9));
            Assert.That(await context.Etudiants.AnyAsync(e => e.NumEtud == "EXISTANT"), Is.True);
            Assert.That(await context.Notes.AnyAsync(n => n.Valeur == 19m), Is.True);
        }
    }
}
