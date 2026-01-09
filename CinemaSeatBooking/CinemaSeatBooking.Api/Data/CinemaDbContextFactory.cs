using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System.IO;

namespace CinemaSeatBooking.Api.Data
{
    // IDesignTimeDbContextFactory arayüzünü implemente ediyoruz.
    // Bu sayede "dotnet ef" komutları çalışırken bu fabrikayı otomatik bulur.
    public class CinemaDbContextFactory : IDesignTimeDbContextFactory<CinemaDbContext>
    {
        public CinemaDbContext CreateDbContext(string[] args)
        {
            // 1. Appsettings.json dosyasını okumak için yapılandırma oluşturuyoruz
            IConfigurationRoot configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json")
                .Build();

            // 2. DbContext ayarlarını oluşturuyoruz
            var builder = new DbContextOptionsBuilder<CinemaDbContext>();

            // 3. Connection String'i alıp SQL Server'a bağlıyoruz
            var connectionString = configuration.GetConnectionString("DefaultConnection");
            builder.UseSqlServer(connectionString);

            // 4. Context'i döndürüyoruz
            return new CinemaDbContext(builder.Options);
        }
    }
}