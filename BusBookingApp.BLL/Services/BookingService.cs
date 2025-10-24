using BusBookingApp.DAL.Repositories;
using BusBookingApp.DAL.Models;

namespace BusBookingApp.BLL.Services
{
    public class BookingService
    {
        private readonly PassengerRepository _passengerRepo;
        private readonly TripRepository _tripRepo;
        private readonly BookingRepository _bookingRepo;

        public BookingService(PassengerRepository passengerRepo, TripRepository tripRepo, BookingRepository bookingRepo)
        {
            _passengerRepo = passengerRepo;
            _tripRepo = tripRepo;
            _bookingRepo = bookingRepo;
        }

        public Passenger RegisterPassengerIfNotExists(string name, string email)
        {
            var existing = _passengerRepo.GetByEmail(email);
            if (existing != null) return existing;

            var id = _passengerRepo.Add(new Passenger { Name = name, Email = email });
            return new Passenger { PassengerId = id, Name = name, Email = email };
        }

        public void BookTrip(int passengerId, int tripId, bool payNow)
        {
            var trip = _tripRepo.GetById(tripId);
            if (trip == null)
                throw new Exception("Рейс не знайдено");

            if (trip.Seats_Taken >= trip.Seats_Total)
                throw new Exception("Немає вільних місць");

            string status = payNow ? "paid" : "reserved";

            _bookingRepo.Add(new Booking
            {
                PassengerId = passengerId,
                TripId = tripId,
                Status = status
            });

            _tripRepo.UpdateSeats(tripId, +1);
        }

        public void PayForBooking(int bookingId)
        {
            var booking = _bookingRepo.GetById(bookingId);
            if (booking == null)
                throw new Exception("Бронювання не знайдено");

            _bookingRepo.UpdateStatus(bookingId, "paid");
        }

        public void CancelBooking(int bookingId)
        {
            var booking = _bookingRepo.GetById(bookingId);
            if (booking == null)
                throw new Exception("Бронювання не знайдено");

            _bookingRepo.UpdateStatus(bookingId, "cancelled");

            _tripRepo.UpdateSeats(booking.TripId, -1);
        }
    }
}
