using Microsoft.AspNetCore.Identity;
using System.Collections.Generic;//POUR LES LISTES   EX ICollection
using System.ComponentModel.DataAnnotations;//POUR LES REGLES DE VALIDITE EX REQUIRED 

namespace Web_RM.Models
{
    public class ApplicationUser : IdentityUser//HERITAGE 
    {
        [Required(ErrorMessage = "Le nom de famille est requis.")]// Data Annotation
        [StringLength(50)]
        public string Nom { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le prénom est requis.")]
        [StringLength(50)]
        public string Prenom { get; set; } = string.Empty;

        [StringLength(150)]
        [Display(Name = "Titre du Profil")]//Titre du Profil sur l'étiquette (Label)
        public string? TitreProfil { get; set; }//IL N EST PAS OBLIGATOIRE IL PEUT ETRE NULLABLE 

        [StringLength(1500)]
        [DataType(DataType.MultilineText)]//grande boîte (textarea) pour écrire un paragraphe
        public string? Biographie { get; set; }

        
        [StringLength(500)] 
        [Display(Name = "Photo de profil")]
      
        public string? ImageUrl { get; set; }//ne stocke pas l'image dans la base de données 

        public virtual ICollection<Project> Projets { get; set; } = new List<Project>();//relation Un-à-Plusieurs
        public virtual ICollection<Competence> Competences { get; set; } = new List<Competence>();
    }
}