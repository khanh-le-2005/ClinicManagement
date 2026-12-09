using System.Data.Common;
using MySqlConnector;

namespace ClinicManagement.Data
{
    public interface IDbConnectionFactory
    {
        DbConnection CreateConnection();
    }

    public class MySqlConnectionFactory : IDbConnectionFactory
    {
        private readonly string _connectionString;

        public MySqlConnectionFactory(string connectionString)
        {
            _connectionString = connectionString;
        }

        public DbConnection CreateConnection()
        {
            return new MySqlConnection(_connectionString);
        }
    }
}