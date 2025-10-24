using System.Data;
using MySqlConnector;

namespace BusBookingApp.DAL
{
    public interface IDbConnectionFactory
    {
        IDbConnection CreateConnection();
    }

    public class MySqlConnectionFactory : IDbConnectionFactory
    {
        private readonly string _connectionString;

        public MySqlConnectionFactory(string connectionString)
        {
            _connectionString = connectionString;
        }

        public IDbConnection CreateConnection()
        {
            return new MySqlConnection(_connectionString);
        }
    }
}
