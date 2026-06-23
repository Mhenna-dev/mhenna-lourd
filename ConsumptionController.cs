using CarFleetManager.Models;
using CarFleetManager.Models.ViewModels;

namespace CarFleetManager.Controllers;

/// <summary>
/// Contrôleur gérant les suivis de consommation de carburant.
/// </summary>
public class ConsumptionController : BaseController
{
    /// <summary>
    /// Récupère l'historique des consommations et les formate pour l'interface utilisateur.
    /// </summary>
    public List<ConsumptionListItem> Index()
    {
        return Db.GetConsumptions().Select(c => new ConsumptionListItem
        {
            Id = c.Id,
            Date = c.Date.ToShortDateString(), // Formatage de la date en chaîne lisible
            CarName = c.CarName,
            Liters = $"{c.Liters:N2} L",       // Ajout de l'unité de volume
            Cost = $"{c.Cost:N2} €",           // Ajout de la devise
            Mileage = c.Mileage,
            Notes = c.Notes
        }).ToList();
    }

    /// <summary>
    /// Récupère un enregistrement de consommation spécifique.
    /// </summary>
    public Consumption? GetById(int id) => Db.GetConsumption(id);

    /// <summary>
    /// Fournit une liste simplifiée des voitures pour alimenter les listes déroulantes (ComboBox).
    /// </summary>
    public List<CarSelectItem> GetCarsForSelect()
    {
        // On ne sélectionne que l'Id et le nom complet (Marque + Modèle) pour alléger le transfert de données
        return Db.GetCars()
            .Select(c => new CarSelectItem { Id = c.Id, Name = $"{c.Brand} {c.Modele}" })
            .ToList();
    }

    /// <summary>
    /// Enregistre une nouvelle entrée de consommation de carburant.
    /// </summary>
    public OperationResult Create(Consumption item)
    {
        // Validation : il faut obligatoirement lier la consommation à une voiture existante
        if (item.CarId <= 0)
            return OperationResult.Fail("Sélectionnez une voiture.");

        Db.AddConsumption(item);
        return OperationResult.Ok();
    }

    /// <summary>
    /// Modifie un enregistrement de consommation existant.
    /// </summary>
    public OperationResult Update(Consumption item)
    {
        if (item.CarId <= 0)
            return OperationResult.Fail("Sélectionnez une voiture.");

        Db.UpdateConsumption(item);
        return OperationResult.Ok();
    }

    /// <summary>
    /// Supprime un enregistrement de consommation.
    /// </summary>
    public void Delete(int id) => Db.DeleteConsumption(id);
}
