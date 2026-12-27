using System.Security.Cryptography;

namespace SinemaCekirdek.Guvenlik
{
    // Şifreleri PBKDF2 ile geri döndürülemez hale getirir. Veritabanına "tuz.hash" yazılır.
    public static class SifreKoruyucu
    {
        public const int EnAzUzunluk = 8;

        private const int TuzBoyutu = 16;
        private const int HashBoyutu = 32;
        private const int Tekrar = 600_000;

        public static string Hashle(string sifre)
        {
            if (sifre == null || sifre.Length < EnAzUzunluk)
                throw new ArgumentException($"Şifre en az {EnAzUzunluk} karakter olmalı.");

            // Tuz her kullanıcıda farklıdır, aynı şifreyi kullananların hash'leri de farklı olur.
            byte[] tuz = RandomNumberGenerator.GetBytes(TuzBoyutu);
            return Convert.ToBase64String(tuz) + "." + Convert.ToBase64String(HashHesapla(sifre, tuz));
        }

        public static bool Dogrula(string sifre, string kayitliDeger)
        {
            string[] parcalar = kayitliDeger.Split('.');
            byte[] tuz = Convert.FromBase64String(parcalar[0]);
            byte[] beklenen = Convert.FromBase64String(parcalar[1]);

            return CryptographicOperations.FixedTimeEquals(HashHesapla(sifre, tuz), beklenen);
        }

        private static byte[] HashHesapla(string sifre, byte[] tuz)
        {
            return Rfc2898DeriveBytes.Pbkdf2(sifre, tuz, Tekrar, HashAlgorithmName.SHA256, HashBoyutu);
        }
    }
}
