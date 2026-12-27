using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Ex4_Bibliotheque.ViewModels
{
    public class LivreFormViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le titre est obligatoire.")]
        [StringLength(150, ErrorMessage = "Maximum 150 caractères.")]
        [Display(Name = "Titre")]
        public string Titre { get; set; } = string.Empty;

        [Required(ErrorMessage = "L'auteur est obligatoire.")]
        [StringLength(100, ErrorMessage = "Maximum 100 caractères.")]
        [Display(Name = "Auteur")]
        public string Auteur { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le code ISBN est obligatoire.")]
        [StringLength(25, ErrorMessage = "Maximum 25 caractères.")]
        [Display(Name = "ISBN")]
        public string ISBN { get; set; } = string.Empty;

        [Required(ErrorMessage = "La date de publication est obligatoire.")]
        [DataType(DataType.Date)]
        [Display(Name = "Date de publication")]
        public DateTime DatePublication { get; set; } = DateTime.Today;

        [Display(Name = "Disponible à l'emprunt")]
        public bool Disponible { get; set; } = true;

        [Required(ErrorMessage = "Veuillez choisir une catégorie.")]
        [Range(1, int.MaxValue, ErrorMessage = "Veuillez choisir une catégorie valide.")]
        [Display(Name = "Catégorie")]
        public int CategorieId { get; set; }

        // Liste déroulante pour le formulaire Razor
        public IEnumerable<SelectListItem> Categories { get; set; } = new List<SelectListItem>();
    }
}
