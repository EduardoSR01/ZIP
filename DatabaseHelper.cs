using System.Data.SqlClient;

namespace AcademiaDoZe
{
    public static class DatabaseHelper
    {
        // IMPORTANT: update this connection string to your database.
        // Example: "Server=localhost;Database=AcademiaDb;Trusted_Connection=True;"
        public static SqlConnection CreateConnection()
        {
            var cs = "YOUR_CONNECTION_STRING";
            return new SqlConnection(cs);
        }
    }
}
