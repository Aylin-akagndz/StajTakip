using System.Text.Json;
using StajTakip.Business.Istisnalar;

namespace StajTakip.Business.YapayZeka;

/// <summary>
/// Ayarları programın yanındaki appsettings.local.json dosyasından okur.
/// Bu dosya .gitignore'da olduğu için API anahtarı GitHub'a gitmez.
/// </summary>
public static class YapayZekaAyarlari
{
    public const string DosyaAdi = "appsettings.local.json";

    private static IYapayZekaServisi? _servis;

    public static string DosyaYolu => Path.Combine(AppContext.BaseDirectory, DosyaAdi);

    /// <summary>Ayar dosyasına göre doğru sağlayıcıyı oluşturur (Factory).</summary>
    public static IYapayZekaServisi Servis => _servis ??= Olustur();

    private static IYapayZekaServisi Olustur()
    {
        if (!File.Exists(DosyaYolu))
            throw new YapayZekaException(
                $"Yapay zeka ayar dosyası bulunamadı:\n{DosyaYolu}\n\nREADME'deki adımlarla {DosyaAdi} dosyasını oluşturun.");

        try
        {
            using var belge = JsonDocument.Parse(File.ReadAllText(DosyaYolu));
            var yz = belge.RootElement.GetProperty("YapayZeka");
            var saglayici = Oku(yz, "Saglayici", "Gemini");

            // Ayar dosyasındaki "Saglayici" değerine göre uygun sınıf oluşturulur
            return saglayici.ToLowerInvariant() switch
            {
                "groq" => new OpenAiUyumluServis("Groq", "https://api.groq.com/openai/v1",
                    AnahtarOku(yz, "GroqApiKey"), Oku(yz, "GroqModel", "llama-3.3-70b-versatile")),
                "ollama" => new OllamaServisi(Oku(yz, "OllamaAdres", "http://localhost:11434"), Oku(yz, "OllamaModel", "gemma3:4b")),
                _ => new GeminiServisi(AnahtarOku(yz, "GeminiApiKey"), Oku(yz, "GeminiModel", "gemini-flash-latest"))
            };
        }
        catch (YapayZekaException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new YapayZekaException($"{DosyaAdi} dosyası okunamadı. Biçimini kontrol edin.", ex);
        }
    }

    private static string AnahtarOku(JsonElement yz, string alan)
    {
        var anahtar = Oku(yz, alan, "");
        if (string.IsNullOrWhiteSpace(anahtar) || anahtar.StartsWith("BURAYA"))
            throw new YapayZekaException($"{DosyaAdi} dosyasındaki \"{alan}\" alanına API anahtarınızı yazın.");
        return anahtar.Trim();
    }

    private static string Oku(JsonElement yz, string alan, string varsayilan) =>
        yz.TryGetProperty(alan, out var deger) && deger.GetString() is { Length: > 0 } metin ? metin : varsayilan;
}
