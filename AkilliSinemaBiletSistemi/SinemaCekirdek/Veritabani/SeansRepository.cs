using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using SinemaCekirdek.Modeller;

namespace SinemaCekirdek.Veritabani
{
    public class SeansRepository
    {
        private readonly SinemaVeritabani _veritabani;

        public SeansRepository(SinemaVeritabani veritabani)
        {
            _veritabani = veritabani;
        }

        public List<KoltukDurumu> SeansKoltuklariniGetir(int seansId)
        {
            var liste = new List<KoltukDurumu>();

            using var baglanti = _veritabani.BaglantiOlustur();
            baglanti.Open();

            using var komut = new SqlCommand(@"
                SELECT k.KoltukId, k.Satir, k.Numara,
                       CASE WHEN b.BiletId IS NULL THEN 0 ELSE 1 END AS Dolu
                FROM Seanslar s
                JOIN Koltuklar k ON k.SalonId = s.SalonId
                LEFT JOIN Biletler b ON b.SeansId = s.SeansId AND b.KoltukId = k.KoltukId
                WHERE s.SeansId = @seansId
                ORDER BY k.Satir, k.Numara", baglanti);

            komut.Parameters.AddWithValue("@seansId", seansId);

            using var okuyucu = komut.ExecuteReader();
            while (okuyucu.Read())
            {
                liste.Add(new KoltukDurumu(
                    okuyucu.GetInt32(0),
                    okuyucu.GetString(1).Trim(),
                    okuyucu.GetInt32(2),
                    okuyucu.GetInt32(3) == 1));
            }

            return liste;
        }
    }
}