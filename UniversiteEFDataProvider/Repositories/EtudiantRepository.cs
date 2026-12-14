using Microsoft.EntityFrameworkCore;
using UniversiteDomain.DataAdapters;
using UniversiteDomain.Entities;
using UniversiteEFDataProvider.Data;

namespace UniversiteEFDataProvider.Repositories;

public class EtudiantRepository(UniversiteDbContext context) : Repository<Etudiant>(context), IEtudiantRepository
{
    protected override IQueryable<Etudiant> Query => Set.Include(e => e.ParcoursSuivi).ThenInclude(p => p!.UesEnseignees);

    public override Task<Etudiant?> FindAsync(long id) => Query.SingleOrDefaultAsync(e => e.Id == id);

    public Task<Etudiant?> FindEtudiantCompletAsync(long id) => Set.AsNoTracking()
        .Include(e => e.ParcoursSuivi)
        .Include(e => e.NotesObtenues).ThenInclude(n => n.Ue)
        .SingleOrDefaultAsync(e => e.Id == id);

    public async Task AffecterParcoursAsync(long idEtudiant, long idParcours)
    {
        var etudiant = await Set.FindAsync(idEtudiant) ?? throw new KeyNotFoundException($"Étudiant {idEtudiant} introuvable.");
        var parcours = await Context.Parcours.FindAsync(idParcours) ?? throw new KeyNotFoundException($"Parcours {idParcours} introuvable.");
        etudiant.ParcoursSuivi = parcours;
        await SaveChangesAsync();
    }

    public Task AffecterParcoursAsync(Etudiant etudiant, Parcours parcours) =>
        AffecterParcoursAsync(etudiant.Id, parcours.Id);
}
