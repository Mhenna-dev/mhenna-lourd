namespace CarFleetManager.Models.ViewModels;

public class ReservationListItem
{
    public int Id { get; set; }
    public string CarName { get; set; } = "";
    public string UserName { get; set; } = "";
    public string CustomerName { get; set; } = "";
    public string CustomerPhone { get; set; } = "";
    public string CustomerEmail { get; set; } = "";
    public string StartDate { get; set; } = "";
    public string EndDate { get; set; } = "";
    public string TotalCost { get; set; } = "";
    public string Status { get; set; } = "";
    public string RawStatus { get; set; } = "";
    public int UserId { get; set; }
}
