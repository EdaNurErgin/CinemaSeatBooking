using System.ComponentModel.DataAnnotations;

namespace CinemaSeatBooking.Api.Models
{
    public class Booking
    {
        [Key]
        public int Id { get; set; }

        public int ShowtimeId { get; set; } // Hangi seans?

        public string CustomerName { get; set; } = "";
        public string CustomerEmail { get; set; } = "";
        public string CustomerPhone { get; set; } = "";

        // Hangi koltukları aldı? (Örn: ["A1", "A2"])
        public List<string> Seats { get; set; } = new();

        public decimal TotalPrice { get; set; }
        public string ReferenceCode { get; set; } = ""; // Sipariş Kodu 

        public DateTime BookingTime { get; set; } = DateTime.Now;
    }
}