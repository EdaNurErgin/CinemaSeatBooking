namespace CinemaSeatBooking.Api.Models
{
    public class BookingRequest
    {
        public int ShowtimeId { get; set; }
        public List<string> SelectedSeats { get; set; } = new();
        public string CustomerName { get; set; } = "";
        public string CustomerEmail { get; set; } = "";
        public string CustomerPhone { get; set; } = "";
        public decimal TotalPrice { get; set; }
        public string ReferenceCode { get; set; } = "";
    }
}