using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using Web_RM.Data;
using Web_RM.Models;

namespace Web_RM.Controllers
{
    [Authorize]
    public class ProjetsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public ProjetsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);
            var projets = await _context.Projets
                .Where(p => p.ApplicationUserId == userId)
                .ToListAsync();
            return View(projets);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

      
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Titre,Description,ImageUrl,Lien,DateCreation")] Project project)//PROTEGER ID ET DONNES SENSIBLE 
        {
            if (ModelState.IsValid)//VERIFIER EST CE QUE LES DONNEES SONT VALIDE 
            {
                project.ApplicationUserId = _userManager.GetUserId(User)!;
                _context.Add(project);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(project);
        }

       
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var userId = _userManager.GetUserId(User);
            
            var projet = await _context.Projets
                .FirstOrDefaultAsync(p => p.Id == id && p.ApplicationUserId == userId);

            if (projet == null)
            {
                
                return NotFound();
            }
            return View(projet);
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Titre,Description,ImageUrl,Lien,DateCreation,ApplicationUserId")] Project projet)
        {
            if (id != projet.Id)
            {
                return NotFound();
            }

          
            var userId = _userManager.GetUserId(User);
            if (projet.ApplicationUserId != userId)
            {
                return Forbid();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(projet);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                   
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(projet);
        }


        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var userId = _userManager.GetUserId(User);

            var projet = await _context.Projets
                .FirstOrDefaultAsync(p => p.Id == id && p.ApplicationUserId == userId);

            if (projet == null)
            {
                return NotFound();
            }

            return View(projet);
        }


        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var userId = _userManager.GetUserId(User);

            var projet = await _context.Projets.FindAsync(id);

            if (projet == null)
            {
                return NotFound(); 
            }

            if (projet.ApplicationUserId != userId)
            {
                return Forbid(); 
            }

            _context.Projets.Remove(projet);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }



    }
}