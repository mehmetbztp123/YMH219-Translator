namespace Translator.Models
{
    /// <summary>
    /// Yapılmış tek bir çeviriyi tutar (geçmiş listesi ve dosyaya kayıt için).
    /// </summary>
    public class CeviriKaydi
    {
        public DateTime Tarih { get; set; }
        public string KaynakDil { get; set; } = "";
        public string HedefDil { get; set; } = "";
        public string KaynakMetin { get; set; } = "";
        public string CevrilmisMetin { get; set; } = "";

        // Geçmiş listesinde görünen kısa özet
        public override string ToString()
        {
            string kisa = KaynakMetin.Length > 30 ? KaynakMetin[..30] + "…" : KaynakMetin;
            return $"[{Tarih:HH:mm}] {KaynakDil}→{HedefDil}: {kisa}";
        }
    }
}
