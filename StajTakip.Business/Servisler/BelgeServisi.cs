using StajTakip.DataAccess;
using StajTakip.DataAccess.Repositories;
using StajTakip.Entities;

namespace StajTakip.Business.Servisler;

public class BelgeServisi : ServisTemel<Belge>
{
    public BelgeServisi(AppDbContext context) : base(context, new Repository<Belge>(context)) { }
    public BelgeServisi() : this(new AppDbContext()) { }

    protected override string KayitAdi => "Belge";

    public override List<Belge> HepsiniGetir() =>
        Repo.Bul(b => b.KullaniciId == Oturum.KullaniciId).OrderByDescending(b => b.OlusturmaTarihi).ToList();

    public override void Ekle(Belge belge)
    {
        belge.KullaniciId = Oturum.KullaniciId;

        // Dosya seçildiyse ve metin dosyasıysa içeriği otomatik oku (yapay zeka için)
        if (string.IsNullOrWhiteSpace(belge.Icerik) && belge.DosyaYolu is not null
            && File.Exists(belge.DosyaYolu) && Path.GetExtension(belge.DosyaYolu).Equals(".txt", StringComparison.OrdinalIgnoreCase))
        {
            belge.Icerik = File.ReadAllText(belge.DosyaYolu);
        }

        base.Ekle(belge);
    }

    public Belge? SonCv() =>
        HepsiniGetir().FirstOrDefault(b => b.Tur == BelgeTuru.CV && !string.IsNullOrWhiteSpace(b.Icerik));
}
