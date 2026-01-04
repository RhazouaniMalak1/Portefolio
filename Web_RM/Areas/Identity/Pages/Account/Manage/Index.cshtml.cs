
using System;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Web_RM.Models;

namespace Web_RM.Areas.Identity.Pages.Account.Manage
{
    public class IndexModel : PageModel
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public IndexModel(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            IWebHostEnvironment webHostEnvironment)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _webHostEnvironment = webHostEnvironment;
        }

        public string? Username { get; set; }
        public string? CurrentImageUrl { get; set; }

        [TempData]
        public string? StatusMessage { get; set; }

        [BindProperty]
        public InputModel Input { get; set; } = new InputModel();

        public class InputModel
        {
            [Display(Name = "Changer la photo de profil")]
            public IFormFile? NewProfilePicture { get; set; }

            [Required]
            [Display(Name = "Prénom")]
            public string Prenom { get; set; } = string.Empty;

            [Required]
            [Display(Name = "Nom")]
            public string Nom { get; set; } = string.Empty;

            public string? TitreProfil { get; set; }
            public string? Biographie { get; set; }
        }

        private async Task LoadAsync(ApplicationUser user)
        {
            var userName = await _userManager.GetUserNameAsync(user);
            Username = userName;
            CurrentImageUrl = user.ImageUrl;

            Input = new InputModel
            {
                Nom = user.Nom,
                Prenom = user.Prenom,
                TitreProfil = user.TitreProfil,
                Biographie = user.Biographie
            };
        }

        public async Task<IActionResult> OnGetAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound();
            await LoadAsync(user);
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound();

            if (!ModelState.IsValid)
            {
                await LoadAsync(user);
                return Page();
            }

            if (Input.NewProfilePicture != null)
            {
                string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images/avatars");
                string uniqueFileName = Guid.NewGuid().ToString() + "_" + Input.NewProfilePicture.FileName;
                string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                Directory.CreateDirectory(uploadsFolder);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await Input.NewProfilePicture.CopyToAsync(fileStream);
                }

                // On enregistre le nom du fichier, et non l'URL complète
                user.ImageUrl = uniqueFileName;
            }

            user.Prenom = Input.Prenom;
            user.Nom = Input.Nom;
            user.TitreProfil = Input.TitreProfil;
            user.Biographie = Input.Biographie;

            await _userManager.UpdateAsync(user);
            await _signInManager.RefreshSignInAsync(user);
            StatusMessage = "Votre profil a été mis à jour";
            return RedirectToPage();
        }
    }
}