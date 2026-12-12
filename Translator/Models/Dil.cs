namespace Translator.Models
{
    /// <summary>
    /// Bir dili temsil eder: ekranda görünen ad ve API'ye giden ISO kodu.
    /// </summary>
    public class Dil
    {
        public string Ad { get; }
        public string Kod { get; }

        public Dil(string ad, string kod)
        {
            Ad = ad;
            Kod = kod;
        }

        // ComboBox'ta görünen metin
        public override string ToString() => $"{Ad} ({Kod})";

        /// <summary>
        /// Hazır dil listesi (menüden kolay seçim için).
        /// </summary>
        public static IReadOnlyList<Dil> HazirDiller { get; } = new List<Dil>
        {
            new Dil("Türkçe", "tr"),
            new Dil("İngilizce", "en"),
            new Dil("Almanca", "de"),
            new Dil("Fransızca", "fr"),
            new Dil("İspanyolca", "es"),
            new Dil("İtalyanca", "it"),
            new Dil("Rusça", "ru"),
            new Dil("Arapça", "ar"),
            new Dil("Japonca", "ja"),
            new Dil("Çince", "zh"),
            new Dil("Portekizce", "pt"),
            new Dil("Felemenkçe", "nl")
        };
    }
}
