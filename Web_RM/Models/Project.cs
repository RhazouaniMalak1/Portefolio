using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;//FOREIGN KEY

namespace Web_RM.Models
{
    public class Project
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le titre est requis.")]
        [StringLength(100, ErrorMessage = "Le titre ne peut pas dépasser 100 caractères.")]
        public string Titre { get; set; } = string.Empty;

        [Required(ErrorMessage = "La description est requise.")]
        [StringLength(1000, ErrorMessage = "La description ne peut pas dépasser 1000 caractères.")]
        public string Description { get; set; } = string.Empty;

        [Display(Name = "URL de l'Image")]
        [StringLength(500, ErrorMessage = "L'URL de l'image ne peut pas dépasser 500 caractères.")]
        [DataType(DataType.Url, ErrorMessage = "Ceci n'est pas une URL valide.")]
        public string? ImageUrl { get; set; }// C EST PAS OBLIGATOIRE 

        [Display(Name = "Lien du Projet")]//LABEL
        [StringLength(500, ErrorMessage = "Le lien du projet ne peut pas dépasser 500 caractères.")]
        [DataType(DataType.Url, ErrorMessage = "Ceci n'est pas une URL valide.")]
        public string? Lien { get; set; }

        [Display(Name = "Date de Création")]
        [DataType(DataType.Date)]// FORMMAT CALENDRIER 
        public DateTime DateCreation { get; set; } = DateTime.Now;

        
        public string ApplicationUserId { get; set; } = string.Empty;
        [ForeignKey("ApplicationUserId")]
        public virtual ApplicationUser? ApplicationUser { get; set; }
    }
}