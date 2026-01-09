using Blazored.LocalStorage;
using System.Net.Http.Json;

namespace CinemaSeatBooking.Services
{
    public class SeatService
    {
        private readonly ILocalStorageService _localStorage;
        private readonly HttpClient _http; //HttpClient eklendi

        public HashSet<string> SelectedSeats { get; private set; } = new();

        public void ReplaceSelectedSeats(IEnumerable<string> seats)
        {
            SelectedSeats = new HashSet<string>(seats);
            if (!string.IsNullOrEmpty(CurrentKey))
                TempSelectionsByShowtime[CurrentKey] = new HashSet<string>(SelectedSeats);
        }

        // Fiyat ve bağlamsal bilgiler
        public decimal UnitPrice { get; set; }
        public string? SelectedMovieTitle { get; set; }
        public DateTime? SelectedShowtime { get; set; }

        //Checkout sayfasında kullandığımız ID alanı buraya eklendi
        public int SelectedShowtimeId { get; set; }

        public string? SelectedAuditorium { get; set; }

        public Dictionary<string, HashSet<string>> reservedByShowtime = new();
        public Dictionary<string, HashSet<string>> TempSelectionsByShowtime { get; private set; } = new();
        public string? CurrentKey { get; private set; }

        //Constructor'a HttpClient eklendi (Dependency Injection)
        public SeatService(ILocalStorageService localStorage, HttpClient http)
        {
            _localStorage = localStorage;
            _http = http;
        }

        public void ToggleSeat(string seatId)
        {
            if (SelectedSeats.Contains(seatId))
                SelectedSeats.Remove(seatId);
            else
                SelectedSeats.Add(seatId);

            if (!string.IsNullOrEmpty(CurrentKey))
                TempSelectionsByShowtime[CurrentKey] = new HashSet<string>(SelectedSeats);
        }

        public void SetCurrentKey(string key)
        {
            CurrentKey = key;
            if (TempSelectionsByShowtime.TryGetValue(key, out var tempSel))
                SelectedSeats = new HashSet<string>(tempSel);
            else
                SelectedSeats = new HashSet<string>();
        }

        public HashSet<string> GetSelectionsFor(string key)
        {
            return TempSelectionsByShowtime.TryGetValue(key, out var sel)
                ? new HashSet<string>(sel)
                : new HashSet<string>();
        }


        // Parametreleri değiştirdik: Artık UserInfo nesnesini de alıyoruz
        public async Task CommitPurchaseAsync(int showtimeId, string name, string email, string phone, decimal price, string refCode)
        {
            // API'ye gidecek paket. 
            // DİKKAT: Buradaki özellik isimleri (ReferenceCode vb.) API'deki BookingRequest ile AYNI olmalı.

            Console.WriteLine($"[DEBUG] API'ye gönderilen veriler: ID={showtimeId}, Ref={refCode}, Name={name}");

            var request = new
            {
                ShowtimeId = showtimeId,
                SelectedSeats = SelectedSeats.ToList(),
                CustomerName = name,
                CustomerEmail = email,
                CustomerPhone = phone,
                TotalPrice = price,
                ReferenceCode = refCode  
                                        
            };

            var response = await _http.PostAsJsonAsync("api/showtimes/book", request);

            if (response.IsSuccessStatusCode)
            {
                SelectedSeats.Clear();
            }
            else
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception(error);
            }
        }

        public void ClearCurrentSelection()
        {
            if (!string.IsNullOrEmpty(CurrentKey))
                TempSelectionsByShowtime.Remove(CurrentKey);
            SelectedSeats.Clear();
        }

        public async Task SaveStateAsync()
        {
            await _localStorage.SetItemAsync("selectedSeats", SelectedSeats);
            await _localStorage.SetItemAsync("unitPrice", UnitPrice);
            await _localStorage.SetItemAsync("movieTitle", SelectedMovieTitle);
            await _localStorage.SetItemAsync("showtime", SelectedShowtime);
            await _localStorage.SetItemAsync("showtimeId", SelectedShowtimeId); // ID'yi de kaydet
            await _localStorage.SetItemAsync("auditorium", SelectedAuditorium);
            await _localStorage.SetItemAsync("tempSelectionsByShowtime", TempSelectionsByShowtime);
            await _localStorage.SetItemAsync("currentKey", CurrentKey);
        }

        public async Task LoadStateAsync()
        {
            var storedSeats = await _localStorage.GetItemAsync<HashSet<string>>("selectedSeats");
            var storedPrice = await _localStorage.GetItemAsync<decimal>("unitPrice");
            var storedTitle = await _localStorage.GetItemAsync<string>("movieTitle");
            var storedShowtime = await _localStorage.GetItemAsync<DateTime?>("showtime");
            var storedShowtimeId = await _localStorage.GetItemAsync<int>("showtimeId"); // ID'yi oku
            var storedAuditorium = await _localStorage.GetItemAsync<string>("auditorium");
            var storedTemps = await _localStorage.GetItemAsync<Dictionary<string, HashSet<string>>>("tempSelectionsByShowtime");
            var storedCurrentKey = await _localStorage.GetItemAsync<string>("currentKey");

            if (storedSeats is not null) SelectedSeats = storedSeats;
            UnitPrice = storedPrice;
            SelectedMovieTitle = storedTitle;
            SelectedShowtime = storedShowtime;
            SelectedShowtimeId = storedShowtimeId; // Yükle
            SelectedAuditorium = storedAuditorium;
            TempSelectionsByShowtime = storedTemps ?? new();
            CurrentKey = storedCurrentKey;

            if (!string.IsNullOrEmpty(CurrentKey) &&
                TempSelectionsByShowtime.TryGetValue(CurrentKey, out var tempSel))
            {
                SelectedSeats = new HashSet<string>(tempSel);
            }
        }

        // Temizlerken ID'yi de sıfırla
        public async Task ClearAsync()
        {
            SelectedSeats.Clear();
            UnitPrice = 0;
            SelectedMovieTitle = null;
            SelectedShowtime = null;
            SelectedShowtimeId = 0;
            SelectedAuditorium = null;

            await _localStorage.RemoveItemAsync("selectedSeats");
            await _localStorage.RemoveItemAsync("unitPrice");
            await _localStorage.RemoveItemAsync("movieTitle");
            await _localStorage.RemoveItemAsync("showtime");
            await _localStorage.RemoveItemAsync("showtimeId");
            await _localStorage.RemoveItemAsync("auditorium");
        }
    }
}