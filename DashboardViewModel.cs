namespace CarFleetManager.Models.ViewModels;

public class DashboardViewModel
{
    public string UserName { get; set; } = "";
    public int TotalCars { get; set; }
    public int AvailableCars { get; set; }
    public int ActiveReservations { get; set; }
    public decimal TotalFuelCost { get; set; }
}
