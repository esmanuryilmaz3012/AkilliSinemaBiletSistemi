namespace SinemaCekirdek.Modeller
{
    public class KoltukDurumu
    {
        public KoltukDurumu(int koltukId, string satir, int numara, bool dolu)
        {
            KoltukId = koltukId;
            Satir = satir;
            Numara = numara;
            Dolu = dolu;
        }

        public int KoltukId { get; }
        public string Satir { get; }
        public int Numara { get; }
        public bool Dolu { get; }
    }
}