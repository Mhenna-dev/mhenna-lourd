using CarFleetManager.Data;
using CarFleetManager.Models;

namespace CarFleetManager.Controllers;

/// <summary>
/// Classe de base abstraite dont héritent tous les contrôleurs.
/// Elle fournit des raccourcis pratiques pour accéder à la base de données et à l'utilisateur connecté.
/// </summary>
public abstract class BaseController
{
    /// <summary>
    /// Raccourci vers l'instance unique de la base de données (Singleton).
    /// </summary>
    protected Database Db => AppState.Database;

    /// <summary>
    /// Raccourci vers l'utilisateur actuellement authentifié dans l'application.
    /// </summary>
    protected User? CurrentUser => AppState.CurrentUser;

    /// <summary>
    /// Propriété calculée permettant de vérifier rapidement si l'utilisateur courant a le rôle Administrateur.
    /// </summary>
    protected bool IsAdmin => CurrentUser?.IsAdmin == true;
}
