using CarFleetManager.Models;

namespace CarFleetManager.Controllers;

/// <summary>
/// Contrôleur gérant l'authentification des utilisateurs (connexion / déconnexion).
/// </summary>
public class AccountController : BaseController
{
    /// <summary>
    /// Tente de connecter un utilisateur avec les identifiants fournis.
    /// </summary>
    public OperationResult Login(string username, string password)
    {
        // Validation de base : on s'assure que les champs ne sont pas vides
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            return OperationResult.Fail("Veuillez remplir tous les champs.");

        // Interrogation de la base de données pour vérifier les identifiants
        var user = Db.Login(username.Trim(), password);
        
        // Si aucun utilisateur ne correspond, on renvoie une erreur
        if (user == null)
            return OperationResult.Fail("Identifiants incorrects.");

        // Si la connexion réussit, on stocke l'utilisateur dans l'état global de l'application
        AppState.CurrentUser = user;
        return OperationResult.Ok();
    }

    /// <summary>
    /// Déconnecte l'utilisateur actif en vidant l'état global.
    /// </summary>
    public void Logout() => AppState.CurrentUser = null;
}
