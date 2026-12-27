using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace GestionScolaire.Models
{
    public class ApplicationUser : IdentityUser
    {
        [Required(ErrorMessage = "Le nom est obligatoire.")]
        [StringLength(80)]
        public string Nom { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le prénom est obligatoire.")]
        [StringLength(80)]
        [Display(Name = "Prénom")]
        public string Prenom { get; set; } = string.Empty;
    }
}
