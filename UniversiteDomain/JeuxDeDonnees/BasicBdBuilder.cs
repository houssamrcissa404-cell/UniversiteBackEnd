using UniversiteDomain.DataAdapters.DataAdaptersFactory;
using UniversiteDomain.Entities;
using UniversiteDomain.UseCases.EtudiantUseCases.Create;
using UniversiteDomain.UseCases.NoteUseCases.Create;
using UniversiteDomain.UseCases.ParcoursUseCases.Create;
using UniversiteDomain.UseCases.ParcoursUseCases.EtudiantDansParcours;
using UniversiteDomain.UseCases.ParcoursUseCases.UeDansParcours;
using UniversiteDomain.UseCases.UeUseCases.Create;

namespace UniversiteDomain.JeuxDeDonnees;

public sealed class BasicBdBuilder(IRepositoryFactory factory) : BdBuilder
{
    private static readonly (string Nom, int Annee)[] Cursus =
        [("DEMO-M1", 1), ("DEMO-OSIE", 2), ("DEMO-ITD", 2), ("DEMO-IDD", 2)];

    private static readonly (string Code, string Intitule)[] Matieres =
    [
        ("DEMO-ISI01", "Architecture des SI 1"), ("DEMO-ISI02", "Conduite de projet"),
        ("DEMO-GEO05", "Marketing"), ("DEMO-INFO18", "Architecture des SI 2")
    ];

    private static readonly (string Nom, string Prenom, int Parcours)[] Etudiants =
    [
        ("Martin", "Camille", 1), ("Bernard", "Alex", 0), ("Petit", "Charlie", 0),
        ("Robert", "Lou", 0), ("Richard", "Sacha", 2), ("Durand", "Noa", 3)
    ];

    private static readonly (int Parcours, int Ue)[] Maquette =
        [(0, 0), (0, 1), (0, 2), (1, 3), (2, 3), (3, 3)];

    private static readonly (int Etudiant, int Ue, decimal Valeur)[] Notes =
        [(1, 0, 12m), (2, 0, 8.5m), (3, 0, 16m), (1, 1, 14m), (2, 1, 6m),
         (3, 2, 11.5m), (0, 3, 10m), (4, 3, 18.3m), (5, 3, 12m)];

    private readonly List<Parcours> parcours = [];
    private readonly List<Etudiant> etudiants = [];
    private readonly List<Ue> ues = [];

    protected override async Task BuildParcoursAsync()
    {
        parcours.Clear();
        var repository = factory.ParcoursRepository();
        var useCase = new CreateParcoursUseCase(factory);
        foreach (var (nom, annee) in Cursus)
        {
            var existant = (await repository.FindByConditionAsync(p => p.NomParcours == nom && p.AnneeFormation == annee))
                .SingleOrDefault();
            parcours.Add(existant ?? await useCase.ExecuteAsync(nom, annee));
        }
    }

    protected override async Task BuildEtudiantsAsync()
    {
        etudiants.Clear();
        var repository = factory.EtudiantRepository();
        var useCase = new CreateEtudiantUseCase(factory);
        for (var index = 0; index < Etudiants.Length; index++)
        {
            var (nom, prenom, _) = Etudiants[index];
            var numero = $"DEMO-ETU-{index + 1:00}";
            var email = $"etudiant{index + 1:00}@example.test";
            var existant = (await repository.FindByConditionAsync(e => e.NumEtud == numero)).SingleOrDefault();
            if (existant is not null && existant.Email != email)
                throw new InvalidOperationException($"Le numéro {numero} appartient déjà à un autre étudiant.");
            etudiants.Add(existant ?? await useCase.ExecuteAsync(numero, nom, prenom, email));
        }
    }

    protected override async Task BuildUesAsync()
    {
        ues.Clear();
        var repository = factory.UeRepository();
        var useCase = new CreateUeUseCase(factory);
        foreach (var (code, intitule) in Matieres)
        {
            var existante = (await repository.FindByConditionAsync(u => u.NumeroUe == code)).SingleOrDefault();
            if (existante is not null && existante.Intitule != intitule)
                throw new InvalidOperationException($"Le code {code} appartient déjà à une autre UE.");
            ues.Add(existante ?? await useCase.ExecuteAsync(code, intitule));
        }
    }

    protected override async Task BuildMaquetteAsync()
    {
        var useCase = new AddUeDansParcoursUseCase(factory);
        foreach (var (indexParcours, indexUe) in Maquette)
        {
            var cursus = parcours[indexParcours];
            var matiere = ues[indexUe];
            if (cursus.UesEnseignees.All(u => u.Id != matiere.Id))
                parcours[indexParcours] = await useCase.ExecuteAsync(cursus.Id, matiere.Id);
        }
    }

    protected override async Task InscrireEtudiantsAsync()
    {
        var useCase = new AddEtudiantDansParcoursUseCase(factory);
        for (var i = 0; i < Etudiants.Length; i++)
        {
            var cible = parcours[Etudiants[i].Parcours];
            var etudiant = etudiants[i];
            if (etudiant.ParcoursSuivi is { } suivi && suivi.Id != cible.Id)
                throw new InvalidOperationException($"Le parcours de {etudiant.NumEtud} a été changé ; il est conservé.");
            if (cible.Inscrits.All(e => e.Id != etudiant.Id))
                parcours[Etudiants[i].Parcours] = await useCase.ExecuteAsync(cible.Id, etudiant.Id);
        }
    }

    protected override async Task NoterAsync()
    {
        var useCase = new CreateNoteUseCase(factory);
        var repository = factory.NoteRepository();
        foreach (var (indexEtudiant, indexUe, valeur) in Notes)
        {
            var idEtudiant = etudiants[indexEtudiant].Id;
            var idUe = ues[indexUe].Id;
            if (await repository.FindAsync(idEtudiant, idUe) is null)
                await useCase.ExecuteAsync(idEtudiant, idUe, valeur);
        }
    }
}
