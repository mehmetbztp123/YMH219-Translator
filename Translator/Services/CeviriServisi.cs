using System.Net;
using System.Text;
using System.Text.Json;

namespace Translator.Services
{
    /// <summary>
    /// MyMemory çeviri API'sine (https://mymemory.translated.net) bağlanan servis.
    /// API anahtarı gerektirmez. Tüm HTTP ve JSON işleri bu sınıfta kapsüllenmiştir;
    /// form yalnızca CevirAsync metodunu çağırır.
    /// </summary>
    public class CeviriServisi : ICeviriServisi
    {
        private const string TemelAdres = "https://api.mymemory.translated.net/get";

        // MyMemory ücretsiz kullanımda bir istekte en fazla 500 bayt metin kabul eder.
        public const int MaksimumBayt = 500;

        // HttpClient her istekte yeniden oluşturulmaz; tek örnek paylaşılır.
        private static readonly HttpClient istemci = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(15)
        };

        public async Task<string> CevirAsync(string metin, string kaynakDilKodu, string hedefDilKodu,
                                             CancellationToken iptal = default)
        {
            // 1) Girdi kontrolleri
            if (string.IsNullOrWhiteSpace(metin))
                throw new CeviriHatasi("Lütfen çevrilecek bir metin girin.");

            if (kaynakDilKodu == hedefDilKodu)
                throw new CeviriHatasi("Kaynak ve hedef dil aynı olamaz.");

            metin = metin.Trim();
            if (Encoding.UTF8.GetByteCount(metin) > MaksimumBayt)
                throw new CeviriHatasi($"Metin çok uzun. Ücretsiz servis tek seferde en fazla {MaksimumBayt} bayt (yaklaşık 250-500 karakter) çevirebilir.");

            // 2) İstek adresini oluştur
            string adres = $"{TemelAdres}?q={Uri.EscapeDataString(metin)}&langpair={kaynakDilKodu}|{hedefDilKodu}";

            // 3) Asenkron istek gönder (arayüz donmaz)
            string json;
            try
            {
                using HttpResponseMessage cevap = await istemci.GetAsync(adres, iptal);

                if (cevap.StatusCode == HttpStatusCode.TooManyRequests)
                    throw new CeviriHatasi("Günlük ücretsiz çeviri kotası doldu. Lütfen daha sonra tekrar deneyin.");

                if (!cevap.IsSuccessStatusCode)
                    throw new CeviriHatasi($"Çeviri servisi hata döndürdü (HTTP {(int)cevap.StatusCode}).");

                json = await cevap.Content.ReadAsStringAsync(iptal);
            }
            catch (HttpRequestException ex)
            {
                throw new CeviriHatasi("Çeviri servisine bağlanılamadı. İnternet bağlantınızı kontrol edin.", ex);
            }
            catch (TaskCanceledException ex) when (!iptal.IsCancellationRequested)
            {
                throw new CeviriHatasi("Servis zamanında cevap vermedi (zaman aşımı). Lütfen tekrar deneyin.", ex);
            }

            // 4) JSON cevabını çözümle
            return CevabiCozumle(json);
        }

        /// <summary>
        /// Örnek cevap:
        /// { "responseData": { "translatedText": "Hello world", "match": 1 },
        ///   "quotaFinished": false, "responseDetails": "", "responseStatus": 200 }
        /// </summary>
        private static string CevabiCozumle(string json)
        {
            try
            {
                using JsonDocument belge = JsonDocument.Parse(json);
                JsonElement kok = belge.RootElement;

                // responseStatus bazen sayı (200), bazen metin ("403") olarak gelir.
                int durum = 200;
                if (kok.TryGetProperty("responseStatus", out JsonElement durumOgesi))
                {
                    if (durumOgesi.ValueKind == JsonValueKind.Number)
                        durum = durumOgesi.GetInt32();
                    else if (durumOgesi.ValueKind == JsonValueKind.String)
                        int.TryParse(durumOgesi.GetString(), out durum);
                }

                if (kok.TryGetProperty("quotaFinished", out JsonElement kota)
                    && kota.ValueKind == JsonValueKind.True)
                    throw new CeviriHatasi("Günlük ücretsiz çeviri kotası doldu. Lütfen daha sonra tekrar deneyin.");

                if (durum != 200)
                {
                    string ayrinti = kok.TryGetProperty("responseDetails", out JsonElement d)
                                     && d.ValueKind == JsonValueKind.String ? d.GetString() ?? "" : "";
                    throw new CeviriHatasi($"Servis çeviriyi yapamadı ({durum}). {ayrinti}".Trim());
                }

                string? ceviri = kok.GetProperty("responseData").GetProperty("translatedText").GetString();
                if (string.IsNullOrWhiteSpace(ceviri))
                    throw new CeviriHatasi("Servis boş bir çeviri döndürdü.");

                // Servis bazen &#39; gibi HTML karakter kodları döndürür.
                return WebUtility.HtmlDecode(ceviri);
            }
            catch (Exception ex) when (ex is JsonException || ex is KeyNotFoundException || ex is InvalidOperationException)
            {
                throw new CeviriHatasi("Servisten beklenmeyen biçimde bir cevap geldi.", ex);
            }
        }
    }
}
