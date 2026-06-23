using Microsoft.Extensions.Configuration;
using MySqlConnector;
using CarFleetManager.Models;

namespace CarFleetManager.Data;

/// <summary>
/// Classe centrale gérant toutes les interactions avec la base de données MySQL.
/// Implémente le pattern Repository pour isoler les requêtes SQL du reste de l'application.
/// </summary>
public class Database
{
    private readonly string _connectionString;

    /// <summary>
    /// Initialise la connexion à la base en lisant la chaîne de connexion depuis la configuration.
    /// </summary>
    public Database(IConfiguration config)
    {
        _connectionString = config.GetConnectionString("Default")
            ?? throw new Exception("ConnectionStrings:Default manquante dans appsettings.json");
    }

    /// <summary>
    /// Ouvre et retourne une nouvelle connexion MySQL. Doit être placée dans un bloc 'using'.
    /// </summary>
    private MySqlConnection Open()
    {
        var conn = new MySqlConnection(_connectionString);
        conn.Open();
        return conn;
    }

    // ---------- CONNEXION ----------

    /// <summary>
    /// Vérifie les identifiants d'un utilisateur et gère la rétrocompatibilité des mots de passe.
    /// </summary>
    public User? Login(string username, string password)
    {
        using var conn = Open();
        using var cmd = new MySqlCommand(
            "SELECT id, username, password, full_name, email, role FROM users WHERE username = @u", conn);
        cmd.Parameters.AddWithValue("@u", username);

        using var reader = cmd.ExecuteReader();
        if (!reader.Read()) return null; // Utilisateur introuvable

        var user = ReadUser(reader);
        bool isValid = false;
        
        // Vérification sécurisée du mot de passe
        // Les hash BCrypt commencent toujours par $2 (ex: $2a$, $2b$, $2y$)
        if (user.Password.StartsWith("$2"))
        {
            isValid = BCrypt.Net.BCrypt.Verify(password, user.Password);
        }
        else
        {
            // Rétrocompatibilité : on vérifie l'ancien mot de passe stocké en clair
            // TODO: Il serait recommandé de forcer la mise à jour du mot de passe ici
            isValid = (user.Password == password);
        }

        return isValid ? user : null;
    }

    // ---------- UTILISATEURS ----------

    /// <summary>
    /// Récupère la liste complète des utilisateurs.
    /// </summary>
    public List<User> GetUsers()
    {
        var list = new List<User>();
        using var conn = Open();
        using var cmd = new MySqlCommand("SELECT id, username, password, full_name, email, role FROM users ORDER BY id", conn);
        using var reader = cmd.ExecuteReader();
        while (reader.Read()) list.Add(ReadUser(reader));
        return list;
    }

    /// <summary>
    /// Récupère un utilisateur spécifique par son identifiant.
    /// </summary>
    public User? GetUser(int id)
    {
        using var conn = Open();
        using var cmd = new MySqlCommand("SELECT id, username, password, full_name, email, role FROM users WHERE id = @id", conn);
        cmd.Parameters.AddWithValue("@id", id);
        using var reader = cmd.ExecuteReader();
        return reader.Read() ? ReadUser(reader) : null;
    }

    /// <summary>
    /// Insère un nouvel utilisateur en base de données.
    /// </summary>
    public void AddUser(User user)
    {
        using var conn = Open();
        using var cmd = new MySqlCommand(
            "INSERT INTO users (username, password, full_name, email, role) VALUES (@u, @p, @f, @e, @r)", conn);
        cmd.Parameters.AddWithValue("@u", user.Username);
        cmd.Parameters.AddWithValue("@p", user.Password); // Le mot de passe doit idéalement être hashé avant d'arriver ici
        cmd.Parameters.AddWithValue("@f", user.FullName);
        cmd.Parameters.AddWithValue("@e", user.Email);
        cmd.Parameters.AddWithValue("@r", user.Role);
        cmd.ExecuteNonQuery();
    }

    /// <summary>
    /// Met à jour les informations d'un utilisateur.
    /// </summary>
    public void UpdateUser(User user)
    {
        using var conn = Open();
        using var cmd = new MySqlCommand(
            "UPDATE users SET username=@u, password=@p, full_name=@f, email=@e, role=@r WHERE id=@id", conn);
        cmd.Parameters.AddWithValue("@id", user.Id);
        cmd.Parameters.AddWithValue("@u", user.Username);
        cmd.Parameters.AddWithValue("@p", user.Password);
        cmd.Parameters.AddWithValue("@f", user.FullName);
        cmd.Parameters.AddWithValue("@e", user.Email);
        cmd.Parameters.AddWithValue("@r", user.Role);
        cmd.ExecuteNonQuery();
    }

    /// <summary>
    /// Supprime un utilisateur (sécurité intégrée dans la requête SQL pour empêcher la suppression d'un administrateur).
    /// </summary>
    public void DeleteUser(int id)
    {
        using var conn = Open();
        // La clause "AND role <> 1" est une sécurité supplémentaire au niveau SQL
        using var cmd = new MySqlCommand("DELETE FROM users WHERE id = @id AND role <> 1", conn);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }

    // ---------- VOITURES ----------

    /// <summary>
    /// Récupère la liste de toutes les voitures du parc.
    /// </summary>
    public List<Car> GetCars()
    {
        var list = new List<Car>();
        using var conn = Open();
        using var cmd = new MySqlCommand(
            "SELECT id, brand, model, license_plate, year, daily_rate, is_available FROM cars ORDER BY id", conn);
        using var reader = cmd.ExecuteReader();
        while (reader.Read()) list.Add(ReadCar(reader));
        return list;
    }

    /// <summary>
    /// Récupère les détails d'une voiture spécifique.
    /// </summary>
    public Car? GetCar(int id)
    {
        using var conn = Open();
        using var cmd = new MySqlCommand(
            "SELECT id, brand, model, license_plate, year, daily_rate, is_available FROM cars WHERE id = @id", conn);
        cmd.Parameters.AddWithValue("@id", id);
        using var reader = cmd.ExecuteReader();
        return reader.Read() ? ReadCar(reader) : null;
    }

    /// <summary>
    /// Ajoute une nouvelle voiture.
    /// </summary>
    public void AddCar(Car car)
    {
        using var conn = Open();
        using var cmd = new MySqlCommand(
            "INSERT INTO cars (brand, model, license_plate, year, daily_rate, is_available) VALUES (@b, @m, @l, @y, @d, @a)", conn);
        cmd.Parameters.AddWithValue("@b", car.Brand);
        cmd.Parameters.AddWithValue("@m", car.Modele);
        cmd.Parameters.AddWithValue("@l", car.LicensePlate);
        cmd.Parameters.AddWithValue("@y", car.Year);
        cmd.Parameters.AddWithValue("@d", car.DailyRate);
        cmd.Parameters.AddWithValue("@a", car.IsAvailable);
        cmd.ExecuteNonQuery();
    }

    /// <summary>
    /// Met à jour les informations d'une voiture.
    /// </summary>
    public void UpdateCar(Car car)
    {
        using var conn = Open();
        using var cmd = new MySqlCommand(
            "UPDATE cars SET brand=@b, model=@m, license_plate=@l, year=@y, daily_rate=@d, is_available=@a WHERE id=@id", conn);
        cmd.Parameters.AddWithValue("@id", car.Id);
        cmd.Parameters.AddWithValue("@b", car.Brand);
        cmd.Parameters.AddWithValue("@m", car.Modele);
        cmd.Parameters.AddWithValue("@l", car.LicensePlate);
        cmd.Parameters.AddWithValue("@y", car.Year);
        cmd.Parameters.AddWithValue("@d", car.DailyRate);
        cmd.Parameters.AddWithValue("@a", car.IsAvailable);
        cmd.ExecuteNonQuery();
    }

    /// <summary>
    /// Supprime une voiture.
    /// </summary>
    public void DeleteCar(int id)
    {
        using var conn = Open();
        using var cmd = new MySqlCommand("DELETE FROM cars WHERE id = @id", conn);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }

    // ---------- CONSOMMATIONS ----------

    /// <summary>
    /// Récupère l'historique complet des consommations avec le nom du véhicule associé via une jointure (JOIN).
    /// </summary>
    public List<Consumption> GetConsumptions()
    {
        var list = new List<Consumption>();
        using var conn = Open();
        using var cmd = new MySqlCommand(@"
            SELECT c.id, c.car_id, CONCAT(ca.brand, ' ', ca.model) AS car_name,
                   c.consumption_date, c.liters, c.cost, c.mileage, c.notes
            FROM consumptions c
            JOIN cars ca ON ca.id = c.car_id
            ORDER BY c.consumption_date DESC", conn);
        using var reader = cmd.ExecuteReader();
        while (reader.Read()) list.Add(ReadConsumption(reader));
        return list;
    }

    /// <summary>
    /// Récupère une consommation spécifique.
    /// </summary>
    public Consumption? GetConsumption(int id)
    {
        using var conn = Open();
        using var cmd = new MySqlCommand(@"
            SELECT c.id, c.car_id, CONCAT(ca.brand, ' ', ca.model) AS car_name,
                   c.consumption_date, c.liters, c.cost, c.mileage, c.notes
            FROM consumptions c
            JOIN cars ca ON ca.id = c.car_id
            WHERE c.id = @id", conn);
        cmd.Parameters.AddWithValue("@id", id);
        using var reader = cmd.ExecuteReader();
        return reader.Read() ? ReadConsumption(reader) : null;
    }

    /// <summary>
    /// Enregistre une nouvelle consommation.
    /// </summary>
    public void AddConsumption(Consumption item)
    {
        using var conn = Open();
        using var cmd = new MySqlCommand(
            "INSERT INTO consumptions (car_id, consumption_date, liters, cost, mileage, notes) VALUES (@c, @d, @l, @co, @m, @n)", conn);
        cmd.Parameters.AddWithValue("@c", item.CarId);
        cmd.Parameters.AddWithValue("@d", item.Date);
        cmd.Parameters.AddWithValue("@l", item.Liters);
        cmd.Parameters.AddWithValue("@co", item.Cost);
        cmd.Parameters.AddWithValue("@m", item.Mileage);
        cmd.Parameters.AddWithValue("@n", item.Notes ?? "");
        cmd.ExecuteNonQuery();
    }

    /// <summary>
    /// Met à jour une consommation existante.
    /// </summary>
    public void UpdateConsumption(Consumption item)
    {
        using var conn = Open();
        using var cmd = new MySqlCommand(
            "UPDATE consumptions SET car_id=@c, consumption_date=@d, liters=@l, cost=@co, mileage=@m, notes=@n WHERE id=@id", conn);
        cmd.Parameters.AddWithValue("@id", item.Id);
        cmd.Parameters.AddWithValue("@c", item.CarId);
        cmd.Parameters.AddWithValue("@d", item.Date);
        cmd.Parameters.AddWithValue("@l", item.Liters);
        cmd.Parameters.AddWithValue("@co", item.Cost);
        cmd.Parameters.AddWithValue("@m", item.Mileage);
        cmd.Parameters.AddWithValue("@n", item.Notes ?? "");
        cmd.ExecuteNonQuery();
    }

    /// <summary>
    /// Supprime un enregistrement de consommation.
    /// </summary>
    public void DeleteConsumption(int id)
    {
        using var conn = Open();
        using var cmd = new MySqlCommand("DELETE FROM consumptions WHERE id = @id", conn);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }

    // ---------- RESERVATIONS ----------

    /// <summary>
    /// Récupère toutes les réservations.
    /// </summary>
    public List<Reservation> GetReservations()
    {
        return QueryReservations("ORDER BY r.start_date DESC");
    }

    /// <summary>
    /// Récupère les réservations effectuées par un utilisateur spécifique.
    /// </summary>
    public List<Reservation> GetReservationsByUser(int userId)
    {
        return QueryReservations("WHERE r.user_id = @uid ORDER BY r.start_date DESC",
            cmd => cmd.Parameters.AddWithValue("@uid", userId));
    }

    /// <summary>
    /// Récupère une réservation spécifique.
    /// </summary>
    public Reservation? GetReservation(int id)
    {
        var list = QueryReservations("WHERE r.id = @id",
            cmd => cmd.Parameters.AddWithValue("@id", id));
        return list.Count > 0 ? list[0] : null;
    }

    /// <summary>
    /// Méthode utilitaire interne pour exécuter des requêtes sur les réservations avec des jointures complexes.
    /// </summary>
    private List<Reservation> QueryReservations(string whereAndOrder, Action<MySqlCommand>? configure = null)
    {
        var list = new List<Reservation>();
        using var conn = Open();
        using var cmd = new MySqlCommand($@"
            SELECT r.id, r.car_id, r.user_id,
                   r.customer_name, r.customer_phone, r.customer_email,
                   CONCAT(c.brand, ' ', c.model) AS car_name,
                   u.full_name AS user_name,
                   r.start_date, r.end_date, r.total_cost, r.status
            FROM reservations r
            JOIN cars c ON c.id = r.car_id
            JOIN users u ON u.id = r.user_id
            {whereAndOrder}", conn);
        configure?.Invoke(cmd);
        using var reader = cmd.ExecuteReader();
        while (reader.Read()) list.Add(ReadReservation(reader));
        return list;
    }

    /// <summary>
    /// Crée une réservation et met à jour la disponibilité de la voiture au sein d'une transaction SQL.
    /// </summary>
    public bool CreateReservation(int carId, int userId, string customerName, string customerPhone, string customerEmail, DateTime start, DateTime end)
    {
        var car = GetCar(carId);
        if (car == null || !car.IsAvailable || end < start) return false;

        // Calcul du coût total de la location
        int days = (end - start).Days + 1;
        decimal total = car.DailyRate * days;

        using var conn = Open();
        // Utilisation d'une transaction pour garantir que la réservation ET l'indisponibilité de la voiture sont appliquées ensemble
        using var tx = conn.BeginTransaction();

        using (var cmd = new MySqlCommand(
            "INSERT INTO reservations (car_id, user_id, customer_name, customer_phone, customer_email, start_date, end_date, total_cost, status) VALUES (@c, @u, @cn, @cp, @ce, @s, @e, @t, 'Active')", conn, tx))
        {
            cmd.Parameters.AddWithValue("@c", carId);
            cmd.Parameters.AddWithValue("@u", userId);
            cmd.Parameters.AddWithValue("@cn", customerName);
            cmd.Parameters.AddWithValue("@cp", customerPhone);
            cmd.Parameters.AddWithValue("@ce", customerEmail);
            cmd.Parameters.AddWithValue("@s", start);
            cmd.Parameters.AddWithValue("@e", end);
            cmd.Parameters.AddWithValue("@t", total);
            cmd.ExecuteNonQuery();
        }

        // On marque la voiture comme indisponible
        using (var cmd = new MySqlCommand("UPDATE cars SET is_available = 0 WHERE id = @id", conn, tx))
        {
            cmd.Parameters.AddWithValue("@id", carId);
            cmd.ExecuteNonQuery();
        }

        tx.Commit(); // Validation de la transaction
        return true;
    }

    /// <summary>
    /// Met à jour les informations d'une réservation existante.
    /// </summary>
    public bool UpdateReservation(int id, string customerName, string customerPhone, string customerEmail, DateTime start, DateTime end)
    {
        var reservation = GetReservation(id);
        if (reservation == null || reservation.Status != "Active") return false;

        var car = GetCar(reservation.CarId);
        if (car == null || end < start) return false;

        // Recalcul du coût en cas de changement de dates
        int days = (end - start).Days + 1;
        decimal total = car.DailyRate * days;

        using var conn = Open();
        using var cmd = new MySqlCommand(
            "UPDATE reservations SET customer_name=@cn, customer_phone=@cp, customer_email=@ce, start_date=@s, end_date=@e, total_cost=@t WHERE id=@id", conn);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.Parameters.AddWithValue("@cn", customerName);
        cmd.Parameters.AddWithValue("@cp", customerPhone);
        cmd.Parameters.AddWithValue("@ce", customerEmail);
        cmd.Parameters.AddWithValue("@s", start);
        cmd.Parameters.AddWithValue("@e", end);
        cmd.Parameters.AddWithValue("@t", total);
        cmd.ExecuteNonQuery();
        
        return true;
    }

    /// <summary>
    /// Annule une réservation (change le statut et libère la voiture).
    /// </summary>
    public bool CancelReservation(int id) => SetReservationStatus(id, "Cancelled");

    /// <summary>
    /// Clôture une réservation (change le statut et libère la voiture).
    /// </summary>
    public bool CompleteReservation(int id) => SetReservationStatus(id, "Completed");

    /// <summary>
    /// Supprime définitivement une réservation.
    /// </summary>
    public void DeleteReservation(int id)
    {
        using var conn = Open();
        using var cmd = new MySqlCommand("DELETE FROM reservations WHERE id = @id", conn);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }

    /// <summary>
    /// Méthode interne gérant les changements de statut des réservations et la libération de la voiture associée.
    /// </summary>
    private bool SetReservationStatus(int id, string newStatus)
    {
        var reservation = GetReservation(id);
        if (reservation == null || reservation.Status != "Active") return false;

        using var conn = Open();
        using var tx = conn.BeginTransaction();

        // 1. Changement du statut de la réservation
        using (var cmd = new MySqlCommand("UPDATE reservations SET status = @s WHERE id = @id AND status = 'Active'", conn, tx))
        {
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@s", newStatus);
            if (cmd.ExecuteNonQuery() == 0)
            {
                tx.Rollback();
                return false;
            }
        }

        // 2. La voiture redevient disponible
        using (var cmd = new MySqlCommand("UPDATE cars SET is_available = 1 WHERE id = @id", conn, tx))
        {
            cmd.Parameters.AddWithValue("@id", reservation.CarId);
            cmd.ExecuteNonQuery();
        }

        tx.Commit();
        return true;
    }

    // ---------- STATISTIQUES (tableau de bord + rapports) ----------

    // Ces méthodes utilisent ExecuteScalar pour récupérer une seule valeur (très performant pour les COUNT/SUM)
    public int CountCars() => Scalar("SELECT COUNT(*) FROM cars");
    public int CountAvailableCars() => Scalar("SELECT COUNT(*) FROM cars WHERE is_available = 1");
    public int CountActiveReservations() => Scalar("SELECT COUNT(*) FROM reservations WHERE status = 'Active'");
    public decimal TotalFuelCost() => ScalarDecimal("SELECT IFNULL(SUM(cost), 0) FROM consumptions");
    public decimal TotalRevenue() => ScalarDecimal("SELECT IFNULL(SUM(total_cost), 0) FROM reservations WHERE status = 'Active'");
    public decimal TotalLiters() => ScalarDecimal("SELECT IFNULL(SUM(liters), 0) FROM consumptions");

    // ---------- LECTURE DES LIGNES SQL ----------
    
    // Ces méthodes utilitaires mappent les résultats SQL (MySqlDataReader) vers les objets C# (Models)

    private static User ReadUser(MySqlDataReader r) => new()
    {
        Id = r.GetInt32("id"),
        Username = r.GetString("username"),
        Password = r.GetString("password"),
        FullName = r.GetString("full_name"),
        Email = r.GetString("email"),
        Role = r.GetInt32("role")
    };

    private static Car ReadCar(MySqlDataReader r) => new()
    {
        Id = r.GetInt32("id"),
        Brand = r.GetString("brand"),
        Modele = r.GetString("model"),
        LicensePlate = r.GetString("license_plate"),
        Year = r.GetInt32("year"),
        DailyRate = r.GetDecimal("daily_rate"),
        IsAvailable = r.GetBoolean("is_available")
    };

    private static Consumption ReadConsumption(MySqlDataReader r) => new()
    {
        Id = r.GetInt32("id"),
        CarId = r.GetInt32("car_id"),
        CarName = r.GetString("car_name"),
        Date = r.GetDateTime("consumption_date"),
        Liters = r.GetDecimal("liters"),
        Cost = r.GetDecimal("cost"),
        Mileage = r.GetInt32("mileage"),
        Notes = r.IsDBNull(r.GetOrdinal("notes")) ? null : r.GetString("notes")
    };

    private static Reservation ReadReservation(MySqlDataReader r) => new()
    {
        Id = r.GetInt32("id"),
        CarId = r.GetInt32("car_id"),
        UserId = r.GetInt32("user_id"),
        CarName = r.GetString("car_name"),
        UserName = r.GetString("user_name"),
        CustomerName = r.GetString("customer_name"),
        CustomerPhone = r.GetString("customer_phone"),
        CustomerEmail = r.GetString("customer_email"),
        StartDate = r.GetDateTime("start_date"),
        EndDate = r.GetDateTime("end_date"),
        TotalCost = r.GetDecimal("total_cost"),
        Status = r.GetString("status")
    };

    /// <summary>
    /// Exécute une requête SQL retournant un entier unique (ex: COUNT).
    /// </summary>
    private int Scalar(string sql)
    {
        using var conn = Open();
        using var cmd = new MySqlCommand(sql, conn);
        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    /// <summary>
    /// Exécute une requête SQL retournant un décimal unique (ex: SUM).
    /// </summary>
    private decimal ScalarDecimal(string sql)
    {
        using var conn = Open();
        using var cmd = new MySqlCommand(sql, conn);
        return Convert.ToDecimal(cmd.ExecuteScalar());
    }
}
