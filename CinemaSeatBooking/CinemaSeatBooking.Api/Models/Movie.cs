using System.ComponentModel.DataAnnotations;

namespace CinemaSeatBooking.Api.Models
{
    public class Movie
    {
        [Key]
        public int Id { get; set; } // String yerine Int tercih edilir, ama String kalacaksa [Key] şart.
        public string Title { get; set; } = "";
        public string Description { get; set; } = "";
        public string PosterUrl { get; set; } = "";

        // EF Core, string listesini direkt saklayamaz. 
        // Bunu DbContext'te JSON'a çevireceğiz veya string birleştirme yapacağız.
        public List<string> Genres { get; set; } = new();

        public int DurationMinutes { get; set; }

        // Bir filmin birden çok gösterim saati olabilir
        public List<Showtime> Showtimes { get; set; } = new();
    }
}