namespace BusBookingApp.DAL.Models
{
    public class Booking
    {
        public int BookingId { get; set; }
        public int PassengerId { get; set; }
        public int TripId { get; set; }
        public string Status { get; set; } = "reserved";
        public DateTime Created_At { get; set; }
    }
}
