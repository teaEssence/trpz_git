using BusBookingApp.DAL.Repositories;
using BusBookingApp.DAL.Models;
using System.Collections.Generic;

namespace BusBookingApp.BLL.Services
{
    public class SearchService
    {
        private readonly TripRepository _tripRepository;

        public SearchService(TripRepository tripRepository)
        {
            _tripRepository = tripRepository;
        }

        public List<BusTrip> SearchTrips(string fromCity, string toCity)
        {
            return _tripRepository.Search(fromCity, toCity);
        }
    }
}
