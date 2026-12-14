using Microsoft.EntityFrameworkCore;
using UniversiteDomain.DataAdapters;
using UniversiteDomain.Entities;
using UniversiteEFDataProvider.Data;

namespace UniversiteEFDataProvider.Repositories;

public class ParcoursRepository(UniversiteDbContext context) : Repository<Parcours>(context), IParcoursRepository
{
    protected override IQueryable<Parcours> Query =>
        Set.Include(p => p.Inscrits).Include(p => p.UesEnseignees).AsSplitQuery();

    public override Task<Parcours?> FindAsync(long id) => Query.SingleOrDefaultAsync(p => p.Id == id);

    public Task<Parcours> AddEtudiantAsync(Parcours parcours, Etudiant etudiant) =>
        AddEtudiantAsync(parcours.Id, etudiant.Id);

    public Task<Parcours> AddEtudiantAsync(long idParcours, long idEtudiant) =>
        AddEtudiantAsync(idParcours, [idEtudiant]);

    public Task<Parcours> AddEtudiantAsync(Parcours? parcours, List<Etudiant> etudiants)
    {
        ArgumentNullException.ThrowIfNull(parcours);
        return AddEtudiantAsync(parcours.Id, etudiants.Select(e => e.Id).ToArray());
    }

    public async Task<Parcours> AddEtudiantAsync(long idParcours, long[] idEtudiants)
    {
        var parcours = await TrouverParcoursAsync(idParcours);
        var ids = idEtudiants.Distinct().ToArray();
        var etudiants = await Context.Etudiants.Include(e => e.ParcoursSuivi)
            .Where(e => ids.Contains(e.Id)).ToListAsync();
        if (etudiants.Count != ids.Length)
            throw new KeyNotFoundException("Au moins un étudiant est introuvable.");
        if (etudiants.Any(e => e.ParcoursSuivi is not null))
            throw new InvalidOperationException("Au moins un étudiant est déjà inscrit à un parcours.");

        parcours.Inscrits.AddRange(etudiants);
        return parcours;
    }

    public Task<Parcours> AddUeAsync(Parcours parcours, Ue ue) => AddUeAsync(parcours.Id, ue.Id);
    public Task<Parcours> AddUeAsync(long idParcours, long idUe) => AddUeAsync(idParcours, [idUe]);

    public Task<Parcours> AddUeAsync(Parcours? parcours, List<Ue> ues)
    {
        ArgumentNullException.ThrowIfNull(parcours);
        return AddUeAsync(parcours.Id, ues.Select(u => u.Id).ToArray());
    }

    public async Task<Parcours> AddUeAsync(long idParcours, long[] idUes)
    {
        var parcours = await TrouverParcoursAsync(idParcours);
        var ids = idUes.Distinct().ToArray();
        var ues = await Context.Ues.Where(u => ids.Contains(u.Id)).ToListAsync();
        if (ues.Count != ids.Length)
            throw new KeyNotFoundException("Au moins une UE est introuvable.");
        if (parcours.UesEnseignees.Any(u => ids.Contains(u.Id)))
            throw new InvalidOperationException("Au moins une UE est déjà dans ce parcours.");

        parcours.UesEnseignees.AddRange(ues);
        return parcours;
    }

    private async Task<Parcours> TrouverParcoursAsync(long id) =>
        await FindAsync(id) ?? throw new KeyNotFoundException($"Parcours {id} introuvable.");
}
