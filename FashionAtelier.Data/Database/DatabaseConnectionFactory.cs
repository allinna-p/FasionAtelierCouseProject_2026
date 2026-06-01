using System.Data.SqlClient;

namespace FashionAtelier.Data.Database
{
    public class DatabaseConnectionFactory
    {
        private readonly string _connectionString;

        public DatabaseConnectionFactory()
        {
            _connectionString = @"Data Source=WIN-3L81NVE6HGQ;Initial Catalog=FashionAtelierDb;Integrated Security=True";
        }

        public SqlConnection CreateConnection()
        {
            return new SqlConnection(_connectionString);
        }
    }
}