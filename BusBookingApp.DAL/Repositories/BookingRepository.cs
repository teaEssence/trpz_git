using BusBookingApp.DAL.Models;
using Dapper;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BusBookingApp.DAL.Repositories
{
    public class BookingRepository
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public BookingRepository(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public int Add(Booking booking)
        {
            using var conn = _connectionFactory.CreateConnection();
            string query = @"INSERT INTO bookings (passenger_id, trip_id, status)
                             VALUES (@PassengerId, @TripId, @Status);
                             SELECT LAST_INSERT_ID();";
            return conn.ExecuteScalar<int>(query, booking);
        }

        public Booking? GetById(int bookingId)
        {
            using var conn = _connectionFactory.CreateConnection();
            string query = @"SELECT id AS BookingId, passenger_id AS PassengerId, 
                                    trip_id AS TripId, status AS Status
                             FROM bookings WHERE id=@id";
            return conn.QueryFirstOrDefault<Booking>(query, new { id = bookingId });
        }

        public List<Booking> GetByPassengerId(int passengerId)
        {
            using var conn = _connectionFactory.CreateConnection();
            string query = @"SELECT id AS BookingId, passenger_id AS PassengerId, 
                                    trip_id AS TripId, status AS Status
                             FROM bookings WHERE passenger_id=@p";
            return conn.Query<Booking>(query, new { p = passengerId }).ToList();
        }

        public void UpdateStatus(int bookingId, string newStatus)
        {
            using var conn = _connectionFactory.CreateConnection();
            conn.Execute("UPDATE bookings SET status=@s WHERE id=@id", new { s = newStatus, id = bookingId });
        }

        public void Delete(int bookingId)
        {
            using var conn = _connectionFactory.CreateConnection();
            conn.Execute("DELETE FROM bookings WHERE id=@id", new { id = bookingId });
        }
    }
}
