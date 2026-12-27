using Ex2_CatalogueFormations.Models;
using Microsoft.AspNetCore.Mvc;

namespace Ex2_CatalogueFormations.Controllers
{
    public class FormationController : Controller
    {
        // Liste temporaire en mémoire pour démarrer sans base de données
        private static readonly List<Formation> _formations = new()
        {
            new Formation { Id = 1, Intitule = "ASP.NET Core MVC", Description = "Création d'applications Web MVC avec Razor et Tag Helpers.", Duree = 30, Prix = 2500m },
            new Formation { Id = 2, Intitule = "Entity Framework Core", Description = "Accès aux données relationnelles, LINQ et migrations SQL Server.", Duree = 24, Prix = 2200m },
            new Formation { Id = 3, Intitule = "Programmation C# Avancée", Description = "POO, génériques, LINQ, gestion des exceptions et fichiers.", Duree = 35, Prix = 2800m },
            new Formation { Id = 4, Intitule = "Initiation HTML5 & Bootstrap", Description = "Mise en page responsive pour interfaces Web modernes.", Duree = 15, Prix = 1200m },
            new Formation { Id = 5, Intitule = "API REST avec ASP.NET Core", Description = "Conception d'API RESTful, DTO, validation et Swagger.", Duree = 20, Prix = 3000m }
        };

        // Route personnalisée vers la liste des formations
        [HttpGet]
        [Route("")]
        [Route("catalogue-formations")]
        [Route("Formation")]
        [Route("Formation/Index")]
        public IActionResult Index(string? recherche, decimal? prixMax)
        {
            IEnumerable<Formation> resultat = _formations;

            if (!string.IsNullOrWhiteSpace(recherche))
            {
                resultat = resultat.Where(f =>
                    f.Intitule.Contains(recherche, StringComparison.OrdinalIgnoreCase));
            }

            if (prixMax.HasValue)
            {
                resultat = resultat.Where(f => f.Prix <= prixMax.Value);
            }

            ViewBag.Recherche = recherche;
            ViewBag.PrixMax = prixMax;

            return View(resultat.ToList());
        }

        [HttpGet]
        public IActionResult Details(int id)
        {
            var formation = _formations.FirstOrDefault(f => f.Id == id);
            if (formation == null)
                return NotFound();

            return View(formation);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Formation formation)
        {
            if (!ModelState.IsValid)
                return View(formation);

            formation.Id = _formations.Count > 0 ? _formations.Max(f => f.Id) + 1 : 1;
            _formations.Add(formation);

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var formation = _formations.FirstOrDefault(f => f.Id == id);
            if (formation == null)
                return NotFound();

            return View(formation);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Formation formation)
        {
            if (id != formation.Id)
                return BadRequest();

            if (!ModelState.IsValid)
                return View(formation);

            var existante = _formations.FirstOrDefault(f => f.Id == id);
            if (existante == null)
                return NotFound();

            existante.Intitule = formation.Intitule;
            existante.Description = formation.Description;
            existante.Duree = formation.Duree;
            existante.Prix = formation.Prix;

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var formation = _formations.FirstOrDefault(f => f.Id == id);
            if (formation == null)
                return NotFound();

            return View(formation);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var formation = _formations.FirstOrDefault(f => f.Id == id);
            if (formation == null)
                return NotFound();

            _formations.Remove(formation);
            return RedirectToAction(nameof(Index));
        }
    }
}
