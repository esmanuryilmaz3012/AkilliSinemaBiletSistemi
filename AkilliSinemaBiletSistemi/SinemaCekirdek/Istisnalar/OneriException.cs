namespace SinemaCekirdek.Istisnalar
{
    // Yapay zeka servisinden öneri alınamadığında fırlatılır. Mesajı kullanıcıya gösterilebilir.
    public class OneriException : Exception
    {
        public OneriException(string mesaj, Exception? icHata = null)
            : base(mesaj, icHata)
        {
        }
    }
}
