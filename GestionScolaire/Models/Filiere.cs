using System.ComponentModel.DataAnnotations;

namespace GestionScolaire.Models
{
    public class Filiere
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom de la filière est obligatoire.")]
        [StringLength(100)]
        [Display(Name = "Nom de la filière")]
        public string Nom { get; set; } = string.Empty;

        [StringLength(300)]
        public string? Description { get; set; }

        // Propriété de navigation : une filière est associée à plusieurs inscriptions
        public ICollection<Inscription> Inscriptions { get; set; } = new List<Inscription>();
    }
}
