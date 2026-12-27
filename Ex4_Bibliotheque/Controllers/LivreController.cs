using Ex4_Bibliotheque.Models;
using Ex4_Bibliotheque.Services;
using Ex4_Bibliotheque.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Ex4_Bibliotheque.Controllers
{
    public class LivreController : Controller
    {
        private readonly IBibliothequeService _service;

        public LivreController(IBibliothequeService service)
        {
            _service = service;
        }

        private IEnumerable<SelectListItem> BuildCategoriesSelectList(int? selectedId = null)
        {
            return _service.GetCategories().Select(c => new SelectListItem
            {
                Value = c.Id.ToString(),
                Text = c.Libelle,
                Selected = selectedId.HasValue && c.Id == selectedId.Value
            }).ToList();
        }

        [HttpGet]
        public IActionResult Index(string? recherche, bool uniquementDisponibles = false)
        {
            var livres = _service.GetLivres(recherche, uniquementDisponibles);
            ViewBag.Recherche = recherche;
            ViewBag.UniquementDisponibles = uniquementDisponibles;
            return View(livres);
        }

        [HttpGet]
        public IActionResult Details(int id)
        {
            var livre = _service.GetLivreById(id);
            if (livre == null)
                return NotFound($"Aucun livre trouvé avec l'identifiant {id}.");

            return View(livre);
        }

        [HttpGet]
        public IActionResult Create()
        {
            var vm = new LivreFormViewModel
            {
                Categories = BuildCategoriesSelectList()
            };
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(LivreFormViewModel vm)
        {
            if (_service.GetCategorieById(vm.CategorieId) == null)
            {
                ModelState.AddModelError(nameof(vm.CategorieId), "La catégorie sélectionnée n'existe pas.");
            }

            if (!ModelState.IsValid)
            {
                vm.Categories = BuildCategoriesSelectList(vm.CategorieId);
                return View(vm);
            }

            var livre = new Livre
            {
                Titre = vm.Titre,
                Auteur = vm.Auteur,
                ISBN = vm.ISBN,
                DatePublication = vm.DatePublication,
                Disponible = vm.Disponible,
                CategorieId = vm.CategorieId
            };

            _service.AddLivre(livre);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var livre = _service.GetLivreById(id);
            if (livre == null)
                return NotFound($"Aucun livre trouvé avec l'identifiant {id}.");

            var vm = new LivreFormViewModel
            {
                Id = livre.Id,
                Titre = livre.Titre,
                Auteur = livre.Auteur,
                ISBN = livre.ISBN,
                DatePublication = livre.DatePublication,
                Disponible = livre.Disponible,
                CategorieId = livre.CategorieId,
                Categories = BuildCategoriesSelectList(livre.CategorieId)
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, LivreFormViewModel vm)
        {
            if (id != vm.Id)
                return BadRequest();

            if (_service.GetCategorieById(vm.CategorieId) == null)
            {
                ModelState.AddModelError(nameof(vm.CategorieId), "La catégorie sélectionnée n'existe pas.");
            }

            if (!ModelState.IsValid)
            {
                vm.Categories = BuildCategoriesSelectList(vm.CategorieId);
                return View(vm);
            }

            var ok = _service.UpdateLivre(new Livre
            {
                Id = vm.Id,
                Titre = vm.Titre,
                Auteur = vm.Auteur,
                ISBN = vm.ISBN,
                DatePublication = vm.DatePublication,
                Disponible = vm.Disponible,
                CategorieId = vm.CategorieId
            });

            if (!ok)
                return NotFound();

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var livre = _service.GetLivreById(id);
            if (livre == null)
                return NotFound($"Aucun livre trouvé avec l'identifiant {id}.");

            return View(livre);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            if (!_service.DeleteLivre(id))
                return NotFound();

            return RedirectToAction(nameof(Index));
        }
    }
}
