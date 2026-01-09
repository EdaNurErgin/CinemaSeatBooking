using CinemaSeatBooking.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking; // ValueComparer için gerekli
using System.Text.Json;

namespace CinemaSeatBooking.Api.Data
{
    public class CinemaDbContext : DbContext
    {
        public CinemaDbContext(DbContextOptions<CinemaDbContext> options) : base(options) { }//hangi veritabınna baglanacagiimizi ef coreye gönderiyoruz (uygulama baslarken veritabanı  ayarları program csden geliyo)

        public DbSet<Movie> Movies { get; set; }
        public DbSet<Showtime> Showtimes { get; set; }

        public DbSet<Booking> Bookings { get; set; }
        //Tablo kolonlarını özel ayarla
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // List<string> Karşılaştırıcısı
            // Bu kod EF Core'un listenin içeriğinin değişip değişmediğini anlamasını sağlar.
            var stringListComparer = new ValueComparer<List<string>>(
                (c1, c2) => c1.SequenceEqual(c2),
                c => c.Aggregate(0, (a, v) => HashCode.Combine(a, v.GetHashCode())),
                c => c.ToList());


         
            modelBuilder.Entity<Movie>()
                .Property(m => m.Genres)
                .HasConversion(
                    v => JsonSerializer.Serialize(v, (JsonSerializerOptions)null),
                    v => JsonSerializer.Deserialize<List<string>>(v, (JsonSerializerOptions)null) ?? new List<string>()
                )
                .Metadata.SetValueComparer(stringListComparer); 

          
            modelBuilder.Entity<Showtime>()
                .Property(s => s.BookedSeats)
                .HasConversion(
                    v => JsonSerializer.Serialize(v, (JsonSerializerOptions)null),
                    v => JsonSerializer.Deserialize<List<string>>(v, (JsonSerializerOptions)null) ?? new List<string>()
                )
                .Metadata.SetValueComparer(stringListComparer); 

            // Fiyat alanı için hassasiyet ayarı (Toplam 18 basamak, virgülden sonra 2 basamak)
            modelBuilder.Entity<Showtime>()
                .Property(s => s.TicketPrice)
                .HasColumnType("decimal(18, 2)"); 

            modelBuilder.Entity<Booking>()
                .Property(b => b.Seats)
                .HasConversion(
                    v => JsonSerializer.Serialize(v, (JsonSerializerOptions)null),
                    v => JsonSerializer.Deserialize<List<string>>(v, (JsonSerializerOptions)null) ?? new List<string>()
                )
                .Metadata.SetValueComparer(stringListComparer);

            modelBuilder.Entity<Booking>()
                .Property(b => b.TotalPrice)
                .HasColumnType("decimal(18, 2)");

            base.OnModelCreating(modelBuilder);
        }
    }
}