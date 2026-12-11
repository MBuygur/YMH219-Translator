using System.Net;
using System.Text.Json;
using CeviriUygulamasi.Models;

namespace CeviriUygulamasi.Services;

/// <summary>
/// MyMemory çeviri API'sini (https://mymemory.translated.net) kullanan servis.
/// Ücretsiz ve anahtarsızdır; bu yüzden repoda gizli bir API anahtarı bulunmaz.
/// </summary>
public class CeviriServisi : ICeviriServisi, IDisposable
{
    /// <summary>MyMemory'nin tek istekte kabul ettiği en fazla karakter sayısı.</summary>
    public const int AzamiKarakter = 500;

    private const string VarsayilanAdres = "https://api.mymemory.translated.net/get";

    private readonly HttpClient _http;
    private readonly string _adres;

    /// <param name="apiAdresi">Boş bırakılırsa MyMemory adresi kullanılır.</param>
    public CeviriServisi(string? apiAdresi = null)
    {
        _adres = string.IsNullOrWhiteSpace(apiAdresi) ? VarsayilanAdres : apiAdresi;
        _http = new HttpClient { Timeout = TimeSpan.FromSeconds(15) };
    }

    /// <summary>
    /// Girdiyi API'ye gitmeden önce kontrol eder. Form da istek başlatmadan önce bunu çağırır.
    /// </summary>
    public static void GirdiyiDogrula(string? metin, Dil kaynak, Dil hedef)
    {
        int uzunluk = (metin ?? "").Trim().Length;
        if (uzunluk == 0)
            throw new CeviriHatasi("Lütfen çevrilecek bir metin girin.");
        if (uzunluk > AzamiKarakter)
            throw new CeviriHatasi($"Metin en fazla {AzamiKarakter} karakter olabilir (şu an {uzunluk}).");
        if (kaynak.Kod == hedef.Kod)
            throw new CeviriHatasi("Kaynak ve hedef dil aynı olamaz.");
    }

    public async Task<CeviriKaydi> CevirAsync(string metin, Dil kaynak, Dil hedef, CancellationToken iptal = default)
    {
        GirdiyiDogrula(metin, kaynak, hedef);
        metin = metin.Trim();

        string url = $"{_adres}?q={Uri.EscapeDataString(metin)}" +
                     $"&langpair={Uri.EscapeDataString(kaynak.Kod + "|" + hedef.Kod)}";

        HttpResponseMessage cevap;
        try
        {
            // await: istek sürerken arayüz iş parçacığı serbest kalır, form donmaz
            cevap = await _http.GetAsync(url, iptal);
        }
        catch (HttpRequestException ex)
        {
            throw new CeviriHatasi("Çeviri servisine ulaşılamadı. İnternet bağlantınızı kontrol edip tekrar deneyin.", ex);
        }
        catch (TaskCanceledException ex) when (!iptal.IsCancellationRequested)
        {
            throw new CeviriHatasi("Servis zamanında cevap vermedi (zaman aşımı). Lütfen tekrar deneyin.", ex);
        }

        using (cevap)
        {
            if (cevap.StatusCode == HttpStatusCode.TooManyRequests)
                throw new CeviriHatasi("Çok fazla istek gönderildi veya günlük ücretsiz kota doldu. Bir süre sonra tekrar deneyin.");
            if (!cevap.IsSuccessStatusCode)
                throw new CeviriHatasi($"Çeviri servisi hata döndürdü (HTTP {(int)cevap.StatusCode}).");

            string json = await cevap.Content.ReadAsStringAsync(iptal);
            return CevabiCozumle(json, metin, kaynak, hedef);
        }
    }

    /// <summary>
    /// MyMemory'nin JSON cevabını çözümler. Örnek:
    /// { "responseData": { "translatedText": "Hello", "match": 1 }, "responseStatus": 200, "responseDetails": "" }
    /// </summary>
    private static CeviriKaydi CevabiCozumle(string json, string metin, Dil kaynak, Dil hedef)
    {
        try
        {
            using JsonDocument belge = JsonDocument.Parse(json);
            JsonElement kok = belge.RootElement;

            int durum = DurumKodunuOku(kok.GetProperty("responseStatus"));
            if (durum != 200)
            {
                string detay = kok.TryGetProperty("responseDetails", out JsonElement d) && d.ValueKind == JsonValueKind.String
                    ? d.GetString() ?? ""
                    : "";
                if (durum == 429 || detay.Contains("QUOTA", StringComparison.OrdinalIgnoreCase))
                    throw new CeviriHatasi("Günlük ücretsiz çeviri kotası doldu. Yarın tekrar deneyin.");
                throw new CeviriHatasi($"Servis isteği kabul etmedi (kod {durum}). {detay}".Trim());
            }

            JsonElement veri = kok.GetProperty("responseData");
            string? ceviri = veri.GetProperty("translatedText").GetString();
            if (string.IsNullOrWhiteSpace(ceviri))
                throw new CeviriHatasi("Servis boş bir çeviri döndürdü.");

            double? benzerlik = null;
            if (veri.TryGetProperty("match", out JsonElement m) && m.ValueKind == JsonValueKind.Number)
                benzerlik = m.GetDouble();

            return new CeviriKaydi
            {
                KaynakMetin = metin,
                CeviriMetni = WebUtility.HtmlDecode(ceviri), // ör. &#39; -> '
                KaynakDilKodu = kaynak.Kod,
                HedefDilKodu = hedef.Kod,
                Tarih = DateTime.Now,
                Benzerlik = benzerlik,
            };
        }
        catch (Exception ex) when (ex is JsonException or KeyNotFoundException or InvalidOperationException)
        {
            throw new CeviriHatasi("Servisten beklenmeyen bir cevap geldi. Lütfen daha sonra tekrar deneyin.", ex);
        }
    }

    // responseStatus bazen sayı (200), bazen metin ("403") olarak geliyor
    private static int DurumKodunuOku(JsonElement e) => e.ValueKind switch
    {
        JsonValueKind.Number => e.GetInt32(),
        JsonValueKind.String when int.TryParse(e.GetString(), out int k) => k,
        _ => throw new InvalidOperationException("responseStatus okunamadı."),
    };

    public void Dispose() => _http.Dispose();
}
