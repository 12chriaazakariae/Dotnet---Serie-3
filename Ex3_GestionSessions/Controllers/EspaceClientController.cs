using Ex3_GestionSessions.Models;
using Microsoft.AspNetCore.Mvc;

namespace Ex3_GestionSessions.Controllers
{
    public class EspaceClientController : Controller
    {
        private const string KeyNom = "VisiteurNom";
        private const string KeyEmail = "VisiteurEmail";
        private const string KeyVisites = "CompteurVisites";

        [HttpGet]
        public IActionResult Index()
        {
            return View(new VisiteurViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Index(VisiteurViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            // Enregistrement des informations dans la session
            HttpContext.Session.SetString(KeyNom, model.Nom);
            HttpContext.Session.SetString(KeyEmail, model.Email);
            HttpContext.Session.SetInt32(KeyVisites, 0);

            return RedirectToAction(nameof(Profil));
        }

        [HttpGet]
        public IActionResult Profil()
        {
            var nom = HttpContext.Session.GetString(KeyNom);
            var email = HttpContext.Session.GetString(KeyEmail);

            // Gestion du cas où aucune information de session n'est disponible
            if (string.IsNullOrEmpty(nom) || string.IsNullOrEmpty(email))
            {
                ViewBag.SessionVide = true;
                return View();
            }

            // Incrémentation du compteur de visites en session
            int visites = (HttpContext.Session.GetInt32(KeyVisites) ?? 0) + 1;
            HttpContext.Session.SetInt32(KeyVisites, visites);

            ViewBag.SessionVide = false;
            ViewBag.Nom = nom;
            ViewBag.Email = email;
            ViewBag.Visites = visites;
            ViewBag.SessionId = HttpContext.Session.Id;

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Deconnexion()
        {
            // Suppression de toutes les données stockées en session
            HttpContext.Session.Clear();
            TempData["Message"] = "Vous avez été déconnecté et les données de session ont été supprimées.";
            return RedirectToAction(nameof(Index));
        }
    }
}
