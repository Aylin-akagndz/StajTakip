namespace StajTakip.Business.YapayZeka;

/// <summary>
/// Yapay zeka sağlayıcıları için ortak sözleşme.
/// Gemini, Ollama ya da başka bir servis bu arayüzü uygulayarak değiştirilebilir (çok biçimlilik).
/// </summary>
public interface IYapayZekaServisi
{
    string SaglayiciAdi { get; }

    Task<string> IlanOzetleAsync(string ilanMetni);

    Task<UyumSonucu> UyumAnaliziAsync(string cvMetni, string ilanMetni);

    Task<string> OnYaziOlusturAsync(string cvMetni, string ilanMetni, string adSoyad);
}

/// <summary>CV ile ilanın uyum analizi sonucu.</summary>
public record UyumSonucu(int Puan, string Degerlendirme, List<string> GucluYonler, List<string> EksikBeceriler);
