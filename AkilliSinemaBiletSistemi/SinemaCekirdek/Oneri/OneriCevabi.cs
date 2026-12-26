namespace SinemaCekirdek.Oneri
{
    // Asistanın cevabı: konuşma metni ve varsa önerdiği seanslar.
    public class OneriCevabi
    {
        public OneriCevabi(string mesaj, List<FilmOnerisi> oneriler)
        {
            Mesaj = mesaj;
            Oneriler = oneriler;
        }

        public string Mesaj { get; }
        public List<FilmOnerisi> Oneriler { get; }
    }
}
