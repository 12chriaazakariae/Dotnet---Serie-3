# Série 3 — ASP.NET Core MVC & Entity Framework Core

**Auteur :** CHRIAA Zakariae — 4ème année IIR, Groupe 4 (EMSI 2026–2027)  
**Chapitre 3 :** Développement avec ASP.NET Core

---

## Structure de la solution (`Serie3.sln`)

| Dossier | Exercice | Description |
| :--- | :--- | :--- |
| `Ex1_GestionEtudiants/` | Exercice 1 | Structure ASP.NET Core MVC et injection de dépendances (`IMessageService` avec `AddScoped`) |
| `Ex2_CatalogueFormations/` | Exercice 2 | Modèle `Formation` (Data Annotations), CRUD en mémoire, vues Razor + Tag Helpers, recherche/filtre prix max et route `/catalogue-formations` |
| `Ex3_GestionSessions/` | Exercice 3 | Mini-espace client avec `AddDistributedMemoryCache`, `AddSession`, `UseSession`, page Profil, compteur de visites, déconnexion et gestion session vide |
| `Ex4_Bibliotheque/` | Exercice 4 | Relation 1-N `Categorie`/`Livre`, CRUD complet, recherche titre/auteur, filtre disponibles et `LivreFormViewModel` |
| `GestionScolaire/` | Exercices 5, 6 & TP de synthèse | EF Core + SQL Server (`GestionScolaireDB`), 3 migrations (`InitialCreate`, `AddTelephoneToEtudiant`, `AddIdentityAndEnseignant`), `Script_Creation_BD.sql`, ASP.NET Core Identity, rôles `Administrateur` / `Utilisateur`, gestion des enseignants, inscriptions, sessions et `Captures/` |

---

## Prérequis

- **.NET 8.0 SDK** (`dotnet --version`)
- **Entity Framework Core CLI** (`dotnet tool install --global dotnet-ef --version 8.0.11`)
- **SQL Server** (local ou conteneur Docker `mcr.microsoft.com/mssql/server:2022-latest`)
- IDE : **JetBrains Rider** ou **Visual Studio** (ouvrir `Serie3.sln`)

---

## Lancer les projets

### Exercices 1 à 4 (aucune base de données requise)
```bash
dotnet build Serie3.sln
dotnet run --project Ex2_CatalogueFormations
# ou Ex1_GestionEtudiants, Ex3_GestionSessions, Ex4_Bibliotheque
```

### Exercices 5, 6 & TP de synthèse (`GestionScolaire`)

1. **Démarrer SQL Server (exemple Docker sous Linux) :**
   ```bash
   docker start sqlserver-td
   ```
2. **Configurer la chaîne de connexion locale :**  
   Copier `GestionScolaire/appsettings.Development.example.json` vers `GestionScolaire/appsettings.Development.json` (ignoré par Git) et renseigner le mot de passe SQL Server (ou adapter pour `Trusted_Connection=True` sous Windows).
3. **Créer / mettre à jour la base de données :**
   ```bash
   cd GestionScolaire
   dotnet ef database update
   ```
   *(Alternative : exécuter le script SQL idempotent `GestionScolaire/Script_Creation_BD.sql` directement dans SQL Server.)*
4. **Démarrer l’application :**
   ```bash
   dotnet run
   ```

---

## Comptes de démonstration pré-initialisés (`DbInitializer`)

Au premier lancement, les rôles, comptes, filières, étudiants, enseignants et inscriptions sont créés automatiquement :

| Rôle | E-mail | Mot de passe | Droits |
| :--- | :--- | :--- | :--- |
| **Administrateur** | `admin@emsi.ma` | `Admin@1234` | Accès complet (CRUD, suppressions, tableau de bord `/Admin`) |
| **Utilisateur** | `utilisateur@emsi.ma` | `User@1234` | Consultation, création/modification, `/Home/EspaceMembre` (suppressions et `/Admin` bloqués `403`) |
