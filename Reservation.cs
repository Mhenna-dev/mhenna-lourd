namespace CarFleetManager.Models;

// Réservation / location
public class Reservation
{
    public int Id { get; set; }
    public int CarId { get; set; }
    public int UserId { get; set; }
    public string CarName { get; set; } = "";
    public string UserName { get; set; } = "";
    public string CustomerName { get; set; } = "";
    public string CustomerPhone { get; set; } = "";
    public string CustomerEmail { get; set; } = "";
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public decimal TotalCost { get; set; }
    public string Status { get; set; } = "Active";
}
