using CinemaSeatBooking.Api.Data;
using CinemaSeatBooking.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CinemaSeatBooking.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ShowtimesController : ControllerBase
    {
        private readonly CinemaDbContext _context;

        public ShowtimesController(CinemaDbContext context)
        {
            _context = context;
        }



        [HttpPost("book")]
        public async Task<IActionResult> BookSeats([FromBody] BookingRequest request)
        {
            // 1. Seansı bul
            var showtime = await _context.Showtimes.FindAsync(request.ShowtimeId);
            if (showtime == null) return NotFound("Seans bulunamadı.");

            // 2. Koltuk Kontrolü (Zaten dolu mu?)
            var allSeats = new HashSet<string>(showtime.BookedSeats);
            foreach (var seat in request.SelectedSeats)
            {
                if (allSeats.Contains(seat)) return BadRequest($"Koltuk {seat} zaten başkası tarafından alındı!");
                allSeats.Add(seat);
            }

            // 3. Showtimes tablosunu güncelle (Koltukları kapat)
            showtime.BookedSeats = allSeats.ToList();

            // 4. Bookings tablosuna YENİ kayıt ekle (Müşteri bilgileri)
            var newBooking = new Booking
            {
                ShowtimeId = request.ShowtimeId,
                CustomerName = request.CustomerName,
                CustomerEmail = request.CustomerEmail,
                CustomerPhone = request.CustomerPhone,
                Seats = request.SelectedSeats,
                TotalPrice = request.TotalPrice,
                ReferenceCode = request.ReferenceCode,
                BookingTime = DateTime.Now
            };

            _context.Bookings.Add(newBooking);

            // 5. Transaction olarak kaydet (İkisi birden yapılsın)
            await _context.SaveChangesAsync();

            return Ok(new { message = "Rezervasyon ve kayıt başarılı" });
        }
    }
}