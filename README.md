# YMH219-Translator — Çok Dilli Sözlük & Çeviri Uygulaması

**Ders:** Nesne Tabanlı Programlama (YMH 219) — Ek Uygulama Ödevi
**Öğrenci:** Mehmet Boztepe — 240541084

Kullanıcının yazdığı metni, seçtiği kaynak dilden hedef dile çeviren bir Windows Forms uygulaması.
Uygulama bir çeviri web servisine (MyMemory API) `HttpClient` ile **asenkron** istek gönderir, dönen
**JSON** cevabını `System.Text.Json` ile çözümler ve sonucu arayüzde gösterir. İstek sürerken arayüz donmaz.

## Ekran Görüntüleri

**Türkçe → İngilizce çeviri ve çeviri geçmişi**

![Çeviri ve geçmiş](docs/screenshots/1-ceviri-ve-gecmis.png)

**Hatalı girişte kullanıcıya gösterilen anlaşılır mesaj (uygulama kapanmaz)**

![Hata mesajı](docs/screenshots/2-hata-mesaji.png)

## Kullanılan Teknolojiler

| Teknoloji | Kullanım amacı |
|---|---|
| C# / .NET 10 (`net10.0-windows`) | Uygulama dili ve çatısı |
| Windows Forms | Arayüz (TextBox, ComboBox, Button, ListBox, ProgressBar, StatusStrip) |
| `HttpClient` | Çeviri API'sine web isteği |
| `async` / `await` | Arayüzü bloklamadan istek atma |
| `System.Text.Json` | API'den dönen JSON cevabını çözümleme, geçmişi JSON olarak kaydetme |
| **System.Speech** (NuGet, 9.0.0) | Çevrilen metni sesli okutma |
| [MyMemory Translation API](https://mymemory.translated.net/doc/spec.php) | Çeviri servisi |

### API tercihi
**MyMemory** API'si kullanıldı. Ücretsizdir ve **API anahtarı gerektirmez**, bu yüzden repoda gizli
bilgi bulunmaz. Ücretsiz kullanımda tek istekte en fazla **500 bayt** metin kabul edilir ve günlük
bir kullanım kotası vardır. İleride anahtarlı bir API kullanılırsa anahtar `appsettings.local.json`
dosyasında tutulmalıdır; bu dosya `.gitignore` ile repoya yüklenmez.

## Kurulum ve Çalıştırma

**Gereksinimler:** Windows 10/11, Visual Studio 2026 (veya .NET 10 SDK), internet bağlantısı.

1. Depoyu klonlayın:
   ```bash
   git clone https://github.com/mehmetbztp123/YMH219-Translator.git
   ```
2. `YMH219-Translator.slnx` dosyasını Visual Studio ile açın.
3. NuGet paketleri (System.Speech) ilk derlemede otomatik olarak yüklenir.
4. **F5** veya üstteki **▶ Translator** düğmesi ile çalıştırın.

Komut satırından:
```bash
dotnet run --project Translator
```

## Uygulamanın Temel Özellikleri

- Hazır dil listesinden (12 dil) **kaynak ve hedef dil seçimi**, **⇄** ile dilleri (ve metinleri) yer değiştirme
- API'ye **asenkron** istek; istek sürerken yükleniyor çubuğu ve durum çubuğu mesajı, arayüz donmaz
- Girilen metnin bayt sayacı (servis sınırı 500 bayt, aşılınca kırmızı olur)
- **Hata yönetimi:** boş metin, aynı kaynak/hedef dil, çok uzun metin, internet yokken bağlanamama,
  zaman aşımı, servis kotası dolması ve beklenmeyen JSON için anlaşılır Türkçe mesaj; uygulama kapanmaz
- Çeviriyi panoya kopyalama
- **İsteğe bağlı geliştirmeler (hepsi yapıldı):**
  - Çeviri geçmişi tutma ve listeleme (çift tıklayınca kayıt tekrar açılır)
  - Geçmişi dosyaya kaydetme (`.txt` veya `.json`); geçmiş ayrıca uygulama kapanırken
    `%AppData%\YMH219-Translator\ceviri_gecmisi.json` dosyasına saklanır ve açılışta geri yüklenir
  - Hazır dil listesi (menü) ile kolay seçim
  - Çevrilen metni sesli okutma (Windows konuşma motoru)

## Proje Yapısı ve Nesne Tabanlı Tasarım

```
YMH219-Translator/
├── YMH219-Translator.slnx
├── Translator/
│   ├── Program.cs                  # Giriş noktası, genel hata yakalama
│   ├── Forms/
│   │   ├── AnaForm.cs              # Arayüz olayları (sadece servisleri kullanır)
│   │   └── AnaForm.Designer.cs
│   ├── Models/
│   │   ├── Dil.cs                  # Dil adı + ISO kodu, hazır dil listesi
│   │   └── CeviriKaydi.cs          # Geçmişteki tek bir çeviri
│   └── Services/
│       ├── ICeviriServisi.cs       # Çeviri servisi arayüzü (soyutlama)
│       ├── CeviriServisi.cs        # MyMemory API: HttpClient + async + JSON
│       ├── CeviriHatasi.cs         # Kullanıcıya gösterilecek özel istisna sınıfı
│       ├── GecmisServisi.cs        # Geçmişi tutma, saklama, dışa aktarma
│       └── SesliOkumaServisi.cs    # Sesli okuma (System.Speech)
└── docs/screenshots/
```

- **Kapsülleme:** Tüm HTTP ve JSON işleri `CeviriServisi` sınıfında; form API adresini veya JSON
  yapısını bilmez, sadece `CevirAsync(...)` metodunu çağırır.
- **Soyutlama / arayüz:** Form `ICeviriServisi` arayüzüne bağlıdır. Başka bir API'ye geçmek için
  yeni bir sınıf yazıp `AnaForm`'a vermek yeterlidir.
- **Özel istisna:** Ağ, zaman aşımı ve servis hataları `CeviriHatasi` sınıfına dönüştürülür; form
  bunları yakalayıp kullanıcıya mesaj olarak gösterir.
- **Tek sorumluluk:** Geçmiş (`GecmisServisi`) ve sesli okuma (`SesliOkumaServisi`) ayrı sınıflardadır.

## Bilinen Sınırlamalar / Geliştirme Notları

- Uygulama internet bağlantısı gerektirir. Bağlantı yoksa *"Çeviri servisine bağlanılamadı. İnternet
  bağlantınızı kontrol edin."* mesajı gösterilir.
- MyMemory ücretsiz kullanımda tek istekte en fazla 500 bayt (Türkçe karakterler 2 bayt sayılır)
  çevirir ve günlük kota uygular; kota dolunca kullanıcı bilgilendirilir.
- Çeviri kalitesi servise bağlıdır; MyMemory bazen insan çevirisi hafızasından farklı sonuçlar döndürebilir.
- Sesli okuma için hedef dile uygun Windows sesi yüklü değilse varsayılan ses kullanılır
  (Ayarlar → Saat ve dil → Konuşma bölümünden yeni ses eklenebilir).
- Geliştirme fikirleri: otomatik dil algılama, uzun metinleri parçalara bölerek çevirme, karanlık tema.
