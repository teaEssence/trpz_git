using BusBookingApp.DAL.Models;
using Dapper;
using System.Collections.Generic;
using System.Linq;

namespace BusBookingApp.DAL.Repositories
{
    public class TripRepository
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public TripRepository(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public BusTrip? GetById(int id)
        {
            using var connection = _connectionFactory.CreateConnection();
            string query = @"
                SELECT 
                    id AS TripId,
                    from_city AS From_City,
                    to_city AS To_City,
                    departure AS Departure_Time,
                    price AS Price,
                    seats_total AS Seats_Total,
                    seats_taken AS Seats_Taken
                FROM bus_trips
                WHERE id = @TripId";
            return connection.QueryFirstOrDefault<BusTrip>(query, new { TripId = id });
        }

        public List<BusTrip> Search(string from, string to)
        {
            using var connection = _connectionFactory.CreateConnection();
            string query = @"
                SELECT 
                    id AS TripId,
                    from_city AS From_City,
                    to_city AS To_City,
                    departure AS Departure_Time,
                    price AS Price,
                    seats_total AS Seats_Total,
                    seats_taken AS Seats_Taken
                FROM bus_trips
                WHERE from_city = @From_City AND to_city = @To_City
                ORDER BY departure";
            return connection.Query<BusTrip>(query, new { From_City = from, To_City = to }).ToList();
        }

        public void IncrementSeatsTaken(int tripId)
        {
            using var conn = _connectionFactory.CreateConnection();
            conn.Execute("UPDATE bus_trips SET seats_taken = seats_taken + 1 WHERE id = @id AND seats_taken < seats_total", new { id = tripId });
        }

        public void UpdateSeats(int tripId, int change)
        {
            using var connection = _connectionFactory.CreateConnection();
            connection.Execute("UPDATE bus_trips SET seats_taken = seats_taken + @change WHERE id = @tripId",
                new { change, tripId });
        }
    }
}
