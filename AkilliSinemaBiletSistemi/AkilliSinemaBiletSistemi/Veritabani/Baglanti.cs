using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Reflection;

namespace AkilliSinemaBiletSistemi.Veritabani
{
    public static class Baglanti
    {
        private static readonly IConfiguration Yapilandirma = new ConfigurationBuilder()
            .AddUserSecrets(Assembly.GetExecutingAssembly())
            .Build();

        public static string DizeAl()
        {
            return Yapilandirma.GetConnectionString("SinemaDb")
                ?? throw new InvalidOperationException(
                    "SinemaDb bağlantı dizesi User Secrets içinde bulunamadı.");
        }
    }
}