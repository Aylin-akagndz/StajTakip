using System.Net.Http.Json;
using System.Text.Json;
using StajTakip.Business.Istisnalar;

namespace StajTakip.Business.YapayZeka;

/// <summary>Google Gemini API (REST) ile çalışan sağlayıcı.</summary>
public class GeminiServisi : YapayZekaServisiTemel
{
    private readonly string _apiAnahtari;
    private readonly string _model;

    public GeminiServisi(string apiAnahtari, string model)
    {
        _apiAnahtari = apiAnahtari;
        _model = model;
    }

    public override string SaglayiciAdi => $"Google Gemini ({_model})";

    protected override async Task<string> MetinUretAsync(string istem, bool jsonIste)
    {
        var adres = $"https://generativelanguage.googleapis.com/v1beta/models/{_model}:generateContent";
        var govde = new
        {
            contents = new[] { new { parts = new[] { new { text = istem } } } },
            generationConfig = new
            {
                temperature = 0.4,
                responseMimeType = jsonIste ? "application/json" : "text/plain"
            }
        };

        using var istek = new HttpRequestMessage(HttpMethod.Post, adres) { Content = JsonContent.Create(govde) };
        istek.Headers.Add("x-goog-api-key", _apiAnahtari); // anahtar adreste değil, başlıkta gönderilir

        HttpResponseMessage cevap;
        try
        {
            cevap = await Http.SendAsync(istek);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            throw new YapayZekaException("Yapay zeka servisine bağlanılamadı. İnternet bağlantınızı kontrol edin.", ex);
        }

        var icerik = await cevap.Content.ReadAsStringAsync();
        if (!cevap.IsSuccessStatusCode)
        {
            var neden = (int)cevap.StatusCode switch
            {
                400 or 403 => "Google isteği reddetti (API anahtarı veya ayar sorunu).",
                404 => $"'{_model}' modeli bulunamadı. Ayar dosyasındaki model adını kontrol edin.",
                429 => "Ücretsiz kullanım sınırına ulaşıldı. Bir dakika bekleyip tekrar deneyin.",
                _ => $"Servis hata döndürdü ({(int)cevap.StatusCode})."
            };
            throw new YapayZekaException($"{neden}\n\nGoogle'ın mesajı: {HataMesajiOku(icerik)}");
        }

        try
        {
            using var belge = JsonDocument.Parse(icerik);
            return belge.RootElement.GetProperty("candidates")[0]
                .GetProperty("content").GetProperty("parts")[0]
                .GetProperty("text").GetString()?.Trim() ?? string.Empty;
        }
        catch (Exception ex)
        {
            throw new YapayZekaException("Yapay zekadan boş veya beklenmeyen bir cevap geldi.", ex);
        }
    }
}
