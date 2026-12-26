using Microsoft.Extensions.Configuration;
using System.Reflection;

namespace AkilliSinemaBiletSistemi
{
    // Repoya yüklenmeyen ayarları User Secrets'tan okur.
    public static class Ayarlar
    {
        private static readonly IConfiguration Yapilandirma = new ConfigurationBuilder()
            .AddUserSecrets(Assembly.GetExecutingAssembly())
            .Build();

        // Anahtar yoksa boş döner. Uygulama yine açılır, yalnızca öneri ekranı uyarı verir.
        public static string GeminiAnahtari()
        {
            return Yapilandirma["Gemini:ApiKey"] ?? string.Empty;
        }
    }
}
