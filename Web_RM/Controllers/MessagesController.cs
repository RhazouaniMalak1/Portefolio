
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using Web_RM.Data;
using Web_RM.Models; 

namespace Web_RM.Controllers
{
    [Authorize(Roles = "Admin")] 
    public class MessagesController : Controller
    {
        private readonly ApplicationDbContext _context;

        
        public MessagesController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            
            var messages = await _context.Messages
                                        .OrderByDescending(m => m.DateEnvoi)
                                        .ToListAsync();

           
            return View(messages);
        }

        public async Task<IActionResult> Details(int? id)
        {
          
            if (id == null)
            {
                return NotFound();
            }

            
         
            var message = await _context.Messages
                                        .FirstOrDefaultAsync(m => m.Id == id);

           
            if (message == null)
            {
                return NotFound();
            }

            
            return View(message);
        }

       
        public async Task<IActionResult> Delete(int? id)
        {
           
            if (id == null)
            {
                return NotFound();
            }

            
            var message = await _context.Messages
                                        .FirstOrDefaultAsync(m => m.Id == id);

            if (message == null)
            {
                return NotFound();
            }

           
            return View(message);
        }

        
        [HttpPost, ActionName("Delete")] 
        [ValidateAntiForgeryToken] 
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var message = await _context.Messages.FindAsync(id);

            
            if (message == null)
            {
                TempData["ErrorMessage"] = "Message introuvable ou déjà supprimé.";
                return RedirectToAction(nameof(Index));
            }

            _context.Messages.Remove(message);
          
            await _context.SaveChangesAsync();

           
            TempData["SuccessMessage"] = "Message supprimé avec succès.";
            return RedirectToAction(nameof(Index));
        }

      
        private bool MessageExists(int id)
        {
           
            return _context.Messages.Any(e => e.Id == id);
        }
    }
}