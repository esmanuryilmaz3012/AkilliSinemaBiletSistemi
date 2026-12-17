using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using SinemaCekirdek.Modeller;

namespace SinemaCekirdek.Veritabani
{
    public class FilmRepository
    {
        private readonly SinemaVeritabani _veritabani;

        public FilmRepository(SinemaVeritabani veritabani)
        {
            _veritabani = veritabani;
        }

        public List<Film> Listele()
        {
            var liste = new List<Film>();

            using var baglanti = _veritabani.BaglantiOlustur();
            baglanti.Open();

            using var komut = new SqlCommand(
                "SELECT FilmId, Ad, Tur, SureDakika FROM Filmler ORDER BY Ad", baglanti);
            using var okuyucu = komut.ExecuteReader();

            while (okuyucu.Read())
            {
                liste.Add(new Film
                {
                    FilmId = okuyucu.GetInt32(0),
                    Ad = okuyucu.GetString(1),
                    Tur = okuyucu.GetString(2),
                    SureDakika = okuyucu.GetInt32(3)
                });
            }

            return liste;
        }

        public void Ekle(Film film)
        {
            using var baglanti = _veritabani.BaglantiOlustur();
            baglanti.Open();

            using var komut = new SqlCommand(
                "INSERT INTO Filmler (Ad, Tur, SureDakika) VALUES (@ad, @tur, @sure)", baglanti);
            komut.Parameters.AddWithValue("@ad", film.Ad);
            komut.Parameters.AddWithValue("@tur", film.Tur);
            komut.Parameters.AddWithValue("@sure", film.SureDakika);

            komut.ExecuteNonQuery();
        }
    }
}
