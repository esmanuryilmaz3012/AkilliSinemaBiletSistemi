using System;

namespace SinemaCekirdek.Odeme
{
    public class SimulasyonOdemeServisi : IOdemeServisi
    {
        public OdemeSonucu Ode(OdemeBilgisi bilgi, decimal tutar)
        {
            if (tutar <= 0)
                return new OdemeSonucu(false, string.Empty, "Tutar sıfırdan büyük olmalı.");

            // Test senaryosu: son dört hanesi 0002 olan kart her zaman reddedilir.
            if (bilgi.SonDortHane == "0002")
                return new OdemeSonucu(false, string.Empty, "Kart reddedildi (test senaryosu).");

            string islemNo = Guid.NewGuid().ToString("N").Substring(0, 12).ToUpperInvariant();
            return new OdemeSonucu(true, islemNo, "Onaylandı");
        }

        public void Iade(string islemNo)
        {
            // Simülasyonda gerçek bir iade yapılmaz. Gerçek sağlayıcıda burada iade isteği gönderilir.
        }
    }
}