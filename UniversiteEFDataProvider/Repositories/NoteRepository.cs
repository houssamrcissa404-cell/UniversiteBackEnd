using Microsoft.EntityFrameworkCore;
using UniversiteDomain.DataAdapters;
using UniversiteDomain.Entities;
using UniversiteEFDataProvider.Data;

namespace UniversiteEFDataProvider.Repositories;

public class NoteRepository(UniversiteDbContext context) : Repository<Note>(context), INoteRepository
{
    protected override IQueryable<Note> Query => Set.Include(n => n.Etudiant).Include(n => n.Ue);

    public override Task<Note?> FindAsync(long id) =>
        throw new NotSupportedException("Une note se recherche par identifiants étudiant et UE.");

    public override Task DeleteAsync(long id) =>
        throw new NotSupportedException("Supprimez la note retrouvée par sa clé composée.");
}
