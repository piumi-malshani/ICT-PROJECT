using MySql.Data.MySqlClient;

// This class is kept in its own namespace, exactly like the original project.
// Each form writes "using ApartmentManagement;" at the top so it can use it.
namespace ApartmentManagement
{
    // Simple database helper class.
    // It only knows how to give the forms a MySQL connection.
    public class Database
    {
        // ---- CHANGE THESE VALUES TO MATCH YOUR OWN MySQL SETUP ----
        // server   : usually localhost
        // user     : usually root
        // password : your MySQL root password (empty by default in XAMPP)
        // database : must match the database created in database_setup.sql
        private string connectionString =
            "server=localhost;user=root;password=;database=apartment_management;";

        // Returns a brand new connection object.
        // The form is responsible for calling conn.Open().
        public MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }
    }
}
