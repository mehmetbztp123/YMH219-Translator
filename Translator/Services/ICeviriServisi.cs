namespace Translator.Services
{
    /// <summary>
    /// Çeviri servislerinin ortak sözleşmesi. Form bu arayüzü kullanır;
    /// böylece başka bir API'ye geçmek için sadece yeni bir sınıf yazmak yeterlidir.
    /// </summary>
    public interface ICeviriServisi
    {
        Task<string> CevirAsync(string metin, string kaynakDilKodu, string hedefDilKodu,
                                CancellationToken iptal = default);
    }
}
