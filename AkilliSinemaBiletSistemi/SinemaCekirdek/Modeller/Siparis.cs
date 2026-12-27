namespace SinemaCekirdek.Modeller
{
    // Ödeme ekranına giden satın alma bilgisi. Oluştuktan sonra değişmez.
    public class Siparis
    {
        public Siparis(SeansKaydi seans, IEnumerable<int> koltukIds, Kullanici alici)
        {
            Seans = seans ?? throw new ArgumentNullException(nameof(seans));
            KoltukIds = koltukIds.ToList();

            if (KoltukIds.Count == 0)
                throw new ArgumentException("En az bir koltuk seçmelisiniz.");

            Alici = alici ?? throw new ArgumentNullException(nameof(alici));
        }

        public SeansKaydi Seans { get; }
        public List<int> KoltukIds { get; }
        public Kullanici Alici { get; }

        public decimal Toplam => KoltukIds.Count * Seans.Fiyat;
    }
}
