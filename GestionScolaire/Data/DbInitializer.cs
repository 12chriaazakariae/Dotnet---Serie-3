using GestionScolaire.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace GestionScolaire.Data
{
    public static class DbInitializer
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            var context = serviceProvider.GetRequiredService<ApplicationDbContext>();
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            // 1. Initialisation des rôles Administrateur et Utilisateur
            string[] roles = { "Administrateur", "Utilisateur" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            // 2. Création des comptes par défaut (Admin et Utilisateur)
            var adminEmail = "admin@emsi.ma";
            if (await userManager.FindByEmailAsync(adminEmail) == null)
            {
                var admin = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    Nom = "Chriaa",
                    Prenom = "Zakariae",
                    EmailConfirmed = true
                };
                var res = await userManager.CreateAsync(admin, "Admin@1234");
                if (res.Succeeded)
                {
                    await userManager.AddToRoleAsync(admin, "Administrateur");
                }
            }

            var userEmail = "utilisateur@emsi.ma";
            if (await userManager.FindByEmailAsync(userEmail) == null)
            {
                var user = new ApplicationUser
                {
                    UserName = userEmail,
                    Email = userEmail,
                    Nom = "Benali",
                    Prenom = "Salma",
                    EmailConfirmed = true
                };
                var res = await userManager.CreateAsync(user, "User@1234");
                if (res.Succeeded)
                {
                    await userManager.AddToRoleAsync(user, "Utilisateur");
                }
            }

            // 3. Insertion d'au moins 3 filières
            if (!await context.Filieres.AnyAsync())
            {
                context.Filieres.AddRange(
                    new Filiere { Nom = "IIR", Description = "Ingénierie Informatique et Réseaux (Développement, Cloud, IA)" },
                    new Filiere { Nom = "IFA", Description = "Ingénierie Financière et Audit" },
                    new Filiere { Nom = "GC", Description = "Génie Civil, Bâtiments et Travaux Publics" }
                );
                await context.SaveChangesAsync();
            }

            // 4. Insertion d'au moins 5 étudiants (ici 6)
            if (!await context.Etudiants.AnyAsync())
            {
                context.Etudiants.AddRange(
                    new Etudiant { Nom = "Chriaa", Prenom = "Zakariae", Email = "zakariae.chriaa@emsi.ma", DateNaissance = new DateTime(2003, 5, 14), Telephone = "0612345678" },
                    new Etudiant { Nom = "Benali", Prenom = "Salma", Email = "salma.benali@emsi.ma", DateNaissance = new DateTime(2004, 2, 22), Telephone = "0623456789" },
                    new Etudiant { Nom = "El Idrissi", Prenom = "Youssef", Email = "youssef.elidrissi@emsi.ma", DateNaissance = new DateTime(2003, 9, 8), Telephone = "0634567890" },
                    new Etudiant { Nom = "Tazi", Prenom = "Kenza", Email = "kenza.tazi@emsi.ma", DateNaissance = new DateTime(2004, 11, 3), Telephone = "0645678901" },
                    new Etudiant { Nom = "Alaoui", Prenom = "Mehdi", Email = "mehdi.alaoui@emsi.ma", DateNaissance = new DateTime(2002, 7, 19), Telephone = "0656789012" },
                    new Etudiant { Nom = "Berrada", Prenom = "Nour", Email = "nour.berrada@emsi.ma", DateNaissance = new DateTime(2004, 4, 27), Telephone = "0667890123" }
                );
                await context.SaveChangesAsync();
            }

            // 5. Insertion de plusieurs inscriptions
            if (!await context.Inscriptions.AnyAsync())
            {
                var filieres = await context.Filieres.ToListAsync();
                var etudiants = await context.Etudiants.ToListAsync();
                var iir = filieres.First(f => f.Nom == "IIR");
                var ifa = filieres.First(f => f.Nom == "IFA");
                var gc = filieres.First(f => f.Nom == "GC");

                context.Inscriptions.AddRange(
                    new Inscription { EtudiantId = etudiants[0].Id, FiliereId = iir.Id, DateInscription = new DateTime(2025, 9, 10), AnneeUniversitaire = "2025-2026" },
                    new Inscription { EtudiantId = etudiants[0].Id, FiliereId = iir.Id, DateInscription = new DateTime(2026, 9, 12), AnneeUniversitaire = "2026-2027" },
                    new Inscription { EtudiantId = etudiants[1].Id, FiliereId = iir.Id, DateInscription = new DateTime(2026, 9, 14), AnneeUniversitaire = "2026-2027" },
                    new Inscription { EtudiantId = etudiants[2].Id, FiliereId = ifa.Id, DateInscription = new DateTime(2026, 9, 15), AnneeUniversitaire = "2026-2027" },
                    new Inscription { EtudiantId = etudiants[3].Id, FiliereId = iir.Id, DateInscription = new DateTime(2026, 9, 16), AnneeUniversitaire = "2026-2027" },
                    new Inscription { EtudiantId = etudiants[4].Id, FiliereId = gc.Id, DateInscription = new DateTime(2026, 9, 18), AnneeUniversitaire = "2026-2027" },
                    new Inscription { EtudiantId = etudiants[5].Id, FiliereId = ifa.Id, DateInscription = new DateTime(2026, 9, 20), AnneeUniversitaire = "2026-2027" }
                );
                await context.SaveChangesAsync();
            }

            // 6. Insertion des enseignants (TP de synthèse)
            if (!await context.Enseignants.AnyAsync())
            {
                context.Enseignants.AddRange(
                    new Enseignant { Nom = "Mansouri", Prenom = "Karim", Email = "k.mansouri@emsi.ma", Specialite = "ASP.NET Core & .NET", Telephone = "0671112233" },
                    new Enseignant { Nom = "Fassi", Prenom = "Nadia", Email = "n.fassi@emsi.ma", Specialite = "Bases de Données & SQL Server", Telephone = "0672223344" },
                    new Enseignant { Nom = "Bennani", Prenom = "Omar", Email = "o.bennani@emsi.ma", Specialite = "Administration Linux & Réseaux", Telephone = "0673334455" },
                    new Enseignant { Nom = "Lahlou", Prenom = "Sanae", Email = "s.lahlou@emsi.ma", Specialite = "Intelligence Artificielle", Telephone = "0674445566" }
                );
                await context.SaveChangesAsync();
            }
        }
    }
}
