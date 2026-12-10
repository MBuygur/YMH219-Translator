using CeviriUygulamasi.Models;

namespace CeviriUygulamasi.Services;

/// <summary>
/// Çeviri yapan servislerin ortak sözleşmesi. Form yalnızca bu arayüzü bilir;
/// başka bir API'ye geçmek için yeni bir sınıf yazmak yeterlidir.
/// </summary>
public interface ICeviriServisi
{
    Task<CeviriKaydi> CevirAsync(string metin, Dil kaynak, Dil hedef, CancellationToken iptal = default);
}
