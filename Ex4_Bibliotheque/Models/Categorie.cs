using System.ComponentModel.DataAnnotations;

namespace Ex4_Bibliotheque.Models
{
    public class Categorie
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Le libellé de la catégorie est obligatoire.")]
        [StringLength(100, ErrorMessage = "Le libellé ne doit pas dépasser 100 caractères.")]
        [Display(Name = "Libellé")]
        public string Libelle { get; set; } = string.Empty;

        // Relation un-à-plusieurs : une catégorie contient plusieurs livres
        public ICollection<Livre> Livres { get; set; } = new List<Livre>();
    }
}
