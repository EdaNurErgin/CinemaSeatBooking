using Blazored.LocalStorage;
using CinemaSeatBooking.Services;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

namespace CinemaSeatBooking
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebAssemblyHostBuilder.CreateDefault(args);
            builder.RootComponents.Add<App>("#app");
            builder.RootComponents.Add<HeadOutlet>("head::after");

            // API Adresin 
            builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri("https://localhost:7185") });

            // Servislerin Kaydı
            builder.Services.AddScoped<MovieService>();
            builder.Services.AddScoped<SeatService>();

            // LocalStorage Eklentisi
            builder.Services.AddBlazoredLocalStorage();

            await builder.Build().RunAsync();
        }
    }
}