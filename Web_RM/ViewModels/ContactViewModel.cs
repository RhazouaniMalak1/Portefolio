
using System;
using System.ComponentModel.DataAnnotations;

namespace Web_RM.ViewModels
{
    public class ContactViewModel
    {
        [Required(ErrorMessage = "Votre nom est requis.")]
        [StringLength(100, ErrorMessage = "Votre nom ne peut pas dépasser 100 caractères.")]
        public string Nom { get; set; } = string.Empty; 

        [Required(ErrorMessage = "Votre adresse e-mail est requise.")]
        [EmailAddress(ErrorMessage = "Veuillez entrer une adresse e-mail valide.")]
        [StringLength(150, ErrorMessage = "Votre e-mail ne peut pas dépasser 150 caractères.")]
        public string Email { get; set; } = string.Empty; 

        [Required(ErrorMessage = "Le message est requis.")]
        [StringLength(1000, ErrorMessage = "Le message ne peut pas dépasser 1000 caractères.")]
        [DataType(DataType.MultilineText)] 
        public string Contenu { get; set; } = string.Empty; 
    }
}