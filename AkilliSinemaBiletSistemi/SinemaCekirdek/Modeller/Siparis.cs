namespace SinemaCekirdek.Modeller
{
    // Ödeme ekranına giden satın alma bilgisi. Oluştuktan sonra değişmez.
    public class Siparis
    {
        public Siparis(SeansKaydi seans, IEnumerable<int> koltukIds, string ad, string soyad, string eposta)
        {
            Seans = seans ?? throw new ArgumentNullException(nameof(seans));
            KoltukIds = koltukIds.ToList();

            if (KoltukIds.Count == 0)
                throw new ArgumentException("En az bir koltuk seçmelisiniz.");

            Ad = ad.Trim();
            Soyad = soyad.Trim();
            Eposta = eposta.Trim();
        }

        public SeansKaydi Seans { get; }
        public List<int> KoltukIds { get; }
        public string Ad { get; }
        public string Soyad { get; }
        public string Eposta { get; }

        public decimal Toplam => KoltukIds.Count * Seans.Fiyat;
    }
}
