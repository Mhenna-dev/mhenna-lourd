using CarFleetManager.Models.ViewModels;

namespace CarFleetManager.Controllers;

/// <summary>
/// Contrôleur gérant les données de la page d'accueil (Tableau de bord).
/// </summary>
public class HomeController : BaseController
{
    /// <summary>
    /// Agrège les statistiques globales du parc automobile pour affichage sur le tableau de bord.
    /// </summary>
    public DashboardViewModel GetDashboard() => new()
    {
        // Récupération du nom de l'utilisateur connecté pour l'afficher en message de bienvenue
        UserName = CurrentUser?.FullName ?? "",
        
        // Exécution de requêtes SQL d'agrégation (COUNT, SUM) via la base de données
        TotalCars = Db.CountCars(),
        AvailableCars = Db.CountAvailableCars(),
        ActiveReservations = Db.CountActiveReservations(),
        TotalFuelCost = Db.TotalFuelCost()
    };
}
