using GestionScolaire.Data;
using GestionScolaire.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace GestionScolaire.Controllers
{
    [Authorize]
    public class EtudiantController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EtudiantController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? recherche, int? filiereId)
        {
            // Mémorisation du dernier filtre et compteur de visites en session
            int visites = (HttpContext.Session.GetInt32("PagesConsultees") ?? 0) + 1;
            HttpContext.Session.SetInt32("PagesConsultees", visites);
            if (!string.IsNullOrWhiteSpace(recherche))
            {
                HttpContext.Session.SetString("DerniereRecherche", recherche);
            }

            IQueryable<Etudiant> query = _context.Etudiants
                .AsNoTracking()
                .Include(e => e.Inscriptions)
                    .ThenInclude(i => i.Filiere);

            if (!string.IsNullOrWhiteSpace(recherche))
            {
                query = query.Where(e =>
                    e.Nom.Contains(recherche) ||
                    e.Prenom.Contains(recherche) ||
                    e.Email.Contains(recherche));
            }

            if (filiereId.HasValue)
            {
                query = query.Where(e => e.Inscriptions.Any(i => i.FiliereId == filiereId.Value));
            }

            var filieres = await _context.Filieres.AsNoTracking().OrderBy(f => f.Nom).ToListAsync();
            ViewBag.Filieres = new SelectList(filieres, "Id", "Nom", filiereId);
            ViewBag.Recherche = recherche;
            ViewBag.FiliereId = filiereId;
            ViewBag.DerniereRecherche = HttpContext.Session.GetString("DerniereRecherche");
            ViewBag.PagesConsultees = visites;

            var etudiants = await query.OrderBy(e => e.Nom).ThenBy(e => e.Prenom).ToListAsync();
            return View(etudiants);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var etudiant = await _context.Etudiants
                .AsNoTracking()
                .Include(e => e.Inscriptions)
                    .ThenInclude(i => i.Filiere)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (etudiant == null)
                return NotFound();

            return View(etudiant);
        }

        [HttpGet]
        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Etudiant etudiant)
        {
            if (!ModelState.IsValid)
                return View(etudiant);

            _context.Etudiants.Add(etudiant);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var etudiant = await _context.Etudiants.FindAsync(id);
            if (etudiant == null)
                return NotFound();

            return View(etudiant);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Etudiant etudiant)
        {
            if (id != etudiant.Id)
                return BadRequest();

            if (!ModelState.IsValid)
                return View(etudiant);

            _context.Update(etudiant);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // Seul le rôle Administrateur est autorisé à supprimer un étudiant
        [Authorize(Roles = "Administrateur")]
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var etudiant = await _context.Etudiants
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.Id == id);

            if (etudiant == null)
                return NotFound();

            return View(etudiant);
        }

        [Authorize(Roles = "Administrateur")]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var etudiant = await _context.Etudiants.FindAsync(id);
            if (etudiant == null)
                return NotFound();

            _context.Etudiants.Remove(etudiant);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
