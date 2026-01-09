namespace CinemaSeatBooking.Models
{
    public class Showtime
    {
        public int Id { get; set; }
        public int MovieId { get; set; }

        public DateTime StartTime { get; set; }

        public int TotalSeats { get; set; }

        public decimal TicketPrice { get; set; }

        public List<string> BookedSeats { get; set; } = new();

        public string AuditoriumId { get; set; } = "Salon 1";
    }
}