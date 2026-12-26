using SinemaCekirdek.Modeller;

namespace SinemaCekirdek.Oneri
{
    public class FilmOnerisi
    {
        public FilmOnerisi(SeansKaydi seans, string neden)
        {
            Seans = seans;
            Neden = neden;
        }

        public SeansKaydi Seans { get; }
        public string Neden { get; }
    }
}
