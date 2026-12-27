using Ex4_Bibliotheque.Models;
using Ex4_Bibliotheque.Services;
using Microsoft.AspNetCore.Mvc;

namespace Ex4_Bibliotheque.Controllers
{
    public class CategorieController : Controller
    {
        private readonly IBibliothequeService _service;

        public CategorieController(IBibliothequeService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View(_service.GetCategories());
        }

        [HttpGet]
        public IActionResult Details(int id)
        {
            var categorie = _service.GetCategorieById(id);
            if (categorie == null)
                return NotFound($"Aucune catégorie trouvée avec l'identifiant {id}.");

            return View(categorie);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Categorie categorie)
        {
            if (!ModelState.IsValid)
                return View(categorie);

            _service.AddCategorie(categorie);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var categorie = _service.GetCategorieById(id);
            if (categorie == null)
                return NotFound($"Aucune catégorie trouvée avec l'identifiant {id}.");

            return View(categorie);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Categorie categorie)
        {
            if (id != categorie.Id)
                return BadRequest();

            if (!ModelState.IsValid)
                return View(categorie);

            if (!_service.UpdateCategorie(categorie))
                return NotFound();

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var categorie = _service.GetCategorieById(id);
            if (categorie == null)
                return NotFound($"Aucune catégorie trouvée avec l'identifiant {id}.");

            return View(categorie);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var categorie = _service.GetCategorieById(id);
            if (categorie == null)
                return NotFound();

            if (!_service.DeleteCategorie(id))
            {
                TempData["Erreur"] = "Impossible de supprimer une catégorie qui contient encore des livres.";
                return RedirectToAction(nameof(Index));
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
