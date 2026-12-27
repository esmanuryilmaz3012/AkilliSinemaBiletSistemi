namespace SinemaCekirdek.Istisnalar
{
    // Zaten hesabı olan bir e-postayla yeniden kayıt olunmak istendiğinde fırlatılır.
    public class EpostaKayitliException : Exception
    {
        public EpostaKayitliException(string mesaj)
            : base(mesaj)
        {
        }
    }
}
