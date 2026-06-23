namespace CarFleetManager.Models;

// Consommation de carburant
public class Consumption
{
    public int Id { get; set; }
    public int CarId { get; set; }
    public string CarName { get; set; } = "";
    public DateTime Date { get; set; }
    public decimal Liters { get; set; }
    public decimal Cost { get; set; }
    public int Mileage { get; set; }
    public string? Notes { get; set; }
}
