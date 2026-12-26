using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using SinemaCekirdek.Istisnalar;
using SinemaCekirdek.Modeller;

namespace SinemaCekirdek.Veritabani
{
    public class FilmRepository
    {
        private const int YabanciAnahtarHatasi = 547;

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
                "SELECT FilmId, Ad, Tur, SureDakika, PosterUrl FROM Filmler ORDER BY Ad", baglanti);
            using var okuyucu = komut.ExecuteReader();

            while (okuyucu.Read())
            {
                liste.Add(new Film
                {
                    FilmId = okuyucu.GetInt32(0),
                    Ad = okuyucu.GetString(1),
                    Tur = okuyucu.GetString(2),
                    SureDakika = okuyucu.GetInt32(3),
                    PosterUrl = okuyucu.IsDBNull(4) ? null : okuyucu.GetString(4)
                });
            }

            return liste;
        }

        // Filmi ekler ve veritabanının verdiği FilmId değerini filme yazar.
        public void Ekle(Film film)
        {
            using var baglanti = _veritabani.BaglantiOlustur();
            baglanti.Open();

            using var komut = new SqlCommand(
                "INSERT INTO Filmler (Ad, Tur, SureDakika, PosterUrl) " +
                "OUTPUT INSERTED.FilmId VALUES (@ad, @tur, @sure, @poster)", baglanti);
            FilmParametreleriniEkle(komut, film);

            film.FilmId = (int)komut.ExecuteScalar();
        }

        public void Guncelle(Film film)
        {
            using var baglanti = _veritabani.BaglantiOlustur();
            baglanti.Open();

            using var komut = new SqlCommand(
                "UPDATE Filmler SET Ad = @ad, Tur = @tur, SureDakika = @sure, PosterUrl = @poster " +
                "WHERE FilmId = @id", baglanti);
            FilmParametreleriniEkle(komut, film);
            komut.Parameters.AddWithValue("@id", film.FilmId);

            if (komut.ExecuteNonQuery() == 0)
                throw new InvalidOperationException("Film bulunamadı, silinmiş olabilir.");
        }

        public void Sil(int filmId)
        {
            using var baglanti = _veritabani.BaglantiOlustur();
            baglanti.Open();

            using var komut = new SqlCommand("DELETE FROM Filmler WHERE FilmId = @id", baglanti);
            komut.Parameters.AddWithValue("@id", filmId);

            try
            {
                komut.ExecuteNonQuery();
            }
            catch (SqlException ex) when (ex.Number == YabanciAnahtarHatasi)
            {
                throw new FilmSilinemezException("Bu filmin seansları olduğu için silinemez.", ex);
            }
        }

        private static void FilmParametreleriniEkle(SqlCommand komut, Film film)
        {
            komut.Parameters.AddWithValue("@ad", film.Ad);
            komut.Parameters.AddWithValue("@tur", film.Tur);
            komut.Parameters.AddWithValue("@sure", film.SureDakika);
            komut.Parameters.AddWithValue("@poster", (object?)film.PosterUrl ?? DBNull.Value);
        }
    }
}
