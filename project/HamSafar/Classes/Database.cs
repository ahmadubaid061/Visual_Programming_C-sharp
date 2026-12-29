using System.Data;
using System.Data.SqlClient;

namespace HamSafar.Classes
{
    // Remembers who is logged in
    public static class Session
    {
        public static int UserId;
        public static string Name;
        public static string Role;
    }

    public static class Database
    {
        private const string ConnectionString =
            @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=HamSafarDB;Integrated Security=True;";

        // For SELECT queries
        public static DataTable GetTable(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection con = new SqlConnection(ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddRange(parameters);
                DataTable table = new DataTable();
                new SqlDataAdapter(cmd).Fill(table);
                return table;
            }
        }

        // For INSERT, UPDATE and DELETE queries
        public static int Execute(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection con = new SqlConnection(ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddRange(parameters);
                con.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public static bool Login(string email, string password)
        {
            DataTable table = GetTable(
                "SELECT UserId, Name, Role FROM Users " +
                "WHERE Email = @email AND Password = @password COLLATE Latin1_General_CS_AS",
                new SqlParameter("@email", email),
                new SqlParameter("@password", password));

            if (table.Rows.Count == 0) return false;

            Session.UserId = (int)table.Rows[0]["UserId"];
            Session.Name = table.Rows[0]["Name"].ToString();
            Session.Role = table.Rows[0]["Role"].ToString();
            return true;
        }

        // Returns false if the email is already registered
        public static bool Register(string name, string email, string phone, string password)
        {
            try
            {
                Execute(
                    "INSERT INTO Users (Name, Email, Phone, Password) " +
                    "VALUES (@name, @email, @phone, @password)",
                    new SqlParameter("@name", name),
                    new SqlParameter("@email", email),
                    new SqlParameter("@phone", phone),
                    new SqlParameter("@password", password));
                return true;
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                return false;
            }
        }

        public static DataTable GetVehicles()
        {
            return GetTable("SELECT VehicleId, Type, Model, Color, LicenseNo, FarePerKm, Status " +
                            "FROM Vehicles WHERE Status <> 'Removed'");
        }

        // id = 0 adds a new vehicle, otherwise updates it.
        // Returns false if the license number already exists.
        public static bool SaveVehicle(Vehicle v)
        {
            string sql = v.Id == 0
                ? "INSERT INTO Vehicles (Type, Model, Color, LicenseNo, FarePerKm) " +
                  "VALUES (@type, @model, @color, @license, @fare)"
                : "UPDATE Vehicles SET Type=@type, Model=@model, Color=@color, " +
                  "LicenseNo=@license, FarePerKm=@fare WHERE VehicleId=@id";
            try
            {
                Execute(sql,
                    new SqlParameter("@type", v.Type.ToString()),
                    new SqlParameter("@model", v.Model),
                    new SqlParameter("@color", v.Color),
                    new SqlParameter("@license", v.LicenseNo),
                    new SqlParameter("@fare", v.FarePerKm),
                    new SqlParameter("@id", v.Id));
                return true;
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                return false;
            }
        }

        // A booked vehicle cannot be removed
        public static bool RemoveVehicle(int id)
        {
            return Execute("UPDATE Vehicles SET Status='Removed' " +
                           "WHERE VehicleId=@id AND Status='Available'",
                           new SqlParameter("@id", id)) > 0;
        }

        public static DataTable GetLocations()
        {
            return GetTable("SELECT LocationId, Name FROM Locations ORDER BY Name");
        }

        public static DataTable GetAvailableVehicles(string type)
        {
            return GetTable("SELECT VehicleId, Type, Model, Color, LicenseNo, FarePerKm " +
                            "FROM Vehicles WHERE Status='Available' AND Type=@type",
                            new SqlParameter("@type", type));
        }

        // Returns false if the vehicle was already taken
        public static bool BookRide(int userId, int vehicleId, int pickupId,
                                    int destinationId, decimal km, decimal fare)
        {
            using (SqlConnection con = new SqlConnection(ConnectionString))
            {
                con.Open();
                using (SqlTransaction tx = con.BeginTransaction())
                {
                    SqlCommand update = new SqlCommand(
                        "UPDATE Vehicles SET Status='Booked' " +
                        "WHERE VehicleId=@vehicle AND Status='Available'", con, tx);
                    update.Parameters.AddWithValue("@vehicle", vehicleId);
                    if (update.ExecuteNonQuery() == 0) return false;

                    SqlCommand insert = new SqlCommand(
                        "INSERT INTO Rides (UserId, VehicleId, PickupId, DestinationId, DistanceKm, Fare) " +
                        "VALUES (@user, @vehicle, @pickup, @destination, @km, @fare)", con, tx);
                    insert.Parameters.AddWithValue("@user", userId);
                    insert.Parameters.AddWithValue("@vehicle", vehicleId);
                    insert.Parameters.AddWithValue("@pickup", pickupId);
                    insert.Parameters.AddWithValue("@destination", destinationId);
                    insert.Parameters.AddWithValue("@km", km);
                    insert.Parameters.AddWithValue("@fare", fare);
                    insert.ExecuteNonQuery();

                    tx.Commit();
                    return true;
                }
            }
        }

        public static DataTable GetRides(int userId)
        {
            return GetTable(
                "SELECT r.RideId, r.BookedAt, p.Name AS Pickup, d.Name AS Destination, " +
                "v.Type, v.LicenseNo, r.DistanceKm, r.Fare, r.Status " +
                "FROM Rides r " +
                "JOIN Vehicles v ON v.VehicleId = r.VehicleId " +
                "JOIN Locations p ON p.LocationId = r.PickupId " +
                "JOIN Locations d ON d.LocationId = r.DestinationId " +
                "WHERE r.UserId = @user ORDER BY r.BookedAt DESC",
                new SqlParameter("@user", userId));
        }

        // Completes or cancels a ride and frees the vehicle
        public static bool FinishRide(int rideId, int userId, RideStatus status)
        {
            return Execute(
                "SET XACT_ABORT ON; BEGIN TRAN; " +
                "UPDATE Vehicles SET Status='Available' WHERE VehicleId IN " +
                "(SELECT VehicleId FROM Rides WHERE RideId=@ride AND UserId=@user AND Status='Booked'); " +
                "UPDATE Rides SET Status=@status " +
                "WHERE RideId=@ride AND UserId=@user AND Status='Booked'; COMMIT;",
                new SqlParameter("@ride", rideId),
                new SqlParameter("@user", userId),
                new SqlParameter("@status", status.ToString())) > 0;
        }

        public static DataTable GetUser(int userId)
        {
            return GetTable("SELECT Name, Phone FROM Users WHERE UserId=@id",
                            new SqlParameter("@id", userId));
        }

        // An empty password keeps the old one
        public static void UpdateProfile(int userId, string name, string phone, string password)
        {
            Execute("UPDATE Users SET Name=@name, Phone=@phone, " +
                    "Password = CASE WHEN @password='' THEN Password ELSE @password END " +
                    "WHERE UserId=@id",
                    new SqlParameter("@name", name),
                    new SqlParameter("@phone", phone),
                    new SqlParameter("@password", password),
                    new SqlParameter("@id", userId));
        }
    }
}