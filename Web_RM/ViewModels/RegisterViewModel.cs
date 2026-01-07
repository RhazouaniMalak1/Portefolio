using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http; //  pour IFormFile

namespace Web_RM.ViewModels
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Le nom est requis.")]
        public string Nom { get; set; } = string.Empty;
        [Required(ErrorMessage = "Le prénom est requis.")]
        public string Prenom { get; set; } = string.Empty; 

        [Required]
        [EmailAddress] 
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le mot de passe est requis.")]
        [StringLength(100, MinimumLength = 4)]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Les mots de passe ne correspondent pas.")]
        public string ConfirmPassword { get; set; } = string.Empty;

       
        [Required(ErrorMessage = "La biographie est requise.")]
        public string Biographie { get; set; } = string.Empty;

        public IFormFile? Photo { get; set; } 
    }
}