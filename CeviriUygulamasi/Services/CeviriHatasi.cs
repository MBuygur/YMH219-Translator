namespace CeviriUygulamasi.Services;

/// <summary>
/// Çeviri sırasında oluşan ve kullanıcıya gösterilebilecek hatalar.
/// Mesajı (Message) doğrudan arayüzde gösterilecek şekilde Türkçe ve anlaşılır yazılır.
/// </summary>
public class CeviriHatasi : Exception
{
    public CeviriHatasi(string mesaj) : base(mesaj) { }

    public CeviriHatasi(string mesaj, Exception icHata) : base(mesaj, icHata) { }
}
