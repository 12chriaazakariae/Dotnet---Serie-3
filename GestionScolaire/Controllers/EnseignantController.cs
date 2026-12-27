using GestionScolaire.Data;
using GestionScolaire.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestionScolaire.Controllers
{
    [Authorize]
    public class EnseignantController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EnseignantController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? recherche)
        {
            IQueryable<Enseignant> query = _context.Enseignants.AsNoTracking();
            if (!string.IsNullOrWhiteSpace(recherche))
            {
                query = query.Where(e =>
                    e.Nom.Contains(recherche) ||
                    e.Prenom.Contains(recherche) ||
                    e.Specialite.Contains(recherche));
            }

            ViewBag.Recherche = recherche;
            return View(await query.OrderBy(e => e.Nom).ToListAsync());
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var enseignant = await _context.Enseignants.AsNoTracking().FirstOrDefaultAsync(e => e.Id == id);
            if (enseignant == null)
                return NotFound();

            return View(enseignant);
        }

        [HttpGet]
        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Enseignant enseignant)
        {
            if (!ModelState.IsValid)
                return View(enseignant);

            _context.Enseignants.Add(enseignant);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var enseignant = await _context.Enseignants.FindAsync(id);
            if (enseignant == null)
                return NotFound();

            return View(enseignant);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Enseignant enseignant)
        {
            if (id != enseignant.Id)
                return BadRequest();

            if (!ModelState.IsValid)
                return View(enseignant);

            _context.Update(enseignant);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Administrateur")]
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var enseignant = await _context.Enseignants.AsNoTracking().FirstOrDefaultAsync(e => e.Id == id);
            if (enseignant == null)
                return NotFound();

            return View(enseignant);
        }

        [Authorize(Roles = "Administrateur")]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var enseignant = await _context.Enseignants.FindAsync(id);
            if (enseignant == null)
                return NotFound();

            _context.Enseignants.Remove(enseignant);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
