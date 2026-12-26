using SinemaCekirdek.Modeller;

namespace SinemaCekirdek.Oneri
{
    public interface IOneriServisi
    {
        // Sohbetin son mesajına cevap verir, önerileri yalnızca verilen seanslardan seçer.
        Task<OneriCevabi> CevaplaAsync(List<SohbetMesaji> gecmis, List<SeansKaydi> seanslar);
    }
}
