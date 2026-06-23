namespace CarFleetManager.Models.ViewModels;

public class ReportsViewModel
{
    public decimal TotalRevenue { get; set; }
    public decimal TotalFuelCost { get; set; }
    public decimal TotalLiters { get; set; }
    public int ActiveReservations { get; set; }
    public List<ReservationListItem> Reservations { get; set; } = [];
    public List<ConsumptionListItem> RecentConsumptions { get; set; } = [];
}
