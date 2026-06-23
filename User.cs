namespace CarFleetManager.Models;

// Utilisateur de l'application
public class User
{
    public int Id { get; set; }
    public string Username { get; set; } = "";
    public string Password { get; set; } = "";
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public int Role { get; set; } // 0 = Standard, 1 = Admin

    public bool IsAdmin => Role == 1;
}
