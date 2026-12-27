using GestionScolaire.Data;
using GestionScolaire.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestionScolaire.Controllers
{
    [Authorize]
    public class FiliereController : Controller
    {
        private readonly ApplicationDbContext _context;

        public FiliereController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var filieres = await _context.Filieres
                .AsNoTracking()
                .Include(f => f.Inscriptions)
                    .ThenInclude(i => i.Etudiant)
                .OrderBy(f => f.Nom)
                .ToListAsync();

            return View(filieres);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var filiere = await _context.Filieres
                .AsNoTracking()
                .Include(f => f.Inscriptions)
                    .ThenInclude(i => i.Etudiant)
                .FirstOrDefaultAsync(f => f.Id == id);

            if (filiere == null)
                return NotFound();

            return View(filiere);
        }

        [HttpGet]
        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Filiere filiere)
        {
            if (!ModelState.IsValid)
                return View(filiere);

            _context.Filieres.Add(filiere);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var filiere = await _context.Filieres.FindAsync(id);
            if (filiere == null)
                return NotFound();

            return View(filiere);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Filiere filiere)
        {
            if (id != filiere.Id)
                return BadRequest();

            if (!ModelState.IsValid)
                return View(filiere);

            _context.Update(filiere);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Administrateur")]
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var filiere = await _context.Filieres.AsNoTracking().FirstOrDefaultAsync(f => f.Id == id);
            if (filiere == null)
                return NotFound();

            return View(filiere);
        }

        [Authorize(Roles = "Administrateur")]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var filiere = await _context.Filieres.FindAsync(id);
            if (filiere == null)
                return NotFound();

            _context.Filieres.Remove(filiere);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
