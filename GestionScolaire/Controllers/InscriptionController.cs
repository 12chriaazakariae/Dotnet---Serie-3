using GestionScolaire.Data;
using GestionScolaire.Models;
using GestionScolaire.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace GestionScolaire.Controllers
{
    [Authorize]
    public class InscriptionController : Controller
    {
        private readonly ApplicationDbContext _context;

        public InscriptionController(ApplicationDbContext context)
        {
            _context = context;
        }

        private async Task<InscriptionCreateViewModel> BuildViewModelAsync(InscriptionCreateViewModel? vm = null)
        {
            vm ??= new InscriptionCreateViewModel();

            vm.Etudiants = await _context.Etudiants
                .AsNoTracking()
                .OrderBy(e => e.Nom)
                .Select(e => new SelectListItem
                {
                    Value = e.Id.ToString(),
                    Text = $"{e.Nom} {e.Prenom} ({e.Email})"
                }).ToListAsync();

            vm.Filieres = await _context.Filieres
                .AsNoTracking()
                .OrderBy(f => f.Nom)
                .Select(f => new SelectListItem
                {
                    Value = f.Id.ToString(),
                    Text = $"{f.Nom} — {f.Description}"
                }).ToListAsync();

            return vm;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var inscriptions = await _context.Inscriptions
                .AsNoTracking()
                .Include(i => i.Etudiant)
                .Include(i => i.Filiere)
                .OrderByDescending(i => i.DateInscription)
                .ToListAsync();

            return View(inscriptions);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            return View(await BuildViewModelAsync());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(InscriptionCreateViewModel vm)
        {
            if (!ModelState.IsValid)
                return View(await BuildViewModelAsync(vm));

            var inscription = new Inscription
            {
                EtudiantId = vm.EtudiantId,
                FiliereId = vm.FiliereId,
                DateInscription = vm.DateInscription,
                AnneeUniversitaire = vm.AnneeUniversitaire
            };

            _context.Inscriptions.Add(inscription);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Administrateur")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var inscription = await _context.Inscriptions.FindAsync(id);
            if (inscription == null)
                return NotFound();

            _context.Inscriptions.Remove(inscription);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
