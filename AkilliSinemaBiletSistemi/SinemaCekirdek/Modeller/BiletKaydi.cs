using System;

namespace SinemaCekirdek.Modeller
{
    public class BiletKaydi
    {
        public BiletKaydi(int biletId, string filmAd, string salonAd, DateTime baslangicZamani,
                          string koltuk, decimal fiyat, DateTime satisZamani)
        {
            BiletId = biletId;
            FilmAd = filmAd;
            SalonAd = salonAd;
            BaslangicZamani = baslangicZamani;
            Koltuk = koltuk;
            Fiyat = fiyat;
            SatisZamani = satisZamani;
        }

        public int BiletId { get; }
        public string FilmAd { get; }
        public string SalonAd { get; }
        public DateTime BaslangicZamani { get; }
        public string Koltuk { get; }
        public decimal Fiyat { get; }
        public DateTime SatisZamani { get; }
    }
}