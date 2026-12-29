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
    }
}