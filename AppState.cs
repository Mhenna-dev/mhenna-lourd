using CarFleetManager.Data;
using CarFleetManager.Models;

namespace CarFleetManager;

public static class AppState
{
    public static Database Database { get; set; } = null!;
    public static User? CurrentUser { get; set; }
}
