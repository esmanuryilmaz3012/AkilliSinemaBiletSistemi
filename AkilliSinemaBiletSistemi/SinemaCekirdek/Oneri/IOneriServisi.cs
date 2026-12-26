using SinemaCekirdek.Modeller;

namespace SinemaCekirdek.Oneri
{
    public interface IOneriServisi
    {
        // Kullanıcının isteğine uyan seansları, verilen listenin içinden seçer.
        Task<List<FilmOnerisi>> OnerAsync(string istek, List<SeansKaydi> seanslar);
    }
}
