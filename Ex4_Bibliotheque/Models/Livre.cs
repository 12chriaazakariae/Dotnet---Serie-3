using System.ComponentModel.DataAnnotations;

namespace Ex4_Bibliotheque.Models
{
    public class Livre
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Le titre est obligatoire.")]
        [StringLength(150)]
        public string Titre { get; set; } = string.Empty;

        [Required(ErrorMessage = "L'auteur est obligatoire.")]
        [StringLength(100)]
        public string Auteur { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le code ISBN est obligatoire.")]
        [StringLength(25)]
        public string ISBN { get; set; } = string.Empty;

        [DataType(DataType.Date)]
        [Display(Name = "Date de publication")]
        public DateTime DatePublication { get; set; }

        [Display(Name = "Disponible")]
        public bool Disponible { get; set; } = true;

        // Clé étrangère et propriété de navigation vers Categorie
        [Required(ErrorMessage = "La catégorie est obligatoire.")]
        [Display(Name = "Catégorie")]
        public int CategorieId { get; set; }

        public Categorie? Categorie { get; set; }
    }
}
