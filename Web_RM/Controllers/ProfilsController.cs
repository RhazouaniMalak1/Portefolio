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
        // Action pour afficher le formulaire de modification (GET)
        [HttpGet]
        public async Task<IActionResult> Edit() // Pas besoin d'ID car on cible l'utilisateur connecté
        {
            var utilisateur = await _userManager.GetUserAsync(User);
            if (utilisateur == null)
            {
                return NotFound("Impossible de charger l'utilisateur.");
            }

            // Nous renvoyons l'objet utilisateur lui-même car il contient tous les champs que nous voulons éditer.
            return View(utilisateur);
        }

        // Action pour traiter la soumission du formulaire de modification (POST)
        [HttpPost]
        [ValidateAntiForgeryToken] // Sécurité contre les attaques CSRF
        public async Task<IActionResult> Edit(ApplicationUser model)
        {
            // 1. Vérification de la sécurité
            if (!ModelState.IsValid)
            {
                // Si la validation du modèle côté client/serveur échoue, on retourne à la vue avec les erreurs.
                return View(model);
            }

            var utilisateur = await _userManager.GetUserAsync(User);
            if (utilisateur == null)
            {
                return NotFound("Impossible de charger l'utilisateur.");
            }

            // 2. Mise à jour des champs que l'utilisateur est autorisé à modifier
            utilisateur.Nom = model.Nom;
            utilisateur.Prenom = model.Prenom;
            utilisateur.TitreProfil = model.TitreProfil;
            utilisateur.Biographie = model.Biographie;
            utilisateur.ImageUrl = model.ImageUrl; // Attention: S'assurer que le champ ImageUrl est bien géré (lien, pas l'image elle-même)

            // 3. Sauvegarde des changements dans la base de données
            var result = await _userManager.UpdateAsync(utilisateur);

            if (result.Succeeded)
            {
                // Mise à jour des claims si nécessaire (ici, on ne touche pas aux claims principaux comme Email/UserName)

                // Redirection vers la page de profil ou une page de confirmation
                return RedirectToAction(nameof(Details), new { id = utilisateur.Id });
            }

            // Gestion des erreurs de la mise à jour d'Identity
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(model);
        }
    }
}