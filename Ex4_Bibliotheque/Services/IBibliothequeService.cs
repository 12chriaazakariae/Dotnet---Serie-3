using Ex4_Bibliotheque.Models;

namespace Ex4_Bibliotheque.Services
{
    public interface IBibliothequeService
    {
        List<Categorie> GetCategories();
        Categorie? GetCategorieById(int id);
        void AddCategorie(Categorie categorie);
        bool UpdateCategorie(Categorie categorie);
        bool DeleteCategorie(int id);

        List<Livre> GetLivres(string? recherche = null, bool uniquementDisponibles = false);
        Livre? GetLivreById(int id);
        void AddLivre(Livre livre);
        bool UpdateLivre(Livre livre);
        bool DeleteLivre(int id);
    }
}
