using System.Globalization;
using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using SinemaCekirdek.Istisnalar;
using SinemaCekirdek.Modeller;

namespace SinemaCekirdek.Oneri
{
    // Google Gemini API'sine HttpClient ile bağlanan öneri servisi.
    public class GeminiOneriServisi : IOneriServisi
    {
        private const string Adres = "https://generativelanguage.googleapis.com/v1beta/interactions";
        private const int EnFazlaOneri = 3;
        private const int EnFazlaGecmis = 10;

        // İlk model yoğunsa veya sınıra takılırsa sıradaki denenir.
        private static readonly string[] Modeller = { "gemini-3.5-flash-lite", "gemini-3.1-flash-lite" };

        private const string Talimat =
            "Sen bir sinemanın sevimli ve yardımsever film asistanısın. Kullanıcıya sen diye hitap et, Türkçe, samimi ve kısa " +
            "konuş (en fazla 2-3 cümle, emoji ve biçimlendirme işareti kullanma). Uygun film sorulursa yalnızca " +
            "verilen listeden en fazla 3 seans öner, en uygun olanı ilk sıraya koy, aynı filmi iki kez önerme. " +
            "Kullanıcı gün, saat veya fiyat belirtirse ona uy. Tam uyan seans yoksa en yakın alternatifi öner ve " +
            "farkı açıkça söyle. Her önerinin nedenini tek cümleyle yaz. Mesajda seans numarası söyleme, seans " +
            "bilgileri zaten ayrıca gösteriliyor. Filmlerin konusunu bilmiyorsun, uydurma; yalnızca film adı, tür, " +
            "saat ve fiyata dayan. İstek belirsizse kısa bir soru sor. Selamlaşma gibi öneri gerektirmeyen " +
            "mesajlarda oneriler listesini boş bırak. Sinema dışındaki konularda yardım etme, kibarca filmlere dön.";

        private static readonly HttpClient Http = new HttpClient { Timeout = TimeSpan.FromSeconds(25) };
        private static readonly CultureInfo Turkce = new CultureInfo("tr-TR");

        private readonly string _apiAnahtari;

        public GeminiOneriServisi(string apiAnahtari)
        {
            _apiAnahtari = apiAnahtari;
        }

        public async Task<OneriCevabi> CevaplaAsync(List<SohbetMesaji> gecmis, List<SeansKaydi> seanslar)
        {
            if (string.IsNullOrWhiteSpace(_apiAnahtari))
                throw new OneriException("Gemini API anahtarı bulunamadı. User Secrets içine Gemini:ApiKey eklenmeli.");

            string mesaj = MesajHazirla(gecmis, seanslar);

            for (int i = 0; ; i++)
            {
                try
                {
                    string cevap = await GonderAsync(Modeller[i], mesaj);
                    return CevabiCoz(cevap, seanslar);
                }
                catch (GeciciHata ex)
                {
                    if (i == Modeller.Length - 1)
                        throw new OneriException(ex.Message, ex);
                }
            }
        }

        // API önceki mesajları hatırlamaz, bu yüzden seanslarla birlikte sohbet geçmişi de her seferinde gönderilir.
        private static string MesajHazirla(List<SohbetMesaji> gecmis, List<SeansKaydi> seanslar)
        {
            var metin = new StringBuilder();
            metin.AppendLine("Şu an: " + DateTime.Now.ToString("dd MMMM yyyy dddd HH:mm", Turkce));
            metin.AppendLine("SEANSLAR (no | film | tür | zaman | fiyat):");

            foreach (var s in seanslar)
                metin.AppendLine($"{s.SeansId} | {s.FilmAd} | {s.Tur} | " +
                                 $"{GunBilgisi(s.BaslangicZamani)}{s.BaslangicZamani.ToString("dd MMMM dddd HH:mm", Turkce)} | " +
                                 $"{s.Fiyat:0} TL");

            metin.AppendLine();
            metin.AppendLine("SOHBET (son mesaja cevap ver):");
            foreach (var m in gecmis.TakeLast(EnFazlaGecmis))
                metin.AppendLine((m.Kullanicidan ? "Kullanıcı: " : "Asistan: ") + m.Metin);

            return metin.ToString();
        }

        // Tarih hesabı modele bırakılmaz, yakın günler listede açıkça yazılır.
        private static string GunBilgisi(DateTime zaman)
        {
            if (zaman.Date == DateTime.Today)
                return "BUGÜN ";
            return zaman.Date == DateTime.Today.AddDays(1) ? "YARIN " : string.Empty;
        }

        private async Task<string> GonderAsync(string model, string mesaj)
        {
            using var paket = new HttpRequestMessage(HttpMethod.Post, Adres);
            paket.Headers.Add("x-goog-api-key", _apiAnahtari);
            paket.Headers.Add("Api-Revision", "2026-05-20");
            paket.Content = JsonContent.Create(new
            {
                model,
                store = false,
                system_instruction = Talimat,
                input = mesaj,
                generation_config = new { thinking_level = "low" },
                response_format = new { type = "text", mime_type = "application/json", schema = CevapSemasi() }
            });

            try
            {
                using var yanit = await Http.SendAsync(paket);

                if (yanit.StatusCode == HttpStatusCode.TooManyRequests)
                    throw new GeciciHata("Ücretsiz kullanım sınırına ulaşıldı. Biraz sonra tekrar deneyin.");
                if ((int)yanit.StatusCode >= 500)
                    throw new GeciciHata("Yapay zeka servisi şu anda yoğun. Biraz sonra tekrar deneyin.");
                if (!yanit.IsSuccessStatusCode)
                    throw new OneriException($"Yapay zeka servisi isteği kabul etmedi (kod {(int)yanit.StatusCode}). " +
                                             "API anahtarını kontrol edin.");

                return await yanit.Content.ReadAsStringAsync();
            }
            catch (TaskCanceledException ex)
            {
                throw new GeciciHata("Yapay zeka servisi zamanında cevap vermedi. Tekrar deneyin.", ex);
            }
            catch (HttpRequestException ex)
            {
                throw new OneriException("Yapay zeka servisine ulaşılamadı. İnternet bağlantınızı kontrol edin.", ex);
            }
        }

        // Modelden { "mesaj": "...", "oneriler": [ { "seansId": 1, "neden": "..." } ] } biçiminde cevap istenir.
        private static object CevapSemasi()
        {
            return new
            {
                type = "object",
                properties = new
                {
                    mesaj = new { type = "string" },
                    oneriler = new
                    {
                        type = "array",
                        items = new
                        {
                            type = "object",
                            properties = new
                            {
                                seansId = new { type = "integer" },
                                neden = new { type = "string" }
                            },
                            required = new[] { "seansId", "neden" }
                        }
                    }
                },
                required = new[] { "mesaj", "oneriler" }
            };
        }

        private static OneriCevabi CevabiCoz(string cevap, List<SeansKaydi> seanslar)
        {
            try
            {
                using var belge = JsonDocument.Parse(cevap);
                string metin = belge.RootElement.GetProperty("steps").EnumerateArray()
                    .Last(adim => adim.GetProperty("type").GetString() == "model_output")
                    .GetProperty("content")[0].GetProperty("text").GetString() ?? string.Empty;

                using var sonuc = JsonDocument.Parse(metin);
                var oneriler = new List<FilmOnerisi>();

                foreach (var oge in sonuc.RootElement.GetProperty("oneriler").EnumerateArray())
                {
                    int seansId = oge.GetProperty("seansId").GetInt32();
                    var seans = seanslar.FirstOrDefault(s => s.SeansId == seansId);

                    // Model listede olmayan bir seans uydurursa gösterilmez.
                    if (seans == null || oneriler.Any(o => o.Seans.FilmAd == seans.FilmAd))
                        continue;

                    oneriler.Add(new FilmOnerisi(seans, oge.GetProperty("neden").GetString() ?? string.Empty));
                }

                string mesaj = sonuc.RootElement.GetProperty("mesaj").GetString() ?? string.Empty;
                return new OneriCevabi(mesaj, oneriler.Take(EnFazlaOneri).ToList());
            }
            catch (Exception ex) when (ex is JsonException or InvalidOperationException or
                                       KeyNotFoundException or FormatException or IndexOutOfRangeException)
            {
                throw new OneriException("Yapay zekanın cevabı anlaşılamadı. Tekrar deneyin.", ex);
            }
        }

        // Yedek modelle tekrar denemeye değer hatalar.
        private class GeciciHata : Exception
        {
            public GeciciHata(string mesaj, Exception? icHata = null) : base(mesaj, icHata)
            {
            }
        }
    }
}
