using System.ComponentModel.DataAnnotations;

namespace Ex2_CatalogueFormations.Models
{
    public class Formation
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "L'intitulé de la formation est obligatoire.")]
        [StringLength(100, ErrorMessage = "L'intitulé ne doit pas dépasser 100 caractères.")]
        [Display(Name = "Intitulé")]
        public string Intitule { get; set; } = string.Empty;

        [Display(Name = "Description")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "La durée est obligatoire.")]
        [Range(1, int.MaxValue, ErrorMessage = "La durée doit être strictement supérieure à 0.")]
        [Display(Name = "Durée (heures)")]
        public int Duree { get; set; }

        [Required(ErrorMessage = "Le prix est obligatoire.")]
        [Range(0, double.MaxValue, ErrorMessage = "Le prix doit être supérieur ou égal à 0.")]
        [Display(Name = "Prix (DH)")]
        public decimal Prix { get; set; }
    }
}
