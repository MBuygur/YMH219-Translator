namespace CeviriUygulamasi.Models;

/// <summary>
/// Tamamlanmış bir çeviri. Hem ekranda gösterilir hem de geçmiş dosyasına (JSON) kaydedilir.
/// System.Text.Json ile okunup yazılabilmesi için özellikler get/set'tir.
/// </summary>
public class CeviriKaydi
{
    public string KaynakMetin { get; set; } = "";
    public string CeviriMetni { get; set; } = "";
    public string KaynakDilKodu { get; set; } = "";
    public string HedefDilKodu { get; set; } = "";
    public DateTime Tarih { get; set; }

    /// <summary>Servisin verdiği eşleşme oranı (0-1). Servis vermezse null.</summary>
    public double? Benzerlik { get; set; }

    // Geçmiş listesinde görünen metin
    public override string ToString()
    {
        string kisa = KaynakMetin.Length > 30 ? KaynakMetin[..30] + "…" : KaynakMetin;
        return $"[{Tarih:dd.MM HH:mm}] {KaynakDilKodu} → {HedefDilKodu}: {kisa}";
    }
}
