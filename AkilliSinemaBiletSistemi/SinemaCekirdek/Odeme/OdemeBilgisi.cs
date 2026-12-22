using System;
using System.Linq;
using System.Text;

namespace SinemaCekirdek.Odeme
{
    public class OdemeBilgisi
    {
        private readonly string _kartNo;

        public OdemeBilgisi(string kartSahibi, string kartNo, string sonKullanma, string cvv)
        {
            if (string.IsNullOrWhiteSpace(kartSahibi))
                throw new ArgumentException("Kart sahibinin adı boş olamaz.");

            _kartNo = new string((kartNo ?? string.Empty).Where(char.IsDigit).ToArray());
            if (!LuhnGecerliMi(_kartNo))
                throw new ArgumentException("Kart numarası geçersiz.");

            var parcalar = (sonKullanma ?? string.Empty).Trim().Split(new[] { '/', '.', '-' });
            if (parcalar.Length != 2 ||
                !int.TryParse(parcalar[0], out int ay) ||
                !int.TryParse(parcalar[1], out int yy) ||
                ay < 1 || ay > 12 || yy < 0 || yy > 99)
                throw new ArgumentException("Son kullanma tarihi AA/YY biçiminde olmalı.");

            var bitis = new DateTime(2000 + yy, ay, 1).AddMonths(1);
            if (bitis <= DateTime.Today)
                throw new ArgumentException("Kartın son kullanma tarihi geçmiş.");

            if (cvv == null || (cvv.Length != 3 && cvv.Length != 4) || !cvv.All(char.IsDigit))
                throw new ArgumentException("CVV 3 veya 4 haneli olmalı.");

            KartSahibi = kartSahibi.Trim();
        }

        public string KartSahibi { get; }

        // Tam kart numarası dışarı açılmaz. Yalnızca maskeli hali kullanılır.
        public string SonDortHane => _kartNo.Substring(_kartNo.Length - 4);
        public string MaskeliNo => "**** **** **** " + SonDortHane;

        public static bool LuhnGecerliMi(string no)
        {
            if (no.Length < 13 || no.Length > 19)
                return false;

            int toplam = 0;
            bool ikinci = false;

            for (int i = no.Length - 1; i >= 0; i--)
            {
                int rakam = no[i] - '0';
                if (ikinci)
                {
                    rakam *= 2;
                    if (rakam > 9)
                        rakam -= 9;
                }
                toplam += rakam;
                ikinci = !ikinci;
            }

            return toplam % 10 == 0;
        }

        public static string TestKartNumarasiUret()
        {
            var rnd = new Random();
            var sb = new StringBuilder("4");
            for (int i = 0; i < 14; i++)
                sb.Append(rnd.Next(10));

            for (int kontrol = 0; kontrol <= 9; kontrol++)
            {
                string aday = sb.ToString() + kontrol;
                if (LuhnGecerliMi(aday))
                    return aday;
            }

            throw new InvalidOperationException("Test kart numarası üretilemedi.");
        }
    }
}