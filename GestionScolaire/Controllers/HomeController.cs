using System.Diagnostics;
using GestionScolaire.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace GestionScolaire.Controllers
{
    public class HomeController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public HomeController(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public IActionResult Index() => View();

        // Page accessible à tout utilisateur connecté (Utilisateur ou Administrateur)
        [Authorize]
        public async Task<IActionResult> EspaceMembre()
        {
            var user = await _userManager.GetUserAsync(User);
            var roles = user != null ? await _userManager.GetRolesAsync(user) : new List<string>();

            int visites = (HttpContext.Session.GetInt32("PagesConsultees") ?? 0) + 1;
            HttpContext.Session.SetInt32("PagesConsultees", visites);

            ViewBag.NomComplet = user != null ? $"{user.Prenom} {user.Nom}" : User.Identity?.Name;
            ViewBag.Email = user?.Email;
            ViewBag.Roles = string.Join(", ", roles);
            ViewBag.PagesConsultees = visites;
            ViewBag.DerniereRecherche = HttpContext.Session.GetString("DerniereRecherche") ?? "Aucune";

            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
