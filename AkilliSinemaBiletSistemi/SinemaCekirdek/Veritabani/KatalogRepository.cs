using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using SinemaCekirdek.Modeller;

namespace SinemaCekirdek.Veritabani
{
    public class KatalogRepository
    {
        private readonly SinemaVeritabani _veritabani;

        public KatalogRepository(SinemaVeritabani veritabani)
        {
            _veritabani = veritabani;
        }

        public List<Sehir> SehirleriGetir()
        {
            var liste = new List<Sehir>();

            using var baglanti = _veritabani.BaglantiOlustur();
            baglanti.Open();

            using var komut = new SqlCommand("SELECT SehirId, Ad FROM Sehirler ORDER BY Ad", baglanti);
            using var okuyucu = komut.ExecuteReader();

            while (okuyucu.Read())
                liste.Add(new Sehir(okuyucu.GetInt32(0), okuyucu.GetString(1)));

            return liste;
        }

        public List<Sinema> SinemalariGetir(int sehirId)
        {
            var liste = new List<Sinema>();

            using var baglanti = _veritabani.BaglantiOlustur();
            baglanti.Open();

            using var komut = new SqlCommand(
                "SELECT SinemaId, Ad FROM Sinemalar WHERE SehirId = @sehirId ORDER BY Ad", baglanti);
            komut.Parameters.AddWithValue("@sehirId", sehirId);

            using var okuyucu = komut.ExecuteReader();
            while (okuyucu.Read())
                liste.Add(new Sinema(okuyucu.GetInt32(0), okuyucu.GetString(1)));

            return liste;
        }

        public List<SeansKaydi> YaklasanSeanslariGetir(int sinemaId)
        {
            var liste = new List<SeansKaydi>();

            using var baglanti = _veritabani.BaglantiOlustur();
            baglanti.Open();

            using var komut = new SqlCommand(@"
        SELECT s.SeansId, f.Ad, f.Tur, sa.Ad, s.BaslangicZamani, s.Fiyat,
               (SELECT COUNT(*) FROM Koltuklar k WHERE k.SalonId = s.SalonId)
             - (SELECT COUNT(*) FROM Biletler b WHERE b.SeansId = s.SeansId) AS BosKoltuk,
               f.PosterUrl
        FROM Seanslar s
        JOIN Filmler f   ON f.FilmId   = s.FilmId
        JOIN Salonlar sa ON sa.SalonId = s.SalonId
        WHERE sa.SinemaId = @sinemaId
          AND s.BaslangicZamani >= GETDATE()
        ORDER BY s.BaslangicZamani, f.Ad", baglanti);
            komut.Parameters.AddWithValue("@sinemaId", sinemaId);

            using var okuyucu = komut.ExecuteReader();
            while (okuyucu.Read())
            {
                liste.Add(new SeansKaydi(
                    okuyucu.GetInt32(0),
                    okuyucu.GetString(1),
                    okuyucu.GetString(2),
                    okuyucu.GetString(3),
                    okuyucu.GetDateTime(4),
                    okuyucu.GetDecimal(5),
                    okuyucu.GetInt32(6),
                    okuyucu.IsDBNull(7) ? null : okuyucu.GetString(7)));
            }

            return liste;
        }
    }
}