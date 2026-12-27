using GestionScolaire.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace GestionScolaire.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Etudiant> Etudiants { get; set; } = null!;
        public DbSet<Filiere> Filieres { get; set; } = null!;
        public DbSet<Inscription> Inscriptions { get; set; } = null!;
        public DbSet<Enseignant> Enseignants { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Inscription>()
                .HasOne(i => i.Etudiant)
                .WithMany(e => e.Inscriptions)
                .HasForeignKey(i => i.EtudiantId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Inscription>()
                .HasOne(i => i.Filiere)
                .WithMany(f => f.Inscriptions)
                .HasForeignKey(i => i.FiliereId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
