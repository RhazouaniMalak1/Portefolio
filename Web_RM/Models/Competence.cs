
using System.ComponentModel.DataAnnotations;//REQUIRED 
using System.ComponentModel.DataAnnotations.Schema;// faire les liens entre les tables avec [ForeignKey]

namespace Web_RM.Models
{
    public class Competence
    {   //ID 
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom de la compétence est requis.")]
        [StringLength(100)]
        [Display(Name = "Compétence")]
        //NOM
        public string Nom { get; set; } = string.Empty;

        // NIVEAU
        [Required(ErrorMessage = "Le niveau est requis.")]
        [Range(1, 5, ErrorMessage = "Le niveau doit être compris entre 1 et 5.")]
        public int Niveau { get; set; }

        //Grâce à cet ID, le système fait le lien avec l'ApplicationUser et atous les attributs 
        public string ApplicationUserId { get; set; } = string.Empty;
        [ForeignKey("ApplicationUserId")]
        public virtual ApplicationUser? ApplicationUser { get; set; }
    }
}