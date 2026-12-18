namespace SinemaCekirdek.Odeme
{
    public interface IOdemeServisi
    {
        OdemeSonucu Ode(OdemeBilgisi bilgi, decimal tutar);
        void Iade(string islemNo);
    }
}