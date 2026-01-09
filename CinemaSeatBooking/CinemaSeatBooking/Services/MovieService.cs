using System.Net.Http.Json;
using CinemaSeatBooking.Models;

namespace CinemaSeatBooking.Services
{
    public class MovieService
    {
        private readonly HttpClient _http;

        public MovieService(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<Movie>> GetMoviesAsync()
        {
            try
            {
                // API'ye istek atıyoruz
                var movies = await _http.GetFromJsonAsync<List<Movie>>("api/movies");
                return movies ?? new List<Movie>();
            }
            catch (Exception ex)
            {

              
                Console.WriteLine($"HATA (GetMoviesAsync): {ex.Message}");
                

                // Hata olursa program donmasın diye boş liste döndürüyoruz
                return new List<Movie>();
            }
        }

        public async Task<Movie?> GetMovieByIdAsync(int id)
        {
            try
            {
                return await _http.GetFromJsonAsync<Movie>($"api/movies/{id}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"HATA (GetMovieByIdAsync): {ex.Message}");
                return null;
            }
        }
    }
}