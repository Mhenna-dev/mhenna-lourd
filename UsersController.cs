using CarFleetManager.Models;
using CarFleetManager.Models.ViewModels;

namespace CarFleetManager.Controllers;

/// <summary>
/// Contrôleur gérant les utilisateurs de l'application (CRUD et permissions).
/// </summary>
public class UsersController : BaseController
{
    /// <summary>
    /// Vérifie si l'utilisateur actuellement connecté possède les droits d'administration.
    /// </summary>
    public OperationResult CheckAdminAccess()
    {
        if (!IsAdmin)
            return OperationResult.Fail("Accès réservé aux administrateurs.");
        return OperationResult.Ok();
    }

    /// <summary>
    /// Récupère la liste des utilisateurs et les formate pour l'affichage.
    /// </summary>
    public List<UserListItem> Index()
    {
        return Db.GetUsers().Select(u => new UserListItem
        {
            Id = u.Id,
            Username = u.Username,
            FullName = u.FullName,
            Email = u.Email,
            Role = u.IsAdmin ? "Administrateur" : "Standard" // Traduction du rôle numérique en texte
        }).ToList();
    }

    /// <summary>
    /// Récupère les détails d'un utilisateur spécifique.
    /// </summary>
    public User? GetById(int id) => Db.GetUser(id);

    /// <summary>
    /// Crée un nouvel utilisateur dans le système.
    /// </summary>
    public OperationResult Create(User user)
    {
        // Seuls les administrateurs peuvent créer de nouveaux comptes
        if (!IsAdmin)
            return OperationResult.Fail("Accès réservé aux administrateurs.");

        // Validation des champs obligatoires
        if (string.IsNullOrWhiteSpace(user.Username) || string.IsNullOrWhiteSpace(user.Password))
            return OperationResult.Fail("Nom d'utilisateur et mot de passe obligatoires.");

        Db.AddUser(user);
        return OperationResult.Ok();
    }

    /// <summary>
    /// Met à jour les informations d'un utilisateur existant.
    /// </summary>
    public OperationResult Update(User user)
    {
        // La modification d'utilisateurs est restreinte aux administrateurs
        if (!IsAdmin)
            return OperationResult.Fail("Accès réservé aux administrateurs.");

        if (string.IsNullOrWhiteSpace(user.Username) || string.IsNullOrWhiteSpace(user.Password))
            return OperationResult.Fail("Nom d'utilisateur et mot de passe obligatoires.");

        Db.UpdateUser(user);
        return OperationResult.Ok();
    }

    /// <summary>
    /// Supprime un compte utilisateur du système.
    /// </summary>
    public OperationResult Delete(int id)
    {
        if (!IsAdmin)
            return OperationResult.Fail("Accès réservé aux administrateurs.");

        var user = Db.GetUser(id);
        
        // Règle de sécurité : On empêche la suppression d'un administrateur pour éviter de bloquer le système
        if (user?.IsAdmin == true)
            return OperationResult.Fail("Impossible de supprimer un administrateur.");

        Db.DeleteUser(id);
        return OperationResult.Ok();
    }
}
