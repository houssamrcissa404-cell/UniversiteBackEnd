using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using UniversiteEFDataProvider.Entities;
using UniversiteDomain.Entities;

namespace UniversiteEFDataProvider.Data;

public class UniversiteDbContext(DbContextOptions<UniversiteDbContext> options) : IdentityDbContext<UniversiteUser, UniversiteRole, string>(options)
{
    public DbSet<Etudiant> Etudiants => Set<Etudiant>();
    public DbSet<Parcours> Parcours => Set<Parcours>();
    public DbSet<Ue> Ues => Set<Ue>();
    public DbSet<Note> Notes => Set<Note>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        base.OnModelCreating(model);
        model.Entity<UniversiteUser>()
            .HasOne(x => x.Etudiant).WithOne()
            .HasForeignKey<UniversiteUser>(x => x.EtudiantId)
            .OnDelete(DeleteBehavior.Cascade);

        model.Entity<Etudiant>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.NumEtud).HasMaxLength(64).IsRequired();
            e.Property(x => x.Email).HasMaxLength(254).IsRequired();
            e.HasIndex(x => x.NumEtud).IsUnique();
            e.HasIndex(x => x.Email).IsUnique();
            e.HasOne(x => x.ParcoursSuivi).WithMany(p => p.Inscrits);
        });

        model.Entity<Parcours>(p =>
        {
            p.HasKey(x => x.Id);
            p.Property(x => x.NomParcours).HasMaxLength(200).IsRequired();
            p.HasIndex(x => new { x.NomParcours, x.AnneeFormation }).IsUnique();
            p.HasMany(x => x.UesEnseignees).WithMany(u => u.EnseigneeDans);
        });

        model.Entity<Ue>(u =>
        {
            u.HasKey(x => x.Id);
            u.Property(x => x.NumeroUe).HasMaxLength(64).IsRequired();
            u.HasIndex(x => x.NumeroUe).IsUnique();
        });

        model.Entity<Note>(n =>
        {
            n.HasKey(x => new { x.EtudiantId, x.UeId });
            n.Property(x => x.Valeur).HasPrecision(5, 2);
            n.HasOne(x => x.Etudiant).WithMany(e => e.NotesObtenues).HasForeignKey(x => x.EtudiantId);
            n.HasOne(x => x.Ue).WithMany(u => u.Notes).HasForeignKey(x => x.UeId);
        });
    }
}
