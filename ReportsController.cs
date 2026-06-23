using CarFleetManager.Models.ViewModels;

namespace CarFleetManager.Controllers;

/// <summary>
/// Contrôleur dédié à la génération de rapports et de statistiques détaillées.
/// </summary>
public class ReportsController : BaseController
{
    /// <summary>
    /// Compile l'ensemble des données financières et d'activité pour la vue des rapports.
    /// </summary>
    public ReportsViewModel Index() => new()
    {
        // Statistiques globales financières et d'utilisation
        TotalRevenue = Db.TotalRevenue(),
        TotalFuelCost = Db.TotalFuelCost(),
        TotalLiters = Db.TotalLiters(),
        ActiveReservations = Db.CountActiveReservations(),
        
        // Récupération et formatage de toutes les réservations pour le tableau de rapport
        Reservations = Db.GetReservations().Select(r => new ReservationListItem
        {
            Id = r.Id,
            CarName = r.CarName,
            UserName = r.UserName,
            CustomerName = r.CustomerName,
            CustomerPhone = r.CustomerPhone,
            CustomerEmail = r.CustomerEmail,
            StartDate = r.StartDate.ToShortDateString(),
            EndDate = r.EndDate.ToShortDateString(),
            TotalCost = $"{r.TotalCost:N2} €",
            Status = r.Status
        }).ToList(),
        
        // Récupération des 10 dernières consommations pour avoir un aperçu récent des dépenses
        RecentConsumptions = Db.GetConsumptions().Take(10).Select(c => new ConsumptionListItem
        {
            Id = c.Id,
            Date = c.Date.ToShortDateString(),
            CarName = c.CarName,
            Liters = $"{c.Liters:N2} L",
            Cost = $"{c.Cost:N2} €",
            Mileage = c.Mileage,
            Notes = c.Notes
        }).ToList()
    };
}
