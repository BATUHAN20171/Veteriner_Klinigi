using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Veteriner_Kliniği.Models;
using Veteriner_Kliniği.Veri;
using Veteriner_Kliniği.Yardımcılar;

namespace Veteriner_Kliniği.Servisler;

public class Veteriner_Saatleri
{
    public Veteriner veteriner { get; set; } = null!;
    public List<DateTime> saatler { get; set; } = new();
}

public class Randevu_Servisi
{
    public const int adım_dakika = 15;

    private readonly Uygulama_Context _context;
    private readonly Erişim_Servisi _erişim;

    public Randevu_Servisi(Uygulama_Context context, Erişim_Servisi erişim)
    {
        _context = context;
        _erişim = erişim;
    }

    public static Gün gün_bul(DateTime tarih)
    {
        return tarih.DayOfWeek == DayOfWeek.Sunday ? Gün.Pazar : (Gün)(int)tarih.DayOfWeek;
    }

    private static DateTime saniyesiz(DateTime tarih)
    {
        return new DateTime(tarih.Year, tarih.Month, tarih.Day, tarih.Hour, tarih.Minute, 0);
    }

    private static bool sadece_veteriner_mi(ClaimsPrincipal kullanıcı)
    {
        return kullanıcı.IsInRole(Roller.veteriner) && !kullanıcı.IsInRole(Roller.admin);
    }

    private static bool personel_mi(ClaimsPrincipal kullanıcı)
    {
        return kullanıcı.IsInRole(Roller.admin) || kullanıcı.IsInRole(Roller.veteriner);
    }

    private IQueryable<Randevu> detaylı_sorgu(ClaimsPrincipal kullanıcı)
    {
        return _erişim.randevular(kullanıcı)
            .Include(r => r.evcil_hayvan).ThenInclude(h => h!.sahip)
            .Include(r => r.hizmet)
            .Include(r => r.veteriner)
            .Include(r => r.muayene_notu);
    }

    public async Task<List<Randevu>> listele(ClaimsPrincipal kullanıcı, Randevu_Durumu? durum = null, DateTime? ilk_tarih = null, DateTime? son_tarih = null, int? veteriner_id = null, int? evcil_hayvan_id = null)
    {
        var sorgu = detaylı_sorgu(kullanıcı);

        if (durum.HasValue)
        {
            sorgu = sorgu.Where(r => r.durum == durum.Value);
        }

        if (ilk_tarih.HasValue)
        {
            var ilk = ilk_tarih.Value.Date;
            sorgu = sorgu.Where(r => r.başlangıç >= ilk);
        }

        if (son_tarih.HasValue)
        {
            var sınır = son_tarih.Value.Date.AddDays(1);
            sorgu = sorgu.Where(r => r.başlangıç < sınır);
        }

        if (veteriner_id.HasValue)
        {
            sorgu = sorgu.Where(r => r.veteriner_id == veteriner_id.Value);
        }

        if (evcil_hayvan_id.HasValue)
        {
            sorgu = sorgu.Where(r => r.evcil_hayvan_id == evcil_hayvan_id.Value);
        }

        return await sorgu.OrderByDescending(r => r.başlangıç).ToListAsync();
    }

    public async Task<Randevu?> getir(ClaimsPrincipal kullanıcı, int id)
    {
        return await detaylı_sorgu(kullanıcı).FirstOrDefaultAsync(r => r.id == id);
    }

    public async Task<List<Veteriner>> hizmeti_veren_veterinerler(int hizmet_id)
    {
        return await _context.veterinerler
            .Include(v => v.uzmanlıklar)
            .Include(v => v.müsaitlikler)
            .AsSplitQuery()
            .Where(v => v.hizmetler.Any(h => h.id == hizmet_id))
            .OrderBy(v => v.ad).ThenBy(v => v.soyad)
            .ToListAsync();
    }

    public async Task<string?> çakışma_nedeni(int evcil_hayvan_id, int hizmet_id, int veteriner_id, DateTime başlangıç, int? hariç_tutulan = null)
    {
        var hizmet = await _context.hizmetler.FirstOrDefaultAsync(h => h.id == hizmet_id);
        if (hizmet == null || !hizmet.aktif_mi)
        {
            return "Seçilen hizmet şu an verilmiyor.";
        }

        var veteriner = await _context.veterinerler
            .Include(v => v.hizmetler)
            .Include(v => v.müsaitlikler)
            .AsSplitQuery()
            .FirstOrDefaultAsync(v => v.id == veteriner_id);
        if (veteriner == null)
        {
            return "Seçilen veteriner bulunamadı.";
        }

        var bitiş = başlangıç.AddMinutes(hizmet.süre_dakika);

        if (başlangıç <= DateTime.Now)
        {
            return "Geçmiş bir tarih ya da saat için randevu alınamaz.";
        }

        if (bitiş.Date != başlangıç.Date)
        {
            return "Randevu başladığı gün içinde bitmelidir.";
        }

        if (!veteriner.hizmetler.Any(h => h.id == hizmet_id))
        {
            return hizmet.ad + " hizmetini " + veteriner.tam_ad + " vermiyor.";
        }

        var gün = gün_bul(başlangıç);
        var başlangıç_saati = TimeOnly.FromDateTime(başlangıç);
        var bitiş_saati = TimeOnly.FromDateTime(bitiş);

        var klinik_saati = await _context.çalışma_saatleri.FirstOrDefaultAsync(c => c.gün == gün);
        if (klinik_saati == null || !klinik_saati.açık_mı)
        {
            return "Klinik " + Biçim.gün_adı(başlangıç) + " günleri kapalı.";
        }

        if (başlangıç_saati < klinik_saati.açılış || bitiş_saati > klinik_saati.kapanış)
        {
            return "Klinik bu gün " + Biçim.saat(klinik_saati.açılış) + " - " + Biçim.saat(klinik_saati.kapanış) + " saatleri arasında açık. Seçilen hizmet " + hizmet.süre_dakika + " dakika sürüyor.";
        }

        var müsait_mi = veteriner.müsaitlikler.Any(m => m.gün == gün && m.başlangıç <= başlangıç_saati && m.bitiş >= bitiş_saati);
        if (!müsait_mi)
        {
            var o_günkü_saatler = veteriner.müsaitlikler.Where(m => m.gün == gün).OrderBy(m => m.başlangıç).ToList();
            if (o_günkü_saatler.Count == 0)
            {
                return veteriner.tam_ad + " " + Biçim.gün_adı(başlangıç) + " günleri çalışmıyor.";
            }

            var aralıklar = string.Join(", ", o_günkü_saatler.Select(m => Biçim.saat(m.başlangıç) + " - " + Biçim.saat(m.bitiş)));
            return veteriner.tam_ad + " bu gün yalnızca " + aralıklar + " saatleri arasında müsait. Seçilen hizmet " + hizmet.süre_dakika + " dakika sürüyor.";
        }

        var hariç_id = hariç_tutulan ?? 0;

        var çakışan = await _context.randevular
            .Where(r => r.veteriner_id == veteriner_id && r.id != hariç_id
                && (r.durum == Randevu_Durumu.Bekliyor || r.durum == Randevu_Durumu.Onaylandı)
                && r.başlangıç < bitiş && r.bitiş > başlangıç)
            .OrderBy(r => r.başlangıç)
            .FirstOrDefaultAsync();
        if (çakışan != null)
        {
            return veteriner.tam_ad + " " + Biçim.saat(çakışan.başlangıç) + " - " + Biçim.saat(çakışan.bitiş) + " arasında başka bir randevuda. Lütfen başka bir saat seçiniz.";
        }

        var hayvan_dolu_mu = await _context.randevular
            .AnyAsync(r => r.evcil_hayvan_id == evcil_hayvan_id && r.id != hariç_id
                && (r.durum == Randevu_Durumu.Bekliyor || r.durum == Randevu_Durumu.Onaylandı)
                && r.başlangıç < bitiş && r.bitiş > başlangıç);
        if (hayvan_dolu_mu)
        {
            return "Bu hayvanın aynı saatlerde başka bir randevusu var.";
        }

        return null;
    }

    public async Task<List<Veteriner_Saatleri>> uygun_saatler(int hizmet_id, DateTime tarih, int? veteriner_id = null)
    {
        return await uygun_saatler(hizmet_id, tarih, veteriner_id, null);
    }

    public async Task<List<Veteriner_Saatleri>> uygun_saatler(int hizmet_id, DateTime tarih, int? veteriner_id, int? hariç_tutulan)
    {
        var sonuç = new List<Veteriner_Saatleri>();

        var hizmet = await _context.hizmetler.FirstOrDefaultAsync(h => h.id == hizmet_id && h.aktif_mi);
        if (hizmet == null)
        {
            return sonuç;
        }

        var gün = gün_bul(tarih);
        var klinik_saati = await _context.çalışma_saatleri.FirstOrDefaultAsync(c => c.gün == gün);
        if (klinik_saati == null || !klinik_saati.açık_mı)
        {
            return sonuç;
        }

        var veterinerler = await hizmeti_veren_veterinerler(hizmet_id);
        if (veteriner_id.HasValue)
        {
            veterinerler = veterinerler.Where(v => v.id == veteriner_id.Value).ToList();
        }

        var gün_başı = tarih.Date;
        var gün_sonu = gün_başı.AddDays(1);
        var veteriner_idleri = veterinerler.Select(v => v.id).ToList();
        var hariç_id = hariç_tutulan ?? 0;

        var o_günkü_randevular = await _context.randevular
            .Where(r => veteriner_idleri.Contains(r.veteriner_id) && r.id != hariç_id
                && (r.durum == Randevu_Durumu.Bekliyor || r.durum == Randevu_Durumu.Onaylandı)
                && r.başlangıç < gün_sonu && r.bitiş > gün_başı)
            .ToListAsync();

        foreach (var veteriner in veterinerler)
        {
            var saatler = new List<DateTime>();

            foreach (var müsaitlik in veteriner.müsaitlikler.Where(m => m.gün == gün).OrderBy(m => m.başlangıç))
            {
                var ilk_saat = müsaitlik.başlangıç > klinik_saati.açılış ? müsaitlik.başlangıç : klinik_saati.açılış;
                var son_saat = müsaitlik.bitiş < klinik_saati.kapanış ? müsaitlik.bitiş : klinik_saati.kapanış;

                var aday = gün_başı.Add(ilk_saat.ToTimeSpan());
                var sınır = gün_başı.Add(son_saat.ToTimeSpan());

                while (aday.AddMinutes(hizmet.süre_dakika) <= sınır)
                {
                    var aday_bitiş = aday.AddMinutes(hizmet.süre_dakika);
                    var dolu_mu = o_günkü_randevular.Any(r => r.veteriner_id == veteriner.id && r.başlangıç < aday_bitiş && r.bitiş > aday);

                    if (aday > DateTime.Now && !dolu_mu && !saatler.Contains(aday))
                    {
                        saatler.Add(aday);
                    }

                    aday = aday.AddMinutes(adım_dakika);
                }
            }

            if (saatler.Count > 0)
            {
                sonuç.Add(new Veteriner_Saatleri { veteriner = veteriner, saatler = saatler.OrderBy(s => s).ToList() });
            }
        }

        return sonuç;
    }

    public async Task<Sonuç<Randevu>> oluştur(ClaimsPrincipal kullanıcı, int evcil_hayvan_id, int hizmet_id, int veteriner_id, DateTime başlangıç, string? sahip_notu)
    {
        if (sadece_veteriner_mi(kullanıcı))
        {
            return Sonuç<Randevu>.hata(Sonuç_Türü.Yetkisiz, "Randevu talebini hayvan sahibi oluşturur.");
        }

        var hayvan = await _erişim.hayvanlar(kullanıcı).FirstOrDefaultAsync(h => h.id == evcil_hayvan_id);
        if (hayvan == null)
        {
            return Sonuç<Randevu>.hata(Sonuç_Türü.Bulunamadı, "Evcil hayvan bulunamadı.");
        }

        var hizmet = await _context.hizmetler.FirstOrDefaultAsync(h => h.id == hizmet_id);
        if (hizmet == null)
        {
            return Sonuç<Randevu>.hata(Sonuç_Türü.Bulunamadı, "Hizmet bulunamadı.");
        }

        if (!hizmet.aktif_mi)
        {
            return Sonuç<Randevu>.hata(Sonuç_Türü.Geçersiz, hizmet.ad + " hizmeti şu an verilmiyor.");
        }

        if (!await _context.veterinerler.AnyAsync(v => v.id == veteriner_id))
        {
            return Sonuç<Randevu>.hata(Sonuç_Türü.Bulunamadı, "Veteriner bulunamadı.");
        }

        başlangıç = saniyesiz(başlangıç);

        var neden = await çakışma_nedeni(evcil_hayvan_id, hizmet_id, veteriner_id, başlangıç);
        if (neden != null)
        {
            return Sonuç<Randevu>.hata(Sonuç_Türü.Çakışma, neden);
        }

        var randevu = new Randevu
        {
            evcil_hayvan_id = evcil_hayvan_id,
            hizmet_id = hizmet_id,
            veteriner_id = veteriner_id,
            başlangıç = başlangıç,
            bitiş = başlangıç.AddMinutes(hizmet.süre_dakika),
            süre_dakika = hizmet.süre_dakika,
            ücret = hizmet.ücret,
            durum = Randevu_Durumu.Bekliyor,
            sahip_notu = string.IsNullOrWhiteSpace(sahip_notu) ? null : sahip_notu.Trim()
        };

        _context.randevular.Add(randevu);
        await _context.SaveChangesAsync();

        return Sonuç<Randevu>.başarılı(randevu, "Randevu talebiniz alındı. Veteriner onayladığında durumu güncellenecek.");
    }

    public async Task<Sonuç<Randevu>> güncelle(ClaimsPrincipal kullanıcı, int id, int evcil_hayvan_id, int hizmet_id, int veteriner_id, DateTime başlangıç, string? sahip_notu)
    {
        if (sadece_veteriner_mi(kullanıcı))
        {
            return Sonuç<Randevu>.hata(Sonuç_Türü.Yetkisiz, "Randevuyu hayvan sahibi değiştirebilir.");
        }

        var randevu = await _erişim.randevular(kullanıcı).FirstOrDefaultAsync(r => r.id == id);
        if (randevu == null)
        {
            return Sonuç<Randevu>.hata(Sonuç_Türü.Bulunamadı, "Randevu bulunamadı.");
        }

        if ((randevu.durum != Randevu_Durumu.Bekliyor && randevu.durum != Randevu_Durumu.Onaylandı) || randevu.başlangıç <= DateTime.Now)
        {
            return Sonuç<Randevu>.hata(Sonuç_Türü.Geçersiz, "Yalnızca ileri tarihli, bekleyen ya da onaylanmış randevular değiştirilebilir.");
        }

        if (!await _erişim.hayvanlar(kullanıcı).AnyAsync(h => h.id == evcil_hayvan_id))
        {
            return Sonuç<Randevu>.hata(Sonuç_Türü.Bulunamadı, "Evcil hayvan bulunamadı.");
        }

        var hizmet = await _context.hizmetler.FirstOrDefaultAsync(h => h.id == hizmet_id);
        if (hizmet == null)
        {
            return Sonuç<Randevu>.hata(Sonuç_Türü.Bulunamadı, "Hizmet bulunamadı.");
        }

        if (!hizmet.aktif_mi)
        {
            return Sonuç<Randevu>.hata(Sonuç_Türü.Geçersiz, hizmet.ad + " hizmeti şu an verilmiyor.");
        }

        başlangıç = saniyesiz(başlangıç);

        var neden = await çakışma_nedeni(evcil_hayvan_id, hizmet_id, veteriner_id, başlangıç, id);
        if (neden != null)
        {
            return Sonuç<Randevu>.hata(Sonuç_Türü.Çakışma, neden);
        }

        randevu.evcil_hayvan_id = evcil_hayvan_id;
        randevu.hizmet_id = hizmet_id;
        randevu.veteriner_id = veteriner_id;
        randevu.başlangıç = başlangıç;
        randevu.bitiş = başlangıç.AddMinutes(hizmet.süre_dakika);
        randevu.süre_dakika = hizmet.süre_dakika;
        randevu.ücret = hizmet.ücret;
        randevu.sahip_notu = string.IsNullOrWhiteSpace(sahip_notu) ? null : sahip_notu.Trim();
        randevu.durum = Randevu_Durumu.Bekliyor;
        randevu.red_nedeni = null;

        await _context.SaveChangesAsync();

        return Sonuç<Randevu>.başarılı(randevu, "Randevu güncellendi. Değişiklikten sonra yeniden onay bekleniyor.");
    }

    public async Task<Sonuç<Randevu>> onayla(ClaimsPrincipal kullanıcı, int id)
    {
        if (!personel_mi(kullanıcı))
        {
            return Sonuç<Randevu>.hata(Sonuç_Türü.Yetkisiz, "Randevuyu yalnızca veteriner ya da yönetici onaylayabilir.");
        }

        var randevu = await _erişim.randevular(kullanıcı).FirstOrDefaultAsync(r => r.id == id);
        if (randevu == null)
        {
            return Sonuç<Randevu>.hata(Sonuç_Türü.Bulunamadı, "Randevu bulunamadı.");
        }

        if (randevu.durum != Randevu_Durumu.Bekliyor)
        {
            return Sonuç<Randevu>.hata(Sonuç_Türü.Geçersiz, "Yalnızca bekleyen randevular onaylanabilir. Bu randevunun durumu: " + randevu.durum + ".");
        }

        if (randevu.başlangıç <= DateTime.Now)
        {
            return Sonuç<Randevu>.hata(Sonuç_Türü.Geçersiz, "Saati geçmiş bir randevu onaylanamaz.");
        }

        randevu.durum = Randevu_Durumu.Onaylandı;
        await _context.SaveChangesAsync();

        return Sonuç<Randevu>.başarılı(randevu, "Randevu onaylandı.");
    }

    public async Task<Sonuç<Randevu>> reddet(ClaimsPrincipal kullanıcı, int id, string? neden)
    {
        if (!personel_mi(kullanıcı))
        {
            return Sonuç<Randevu>.hata(Sonuç_Türü.Yetkisiz, "Randevuyu yalnızca veteriner ya da yönetici reddedebilir.");
        }

        if (string.IsNullOrWhiteSpace(neden))
        {
            return Sonuç<Randevu>.hata(Sonuç_Türü.Geçersiz, "Reddetme nedeni yazılmalıdır.");
        }

        var randevu = await _erişim.randevular(kullanıcı).FirstOrDefaultAsync(r => r.id == id);
        if (randevu == null)
        {
            return Sonuç<Randevu>.hata(Sonuç_Türü.Bulunamadı, "Randevu bulunamadı.");
        }

        if (randevu.durum != Randevu_Durumu.Bekliyor && randevu.durum != Randevu_Durumu.Onaylandı)
        {
            return Sonuç<Randevu>.hata(Sonuç_Türü.Geçersiz, "Bu randevu reddedilemez. Randevunun durumu: " + randevu.durum + ".");
        }

        neden = neden.Trim();
        randevu.durum = Randevu_Durumu.Reddedildi;
        randevu.red_nedeni = neden.Length > 300 ? neden.Substring(0, 300) : neden;
        await _context.SaveChangesAsync();

        return Sonuç<Randevu>.başarılı(randevu, "Randevu reddedildi.");
    }

    public async Task<Sonuç<Randevu>> iptal_et(ClaimsPrincipal kullanıcı, int id)
    {
        if (sadece_veteriner_mi(kullanıcı))
        {
            return Sonuç<Randevu>.hata(Sonuç_Türü.Yetkisiz, "Veterinerler randevuyu iptal etmek yerine reddedebilir.");
        }

        var randevu = await _erişim.randevular(kullanıcı).FirstOrDefaultAsync(r => r.id == id);
        if (randevu == null)
        {
            return Sonuç<Randevu>.hata(Sonuç_Türü.Bulunamadı, "Randevu bulunamadı.");
        }

        if (randevu.durum != Randevu_Durumu.Bekliyor && randevu.durum != Randevu_Durumu.Onaylandı)
        {
            return Sonuç<Randevu>.hata(Sonuç_Türü.Geçersiz, "Bu randevu iptal edilemez. Randevunun durumu: " + randevu.durum + ".");
        }

        if (randevu.başlangıç <= DateTime.Now)
        {
            return Sonuç<Randevu>.hata(Sonuç_Türü.Geçersiz, "Saati geçmiş bir randevu iptal edilemez.");
        }

        randevu.durum = Randevu_Durumu.İptal;
        await _context.SaveChangesAsync();

        return Sonuç<Randevu>.başarılı(randevu, "Randevu iptal edildi.");
    }

    public async Task<Sonuç<Randevu>> muayene_notu_kaydet(ClaimsPrincipal kullanıcı, int id, Muayene_Notu not)
    {
        if (!personel_mi(kullanıcı))
        {
            return Sonuç<Randevu>.hata(Sonuç_Türü.Yetkisiz, "Muayene notunu veteriner girer.");
        }

        var randevu = await _erişim.randevular(kullanıcı)
            .Include(r => r.muayene_notu)
            .Include(r => r.evcil_hayvan)
            .FirstOrDefaultAsync(r => r.id == id);
        if (randevu == null)
        {
            return Sonuç<Randevu>.hata(Sonuç_Türü.Bulunamadı, "Randevu bulunamadı.");
        }

        if (randevu.durum == Randevu_Durumu.Tamamlandı && randevu.muayene_notu != null)
        {
            randevu.muayene_notu.tanı = not.tanı.Trim();
            randevu.muayene_notu.tedavi = not.tedavi;
            randevu.muayene_notu.açıklama = not.açıklama;
            randevu.muayene_notu.ölçülen_kilo = not.ölçülen_kilo;

            if (not.ölçülen_kilo.HasValue)
            {
                randevu.evcil_hayvan!.kilo = not.ölçülen_kilo.Value;
            }

            await _context.SaveChangesAsync();
            return Sonuç<Randevu>.başarılı(randevu, "Muayene notu güncellendi.");
        }

        if (randevu.durum != Randevu_Durumu.Onaylandı)
        {
            return Sonuç<Randevu>.hata(Sonuç_Türü.Geçersiz, "Muayene notu yalnızca onaylanmış randevulara girilebilir.");
        }

        if (randevu.başlangıç > DateTime.Now)
        {
            return Sonuç<Randevu>.hata(Sonuç_Türü.Geçersiz, "Randevu saati gelmeden muayene notu girilemez.");
        }

        randevu.muayene_notu = new Muayene_Notu
        {
            randevu_id = randevu.id,
            tanı = not.tanı.Trim(),
            tedavi = not.tedavi,
            açıklama = not.açıklama,
            ölçülen_kilo = not.ölçülen_kilo,
            eklenme_tarihi = DateTime.Now
        };
        randevu.durum = Randevu_Durumu.Tamamlandı;

        if (not.ölçülen_kilo.HasValue)
        {
            randevu.evcil_hayvan!.kilo = not.ölçülen_kilo.Value;
        }

        await _context.SaveChangesAsync();

        return Sonuç<Randevu>.başarılı(randevu, "Randevu tamamlandı, muayene notu kaydedildi.");
    }

    public async Task<Sonuç<Randevu>> sil(ClaimsPrincipal kullanıcı, int id)
    {
        if (!kullanıcı.IsInRole(Roller.admin))
        {
            return Sonuç<Randevu>.hata(Sonuç_Türü.Yetkisiz, "Randevuyu yalnızca yönetici silebilir.");
        }

        var randevu = await _context.randevular.FirstOrDefaultAsync(r => r.id == id);
        if (randevu == null)
        {
            return Sonuç<Randevu>.hata(Sonuç_Türü.Bulunamadı, "Randevu bulunamadı.");
        }

        _context.randevular.Remove(randevu);
        await _context.SaveChangesAsync();

        return Sonuç<Randevu>.başarılı(randevu, "Randevu silindi.");
    }
}
