namespace CarFleetManager.Models.ViewModels;

public class ConsumptionListItem
{
    public int Id { get; set; }
    public string Date { get; set; } = "";
    public string CarName { get; set; } = "";
    public string Liters { get; set; } = "";
    public string Cost { get; set; } = "";
    public int Mileage { get; set; }
    public string? Notes { get; set; }
}
