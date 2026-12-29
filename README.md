# Staj ve İş Başvuru Takip Sistemi

Üniversite öğrencilerinin staj ve iş başvurularını tek bir yerden takip etmesini sağlayan, yapay zeka destekli bir masaüstü uygulaması.

> Fırat Üniversitesi Teknoloji Fakültesi, Yazılım Mühendisliği Bölümü
> YMH219 Nesne Tabanlı Programlama dersi dönem projesi (2026-2027 Güz)

## Özellikler

- **Kullanıcı hesabı:** Kayıt ve giriş (şifreler PBKDF2 ile özetlenerek saklanır)
- **Şirketler, ilanlar, başvurular, mülakatlar ve belgeler** için ekleme, listeleme, güncelleme ve silme işlemleri
- **Staj ve iş başvuruları** için ayrı alanlar (staj tarihleri, zorunlu staj, maaş beklentisi, pozisyon seviyesi)
- **Durum takibi:** Taslak, Gönderildi, İnceleniyor, Mülakat, Teklif, Kabul, Red, Geri çekildi. Her değişiklik geçmişe kaydedilir.
- **Ana panel:** Özet kartlar, durum dağılımı grafiği, yaklaşan mülakatlar ve dönüş bekleyen başvurular için hatırlatma
- **Yapay zeka:**
  - İlan metnini maddeler halinde özetleme
  - CV ile ilanın uyumunu 0-100 arası puanlama, güçlü ve eksik yönleri listeleme
  - CV'ye ve ilana göre kişiselleştirilmiş ön yazı oluşturma
- **Raporlama:** Her listeyi başlıklı ve sayfa numaralı PDF olarak kaydetme, Excel'e aktarma ve yazdırma

## Kullanılan teknolojiler

| Alan | Teknoloji |
|---|---|
| Dil ve ortam | C#, .NET 10, Visual Studio 2026, Windows Forms |
| Arayüz | DevExpress WinForms 26.2 (Ribbon, GridControl, ChartControl, LayoutControl, XtraPrinting) |
| Veritabanı | SQLite, Entity Framework Core 10 |
| Yapay zeka | Groq API (openai/gpt-oss-120b). Google Gemini ve yerel Ollama da desteklenir. |
| Kurulum | Inno Setup 6 |

## Mimari

Proje dört katmandan oluşur:

```
StajTakip.slnx
├── StajTakip.Entities     -> Varlık sınıfları, enum'lar, IDogrulanabilir arayüzü
├── StajTakip.DataAccess   -> AppDbContext (EF Core + SQLite), generic Repository<T>
├── StajTakip.Business     -> Servisler, doğrulama, özel exception'lar, yapay zeka servisleri
└── StajTakip.UI           -> DevExpress formları, liste ekranları, raporlama
```

Kullanılan OOP kavramlarından bazıları:

- **Soyut sınıflar:** `BaseEntity`, `Basvuru`, `ServisTemel<T>`, `ListeKontrolTemel<T, TServis>`, `DuzenleFormTemel`, `YapayZekaServisiTemel`
- **Kalıtım ve çok biçimlilik:** `StajBasvurusu` ve `IsBasvurusu` (`OzetGetir()`, `Dogrula()`, `HatirlatmaGunu`); `GeminiServisi`, `OpenAiUyumluServis` (Groq) ve `OllamaServisi`
- **Arayüzler:** `IRepository<T>`, `IDogrulanabilir`, `IYapayZekaServisi`, `IYenilenebilir`
- **Generic yapılar:** `Repository<T> where T : BaseEntity`, `ServisTemel<T>`, `EnumDoldur<TEnum>()`
- **Kapsülleme:** `Basvuru.Durum` alanı yalnızca `DurumDegistir()` metoduyla değişir ve her değişiklik geçmişe yazılır.
- **İstisna yönetimi:** `DogrulamaException`, `IslemException`, `KayitBulunamadiException`, `YapayZekaException`

## Kurulum ve çalıştırma

### Gereksinimler
- Windows 10/11 (x64)
- Visual Studio 2026 (.NET masaüstü geliştirme iş yükü) veya .NET 10 SDK
- DevExpress WinForms 26.2 (deneme sürümü yeterlidir)

### Kaynak koddan çalıştırma
```powershell
git clone https://github.com/Aylin-akagndz/StajTakip.git
cd StajTakip
dotnet build
dotnet run --project StajTakip.UI
```
Veritabanı ilk açılışta `%LocalAppData%\StajTakip\staj_takip.db` konumunda otomatik oluşturulur ve örnek şirketler eklenir.

### Yapay zeka ayarı
1. [console.groq.com](https://console.groq.com) adresinden ücretsiz bir API anahtarı alın.
2. `StajTakip.UI/appsettings.ornek.json` dosyasını aynı klasöre `appsettings.local.json` adıyla kopyalayın.
3. `GroqApiKey` alanına anahtarınızı yazın.

Kurulumla (setup.exe) yüklenen sürümde ayar dosyası `%LocalAppData%\StajTakip\appsettings.local.json` konumuna konur.

> `appsettings.local.json` dosyası `.gitignore` içindedir. API anahtarı repoya yüklenmez.

### Kurulum dosyası (setup.exe) oluşturma
```powershell
dotnet publish StajTakip.UI -c Release -r win-x64 --self-contained true -o publish
```
Ardından `kurulum/StajTakip.iss` dosyasını Inno Setup ile açıp **Compile**'a basın. Kurulum dosyası `kurulum/cikti/StajTakip_Kurulum.exe` konumunda oluşur.

## Notlar
- DevExpress'in deneme sürümü kullanıldığı için PDF çıktılarında değerlendirme filigranı görünür.
- Bu projenin geliştirilmesinde yapay zeka araçlarından (Claude) kod yazımı ve dokümantasyon için yardım alınmıştır.

## Geliştirici
Aylin Akagündüz – Fırat Üniversitesi Yazılım Mühendisliği
