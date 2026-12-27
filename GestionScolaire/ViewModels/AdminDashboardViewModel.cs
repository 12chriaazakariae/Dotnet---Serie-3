namespace GestionScolaire.ViewModels
{
    public class AdminDashboardViewModel
    {
        public int TotalEtudiants { get; set; }
        public int TotalFilieres { get; set; }
        public int TotalEnseignants { get; set; }
        public int TotalInscriptions { get; set; }
        public List<UserRoleInfo> Utilisateurs { get; set; } = new();
    }

    public class UserRoleInfo
    {
        public string NomComplet { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Roles { get; set; } = string.Empty;
    }
}
