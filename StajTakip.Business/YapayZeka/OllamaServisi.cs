using System.Net.Http.Json;
using System.Text.Json;
using StajTakip.Business.Istisnalar;

namespace StajTakip.Business.YapayZeka;

/// <summary>
/// Bilgisayarda yerel çalışan Ollama modeli ile çalışan sağlayıcı (internet ve API anahtarı gerekmez).
/// </summary>
public class OllamaServisi : YapayZekaServisiTemel
{
    private readonly string _adres;
    private readonly string _model;

    public OllamaServisi(string adres, string model)
    {
        _adres = adres.TrimEnd('/');
        _model = model;
    }

    public override string SaglayiciAdi => $"Ollama ({_model})";

    protected override async Task<string> MetinUretAsync(string istem, bool jsonIste)
    {
        var govde = new Dictionary<string, object>
        {
            ["model"] = _model,
            ["prompt"] = istem,
            ["stream"] = false
        };
        if (jsonIste)
            govde["format"] = "json";

        try
        {
            var cevap = await Http.PostAsJsonAsync($"{_adres}/api/generate", govde);
            cevap.EnsureSuccessStatusCode();
            using var belge = JsonDocument.Parse(await cevap.Content.ReadAsStringAsync());
            return belge.RootElement.GetProperty("response").GetString()?.Trim() ?? string.Empty;
        }
        catch (Exception ex) when (ex is not YapayZekaException)
        {
            throw new YapayZekaException($"Ollama'ya ulaşılamadı ({_adres}). Ollama'nın çalıştığından emin olun.", ex);
        }
    }
}
