namespace CarFleetManager.Models;

// Voiture du parc
public class Car
{
    public int Id { get; set; }
    public string Brand { get; set; } = "";
    public string Modele { get; set; } = "";
    public string LicensePlate { get; set; } = "";
    public int Year { get; set; }
    public decimal DailyRate { get; set; }
    public bool IsAvailable { get; set; } = true;
}
