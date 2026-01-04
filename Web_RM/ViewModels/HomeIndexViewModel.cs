
using System.Collections.Generic;
using Web_RM.Models; 

namespace Web_RM.ViewModels
{
    public class HomeIndexViewModel
    {
        
        public string Nom { get; set; } = string.Empty;
        public string Photo { get; set; } = string.Empty;
        public string Bio { get; set; } = string.Empty;
        public string LinkedIn { get; set; } = string.Empty;
        public string GitHub { get; set; } = string.Empty;

      
        public List<Competence> Competences { get; set; } = new List<Competence>();
        public List<Project> Projets { get; set; } = new List<Project>(); 
    }
}