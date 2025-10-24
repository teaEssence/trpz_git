namespace BusBookingApp.DAL.Models
{
    public class BusTrip
    {
        public int TripId { get; set; }
        public string From_City { get; set; } = "";
        public string To_City { get; set; } = "";
        public DateTime Departure_Time { get; set; }
        public decimal Price { get; set; }
        public int Seats_Total { get; set; }
        public int Seats_Taken { get; set; }
        public int Available_Seats => Seats_Total - Seats_Taken;
    }
}
