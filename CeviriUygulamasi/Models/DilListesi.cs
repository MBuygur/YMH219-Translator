namespace CeviriUygulamasi.Models;

/// <summary>
/// Kullanıcının menüden seçebileceği hazır dil listesi.
/// </summary>
public static class DilListesi
{
    public static IReadOnlyList<Dil> Tumu { get; } = new List<Dil>
    {
        new Dil("tr", "Türkçe"),
        new Dil("en", "İngilizce"),
        new Dil("de", "Almanca"),
        new Dil("fr", "Fransızca"),
        new Dil("es", "İspanyolca"),
        new Dil("it", "İtalyanca"),
        new Dil("ru", "Rusça"),
        new Dil("ar", "Arapça"),
        new Dil("ja", "Japonca"),
        new Dil("zh-CN", "Çince (Basitleştirilmiş)"),
    };

    public static Dil? KodaGoreBul(string kod) =>
        Tumu.FirstOrDefault(d => d.Kod.Equals(kod, StringComparison.OrdinalIgnoreCase));
}
