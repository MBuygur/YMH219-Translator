using System.Text.Encodings.Web;
using System.Text.Json;
using CeviriUygulamasi.Models;

namespace CeviriUygulamasi.Services;

/// <summary>
/// Geçmiş dosyası okunamadığında veya yazılamadığında fırlatılır.
/// </summary>
public class GecmisHatasi : Exception
{
    public GecmisHatasi(string mesaj, Exception icHata) : base(mesaj, icHata) { }
}

/// <summary>
/// Çeviri geçmişini bellekte tutar ve JSON dosyasına kaydeder.
/// Varsayılan dosya: %AppData%\YMH219-Translator\gecmis.json
/// </summary>
public class GecmisServisi
{
    public const int AzamiKayit = 100;

    // Türkçe karakterler dosyada ı gibi kaçış kodu yerine okunabilir hâlde yazılsın
    private static readonly JsonSerializerOptions JsonAyarlari = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    private readonly List<CeviriKaydi> _kayitlar = new();

    public string DosyaYolu { get; }

    /// <summary>En yeni kayıt en başta olacak şekilde geçmiş.</summary>
    public IReadOnlyList<CeviriKaydi> Kayitlar => _kayitlar;

    public GecmisServisi(string? dosyaYolu = null)
    {
        DosyaYolu = string.IsNullOrWhiteSpace(dosyaYolu)
            ? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "YMH219-Translator", "gecmis.json")
            : dosyaYolu;
    }

    public async Task YukleAsync()
    {
        if (!File.Exists(DosyaYolu))
            return;

        try
        {
            string json = await File.ReadAllTextAsync(DosyaYolu);
            List<CeviriKaydi>? okunan = JsonSerializer.Deserialize<List<CeviriKaydi>>(json);
            _kayitlar.Clear();
            if (okunan != null)
                _kayitlar.AddRange(okunan.Take(AzamiKayit));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
            throw new GecmisHatasi($"Çeviri geçmişi okunamadı ({DosyaYolu}). Geçmiş boş olarak başlatıldı.", ex);
        }
    }

    public async Task EkleAsync(CeviriKaydi kayit)
    {
        _kayitlar.Insert(0, kayit);
        if (_kayitlar.Count > AzamiKayit)
            _kayitlar.RemoveRange(AzamiKayit, _kayitlar.Count - AzamiKayit);
        await KaydetAsync();
    }

    public async Task TemizleAsync()
    {
        _kayitlar.Clear();
        await KaydetAsync();
    }

    private async Task KaydetAsync()
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(DosyaYolu)!);
            string json = JsonSerializer.Serialize(_kayitlar, JsonAyarlari);
            await File.WriteAllTextAsync(DosyaYolu, json);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new GecmisHatasi($"Çeviri geçmişi kaydedilemedi ({DosyaYolu}).", ex);
        }
    }
}
