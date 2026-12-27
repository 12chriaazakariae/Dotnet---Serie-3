using System.ComponentModel.DataAnnotations;

namespace GestionScolaire.Models
{
    public class Enseignant
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom est obligatoire.")]
        [StringLength(80)]
        public string Nom { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le prénom est obligatoire.")]
        [StringLength(80)]
        [Display(Name = "Prénom")]
        public string Prenom { get; set; } = string.Empty;

        [Required(ErrorMessage = "L'adresse e-mail est obligatoire.")]
        [EmailAddress(ErrorMessage = "Format d'e-mail invalide.")]
        [StringLength(150)]
        [Display(Name = "E-mail")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "La spécialité est obligatoire.")]
        [StringLength(120)]
        [Display(Name = "Spécialité")]
        public string Specialite { get; set; } = string.Empty;

        [Phone(ErrorMessage = "Numéro de téléphone invalide.")]
        [StringLength(20)]
        [Display(Name = "Téléphone")]
        public string? Telephone { get; set; }
    }
}
