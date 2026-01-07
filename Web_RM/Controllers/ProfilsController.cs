using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using Web_RM.Models; 

namespace Web_RM.Controllers
{// PAS DE AUTHORIZE CAR ON VEUT QUE TOUT LE MONDE PUISSE VOIR LES PROFILS
    public class ProfilsController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public ProfilsController(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

       
        public async Task<IActionResult> Index()
        {
           
        var utilisateurs = await _userManager.Users
        .Where(u => u.Projets.Any())
        .ToListAsync();
            return View(utilisateurs);
        }

       
        public async Task<IActionResult> Details(string id)//IL PREND EN PARAMETRE L'ID DE L'UTILISATEUR Il accepte le vide pas obligé de mettre ?
        {
            if (id == null)//Verifie l'URL
            {
                return NotFound();
            }

            var utilisateur = await _userManager.Users
                .Include(u => u.Projets)      //AFFICHER LES PROJETS
                .Include(u => u.Competences) //AFFICHER LES COMPETENCES
                .FirstOrDefaultAsync(u => u.Id == id);//RECHERCHE L'UTILISATEUR AVEC L'ID DONNE SI ON A FAIT WHERE IL DONNE UNE LISTE

            if (utilisateur == null) //Vérifie dans la base de données
            {
                return NotFound();
            }

            return View(utilisateur);
        }
       
        [HttpGet]
        public async Task<IActionResult> Edit() 
        {
            var utilisateur = await _userManager.GetUserAsync(User);
            if (utilisateur == null)
            {
                return NotFound("Impossible de charger l'utilisateur.");
            }

           
            return View(utilisateur);
        }

        [HttpPost]
        [ValidateAntiForgeryToken] 
        public async Task<IActionResult> Edit(ApplicationUser model)
        {
           
            if (!ModelState.IsValid)
            {
                
                return View(model);
            }

            var utilisateur = await _userManager.GetUserAsync(User);
            if (utilisateur == null)
            {
                return NotFound("Impossible de charger l'utilisateur.");
            }

           
            utilisateur.Nom = model.Nom;
            utilisateur.Prenom = model.Prenom;
            utilisateur.TitreProfil = model.TitreProfil;
            utilisateur.Biographie = model.Biographie;
            utilisateur.ImageUrl = model.ImageUrl; 

           
            var result = await _userManager.UpdateAsync(utilisateur);

            if (result.Succeeded)
            {
              
                
                return RedirectToAction(nameof(Details), new { id = utilisateur.Id });
            }

            
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(model);
        }
    }
}