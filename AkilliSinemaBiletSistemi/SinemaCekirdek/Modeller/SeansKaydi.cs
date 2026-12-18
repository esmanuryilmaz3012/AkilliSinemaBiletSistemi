using System;

namespace SinemaCekirdek.Modeller
{
    public class SeansKaydi
    {
        public SeansKaydi(int seansId, string filmAd, string tur, string salonAd,
                          DateTime baslangicZamani, decimal fiyat)
        {
            SeansId = seansId;
            FilmAd = filmAd;
            Tur = tur;
            SalonAd = salonAd;
            BaslangicZamani = baslangicZamani;
            Fiyat = fiyat;
        }

        public int SeansId { get; }
        public string FilmAd { get; }
        public string Tur { get; }
        public string SalonAd { get; }
        public DateTime BaslangicZamani { get; }
        public decimal Fiyat { get; }
    }
}