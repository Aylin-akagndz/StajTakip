using Microsoft.EntityFrameworkCore;
using StajTakip.Entities;

namespace StajTakip.DataAccess;

public class AppDbContext : DbContext
{
    public DbSet<Kullanici> Kullanicilar => Set<Kullanici>();
    public DbSet<Sirket> Sirketler => Set<Sirket>();
    public DbSet<Ilan> Ilanlar => Set<Ilan>();
    public DbSet<Basvuru> Basvurular => Set<Basvuru>();
    public DbSet<StajBasvurusu> StajBasvurulari => Set<StajBasvurusu>();
    public DbSet<IsBasvurusu> IsBasvurulari => Set<IsBasvurusu>();
    public DbSet<Mulakat> Mulakatlar => Set<Mulakat>();
    public DbSet<Belge> Belgeler => Set<Belge>();
    public DbSet<DurumGecmisi> DurumGecmisleri => Set<DurumGecmisi>();

    public AppDbContext() { }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    /// <summary>
    /// Veritabanı dosyası: %LocalAppData%\StajTakip\staj_takip.db
    /// (Program Files yazılabilir olmadığı için setup sonrası da sorunsuz çalışır.)
    /// </summary>
    public static string VeritabaniYolu
    {
        get
        {
            var klasor = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "StajTakip");
            Directory.CreateDirectory(klasor);
            return Path.Combine(klasor, "staj_takip.db");
        }
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
            optionsBuilder.UseSqlite($"Data Source={VeritabaniYolu}");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Enum'lar veritabanında okunabilir olsun diye metin olarak saklanır
        modelBuilder.Entity<Ilan>().Property(i => i.Tur).HasConversion<string>();
        modelBuilder.Entity<Ilan>().Property(i => i.CalismaSekli).HasConversion<string>();
        modelBuilder.Entity<Basvuru>().Property(b => b.Durum).HasConversion<string>();
        modelBuilder.Entity<Mulakat>().Property(m => m.Tur).HasConversion<string>();
        modelBuilder.Entity<Belge>().Property(b => b.Tur).HasConversion<string>();
        modelBuilder.Entity<Kullanici>().Property(k => k.Rol).HasConversion<string>();
        modelBuilder.Entity<DurumGecmisi>().Property(d => d.EskiDurum).HasConversion<string>();
        modelBuilder.Entity<DurumGecmisi>().Property(d => d.YeniDurum).HasConversion<string>();

        // Kullanıcı
        modelBuilder.Entity<Kullanici>(e =>
        {
            e.ToTable("Kullanici");
            e.Property(k => k.AdSoyad).HasMaxLength(100).IsRequired();
            e.Property(k => k.Eposta).HasMaxLength(150).IsRequired();
            e.HasIndex(k => k.Eposta).IsUnique();
        });

        // Şirket 1 - N İlan
        modelBuilder.Entity<Sirket>(e =>
        {
            e.ToTable("Sirket");
            e.Property(s => s.Ad).HasMaxLength(150).IsRequired();
            e.HasMany(s => s.Ilanlar).WithOne(i => i.Sirket)
             .HasForeignKey(i => i.SirketId).OnDelete(DeleteBehavior.Restrict);
        });

        // İlan 1 - N Başvuru
        modelBuilder.Entity<Ilan>(e =>
        {
            e.ToTable("Ilan");
            e.Property(i => i.Baslik).HasMaxLength(200).IsRequired();
            e.HasMany(i => i.Basvurular).WithOne(b => b.Ilan)
             .HasForeignKey(b => b.IlanId).OnDelete(DeleteBehavior.Restrict);
        });

        // Başvuru: kalıtım (TPH) -> tek tablo, "BasvuruTipi" sütunu türü belirler
        modelBuilder.Entity<Basvuru>(e =>
        {
            e.ToTable("Basvuru");
            e.HasDiscriminator<string>("BasvuruTipi")
             .HasValue<StajBasvurusu>("Staj")
             .HasValue<IsBasvurusu>("Is");

            e.HasOne(b => b.Kullanici).WithMany(k => k.Basvurular)
             .HasForeignKey(b => b.KullaniciId).OnDelete(DeleteBehavior.Cascade);

            e.HasMany(b => b.Mulakatlar).WithOne(m => m.Basvuru)
             .HasForeignKey(m => m.BasvuruId).OnDelete(DeleteBehavior.Cascade);

            e.HasMany(b => b.DurumGecmisleri).WithOne(d => d.Basvuru)
             .HasForeignKey(d => d.BasvuruId).OnDelete(DeleteBehavior.Cascade);

            // Başvuru N - N Belge (ara tablo: BasvuruBelge)
            e.HasMany(b => b.Belgeler).WithMany(bl => bl.Basvurular)
             .UsingEntity(j => j.ToTable("BasvuruBelge"));
        });

        modelBuilder.Entity<IsBasvurusu>().Property(b => b.MaasBeklentisi).HasConversion<double?>();

        modelBuilder.Entity<Mulakat>().ToTable("Mulakat");
        modelBuilder.Entity<DurumGecmisi>().ToTable("DurumGecmisi");

        modelBuilder.Entity<Belge>(e =>
        {
            e.ToTable("Belge");
            e.Property(b => b.Ad).HasMaxLength(150).IsRequired();
            e.HasOne(b => b.Kullanici).WithMany(k => k.Belgeler)
             .HasForeignKey(b => b.KullaniciId).OnDelete(DeleteBehavior.Cascade);
        });
    }
}
