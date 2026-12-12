using System.Globalization;
using System.Speech.Synthesis;

namespace Translator.Services
{
    /// <summary>
    /// Windows'un konuşma motoru (System.Speech) ile metni sesli okur.
    /// Hedef dile uygun bir ses yüklüyse onu, değilse varsayılan sesi kullanır.
    /// </summary>
    public class SesliOkumaServisi : IDisposable
    {
        private readonly SpeechSynthesizer sentezleyici = new();

        /// <summary>Okuma bittiğinde veya durdurulduğunda tetiklenir.</summary>
        public event EventHandler? OkumaBitti;

        public bool OkuyorMu => sentezleyici.State == SynthesizerState.Speaking;

        public SesliOkumaServisi()
        {
            sentezleyici.SetOutputToDefaultAudioDevice();
            sentezleyici.SpeakCompleted += (s, e) => OkumaBitti?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>
        /// Metni okumaya başlar. Dile uygun ses bulunamazsa false döner (yine de varsayılan sesle okur).
        /// </summary>
        public bool Oku(string metin, string dilKodu)
        {
            if (string.IsNullOrWhiteSpace(metin)) return true;

            Durdur();
            bool sesBulundu = DileUygunSesSec(dilKodu);
            sentezleyici.SpeakAsync(metin);
            return sesBulundu;
        }

        public void Durdur() => sentezleyici.SpeakAsyncCancelAll();

        private bool DileUygunSesSec(string dilKodu)
        {
            foreach (InstalledVoice ses in sentezleyici.GetInstalledVoices())
            {
                CultureInfo kultur = ses.VoiceInfo.Culture;
                if (ses.Enabled && kultur.TwoLetterISOLanguageName.Equals(dilKodu, StringComparison.OrdinalIgnoreCase))
                {
                    sentezleyici.SelectVoice(ses.VoiceInfo.Name);
                    return true;
                }
            }
            return false;
        }

        public void Dispose() => sentezleyici.Dispose();
    }
}
