using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http; // IMPORTANT pour IFormFile

namespace Web_RM.ViewModels
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Le nom est requis.")]
        public string Nom { get; set; } = string.Empty;
        [Required(ErrorMessage = "Le prénom est requis.")]
        public string Prenom { get; set; } = string.Empty; // Surtout PAS de [EmailAddress] ici !

        [Required]
        [EmailAddress] // Celui-là doit être UNIQUEMENT sur l'Email
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le mot de passe est requis.")]
        [StringLength(100, MinimumLength = 4)]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Les mots de passe ne correspondent pas.")]
        public string ConfirmPassword { get; set; } = string.Empty;

        // --- AJOUTS POUR TON PORTFOLIO ---
        [Required(ErrorMessage = "La biographie est requise.")]
        public string Biographie { get; set; } = string.Empty;

        public IFormFile? Photo { get; set; } // Pour recevoir le fichier image
    }
}