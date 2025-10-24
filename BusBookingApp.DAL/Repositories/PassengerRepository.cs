using BusBookingApp.DAL.Models;
using Dapper;
using System.Security.Cryptography;
using System.Text;

namespace BusBookingApp.DAL.Repositories
{
    public class PassengerRepository
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public PassengerRepository(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public Passenger? GetByEmail(string email)
        {
            using var connection = _connectionFactory.CreateConnection();
            string query = @"
                SELECT id AS PassengerId, name AS Name, email AS Email, password_hash AS PasswordHash
                FROM passengers
                WHERE email = @Email";
            return connection.QueryFirstOrDefault<Passenger>(query, new { Email = email });
        }

        public int Add(Passenger passenger)
        {
            using var connection = _connectionFactory.CreateConnection();
            string query = "INSERT INTO passengers (name, email, password_hash) VALUES (@Name, @Email, @PasswordHash); SELECT LAST_INSERT_ID();";
            return connection.ExecuteScalar<int>(query, passenger);
        }

        public static string HashPassword(string password)
        {
            using var sha = SHA256.Create();
            var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
            return BitConverter.ToString(bytes).Replace("-", "").ToLower();
        }
    }
}
