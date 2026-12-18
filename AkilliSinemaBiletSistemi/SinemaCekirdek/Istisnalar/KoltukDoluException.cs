using System;

namespace SinemaCekirdek.Istisnalar
{
    public class KoltukDoluException : Exception
    {
        public KoltukDoluException(string mesaj, Exception icHata)
            : base(mesaj, icHata)
        {
        }
    }
}