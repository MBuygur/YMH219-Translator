namespace CeviriUygulamasi.Models;

/// <summary>
/// Bir dili temsil eder: API'ye gönderilen ISO kodu (ör. "tr") ve ekranda görünen adı (ör. "Türkçe").
/// </summary>
public class Dil
{
    public string Kod { get; }
    public string Ad { get; }

    public Dil(string kod, string ad)
    {
        if (string.IsNullOrWhiteSpace(kod))
            throw new ArgumentException("Dil kodu boş olamaz.", nameof(kod));

        Kod = kod;
        Ad = ad;
    }

    // ComboBox'ta görünen metin
    public override string ToString() => $"{Ad} ({Kod})";
}
