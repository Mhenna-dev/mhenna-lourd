namespace CarFleetManager.Models.ViewModels;

public class CarListItem
{
    public int Id { get; set; }
    public string Brand { get; set; } = "";
    public string Modele { get; set; } = "";
    public string LicensePlate { get; set; } = "";
    public int Year { get; set; }
    public string DailyRate { get; set; } = "";
    public string Status { get; set; } = "";
    public bool IsAvailable { get; set; }
}
