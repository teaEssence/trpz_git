using BusBookingApp.BLL.Services;
using BusBookingApp.DAL;
using BusBookingApp.DAL.Repositories;
using BusBookingApp.DAL.Models;
using System;
using System.Linq;

namespace BusBookingApp.UI
{
    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("===== teaTicket =====");

            var connectionFactory = new MySqlConnectionFactory(
                "Server=localhost;Database=bus_booking;User ID=root;Password=Adsa1111#;"
            );

            var passengerRepo = new PassengerRepository(connectionFactory);
            var tripRepo = new TripRepository(connectionFactory);
            var bookingRepo = new BookingRepository(connectionFactory);

            var bookingService = new BookingService(passengerRepo, tripRepo, bookingRepo);
            var searchService = new SearchService(tripRepo);
            var authService = new AuthService(passengerRepo);

            Passenger? passenger = null;

            while (passenger == null)
            {
                Console.WriteLine("\n===== АУТЕНТИФІКАЦІЯ =====");
                Console.WriteLine("1. Увійти");
                Console.WriteLine("2. Зареєструватися");
                Console.WriteLine("0. Вийти");
                Console.Write("Вибір: ");
                var authChoice = Console.ReadLine();

                switch (authChoice)
                {
                    case "1":
                        Console.Write("Email: ");
                        var emailLogin = Console.ReadLine()?.Trim();
                        Console.Write("Пароль: ");
                        var passLogin = Console.ReadLine()?.Trim();

                        passenger = authService.Login(emailLogin!, passLogin!);
                        if (passenger == null)
                        {
                            Console.WriteLine("Невірний email або пароль. Спробуйте ще раз.");
                        }
                        else
                        {
                            Console.WriteLine($"\nВхід виконано! Вітаємо, {passenger.Name}!");
                        }
                        break;

                    case "2":
                        Console.Write("Ім'я: ");
                        var name = Console.ReadLine()?.Trim();
                        Console.Write("Email: ");
                        var email = Console.ReadLine()?.Trim();
                        Console.Write("Пароль: ");
                        var password = Console.ReadLine()?.Trim();

                        try
                        {
                            passenger = authService.Register(name!, email!, password!);
                            Console.WriteLine($"\nРеєстрація успішна! Вітаємо, {passenger.Name}!");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Помилка: {ex.Message}");
                        }
                        break;

                    case "0":
                        Console.WriteLine("\nДо побачення!");
                        return;

                    default:
                        Console.WriteLine("Невірний вибір, спробуйте ще раз.");
                        break;
                }
            }

            while (true)
            {
                Console.WriteLine("\n===== ГОЛОВНЕ МЕНЮ =====");
                Console.WriteLine("1. Пошук рейсів");
                Console.WriteLine("2. Мої бронювання");
                Console.WriteLine("3. Оплатити бронювання");
                Console.WriteLine("4. Мої квитки");
                Console.WriteLine("0. Вийти");
                Console.Write("Ваш вибір: ");
                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        SearchTrips(searchService, bookingService, passenger.PassengerId);
                        break;
                    case "2":
                        ShowBookings(bookingRepo, passenger.PassengerId, bookingService, tripRepo);
                        break;
                    case "3":
                        PayForBooking(bookingService, bookingRepo, passenger.PassengerId);
                        break;
                    case "4":
                        ShowPaidTickets(bookingRepo, tripRepo, passenger.PassengerId);
                        break;
                    case "0":
                        Console.WriteLine("\nЦарство небесне");
                        return;
                    default:
                        Console.WriteLine("Нє");
                        break;
                }
            }
        }

        static void SearchTrips(SearchService searchService, BookingService bookingService, int passengerId)
        {
            Console.Write("\nЗвідки: ");
            var from = Console.ReadLine();
            Console.Write("Куди: ");
            var to = Console.ReadLine();

            var trips = searchService.SearchTrips(from!, to!);

            if (trips.Count == 0)
            {
                Console.WriteLine("Рейсів не знайдено.");
                return;
            }

            Console.WriteLine("\nЗнайдені рейси:");
            foreach (var t in trips)
                Console.WriteLine($"ID: {t.TripId} | {t.From_City} → {t.To_City} | {t.Departure_Time} | {t.Price} грн | Вільно: {t.Seats_Total - t.Seats_Taken}");

            Console.Write("\nВведіть id рейсу для бронювання або 'exit' для повернення до головного меню: ");
            var input = Console.ReadLine();
            if (input?.ToLower() == "exit") return;

            if (!int.TryParse(input, out int tripId))
            {
                Console.WriteLine("Неправельний id.");
                return;
            }

            Console.Write("Оплатити зараз? (так/ні): ");
            var payNow = Console.ReadLine()?.Trim().ToLower() == "так";

            try
            {
                bookingService.BookTrip(passengerId, tripId, payNow);
                Console.WriteLine(payNow ? "Оплата успішна!" : "Рейс заброньовано без оплати.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка бронювання: {ex.Message}");
            }
        }

        static void ShowBookings(BookingRepository bookingRepo, int passengerId, BookingService bookingService, TripRepository tripRepo)
        {
            var bookings = bookingRepo.GetByPassengerId(passengerId);

            if (bookings.Count == 0)
            {
                Console.WriteLine("\nУ вас немає бронювань.");
                return;
            }

            Console.WriteLine("\nВаші бронювання:");
            foreach (var b in bookings)
            {
                var trip = tripRepo.GetById(b.TripId);
                if (trip != null)
                {
                    Console.WriteLine($"Бронювання ID: {b.BookingId} | {trip.From_City} → {trip.To_City} | {trip.Departure_Time} | {trip.Price} грн | Статус: {b.Status}");
                }
            }

            Console.Write("\nБажаєте скасувати бронювання? (id або 'exit'): ");
            var input = Console.ReadLine();
            if (input?.ToLower() == "exit") return;

            if (int.TryParse(input, out int bookingId))
            {
                try
                {
                    bookingService.CancelBooking(bookingId);
                    Console.WriteLine("Бронювання скасовано.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Помилка: {ex.Message}");
                }
            }
        }

        static void PayForBooking(BookingService bookingService, BookingRepository bookingRepo, int passengerId)
        {
            var bookings = bookingRepo.GetByPassengerId(passengerId)
                                      .Where(b => b.Status == "reserved")
                                      .ToList();

            if (bookings.Count == 0)
            {
                Console.WriteLine("\nНемає бронювань, що потребують оплати.");
                return;
            }

            Console.WriteLine("\nБронювання для оплати:");
            foreach (var b in bookings)
                Console.WriteLine($"ID: {b.BookingId} | Рейс: {b.TripId} | Статус: {b.Status}");

            Console.Write("Введіть id бронювання для оплати або 'exit' для скасування: ");
            var input = Console.ReadLine();

            if (input?.ToLower() == "exit")
            {
                Console.WriteLine("Оплату скасовано.");
                return;
            }

            if (!int.TryParse(input, out int bookingId))
            {
                Console.WriteLine("Неправильний id.");
                return;
            }

            try
            {
                bookingService.PayForBooking(bookingId);
                Console.WriteLine("Оплата успішна!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка: {ex.Message}");
            }
        }

        static void ShowPaidTickets(BookingRepository bookingRepo, TripRepository tripRepo, int passengerId)
        {
            var tickets = bookingRepo.GetByPassengerId(passengerId)
                                     .Where(b => b.Status == "paid")
                                     .ToList();

            if (tickets.Count == 0)
            {
                Console.WriteLine("\nНемає оплачених квитків.");
                return;
            }

            Console.WriteLine("\n===== Ваші квитки =====");
            foreach (var b in tickets)
            {
                var trip = tripRepo.GetById(b.TripId);
                if (trip != null)
                {
                    Console.WriteLine($"Квиток id: {b.BookingId} | {trip.From_City} → {trip.To_City} | {trip.Departure_Time} | {trip.Price} грн");
                }
            }
        }
    }
}
