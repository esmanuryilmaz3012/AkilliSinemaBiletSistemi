namespace SinemaCekirdek.Istisnalar
{
    // Seansı olan bir film silinmek istendiğinde fırlatılır.
    public class FilmSilinemezException : Exception
    {
        public FilmSilinemezException(string mesaj, Exception icHata)
            : base(mesaj, icHata)
        {
        }
    }
}
