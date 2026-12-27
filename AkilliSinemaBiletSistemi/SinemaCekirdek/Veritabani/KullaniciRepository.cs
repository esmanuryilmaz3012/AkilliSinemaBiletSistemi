using Microsoft.Data.SqlClient;
using SinemaCekirdek.Guvenlik;
using SinemaCekirdek.Istisnalar;
using SinemaCekirdek.Modeller;

namespace SinemaCekirdek.Veritabani
{
    public class KullaniciRepository
    {
        private readonly SinemaVeritabani _veritabani;

        public KullaniciRepository(SinemaVeritabani veritabani)
        {
            _veritabani = veritabani;
        }

        // E-posta veya şifre yanlışsa null döner.
        public Kullanici? GirisYap(string eposta, string sifre)
        {
            using var baglanti = _veritabani.BaglantiOlustur();
            baglanti.Open();

            using var komut = new SqlCommand(
                "SELECT MusteriId, Ad, Soyad, Eposta, YoneticiMi, SifreHash FROM Musteriler " +
                "WHERE Eposta = @eposta AND SifreHash IS NOT NULL", baglanti);
            komut.Parameters.AddWithValue("@eposta", eposta.Trim());

            using var okuyucu = komut.ExecuteReader();
            if (!okuyucu.Read() || !SifreKoruyucu.Dogrula(sifre, okuyucu.GetString(5)))
                return null;

            return new Kullanici(okuyucu.GetInt32(0), okuyucu.GetString(1), okuyucu.GetString(2),
                                 okuyucu.GetString(3), okuyucu.GetBoolean(4));
        }

        public Kullanici KayitOl(string ad, string soyad, string eposta, string sifre)
        {
            var yeni = new Kullanici(0, ad, soyad, eposta, false);
            string hash = SifreKoruyucu.Hashle(sifre);

            using var baglanti = _veritabani.BaglantiOlustur();
            baglanti.Open();

            // Giriş sistemi gelmeden önce bilet almış müşterinin şifresi yoktur, kayıt olunca eski biletleri korunur.
            using var guncelle = new SqlCommand(
                "UPDATE Musteriler SET Ad = @ad, Soyad = @soyad, SifreHash = @hash " +
                "OUTPUT INSERTED.MusteriId WHERE Eposta = @eposta AND SifreHash IS NULL", baglanti);
            ParametreleriEkle(guncelle, yeni, hash);

            object? id = guncelle.ExecuteScalar();
            if (id == null)
            {
                using var ekle = new SqlCommand(
                    "INSERT INTO Musteriler (Ad, Soyad, Eposta, SifreHash) " +
                    "OUTPUT INSERTED.MusteriId VALUES (@ad, @soyad, @eposta, @hash)", baglanti);
                ParametreleriEkle(ekle, yeni, hash);

                try
                {
                    id = ekle.ExecuteScalar();
                }
                catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
                {
                    throw new EpostaKayitliException("Bu e-posta ile zaten bir hesap var. Giriş yapmayı deneyin.");
                }
            }

            return new Kullanici((int)id!, yeni.Ad, yeni.Soyad, yeni.Eposta, false);
        }

        private static void ParametreleriEkle(SqlCommand komut, Kullanici kullanici, string hash)
        {
            komut.Parameters.AddWithValue("@ad", kullanici.Ad);
            komut.Parameters.AddWithValue("@soyad", kullanici.Soyad);
            komut.Parameters.AddWithValue("@eposta", kullanici.Eposta);
            komut.Parameters.AddWithValue("@hash", hash);
        }
    }
}
