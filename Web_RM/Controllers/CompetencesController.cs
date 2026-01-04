using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using Web_RM.Data;
using Web_RM.Models;

namespace Web_RM.Controllers //var userId = _userManager.GetUserId(User)ON ECRIT CELA PLUSIEURS FOIS DANS LE CODE AU LIEU DE L ECRIRE UNE SEULE CAR User (l'identité du visiteur) est encore vide (n'existe pas encore) au moment de la construction ; elle n'est remplie qu'au moment où on entre dans la méthode
{
    [Authorize]//IL FAUT PASSER PAR LOGIN
    public class CompetencesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public CompetencesController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }//PREPARATION

       
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);
            var competences = await _context.Competences
                .Where(c => c.ApplicationUserId == userId)// FILTER USER ID
                .ToListAsync();
            return View(competences);
        }

        
        public IActionResult Create()
        {
            return View();
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Nom,Niveau")] Competence competence)
        {
            if (ModelState.IsValid)
            {
                competence.ApplicationUserId = _userManager.GetUserId(User)!;
                _context.Add(competence);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(competence);
        }

      
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var userId = _userManager.GetUserId(User);
            var competence = await _context.Competences
                .FirstOrDefaultAsync(c => c.Id == id && c.ApplicationUserId == userId);

            if (competence == null)
            {
                return NotFound();
            }
            return View(competence);
        }

       
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nom,Niveau,ApplicationUserId")] Competence competence)
        {
            if (id != competence.Id)
            {
                return NotFound();
            }

            var userId = _userManager.GetUserId(User);
            if (competence.ApplicationUserId != userId)
            {
                return Forbid();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(competence);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(competence);
        }

       
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var userId = _userManager.GetUserId(User);
           
            var competence = await _context.Competences
                .FirstOrDefaultAsync(m => m.Id == id && m.ApplicationUserId == userId);

            if (competence == null)
            {
                return NotFound();
            }

            return View(competence);
        }

       
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var userId = _userManager.GetUserId(User);
            
            var competence = await _context.Competences
                .FirstOrDefaultAsync(c => c.Id == id && c.ApplicationUserId == userId);

            if (competence != null)
            {
                _context.Competences.Remove(competence);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

       

    }
}