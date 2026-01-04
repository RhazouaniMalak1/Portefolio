
using System;
using System.ComponentModel.DataAnnotations;// REQUIRED 

namespace Web_RM.Models
{
    public class Message
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom est requis.")]//DATA ANNOTATION 
        [StringLength(100, ErrorMessage = "Le nom ne peut pas dépasser 100 caractères.")]
        public string Nom { get; set; } = string.Empty; 

        [Required(ErrorMessage = "L'adresse e-mail est requise.")]
        [EmailAddress(ErrorMessage = "Format d'adresse e-mail invalide.")]
        [StringLength(150, ErrorMessage = "L'e-mail ne peut pas dépasser 150 caractères.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le contenu du message est requis.")]
        [StringLength(1000, ErrorMessage = "Le message ne peut pas dépasser 1000 caractères.")]
        public string Contenu { get; set; } = string.Empty; 

        public DateTime DateEnvoi { get; set; } = DateTime.Now;
    }
}