using System.Text.Json;
using StajTakip.Business.Istisnalar;

namespace StajTakip.Business.YapayZeka;

/// <summary>
/// Tüm sağlayıcıların ortak atası: istemleri (prompt) hazırlar ve cevapları yorumlar.
/// Alt sınıflar sadece "modele metin gönder, cevabı al" kısmını yazar (Template Method).
/// </summary>
public abstract class YapayZekaServisiTemel : IYapayZekaServisi
{
    protected static readonly HttpClient Http = new() { Timeout = TimeSpan.FromMinutes(5) }; // yerel modeller yavaş olabilir

    public abstract string SaglayiciAdi { get; }

    /// <summary>Modele istemi gönderir, metin cevabı döndürür.</summary>
    protected abstract Task<string> MetinUretAsync(string istem, bool jsonIste);

    /// <summary>Model yine de Markdown kullanırsa ekranda düzgün görünsün diye temizler.</summary>
    protected static string MarkdownTemizle(string metin) =>
        System.Text.RegularExpressions.Regex.Replace(
            System.Text.RegularExpressions.Regex.Replace(metin, @"\*\*|__|^#+\s*", "", System.Text.RegularExpressions.RegexOptions.Multiline),
            @"^\s*[-*]\s+", "• ", System.Text.RegularExpressions.RegexOptions.Multiline).Trim();

    public Task<string> IlanOzetleAsync(string ilanMetni)
    {
        BosKontrol(ilanMetni, "İlan metni");
        var istem = $"""
            Aşağıdaki staj/iş ilanını bir üniversite öğrencisi için Türkçe olarak özetle.
            En fazla 5 kısa madde yaz: pozisyon, aranan beceriler, çalışma şekli/süre, öne çıkan avantajlar ve dikkat edilmesi gerekenler.
            Sadece ilanda yazan bilgileri kullan, ilanda olmayan beceri veya teknoloji ekleme.
            Sadece maddeleri yaz, giriş veya kapanış cümlesi ekleme. Markdown (**, #) kullanma; her maddeyi "• " ile başlat.

            İLAN:
            {ilanMetni}
            """;
        return TemizMetinAsync(istem);
    }

    private async Task<string> TemizMetinAsync(string istem) => MarkdownTemizle(await MetinUretAsync(istem, jsonIste: false));

    public async Task<UyumSonucu> UyumAnaliziAsync(string cvMetni, string ilanMetni)
    {
        BosKontrol(cvMetni, "CV metni");
        BosKontrol(ilanMetni, "İlan metni");
        var istem = $$"""
            Bir kariyer danışmanı gibi davran. Adayın CV'sini ilanla karşılaştır ve uyumu 0-100 arası puanla.
            Cevabı SADECE şu JSON biçiminde ve Türkçe ver:
            {"puan": 0, "degerlendirme": "2-3 cümlelik genel değerlendirme", "gucluYonler": ["..."], "eksikBeceriler": ["..."]}

            CV:
            {{cvMetni}}

            İLAN:
            {{ilanMetni}}
            """;
        var cevap = await MetinUretAsync(istem, jsonIste: true);
        return UyumCevabiniCoz(cevap);
    }

    public Task<string> OnYaziOlusturAsync(string cvMetni, string ilanMetni, string adSoyad)
    {
        BosKontrol(cvMetni, "CV metni");
        BosKontrol(ilanMetni, "İlan metni");
        var istem = $"""
            Aşağıdaki CV ve ilana göre {adSoyad} adına Türkçe, samimi ama profesyonel bir ön yazı (cover letter) yaz.
            En fazla 3 paragraf olsun. CV'de olmayan deneyim veya beceri uydurma.
            Düz metin yaz, Markdown (**, #) kullanma.
            "Sayın İşe Alım Ekibi," ile başla ve "Saygılarımla,\n{adSoyad}" ile bitir.

            CV:
            {cvMetni}

            İLAN:
            {ilanMetni}
            """;
        return TemizMetinAsync(istem);
    }

    /// <summary>Servisin döndürdüğü hata JSON'undan okunabilir mesajı çıkarır.</summary>
    protected static string HataMesajiOku(string icerik)
    {
        try
        {
            using var belge = JsonDocument.Parse(icerik);
            return belge.RootElement.GetProperty("error").GetProperty("message").GetString() ?? icerik;
        }
        catch
        {
            return icerik.Length > 300 ? icerik[..300] : icerik;
        }
    }

    private static void BosKontrol(string metin, string ad)
    {
        if (string.IsNullOrWhiteSpace(metin))
            throw new DogrulamaException($"{ad} boş. Yapay zeka analizi için önce bu bilgiyi girin.");
    }

    internal static UyumSonucu UyumCevabiniCoz(string cevap)
    {
        try
        {
            // Model bazen JSON'u ```json ... ``` içine alır; sadece { } arasını al
            var bas = cevap.IndexOf('{');
            var son = cevap.LastIndexOf('}');
            using var belge = JsonDocument.Parse(cevap[bas..(son + 1)]);
            var kok = belge.RootElement;

            var puan = Math.Clamp(kok.GetProperty("puan").GetInt32(), 0, 100);
            return new UyumSonucu(
                puan,
                kok.TryGetProperty("degerlendirme", out var d) ? d.GetString() ?? "" : "",
                Liste(kok, "gucluYonler"),
                Liste(kok, "eksikBeceriler"));
        }
        catch (Exception ex)
        {
            throw new YapayZekaException("Yapay zekanın cevabı anlaşılamadı. Lütfen tekrar deneyin.", ex);
        }
    }

    private static List<string> Liste(JsonElement kok, string alan) =>
        kok.TryGetProperty(alan, out var dizi) && dizi.ValueKind == JsonValueKind.Array
            ? dizi.EnumerateArray().Select(e => e.GetString() ?? "").Where(s => s.Length > 0).ToList()
            : new List<string>();
}
