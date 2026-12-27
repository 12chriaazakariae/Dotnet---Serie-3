using Ex4_Bibliotheque.Models;

namespace Ex4_Bibliotheque.Services
{
    public class BibliothequeService : IBibliothequeService
    {
        private readonly List<Categorie> _categories = new();
        private readonly List<Livre> _livres = new();

        public BibliothequeService()
        {
            // Données initiales de démonstration
            _categories.AddRange(new[]
            {
                new Categorie { Id = 1, Libelle = "Développement Web" },
                new Categorie { Id = 2, Libelle = "Bases de Données" },
                new Categorie { Id = 3, Libelle = "Architecture Logicielle" },
                new Categorie { Id = 4, Libelle = "Algorithmique & IA" }
            });

            _livres.AddRange(new[]
            {
                new Livre { Id = 1, Titre = "ASP.NET Core in Action", Auteur = "Andrew Lock", ISBN = "978-1633438620", DatePublication = new DateTime(2023, 6, 15), Disponible = true, CategorieId = 1 },
                new Livre { Id = 2, Titre = "Entity Framework Core in Action", Auteur = "Jon P Smith", ISBN = "978-1617298363", DatePublication = new DateTime(2021, 4, 20), Disponible = true, CategorieId = 2 },
                new Livre { Id = 3, Titre = "Clean Architecture", Auteur = "Robert C. Martin", ISBN = "978-0134494166", DatePublication = new DateTime(2017, 9, 10), Disponible = false, CategorieId = 3 },
                new Livre { Id = 4, Titre = "Pro C# 10 with .NET 6", Auteur = "Andrew Troelsen", ISBN = "978-1484278680", DatePublication = new DateTime(2022, 8, 5), Disponible = true, CategorieId = 1 },
                new Livre { Id = 5, Titre = "SQL Server 2022 Administration", Auteur = "Bob Ward", ISBN = "978-1484288634", DatePublication = new DateTime(2022, 11, 1), Disponible = false, CategorieId = 2 },
                new Livre { Id = 6, Titre = "Introduction aux Algorithmes", Auteur = "Thomas H. Cormen", ISBN = "978-2100545261", DatePublication = new DateTime(2020, 3, 12), Disponible = true, CategorieId = 4 }
            });

            SynchroniserNavigation();
        }

        private void SynchroniserNavigation()
        {
            foreach (var cat in _categories)
            {
                cat.Livres = _livres.Where(l => l.CategorieId == cat.Id).ToList();
            }

            foreach (var livre in _livres)
            {
                livre.Categorie = _categories.FirstOrDefault(c => c.Id == livre.CategorieId);
            }
        }

        public List<Categorie> GetCategories()
        {
            SynchroniserNavigation();
            return _categories.OrderBy(c => c.Libelle).ToList();
        }

        public Categorie? GetCategorieById(int id)
        {
            SynchroniserNavigation();
            return _categories.FirstOrDefault(c => c.Id == id);
        }

        public void AddCategorie(Categorie categorie)
        {
            categorie.Id = _categories.Count > 0 ? _categories.Max(c => c.Id) + 1 : 1;
            _categories.Add(categorie);
            SynchroniserNavigation();
        }

        public bool UpdateCategorie(Categorie categorie)
        {
            var existing = _categories.FirstOrDefault(c => c.Id == categorie.Id);
            if (existing == null) return false;
            existing.Libelle = categorie.Libelle;
            SynchroniserNavigation();
            return true;
        }

        public bool DeleteCategorie(int id)
        {
            var existing = _categories.FirstOrDefault(c => c.Id == id);
            if (existing == null) return false;
            // Interdire ou nettoyer les livres liés : ici on ne supprime que si aucun livre n'y est rattaché
            if (_livres.Any(l => l.CategorieId == id)) return false;
            _categories.Remove(existing);
            SynchroniserNavigation();
            return true;
        }

        public List<Livre> GetLivres(string? recherche = null, bool uniquementDisponibles = false)
        {
            SynchroniserNavigation();
            IEnumerable<Livre> query = _livres;

            if (!string.IsNullOrWhiteSpace(recherche))
            {
                query = query.Where(l =>
                    l.Titre.Contains(recherche, StringComparison.OrdinalIgnoreCase) ||
                    l.Auteur.Contains(recherche, StringComparison.OrdinalIgnoreCase));
            }

            if (uniquementDisponibles)
            {
                query = query.Where(l => l.Disponible);
            }

            return query.OrderBy(l => l.Titre).ToList();
        }

        public Livre? GetLivreById(int id)
        {
            SynchroniserNavigation();
            return _livres.FirstOrDefault(l => l.Id == id);
        }

        public void AddLivre(Livre livre)
        {
            livre.Id = _livres.Count > 0 ? _livres.Max(l => l.Id) + 1 : 1;
            _livres.Add(livre);
            SynchroniserNavigation();
        }

        public bool UpdateLivre(Livre livre)
        {
            var existing = _livres.FirstOrDefault(l => l.Id == livre.Id);
            if (existing == null) return false;

            existing.Titre = livre.Titre;
            existing.Auteur = livre.Auteur;
            existing.ISBN = livre.ISBN;
            existing.DatePublication = livre.DatePublication;
            existing.Disponible = livre.Disponible;
            existing.CategorieId = livre.CategorieId;
            SynchroniserNavigation();
            return true;
        }

        public bool DeleteLivre(int id)
        {
            var existing = _livres.FirstOrDefault(l => l.Id == id);
            if (existing == null) return false;
            _livres.Remove(existing);
            SynchroniserNavigation();
            return true;
        }
    }
}
