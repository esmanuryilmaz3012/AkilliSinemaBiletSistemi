namespace AkilliSinemaBiletSistemi.Modeller
{
    public class Film
    {
        private string _ad = string.Empty;
        private int _sureDakika;

        public int FilmId { get; set; }

        public string Ad
        {
            get => _ad;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Film adı boş olamaz.");
                _ad = value.Trim();
            }
        }

        public string Tur { get; set; } = string.Empty;

        public int SureDakika
        {
            get => _sureDakika;
            set
            {
                if (value <= 0)
                    throw new ArgumentOutOfRangeException(nameof(value), "Süre 0'dan büyük olmalı.");
                _sureDakika = value;
            }
        }
    }
}