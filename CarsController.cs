using CarFleetManager.Models;
using CarFleetManager.Models.ViewModels;

namespace CarFleetManager.Controllers;

/// <summary>
/// Contrôleur gérant la logique métier liée aux véhicules (CRUD et réservations).
/// </summary>
public class CarsController : BaseController
{
    /// <summary>
    /// Récupère la liste de toutes les voitures et les formate pour l'affichage (ViewModel).
    /// </summary>
    public List<CarListItem> Index()
    {
        // On récupère les entités brutes de la base de données et on les mappe vers des objets optimisés pour la vue
        return Db.GetCars().Select(c => new CarListItem
        {
            Id = c.Id,
            Brand = c.Brand,
            Modele = c.Modele,
            LicensePlate = c.LicensePlate,
            Year = c.Year,
            DailyRate = $"{c.DailyRate:N2} €", // Formatage monétaire
            Status = c.IsAvailable ? "Disponible" : "Louée", // Traduction du booléen en texte lisible
            IsAvailable = c.IsAvailable
        }).ToList();
    }

    /// <summary>
    /// Récupère les détails d'une voiture spécifique via son identifiant.
    /// </summary>
    public Car? GetById(int id) => Db.GetCar(id);

    /// <summary>
    /// Ajoute une nouvelle voiture dans le parc automobile.
    /// </summary>
    public OperationResult Create(Car car)
    {
        // Vérification des règles métier : la marque et le modèle sont obligatoires
        if (string.IsNullOrWhiteSpace(car.Brand) || string.IsNullOrWhiteSpace(car.Modele))
            return OperationResult.Fail("Marque et modèle obligatoires.");

        Db.AddCar(car);
        return OperationResult.Ok();
    }

    /// <summary>
    /// Met à jour les informations d'une voiture existante.
    /// </summary>
    public OperationResult Update(Car car)
    {
        // Les mêmes règles de validation s'appliquent lors de la modification
        if (string.IsNullOrWhiteSpace(car.Brand) || string.IsNullOrWhiteSpace(car.Modele))
            return OperationResult.Fail("Marque et modèle obligatoires.");

        Db.UpdateCar(car);
        return OperationResult.Ok();
    }

    /// <summary>
    /// Supprime définitivement une voiture de la base de données.
    /// </summary>
    public void Delete(int id) => Db.DeleteCar(id);

    /// <summary>
    /// Crée une réservation pour une voiture donnée.
    /// </summary>
    public OperationResult Reserve(int carId, string customerName, string customerPhone, string customerEmail, DateTime start, DateTime end)
    {
        // Validation de la cohérence des dates
        if (end < start)
            return OperationResult.Fail("La date de fin doit être après la date de début.");

        // Validation des informations de contact du client
        if (string.IsNullOrWhiteSpace(customerName) || string.IsNullOrWhiteSpace(customerPhone) || string.IsNullOrWhiteSpace(customerEmail))
            return OperationResult.Fail("Veuillez remplir toutes les informations du client.");

        // On vérifie que la voiture existe et qu'elle n'est pas déjà louée
        var car = Db.GetCar(carId);
        if (car == null || !car.IsAvailable)
            return OperationResult.Fail("Cette voiture n'est pas disponible.");

        // Tentative de création de la réservation en base de données (inclut la transaction qui rend la voiture indisponible)
        if (!Db.CreateReservation(carId, CurrentUser!.Id, customerName.Trim(), customerPhone.Trim(), customerEmail.Trim(), start.Date, end.Date))
            return OperationResult.Fail("Impossible de réserver cette voiture.");

        return OperationResult.Ok();
    }
}
