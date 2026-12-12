namespace Translator.Services
{
    /// <summary>
    /// Çeviri sırasında oluşan ve kullanıcıya gösterilebilecek anlaşılır hata.
    /// Ağ, zaman aşımı, servis ve girdi hataları bu sınıfa dönüştürülür.
    /// </summary>
    public class CeviriHatasi : Exception
    {
        public CeviriHatasi(string mesaj) : base(mesaj) { }

        public CeviriHatasi(string mesaj, Exception icHata) : base(mesaj, icHata) { }
    }
}
