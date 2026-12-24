using System;

namespace SinemaCekirdek.Modeller
{
    public class SeansKaydi
    {
        public SeansKaydi(int seansId, string filmAd, string tur, string salonAd,
                          DateTime baslangicZamani, decimal fiyat, int bosKoltuk, string posterUrl)
        {
            SeansId = seansId;
            FilmAd = filmAd;
            Tur = tur;
            SalonAd = salonAd;
            BaslangicZamani = baslangicZamani;
            Fiyat = fiyat;
            BosKoltuk = bosKoltuk;
            PosterUrl = posterUrl;
        }

        public int SeansId { get; }
        public string FilmAd { get; }
        public string Tur { get; }
        public string SalonAd { get; }
        public DateTime BaslangicZamani { get; }
        public decimal Fiyat { get; }
        public int BosKoltuk { get; }
        public string PosterUrl { get; }
    }
}