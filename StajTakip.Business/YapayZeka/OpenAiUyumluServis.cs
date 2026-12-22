using System.Net.Http.Json;
using System.Text.Json;
using StajTakip.Business.Istisnalar;

namespace StajTakip.Business.YapayZeka;

/// <summary>
/// OpenAI uyumlu "chat completions" API'si sunan servisler (Groq, OpenRouter vb.) için sağlayıcı.
/// Groq ücretsiz katmanı kart gerektirmez.
/// </summary>
public class OpenAiUyumluServis : YapayZekaServisiTemel
{
    private readonly string _ad;
    private readonly string _adres;
    private readonly string _apiAnahtari;
    private readonly string _model;

    public OpenAiUyumluServis(string ad, string adres, string apiAnahtari, string model)
    {
        _ad = ad;
        _adres = adres.TrimEnd('/');
        _apiAnahtari = apiAnahtari;
        _model = model;
    }

    public override string SaglayiciAdi => $"{_ad} ({_model})";

    protected override async Task<string> MetinUretAsync(string istem, bool jsonIste)
    {
        var govde = new Dictionary<string, object>
        {
            ["model"] = _model,
            ["temperature"] = 0.4,
            ["messages"] = new[]
            {
                new { role = "system", content = "Sen Türkçe konuşan, üniversite öğrencilerine staj ve iş başvurularında yardım eden bir kariyer asistanısın." },
                new { role = "user", content = istem }
            }
        };
        if (jsonIste)
            govde["response_format"] = new { type = "json_object" };

        using var istek = new HttpRequestMessage(HttpMethod.Post, $"{_adres}/chat/completions")
        {
            Content = JsonContent.Create(govde)
        };
        istek.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _apiAnahtari);

        HttpResponseMessage cevap;
        try
        {
            cevap = await Http.SendAsync(istek);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            throw new YapayZekaException($"{_ad} servisine bağlanılamadı. İnternet bağlantınızı kontrol edin.", ex);
        }

        var icerik = await cevap.Content.ReadAsStringAsync();
        if (!cevap.IsSuccessStatusCode)
        {
            var neden = (int)cevap.StatusCode switch
            {
                401 or 403 => "API anahtarı geçersiz. appsettings.local.json dosyasını kontrol edin.",
                404 => $"'{_model}' modeli bulunamadı. Ayar dosyasındaki model adını kontrol edin.",
                429 => "Ücretsiz kullanım sınırına ulaşıldı. Bir dakika bekleyip tekrar deneyin.",
                _ => $"Servis hata döndürdü ({(int)cevap.StatusCode})."
            };
            throw new YapayZekaException($"{neden}\n\nServisin mesajı: {HataMesajiOku(icerik)}");
        }

        try
        {
            using var belge = JsonDocument.Parse(icerik);
            return belge.RootElement.GetProperty("choices")[0]
                .GetProperty("message").GetProperty("content").GetString()?.Trim() ?? string.Empty;
        }
        catch (Exception ex)
        {
            throw new YapayZekaException("Yapay zekadan boş veya beklenmeyen bir cevap geldi.", ex);
        }
    }
}
