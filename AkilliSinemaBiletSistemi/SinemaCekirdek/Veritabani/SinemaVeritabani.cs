using System;
using Microsoft.Data.SqlClient;

namespace SinemaCekirdek.Veritabani
{
    public class SinemaVeritabani
    {
        private readonly string _baglantiDizesi;

        public SinemaVeritabani(string baglantiDizesi)
        {
            if (string.IsNullOrWhiteSpace(baglantiDizesi))
                throw new ArgumentException("Bağlantı dizesi boş olamaz.");

            _baglantiDizesi = baglantiDizesi;
        }

        public SqlConnection BaglantiOlustur() => new SqlConnection(_baglantiDizesi);
    }
}