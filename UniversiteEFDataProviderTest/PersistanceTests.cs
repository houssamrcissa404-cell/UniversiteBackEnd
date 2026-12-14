using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;
using UniversiteDomain.Entities;
using UniversiteDomain.UseCases.EtudiantUseCases.Create;
using UniversiteDomain.UseCases.NoteUseCases.Create;
using UniversiteDomain.UseCases.ParcoursUseCases.Create;
using UniversiteDomain.UseCases.ParcoursUseCases.EtudiantDansParcours;
using UniversiteDomain.UseCases.ParcoursUseCases.UeDansParcours;
using UniversiteDomain.UseCases.UeUseCases.Create;
using UniversiteEFDataProvider.Data;
using UniversiteEFDataProvider.RepositoryFactories;

namespace UniversiteEFDataProviderTest;

public class PersistanceTests
{
    [Test]
    public async Task PersisteUnEtudiantSonParcoursSonUeEtSaNote()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<UniversiteDbContext>().UseSqlite(connection).Options;
        long idEtudiant, idParcours, idUe;

        await using (var context = new UniversiteDbContext(options))
        {
            var factory = new RepositoryFactory(context);
            await factory.EnsureCreatedAsync();
            var etudiant = await new CreateEtudiantUseCase(factory)
                .ExecuteAsync("E1", "Martin", "Camille", "camille@example.test");
            var parcours = await new CreateParcoursUseCase(factory).ExecuteAsync("MIAGE", 1);
            var ue = await new CreateUeUseCase(factory).ExecuteAsync("UE1", "Architecture logicielle");
            idEtudiant = etudiant.Id;
            idParcours = parcours.Id;
            idUe = ue.Id;
            await new AddEtudiantDansParcoursUseCase(factory).ExecuteAsync(idParcours, idEtudiant);
            await new AddUeDansParcoursUseCase(factory).ExecuteAsync(idParcours, idUe);
        }

        // Les relations sont bien enregistrées, pas seulement présentes dans le premier contexte.
        await using (var context = new UniversiteDbContext(options))
        {
            var factory = new RepositoryFactory(context);
            var note = await new CreateNoteUseCase(factory).ExecuteAsync(idEtudiant, idUe, 15.5m);
            Assert.That(note.Valeur, Is.EqualTo(15.5m));
        }

        await using (var context = new UniversiteDbContext(options))
        {
            var factory = new RepositoryFactory(context);
            var parcours = await factory.ParcoursRepository().FindAsync(idParcours);
            var note = await factory.NoteRepository().FindAsync(idEtudiant, idUe);
            Assert.That(parcours!.Inscrits.Select(e => e.Id), Is.EqualTo(new[] { idEtudiant }));
            Assert.That(parcours.UesEnseignees.Select(u => u.Id), Is.EqualTo(new[] { idUe }));
            Assert.That(note!.Valeur, Is.EqualTo(15.5m));
        }
    }

    [Test]
    public async Task LaBaseRefuseUnNumeroDUeEnDouble()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<UniversiteDbContext>().UseSqlite(connection).Options;
        await using var context = new UniversiteDbContext(options);
        var factory = new RepositoryFactory(context);
        await factory.EnsureCreatedAsync();

        await factory.UeRepository().CreateAsync(new Ue { NumeroUe = "UE1", Intitule = "Architecture" });
        Assert.ThrowsAsync<DbUpdateException>(() =>
            factory.UeRepository().CreateAsync(new Ue { NumeroUe = "UE1", Intitule = "Conception" }));
    }
}
