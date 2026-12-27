using System.ComponentModel.DataAnnotations;

namespace Ex3_GestionSessions.Models
{
    public class VisiteurViewModel
    {
        [Required(ErrorMessage = "Le nom est obligatoire.")]
        [StringLength(80, ErrorMessage = "Le nom ne doit pas dépasser 80 caractères.")]
        [Display(Name = "Nom complet")]
        public string Nom { get; set; } = string.Empty;

        [Required(ErrorMessage = "L'adresse e-mail est obligatoire.")]
        [EmailAddress(ErrorMessage = "Veuillez saisir une adresse e-mail valide.")]
        [Display(Name = "Adresse e-mail")]
        public string Email { get; set; } = string.Empty;
    }
}
