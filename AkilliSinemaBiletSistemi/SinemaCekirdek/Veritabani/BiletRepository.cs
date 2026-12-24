using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using SinemaCekirdek.Istisnalar;
using SinemaCekirdek.Modeller;

namespace SinemaCekirdek.Veritabani
{
    public class BiletRepository
    {
        private readonly SinemaVeritabani _veritabani;

        public BiletRepository(SinemaVeritabani veritabani)
        {
            _veritabani = veritabani;
        }

        public void SatinAl(int seansId, List<int> koltukIds,
                            string ad, string soyad, string eposta)
        {
            using var baglanti = _veritabani.BaglantiOlustur();
            baglanti.Open();

            using var islem = baglanti.BeginTransaction();
            try
            {
                int musteriId = MusteriIdAl(baglanti, islem, ad, soyad, eposta);

                foreach (int koltukId in koltukIds)
                {
                    using var komut = new SqlCommand(
                        "INSERT INTO Biletler (SeansId, KoltukId, MusteriId) " +
                        "VALUES (@seans, @koltuk, @musteri)", baglanti, islem);
                    komut.Parameters.AddWithValue("@seans", seansId);
                    komut.Parameters.AddWithValue("@koltuk", koltukId);
                    komut.Parameters.AddWithValue("@musteri", musteriId);
                    komut.ExecuteNonQuery();
                }

                islem.Commit();
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                islem.Rollback();
                throw new KoltukDoluException(
                    "Seçtiğiniz koltuklardan biri az önce satıldı. Lütfen koltukları yeniden seçin.", ex);
            }
            catch
            {
                islem.Rollback();
                throw;
            }
        }

        private static int MusteriIdAl(SqlConnection baglanti, SqlTransaction islem,
                                       string ad, string soyad, string eposta)
        {
            using (var bul = new SqlCommand(
                "SELECT MusteriId FROM Musteriler WHERE Eposta = @eposta", baglanti, islem))
            {
                bul.Parameters.AddWithValue("@eposta", eposta);
                object sonuc = bul.ExecuteScalar();
                if (sonuc != null)
                    return (int)sonuc;
            }

            using var ekle = new SqlCommand(
                "INSERT INTO Musteriler (Ad, Soyad, Eposta) " +
                "OUTPUT INSERTED.MusteriId VALUES (@ad, @soyad, @eposta)", baglanti, islem);
            ekle.Parameters.AddWithValue("@ad", ad);
            ekle.Parameters.AddWithValue("@soyad", soyad);
            ekle.Parameters.AddWithValue("@eposta", eposta);
            return (int)ekle.ExecuteScalar();
        }

        public List<BiletKaydi> BiletleriGetir(string eposta)
        {
            var liste = new List<BiletKaydi>();

            using var baglanti = _veritabani.BaglantiOlustur();
            baglanti.Open();

            using var komut = new SqlCommand(@"
        SELECT b.BiletId, f.Ad, sa.Ad, s.BaslangicZamani,
               k.Satir + CAST(k.Numara AS VARCHAR(3)), s.Fiyat, b.SatisZamani
        FROM Biletler b
        JOIN Musteriler m ON m.MusteriId = b.MusteriId
        JOIN Seanslar s   ON s.SeansId   = b.SeansId
        JOIN Filmler f    ON f.FilmId    = s.FilmId
        JOIN Salonlar sa  ON sa.SalonId  = s.SalonId
        JOIN Koltuklar k  ON k.KoltukId  = b.KoltukId
        WHERE m.Eposta = @eposta
        ORDER BY s.BaslangicZamani, k.Satir, k.Numara", baglanti);
            komut.Parameters.AddWithValue("@eposta", eposta);

            using var okuyucu = komut.ExecuteReader();
            while (okuyucu.Read())
            {
                liste.Add(new BiletKaydi(
                    okuyucu.GetInt32(0),
                    okuyucu.GetString(1),
                    okuyucu.GetString(2),
                    okuyucu.GetDateTime(3),
                    okuyucu.GetString(4),
                    okuyucu.GetDecimal(5),
                    okuyucu.GetDateTime(6)));
            }

            return liste;
        }
    }
}