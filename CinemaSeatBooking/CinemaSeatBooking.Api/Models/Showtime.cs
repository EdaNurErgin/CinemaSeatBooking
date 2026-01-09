using System.ComponentModel.DataAnnotations;

namespace CinemaSeatBooking.Api.Models
{
    public class Showtime
    {
        [Key]
        public int Id { get; set; }
        public int MovieId { get; set; } // Foreign Key
        public DateTime StartTime { get; set; }

        public int TotalSeats { get; set; }
        public decimal TicketPrice { get; set; }

        // Dolu koltukları tutmak için. Yine List conversion gerekecek.
        public List<string> BookedSeats { get; set; } = new();

        // Navigation Property 
        public Movie? Movie { get; set; }
    }
}