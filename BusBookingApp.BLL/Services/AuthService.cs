using BusBookingApp.DAL.Models;
using BusBookingApp.DAL.Repositories;

namespace BusBookingApp.BLL.Services
{
    public class AuthService
    {
        private readonly PassengerRepository _passengerRepo;

        public AuthService(PassengerRepository passengerRepo)
        {
            _passengerRepo = passengerRepo;
        }

        public Passenger Register(string name, string email, string password)
        {
            var existing = _passengerRepo.GetByEmail(email);
            if (existing != null)
                throw new Exception("Користувач з цим email вже існує!");

            var hashedPassword = PassengerRepository.HashPassword(password);

            var id = _passengerRepo.Add(new Passenger
            {
                Name = name,
                Email = email,
                PasswordHash = hashedPassword
            });

            return new Passenger
            {
                PassengerId = id,
                Name = name,
                Email = email,
                PasswordHash = hashedPassword
            };
        }

        public Passenger? Login(string email, string password)
        {
            var passenger = _passengerRepo.GetByEmail(email);
            if (passenger == null) return null;

            var hash = PassengerRepository.HashPassword(password);
            if (passenger.PasswordHash != hash)
                return null;

            return passenger;
        }
    }
}
