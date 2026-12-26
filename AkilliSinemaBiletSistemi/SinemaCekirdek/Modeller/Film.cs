namespace SinemaCekirdek.Modeller
{
    public class Film
    {
        private string _ad = string.Empty;
        private string _tur = string.Empty;
        private int _sureDakika;
        private string? _posterUrl;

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

        public string Tur
        {
            get => _tur;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Film türü boş olamaz.");
                _tur = value.Trim();
            }
        }

        public int SureDakika
        {
            get => _sureDakika;
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Süre 0'dan büyük olmalı.");
                _sureDakika = value;
            }
        }

        // Afiş zorunlu değildir. Girilirse http veya https adresi olmalıdır.
        public string? PosterUrl
        {
            get => _posterUrl;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    _posterUrl = null;
                    return;
                }

                if (!Uri.TryCreate(value.Trim(), UriKind.Absolute, out var adres) ||
                    (adres.Scheme != Uri.UriSchemeHttp && adres.Scheme != Uri.UriSchemeHttps))
                    throw new ArgumentException("Afiş adresi http:// veya https:// ile başlamalı.");

                _posterUrl = value.Trim();
            }
        }
    }
}
