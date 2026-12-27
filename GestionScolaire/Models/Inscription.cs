using System.ComponentModel.DataAnnotations;

namespace GestionScolaire.Models
{
    public class Inscription
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Date d'inscription")]
        public DateTime DateInscription { get; set; } = DateTime.Today;

        [Required(ErrorMessage = "L'année universitaire est obligatoire.")]
        [StringLength(20)]
        [Display(Name = "Année universitaire")]
        public string AnneeUniversitaire { get; set; } = "2026-2027";

        // Clés étrangères et propriétés de navigation
        [Display(Name = "Étudiant")]
        public int EtudiantId { get; set; }
        public Etudiant? Etudiant { get; set; }

        [Display(Name = "Filière")]
        public int FiliereId { get; set; }
        public Filiere? Filiere { get; set; }
    }
}
