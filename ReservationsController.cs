using CarFleetManager.Models;
using CarFleetManager.Models.ViewModels;

namespace CarFleetManager.Controllers;

/// <summary>
/// Contrôleur gérant le cycle de vie des réservations (Création, Modification, Annulation, Clôture).
/// </summary>
public class ReservationsController : BaseController
{
    /// <summary>
    /// Récupère toutes les réservations et les formate pour l'affichage.
    /// </summary>
    public List<ReservationListItem> Index()
    {
        var list = Db.GetReservations();
        // Utilisation d'une méthode utilitaire (MapToListItem) pour transformer les entités en ViewModels
        return list.Select(MapToListItem).ToList();
    }

    /// <summary>
    /// Récupère les détails d'une réservation spécifique.
    /// </summary>
    public Reservation? GetById(int id) => Db.GetReservation(id);

    /// <summary>
    /// Met à jour les informations d'une réservation existante.
    /// </summary>
    public OperationResult Update(int reservationId, string customerName, string customerPhone, string customerEmail, DateTime start, DateTime end)
    {
        // Vérification de la cohérence temporelle
        if (end < start)
            return OperationResult.Fail("La date de fin doit être après la date de début.");

        // Vérification de la présence des informations de contact
        if (string.IsNullOrWhiteSpace(customerName) || string.IsNullOrWhiteSpace(customerPhone) || string.IsNullOrWhiteSpace(customerEmail))
            return OperationResult.Fail("Veuillez remplir toutes les informations du client.");

        // Tentative de mise à jour en base. Échoue si la réservation n'est pas active ou introuvable.
        if (!Db.UpdateReservation(reservationId, customerName.Trim(), customerPhone.Trim(), customerEmail.Trim(), start.Date, end.Date))
            return OperationResult.Fail("Impossible de modifier cette réservation.");

        return OperationResult.Ok();
    }

    /// <summary>
    /// Annule une réservation en cours et libère la voiture associée.
    /// </summary>
    public OperationResult Cancel(int id)
    {
        var reservation = Db.GetReservation(id);
        
        // On ne peut annuler qu'une réservation qui est actuellement active
        if (reservation == null || reservation.Status != "Active")
            return OperationResult.Fail("Réservation introuvable ou non active.");

        Db.CancelReservation(id);
        return OperationResult.Ok();
    }

    /// <summary>
    /// Marque une réservation comme terminée (retour du véhicule) et libère la voiture.
    /// </summary>
    public OperationResult Complete(int id)
    {
        var reservation = Db.GetReservation(id);
        
        // On ne peut clôturer qu'une réservation qui est actuellement active
        if (reservation == null || reservation.Status != "Active")
            return OperationResult.Fail("Réservation introuvable ou non active.");

        Db.CompleteReservation(id);
        return OperationResult.Ok();
    }

    /// <summary>
    /// Supprime définitivement l'historique d'une réservation.
    /// </summary>
    public OperationResult Delete(int id)
    {
        var reservation = Db.GetReservation(id);
        
        // Règle métier : On interdit la suppression pure et simple d'une réservation en cours.
        // Il faut d'abord l'annuler ou la terminer pour libérer la voiture proprement.
        if (reservation == null || reservation.Status == "Active")
            return OperationResult.Fail("Impossible de supprimer une réservation active.");

        Db.DeleteReservation(id);
        return OperationResult.Ok();
    }

    /// <summary>
    /// Méthode utilitaire privée pour convertir une entité Reservation en ReservationListItem (ViewModel).
    /// </summary>
    private static ReservationListItem MapToListItem(Reservation r) => new()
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
        RawStatus = r.Status, // Statut technique pour la logique (ex: "Active")
        Status = StatusLabel(r.Status), // Statut traduit pour l'affichage (ex: "Annulée")
        UserId = r.UserId
    };

    /// <summary>
    /// Traduit les statuts techniques de la base de données en termes lisibles en français.
    /// </summary>
    private static string StatusLabel(string status) => status switch
    {
        "Active" => "Active",
        "Cancelled" => "Annulée",
        "Completed" => "Terminée",
        _ => status
    };
}
