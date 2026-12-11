# YMH219-Translator — Çok Dilli Sözlük ve Çeviri Uygulaması (API)

Nesne Tabanlı Programlama (YMH 219) dersi ek ödevi kapsamında geliştirilmiş bir **Windows Forms** uygulamasıdır.
Kullanıcı kaynak ve hedef dili seçip bir metin girer; uygulama bu metni **MyMemory Translation API**'ye
`HttpClient` ile **asenkron** olarak gönderir, dönen **JSON** cevabını çözümler ve çeviriyi ekranda gösterir.
İstek sürerken arayüz donmaz; ağ veya servis hatalarında kullanıcıya anlaşılır bir mesaj gösterilir ve uygulama kapanmaz.

## Kullanılan Teknoloji / NuGet Paketleri

| Bileşen | Açıklama |
|---|---|
| C# / .NET 10 (`net10.0-windows`) | Uygulama dili ve çalışma ortamı |
| Windows Forms | Masaüstü arayüz (TextBox, ComboBox, Button, ListBox, StatusStrip) |
| `System.Net.Http.HttpClient` | Web API çağrısı |
| `async` / `await`, `CancellationToken` | Arayüzü bloklamayan, iptal edilebilir istek |
| `System.Text.Json` | API cevabını çözümleme ve geçmişi JSON dosyasına kaydetme |
| **MyMemory Translation API** | `https://api.mymemory.translated.net/get` — ücretsiz, **API anahtarı gerektirmez** |

**Ek NuGet paketi kullanılmamıştır**; yukarıdaki kütüphanelerin tamamı .NET ile birlikte gelir.

> **API anahtarı hakkında:** Seçilen MyMemory servisi anahtarsız çalıştığı için depoda hiçbir anahtar veya gizli bilgi
> bulunmaz. Anahtarlı bir servise geçilirse anahtar kaynak koda yazılmamalı, ortam değişkeninde veya `.gitignore` ile
> hariç tutulan yerel bir ayar dosyasında saklanmalıdır.

## Kurulum ve Çalıştırma

**Gereksinimler:** Windows 10/11, [.NET 10 SDK](https://dotnet.microsoft.com/download) (veya .NET masaüstü iş yükü yüklü Visual Studio 2026), internet bağlantısı.

**Visual Studio ile:**
1. Depoyu klonlayın: `git clone https://github.com/MBuygur/YMH219-Translator.git`
2. `YMH219-Translator.slnx` dosyasını Visual Studio ile açın.
3. `F5` (Hata Ayıklamayı Başlat) veya `Ctrl+F5` ile çalıştırın.

**Komut satırı ile:**
```powershell
git clone https://github.com/MBuygur/YMH219-Translator.git
cd YMH219-Translator
dotnet run --project CeviriUygulamasi
```

## Uygulamanın Temel Özellikleri

- **Dil seçimi:** Hazır dil listesinden (Türkçe, İngilizce, Almanca, Fransızca, İspanyolca, İtalyanca, Rusça, Arapça, Japonca, Çince) kaynak ve hedef dil seçilir; `⇄` düğmesi dilleri ve metinleri yer değiştirir.
- **Asenkron çeviri:** `Çevir` düğmesi veya `Ctrl+Enter` ile istek gönderilir. İstek sürerken ilerleme çubuğu döner, düğme `İptal` olur ve istek iptal edilebilir; pencere donmaz.
- **Hata yönetimi:** İnternet yokken, servis zaman aşımına uğradığında, günlük kota dolduğunda veya beklenmeyen bir cevap geldiğinde anlaşılır Türkçe mesaj gösterilir (durum çubuğu + uyarı kutusu).
- **Giriş kontrolü:** Boş metin, 500 karakteri aşan metin ve aynı kaynak/hedef dil, istek gönderilmeden önce yakalanır. Karakter sayacı sınır aşılınca kırmızıya döner.
- **Çeviri geçmişi:** Her başarılı çeviri listeye eklenir ve `%AppData%\YMH219-Translator\gecmis.json` dosyasına kaydedilir (en fazla 100 kayıt). Uygulama yeniden açıldığında geçmiş geri yüklenir; bir kayda çift tıklanınca metin ve çeviri tekrar yüklenir; geçmiş onay alınarak temizlenebilir.
- **Kopyalama:** Çeviri tek tıkla panoya kopyalanır.

### Proje Yapısı (Nesne Tabanlı Tasarım)

```
CeviriUygulamasi/
├── Program.cs                 Uygulama giriş noktası
├── AnaForm.cs / .Designer.cs  Arayüz ve kullanıcı etkileşimi (yalnızca servisleri çağırır)
├── Models/
│   ├── Dil.cs                 Dil kodu + adı
│   ├── DilListesi.cs          Hazır dil listesi
│   └── CeviriKaydi.cs         Tek bir çeviri kaydı (geçmiş için)
└── Services/
    ├── ICeviriServisi.cs      Çeviri servisi arayüzü
    ├── CeviriServisi.cs       MyMemory API çağrısı, JSON çözümleme, hata dönüştürme
    ├── CeviriHatasi.cs        Kullanıcıya gösterilecek mesajı taşıyan özel istisna
    └── GecmisServisi.cs       Geçmişi JSON dosyasında tutma
```

Çeviri işlemi `CeviriServisi` sınıfında kapsüllenmiştir. Form, servise `ICeviriServisi` arayüzü üzerinden erişir.
Servis; `HttpRequestException`, zaman aşımı, HTTP durum kodları ve `JsonException` gibi teknik hataları
`CeviriHatasi` türünde, kullanıcının anlayacağı mesajlara dönüştürür. Form yalnızca bu istisnayı yakalayıp gösterir.

## Ekran Görüntüleri

**1. Başarılı çeviri ve çeviri geçmişi**

![Başarılı çeviri ve geçmiş](docs/ekran-goruntuleri/01-ceviri-ve-gecmis.png)

**2. Çevrimdışı durum — servise ulaşılamadığında gösterilen hata mesajı (uygulama kapanmaz)**

![Çevrimdışı hata mesajı](docs/ekran-goruntuleri/02-cevrimdisi-hata.png)

**3. Hatalı giriş — kaynak ve hedef dil aynı seçildiğinde uyarı**

![Hatalı giriş uyarısı](docs/ekran-goruntuleri/03-gecersiz-giris.png)

> Çevrimdışı durumu denemek için bilgisayarın internet bağlantısını kesip `Çevir` düğmesine basmak yeterlidir.
> Bağlantıyı kesmeden denemek için uygulama, yalnızca test amaçlı `CEVIRI_API_ADRESI` ortam değişkenini okur.
> Bu değişkene ulaşılamayan bir adres verilirse aynı hata mesajı görülür:
> ```powershell
> $env:CEVIRI_API_ADRESI = "https://bu-adres-yok.invalid/get"; dotnet run --project CeviriUygulamasi
> ```

## Bilinen Sınırlamalar / Geliştirme Notları

- Uygulama **internet bağlantısı** gerektirir; çevrimdışıyken çeviri yapılamaz (yalnızca hata mesajı ve geçmiş görüntülenir).
- MyMemory ücretsiz sürümünde **istek başına 500 karakter** sınırı ve **günlük kelime kotası** vardır. Kota dolduğunda uygulama bunu kullanıcıya bildirir.
- MyMemory bir çeviri belleği servisidir; çeviriler bazen kelimesi kelimesine olmayabilir. Durum çubuğunda gösterilen "eşleşme %" değeri servisin döndürdüğü benzerlik oranıdır.
- Kaynak dil otomatik algılanmaz; kullanıcının seçmesi gerekir.
- İsteğe bağlı özelliklerden **sesli okutma** henüz eklenmedi (`System.Speech` ile ileride eklenebilir).
- Uygulama Windows Forms kullandığı için yalnızca Windows'ta çalışır.

## Öğrenci Bilgileri

| | |
|---|---|
| **Ad Soyad** | Mehmet Berat Uygur |
| **Öğrenci No** | 250541006 |
| **Ders** | Nesne Tabanlı Programlama (YMH 219) |
| **Ödev** | Ek Ödev — Çok Dilli Sözlük ve Çeviri Uygulaması (API) |
