using System.Net.Mail;

namespace SinemaCekirdek.Modeller
{
    // Giriş yapan kişi. Şifre bu sınıfta tutulmaz.
    public class Kullanici
    {
        public Kullanici(int musteriId, string ad, string soyad, string eposta, bool yoneticiMi)
        {
            Ad = Kontrol(ad, "Ad", 50);
            Soyad = Kontrol(soyad, "Soyad", 50);
            Eposta = Kontrol(eposta, "E-posta", 150);

            if (!MailAddress.TryCreate(Eposta, out var adres) || adres.Address != Eposta || !adres.Host.Contains('.'))
                throw new ArgumentException("Geçerli bir e-posta adresi girin.");

            MusteriId = musteriId;
            YoneticiMi = yoneticiMi;
        }

        public int MusteriId { get; }
        public string Ad { get; }
        public string Soyad { get; }
        public string Eposta { get; }
        public bool YoneticiMi { get; }

        public string AdSoyad => Ad + " " + Soyad;

        private static string Kontrol(string deger, string alan, int enFazla)
        {
            deger = (deger ?? string.Empty).Trim();

            if (deger.Length == 0)
                throw new ArgumentException(alan + " boş bırakılamaz.");
            if (deger.Length > enFazla)
                throw new ArgumentException($"{alan} en fazla {enFazla} karakter olabilir.");

            return deger;
        }
    }
}
