using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GestionScolaire.ViewModels
{
    public class InscriptionCreateViewModel
    {
        [Required(ErrorMessage = "Veuillez sélectionner un étudiant.")]
        [Display(Name = "Étudiant")]
        public int EtudiantId { get; set; }

        [Required(ErrorMessage = "Veuillez sélectionner une filière.")]
        [Display(Name = "Filière")]
        public int FiliereId { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Date d'inscription")]
        public DateTime DateInscription { get; set; } = DateTime.Today;

        [Required(ErrorMessage = "L'année universitaire est obligatoire.")]
        [StringLength(20)]
        [Display(Name = "Année universitaire")]
        public string AnneeUniversitaire { get; set; } = "2026-2027";

        public IEnumerable<SelectListItem> Etudiants { get; set; } = new List<SelectListItem>();
        public IEnumerable<SelectListItem> Filieres { get; set; } = new List<SelectListItem>();
    }
}
