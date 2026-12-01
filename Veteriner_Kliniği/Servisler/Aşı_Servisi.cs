using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Veteriner_Kliniği.Models;
using Veteriner_Kliniği.Veri;
using Veteriner_Kliniği.Yardımcılar;

namespace Veteriner_Kliniği.Servisler;

public class Aşı_Satırı
{
    public Aşı_Kaydı kayıt { get; set; } = null!;
    public string durum { get; set; } = "";
    public int? kalan_gün { get; set; }
}

public class Aşı_Takvimi
{
    public Evcil_Hayvan hayvan { get; set; } = null!;
    public List<Aşı_Satırı> geçmiş { get; set; } = new();
    public List<Aşı_Satırı> yaklaşan { get; set; } = new();
}

public class Aşı_Servisi
{
    public const int yakın_gün = 30;

    private readonly Uygulama_Context _context;
    private readonly Erişim_Servisi _erişim;

    public Aşı_Servisi(Uygulama_Context context, Erişim_Servisi erişim)
    {
        _context = context;
        _erişim = erişim;
    }

    public static string durum_bul(Aşı_Kaydı kayıt, IEnumerable<Aşı_Kaydı> hayvanın_kayıtları)
    {
        if (!kayıt.sonraki_doz_tarihi.HasValue)
        {
            return "Tek doz";
        }

        var yenilendi_mi = hayvanın_kayıtları.Any(a => a.id != kayıt.id
            && Biçim.aynı_mı(a.aşı_adı, kayıt.aşı_adı)
            && a.yapıldığı_tarih > kayıt.yapıldığı_tarih);
        if (yenilendi_mi)
        {
            return "Yenilendi";
        }

        var kalan = (kayıt.sonraki_doz_tarihi.Value.Date - DateTime.Today).Days;
        if (kalan < 0)
        {
            return "Gecikti";
        }

        return kalan <= yakın_gün ? "Yaklaşıyor" : "Planlandı";
    }

    private static Aşı_Satırı satır_oluştur(Aşı_Kaydı kayıt, IEnumerable<Aşı_Kaydı> hayvanın_kayıtları)
    {
        return new Aşı_Satırı
        {
            kayıt = kayıt,
            durum = durum_bul(kayıt, hayvanın_kayıtları),
            kalan_gün = kayıt.sonraki_doz_tarihi.HasValue ? (kayıt.sonraki_doz_tarihi.Value.Date - DateTime.Today).Days : null
        };
    }

    public Aşı_Takvimi takvim(Evcil_Hayvan hayvan)
    {
        var kayıtlar = hayvan.aşı_kayıtları;
        var satırlar = kayıtlar
            .OrderByDescending(a => a.yapıldığı_tarih)
            .Select(a => satır_oluştur(a, kayıtlar))
            .ToList();

        return new Aşı_Takvimi
        {
            hayvan = hayvan,
            geçmiş = satırlar,
            yaklaşan = satırlar
                .Where(s => s.durum == "Gecikti" || s.durum == "Yaklaşıyor" || s.durum == "Planlandı")
                .OrderBy(s => s.kayıt.sonraki_doz_tarihi)
                .ToList()
        };
    }

    public async Task<Aşı_Takvimi?> takvim_getir(ClaimsPrincipal kullanıcı, int hayvan_id)
    {
        var hayvan = await _erişim.hayvanlar(kullanıcı)
            .Include(h => h.aşı_kayıtları)
            .Include(h => h.sahip)
            .FirstOrDefaultAsync(h => h.id == hayvan_id);

        return hayvan == null ? null : takvim(hayvan);
    }

    public async Task<List<Aşı_Takvimi>> takvimler(ClaimsPrincipal kullanıcı, string? hayvan_adı = null)
    {
        var hayvanlar = await _erişim.hayvanlar(kullanıcı)
            .Include(h => h.aşı_kayıtları)
            .Include(h => h.sahip)
            .OrderBy(h => h.ad)
            .ToListAsync();

        if (!string.IsNullOrWhiteSpace(hayvan_adı))
        {
            hayvanlar = hayvanlar.Where(h => Biçim.aynı_mı(h.ad, hayvan_adı)).ToList();
        }

        return hayvanlar.Select(takvim).ToList();
    }

    public async Task<List<Aşı_Satırı>> yaklaşan_aşılar(ClaimsPrincipal kullanıcı, int gün)
    {
        var sınır = DateTime.Today.AddDays(gün);

        var hayvanlar = await _erişim.hayvanlar(kullanıcı)
            .Include(h => h.aşı_kayıtları)
            .Include(h => h.sahip)
            .Where(h => h.aşı_kayıtları.Any(a => a.sonraki_doz_tarihi != null && a.sonraki_doz_tarihi <= sınır))
            .ToListAsync();

        return hayvanlar
            .SelectMany(h => takvim(h).yaklaşan)
            .Where(s => s.kayıt.sonraki_doz_tarihi <= sınır)
            .OrderBy(s => s.kayıt.sonraki_doz_tarihi)
            .ToList();
    }

    public async Task<List<Aşı_Satırı>> listele(ClaimsPrincipal kullanıcı, int? hayvan_id = null, string? ara = null)
    {
        var sorgu = _erişim.hayvanlar(kullanıcı)
            .Include(h => h.aşı_kayıtları)
            .Include(h => h.sahip)
            .AsQueryable();

        if (hayvan_id.HasValue)
        {
            sorgu = sorgu.Where(h => h.id == hayvan_id.Value);
        }

        var hayvanlar = await sorgu.ToListAsync();

        var satırlar = hayvanlar.SelectMany(h => takvim(h).geçmiş);

        if (!string.IsNullOrWhiteSpace(ara))
        {
            var aranan = ara.Trim();
            satırlar = satırlar.Where(s => Biçim.türkçe.CompareInfo.IndexOf(s.kayıt.aşı_adı, aranan, System.Globalization.CompareOptions.IgnoreCase) >= 0
                || Biçim.türkçe.CompareInfo.IndexOf(s.kayıt.evcil_hayvan!.ad, aranan, System.Globalization.CompareOptions.IgnoreCase) >= 0);
        }

        return satırlar.OrderByDescending(s => s.kayıt.yapıldığı_tarih).ToList();
    }

    public async Task<Aşı_Kaydı?> getir(ClaimsPrincipal kullanıcı, int id)
    {
        return await _erişim.aşı_kayıtları(kullanıcı)
            .Include(a => a.evcil_hayvan)
            .FirstOrDefaultAsync(a => a.id == id);
    }

    public async Task<Aşı_Satırı> satır_getir(Aşı_Kaydı kayıt)
    {
        var hayvanın_kayıtları = await _context.aşı_kayıtları
            .Where(a => a.evcil_hayvan_id == kayıt.evcil_hayvan_id)
            .ToListAsync();

        return satır_oluştur(kayıt, hayvanın_kayıtları);
    }

    private static string? tarih_hatası(Aşı_Kaydı kayıt)
    {
        if (kayıt.yapıldığı_tarih.Date > DateTime.Today)
        {
            return "Aşının yapıldığı tarih ileri bir tarih olamaz.";
        }

        if (kayıt.sonraki_doz_tarihi.HasValue && kayıt.sonraki_doz_tarihi.Value.Date <= kayıt.yapıldığı_tarih.Date)
        {
            return "Sonraki doz tarihi, aşının yapıldığı tarihten sonra olmalıdır.";
        }

        return null;
    }

    public async Task<Sonuç<Aşı_Kaydı>> ekle(ClaimsPrincipal kullanıcı, Aşı_Kaydı kayıt)
    {
        if (!await _erişim.hayvanlar(kullanıcı).AnyAsync(h => h.id == kayıt.evcil_hayvan_id))
        {
            return Sonuç<Aşı_Kaydı>.hata(Sonuç_Türü.Bulunamadı, "Evcil hayvan bulunamadı.");
        }

        var hata_mesajı = tarih_hatası(kayıt);
        if (hata_mesajı != null)
        {
            return Sonuç<Aşı_Kaydı>.hata(Sonuç_Türü.Geçersiz, hata_mesajı);
        }

        var yeni = new Aşı_Kaydı
        {
            evcil_hayvan_id = kayıt.evcil_hayvan_id,
            aşı_adı = kayıt.aşı_adı.Trim(),
            yapıldığı_tarih = kayıt.yapıldığı_tarih.Date,
            sonraki_doz_tarihi = kayıt.sonraki_doz_tarihi?.Date,
            açıklama = string.IsNullOrWhiteSpace(kayıt.açıklama) ? null : kayıt.açıklama.Trim()
        };

        _context.aşı_kayıtları.Add(yeni);
        await _context.SaveChangesAsync();

        return Sonuç<Aşı_Kaydı>.başarılı(yeni, "Aşı kaydı eklendi.");
    }

    public async Task<Sonuç<Aşı_Kaydı>> güncelle(ClaimsPrincipal kullanıcı, int id, Aşı_Kaydı yeni)
    {
        var kayıt = await getir(kullanıcı, id);
        if (kayıt == null)
        {
            return Sonuç<Aşı_Kaydı>.hata(Sonuç_Türü.Bulunamadı, "Aşı kaydı bulunamadı.");
        }

        if (kayıt.evcil_hayvan_id != yeni.evcil_hayvan_id && !await _erişim.hayvanlar(kullanıcı).AnyAsync(h => h.id == yeni.evcil_hayvan_id))
        {
            return Sonuç<Aşı_Kaydı>.hata(Sonuç_Türü.Bulunamadı, "Evcil hayvan bulunamadı.");
        }

        var hata_mesajı = tarih_hatası(yeni);
        if (hata_mesajı != null)
        {
            return Sonuç<Aşı_Kaydı>.hata(Sonuç_Türü.Geçersiz, hata_mesajı);
        }

        kayıt.evcil_hayvan_id = yeni.evcil_hayvan_id;
        kayıt.aşı_adı = yeni.aşı_adı.Trim();
        kayıt.yapıldığı_tarih = yeni.yapıldığı_tarih.Date;
        kayıt.sonraki_doz_tarihi = yeni.sonraki_doz_tarihi?.Date;
        kayıt.açıklama = string.IsNullOrWhiteSpace(yeni.açıklama) ? null : yeni.açıklama.Trim();

        await _context.SaveChangesAsync();

        return Sonuç<Aşı_Kaydı>.başarılı(kayıt, "Aşı kaydı güncellendi.");
    }

    public async Task<Sonuç<Aşı_Kaydı>> sil(ClaimsPrincipal kullanıcı, int id)
    {
        var kayıt = await getir(kullanıcı, id);
        if (kayıt == null)
        {
            return Sonuç<Aşı_Kaydı>.hata(Sonuç_Türü.Bulunamadı, "Aşı kaydı bulunamadı.");
        }

        _context.aşı_kayıtları.Remove(kayıt);
        await _context.SaveChangesAsync();

        return Sonuç<Aşı_Kaydı>.başarılı(kayıt, "Aşı kaydı silindi.");
    }
}
