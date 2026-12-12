using System.Text;
using System.Text.Json;
using Translator.Models;

namespace Translator.Services
{
    /// <summary>
    /// Çeviri geçmişini bellekte tutar, kalıcı olarak saklar ve dışa aktarır.
    /// Geçmiş, kullanıcının AppData klasöründeki bir JSON dosyasında saklanır.
    /// </summary>
    public class GecmisServisi
    {
        private const int MaksimumKayit = 100;

        private readonly List<CeviriKaydi> kayitlar = new();
        private readonly string dosyaYolu;

        private static readonly JsonSerializerOptions jsonAyarlari = new()
        {
            WriteIndented = true,
            Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        public GecmisServisi()
        {
            string klasor = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "YMH219-Translator");
            Directory.CreateDirectory(klasor);
            dosyaYolu = Path.Combine(klasor, "ceviri_gecmisi.json");
        }

        /// <summary>En yeni kayıt en başta olacak şekilde geçmiş.</summary>
        public IReadOnlyList<CeviriKaydi> Kayitlar => kayitlar;

        public void Ekle(CeviriKaydi kayit)
        {
            kayitlar.Insert(0, kayit);
            if (kayitlar.Count > MaksimumKayit)
                kayitlar.RemoveAt(kayitlar.Count - 1);
        }

        public void Temizle() => kayitlar.Clear();

        /// <summary>Uygulama açılırken önceki geçmişi yükler. Dosya bozuksa boş geçmişle devam eder.</summary>
        public async Task YukleAsync()
        {
            if (!File.Exists(dosyaYolu)) return;
            try
            {
                await using FileStream akis = File.OpenRead(dosyaYolu);
                var okunan = await JsonSerializer.DeserializeAsync<List<CeviriKaydi>>(akis, jsonAyarlari);
                kayitlar.Clear();
                if (okunan != null) kayitlar.AddRange(okunan.Take(MaksimumKayit));
            }
            catch (Exception ex) when (ex is JsonException || ex is IOException || ex is UnauthorizedAccessException)
            {
                kayitlar.Clear();
            }
        }

        /// <summary>Geçmişi AppData'daki JSON dosyasına yazar.</summary>
        public void Sakla()
        {
            File.WriteAllText(dosyaYolu, JsonSerializer.Serialize(kayitlar, jsonAyarlari), Encoding.UTF8);
        }

        /// <summary>Geçmişi kullanıcının seçtiği dosyaya (.txt veya .json) kaydeder.</summary>
        public async Task DisaAktarAsync(string yol)
        {
            if (Path.GetExtension(yol).Equals(".json", StringComparison.OrdinalIgnoreCase))
            {
                await using FileStream akis = File.Create(yol);
                await JsonSerializer.SerializeAsync(akis, kayitlar, jsonAyarlari);
                return;
            }

            var sb = new StringBuilder();
            sb.AppendLine("YMH219 Çeviri Geçmişi");
            sb.AppendLine(new string('=', 40));
            foreach (CeviriKaydi k in kayitlar)
            {
                sb.AppendLine($"{k.Tarih:dd.MM.yyyy HH:mm}  {k.KaynakDil} → {k.HedefDil}");
                sb.AppendLine("Metin : " + k.KaynakMetin);
                sb.AppendLine("Çeviri: " + k.CevrilmisMetin);
                sb.AppendLine(new string('-', 40));
            }
            await File.WriteAllTextAsync(yol, sb.ToString(), Encoding.UTF8);
        }
    }
}
