using GestionScolaire.Data;
using GestionScolaire.Models;
using GestionScolaire.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestionScolaire.Controllers
{
    [Authorize(Roles = "Administrateur")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public AdminController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var users = await _userManager.Users.ToListAsync();
            var userList = new List<UserRoleInfo>();

            foreach (var u in users)
            {
                var roles = await _userManager.GetRolesAsync(u);
                userList.Add(new UserRoleInfo
                {
                    NomComplet = $"{u.Prenom} {u.Nom}",
                    Email = u.Email ?? "",
                    Roles = string.Join(", ", roles)
                });
            }

            var vm = new AdminDashboardViewModel
            {
                TotalEtudiants = await _context.Etudiants.CountAsync(),
                TotalFilieres = await _context.Filieres.CountAsync(),
                TotalEnseignants = await _context.Enseignants.CountAsync(),
                TotalInscriptions = await _context.Inscriptions.CountAsync(),
                Utilisateurs = userList
            };

            return View(vm);
        }
    }
}
