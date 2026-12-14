using System.Linq.Expressions;
using Moq;
using UniversiteDomain.DataAdapters;
using UniversiteDomain.DataAdapters.DataAdaptersFactory;
using UniversiteDomain.Entities;
using UniversiteDomain.Exceptions.EtudiantExceptions;
using UniversiteDomain.Exceptions.NoteExceptions;
using UniversiteDomain.Exceptions.UeExceptions;
using UniversiteDomain.UseCases.NoteUseCases.Create;
using UniversiteDomain.UseCases.ParcoursUseCases.Create;
using UniversiteDomain.UseCases.ParcoursUseCases.EtudiantDansParcours;
using UniversiteDomain.UseCases.ParcoursUseCases.UeDansParcours;
using UniversiteDomain.UseCases.UeUseCases.Create;

namespace UniversiteDomainUnitTests;

public class RelationsDomainTests
{
    private Mock<IRepositoryFactory> factory = null!;
    private Mock<IParcoursRepository> parcours = null!;
    private Mock<IEtudiantRepository> etudiants = null!;
    private Mock<IUeRepository> ues = null!;
    private Mock<INoteRepository> notes = null!;

    [SetUp]
    public void Initialiser()
    {
        factory = new();
        parcours = new();
        etudiants = new();
        ues = new();
        notes = new();
        factory.Setup(f => f.ParcoursRepository()).Returns(parcours.Object);
        factory.Setup(f => f.EtudiantRepository()).Returns(etudiants.Object);
        factory.Setup(f => f.UeRepository()).Returns(ues.Object);
        factory.Setup(f => f.NoteRepository()).Returns(notes.Object);
        factory.Setup(f => f.SaveChangesAsync()).Returns(Task.CompletedTask);
    }

    [Test]
    public async Task CreeUnParcours()
    {
        parcours.Setup(r => r.FindByConditionAsync(It.IsAny<Expression<Func<Parcours, bool>>>()))
            .ReturnsAsync(new List<Parcours>());
        parcours.Setup(r => r.CreateAsync(It.IsAny<Parcours>())).ReturnsAsync((Parcours p) => p);

        var resultat = await new CreateParcoursUseCase(factory.Object).ExecuteAsync("MIAGE", 1);

        Assert.That(resultat.NomParcours, Is.EqualTo("MIAGE"));
        factory.Verify(f => f.SaveChangesAsync(), Times.Once);
    }

    [Test]
    public async Task InscritUnEtudiantDansUnParcours()
    {
        var etudiant = new Etudiant { Id = 1 };
        var cible = new Parcours { Id = 3 };
        parcours.Setup(r => r.FindByConditionAsync(It.IsAny<Expression<Func<Parcours, bool>>>()))
            .ReturnsAsync(new List<Parcours> { cible });
        etudiants.Setup(r => r.FindByConditionAsync(It.IsAny<Expression<Func<Etudiant, bool>>>()))
            .ReturnsAsync(new List<Etudiant> { etudiant });
        parcours.Setup(r => r.AddEtudiantAsync(3, 1))
            .ReturnsAsync(new Parcours { Id = 3, Inscrits = [etudiant] });

        var resultat = await new AddEtudiantDansParcoursUseCase(factory.Object).ExecuteAsync(3, 1);

        Assert.That(resultat.Inscrits.Select(e => e.Id), Is.EqualTo(new long[] { 1 }));
        factory.Verify(f => f.SaveChangesAsync(), Times.Once);
    }

    [Test]
    public void NInscritPersonneSiUnEtudiantEstIntrouvable()
    {
        parcours.Setup(r => r.FindByConditionAsync(It.IsAny<Expression<Func<Parcours, bool>>>()))
            .ReturnsAsync(new List<Parcours> { new() { Id = 3 } });
        etudiants.Setup(r => r.FindByConditionAsync(It.IsAny<Expression<Func<Etudiant, bool>>>()))
            .ReturnsAsync((Expression<Func<Etudiant, bool>> filtre) =>
                new[] { new Etudiant { Id = 1 } }.Where(filtre.Compile()).ToList());

        Assert.ThrowsAsync<EtudiantNotFoundException>(() =>
            new AddEtudiantDansParcoursUseCase(factory.Object).ExecuteAsync(3, new long[] { 1, 2 }));

        parcours.Verify(r => r.AddEtudiantAsync(It.IsAny<long>(), It.IsAny<long[]>()), Times.Never);
        factory.Verify(f => f.SaveChangesAsync(), Times.Never);
    }

    [Test]
    public async Task CreeUneUe()
    {
        ues.Setup(r => r.FindByConditionAsync(It.IsAny<Expression<Func<Ue, bool>>>()))
            .ReturnsAsync(new List<Ue>());
        ues.Setup(r => r.CreateAsync(It.IsAny<Ue>())).ReturnsAsync((Ue ue) => ue);

        var resultat = await new CreateUeUseCase(factory.Object).ExecuteAsync("UE1", "Architecture");

        Assert.That(resultat.NumeroUe, Is.EqualTo("UE1"));
        factory.Verify(f => f.SaveChangesAsync(), Times.Once);
    }

    [Test]
    public void RefuseUnNumeroDUeDejaUtilise()
    {
        ues.Setup(r => r.FindByConditionAsync(It.IsAny<Expression<Func<Ue, bool>>>()))
            .ReturnsAsync(new List<Ue> { new() { NumeroUe = "UE1" } });

        Assert.ThrowsAsync<DuplicateNumeroUeException>(() =>
            new CreateUeUseCase(factory.Object).ExecuteAsync("UE1", "Architecture"));
        ues.Verify(r => r.CreateAsync(It.IsAny<Ue>()), Times.Never);
    }

    [Test]
    public async Task AjouteUneUeAuParcours()
    {
        var ue = new Ue { Id = 2 };
        parcours.Setup(r => r.FindByConditionAsync(It.IsAny<Expression<Func<Parcours, bool>>>()))
            .ReturnsAsync(new List<Parcours> { new() { Id = 3 } });
        ues.Setup(r => r.FindByConditionAsync(It.IsAny<Expression<Func<Ue, bool>>>()))
            .ReturnsAsync(new List<Ue> { ue });
        parcours.Setup(r => r.AddUeAsync(3, 2))
            .ReturnsAsync(new Parcours { Id = 3, UesEnseignees = [ue] });

        var resultat = await new AddUeDansParcoursUseCase(factory.Object).ExecuteAsync(3, 2);

        Assert.That(resultat.UesEnseignees.Select(u => u.Id), Is.EqualTo(new long[] { 2 }));
        factory.Verify(f => f.SaveChangesAsync(), Times.Once);
    }

    [Test]
    public void RefuseUneUeDejaDansLeParcours()
    {
        var ue = new Ue { Id = 2 };
        parcours.Setup(r => r.FindByConditionAsync(It.IsAny<Expression<Func<Parcours, bool>>>()))
            .ReturnsAsync(new List<Parcours> { new() { Id = 3, UesEnseignees = [ue] } });
        ues.Setup(r => r.FindByConditionAsync(It.IsAny<Expression<Func<Ue, bool>>>()))
            .ReturnsAsync(new List<Ue> { ue });

        Assert.ThrowsAsync<UeAlreadyInParcoursException>(() =>
            new AddUeDansParcoursUseCase(factory.Object).ExecuteAsync(3, 2));
        parcours.Verify(r => r.AddUeAsync(It.IsAny<long>(), It.IsAny<long>()), Times.Never);
    }

    [TestCase(0)]
    [TestCase(20)]
    public async Task EnregistreUneNoteAuxBornes(int valeur)
    {
        PreparerInscription();
        notes.Setup(r => r.FindByConditionAsync(It.IsAny<Expression<Func<Note, bool>>>()))
            .ReturnsAsync(new List<Note>());
        notes.Setup(r => r.CreateAsync(It.IsAny<Note>())).ReturnsAsync((Note note) => note);

        var resultat = await new CreateNoteUseCase(factory.Object).ExecuteAsync(1, 2, valeur);

        Assert.That(resultat.Valeur, Is.EqualTo(valeur));
        factory.Verify(f => f.SaveChangesAsync(), Times.Once);
    }

    [TestCase(-1)]
    [TestCase(21)]
    public void RefuseUneNoteHorsBareme(int valeur)
    {
        Assert.ThrowsAsync<InvalidNoteException>(() =>
            new CreateNoteUseCase(factory.Object).ExecuteAsync(1, 2, valeur));
        notes.Verify(r => r.CreateAsync(It.IsAny<Note>()), Times.Never);
    }

    [Test]
    public void RefuseUneNotePourUneUeHorsParcours()
    {
        PreparerInscription(dansParcours: false);
        Assert.ThrowsAsync<UeHorsParcoursException>(() =>
            new CreateNoteUseCase(factory.Object).ExecuteAsync(1, 2, 14m));
        notes.Verify(r => r.CreateAsync(It.IsAny<Note>()), Times.Never);
    }

    [Test]
    public void RefuseUneDeuxiemeNoteDansLaMemeUe()
    {
        PreparerInscription();
        notes.Setup(r => r.FindByConditionAsync(It.IsAny<Expression<Func<Note, bool>>>()))
            .ReturnsAsync(new List<Note> { new() { EtudiantId = 1, UeId = 2 } });

        Assert.ThrowsAsync<DuplicateNoteException>(() =>
            new CreateNoteUseCase(factory.Object).ExecuteAsync(1, 2, 14m));
        notes.Verify(r => r.CreateAsync(It.IsAny<Note>()), Times.Never);
    }

    private void PreparerInscription(bool dansParcours = true)
    {
        var ue = new Ue { Id = 2 };
        var cursus = new Parcours { Id = 3, UesEnseignees = dansParcours ? [ue] : [] };
        etudiants.Setup(r => r.FindAsync(1L)).ReturnsAsync(new Etudiant { Id = 1, ParcoursSuivi = cursus });
        ues.Setup(r => r.FindAsync(2L)).ReturnsAsync(ue);
    }
}
