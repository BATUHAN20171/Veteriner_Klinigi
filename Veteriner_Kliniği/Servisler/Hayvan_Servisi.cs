using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Veteriner_Kliniği.Models;
using Veteriner_Kliniği.Veri;

namespace Veteriner_Kliniği.Servisler;

public class Hayvan_Servisi
{
    private readonly Uygulama_Context _context;
    private readonly Erişim_Servisi _erişim;

    public Hayvan_Servisi(Uygulama_Context context, Erişim_Servisi erişim)
    {
        _context = context;
        _erişim = erişim;
    }

    private static bool sadece_veteriner_mi(ClaimsPrincipal kullanıcı)
    {
        return kullanıcı.IsInRole(Roller.veteriner) && !kullanıcı.IsInRole(Roller.admin);
    }

    public async Task<List<Evcil_Hayvan>> listele(ClaimsPrincipal kullanıcı, string? tür = null, string? ara = null, string? sahip_id = null)
    {
        var sorgu = _erişim.hayvanlar(kullanıcı).Include(h => h.sahip).AsQueryable();

        if (!string.IsNullOrEmpty(sahip_id))
        {
            sorgu = sorgu.Where(h => h.sahip_id == sahip_id);
        }

        var hayvanlar = await sorgu.OrderBy(h => h.ad).ToListAsync();

        if (!string.IsNullOrWhiteSpace(tür))
        {
            var liste = new List<Evcil_Hayvan>();
            foreach (var h in hayvanlar)
            {
                if (Yardımcılar.Biçim.aynı_mı(h.tür, tür))
                {
                    liste.Add(h);
                }
            }
            hayvanlar = liste;
        }

        if (!string.IsNullOrWhiteSpace(ara))
        {
            string aranan = ara.Trim();
            var karşılaştırıcı = Yardımcılar.Biçim.türkçe.CompareInfo;
            var seçenek = System.Globalization.CompareOptions.IgnoreCase;
            List<Evcil_Hayvan> bulunanlar = new List<Evcil_Hayvan>();

            foreach (var h in hayvanlar)
            {
                bool bulundu = false;

                if (karşılaştırıcı.IndexOf(h.ad, aranan, seçenek) >= 0)
                {
                    bulundu = true;
                }
                if (h.ırk != null && karşılaştırıcı.IndexOf(h.ırk, aranan, seçenek) >= 0)
                {
                    bulundu = true;
                }
                if (h.sahip != null && karşılaştırıcı.IndexOf(h.sahip.tam_ad, aranan, seçenek) >= 0)
                {
                    bulundu = true;
                }

                if (bulundu)
                {
                    bulunanlar.Add(h);
                }
            }

            hayvanlar = bulunanlar;
        }

        return hayvanlar;
    }

    public async Task<Evcil_Hayvan?> getir(ClaimsPrincipal kullanıcı, int id)
    {
        return await _erişim.hayvanlar(kullanıcı)
            .Include(h => h.sahip)
            .FirstOrDefaultAsync(h => h.id == id);
    }

    public async Task<List<string>> türler(ClaimsPrincipal kullanıcı)
    {
        var türler = await _erişim.hayvanlar(kullanıcı).Select(h => h.tür).Distinct().ToListAsync();
        return türler.OrderBy(t => t, StringComparer.Create(Yardımcılar.Biçim.türkçe, true)).ToList();
    }

    public async Task<Sonuç<Evcil_Hayvan>> ekle(ClaimsPrincipal kullanıcı, Evcil_Hayvan hayvan)
    {
        if (sadece_veteriner_mi(kullanıcı))
        {
            return Sonuç<Evcil_Hayvan>.hata(Sonuç_Türü.Yetkisiz, "Veterinerler evcil hayvan kaydı açamaz.");
        }

        if (kullanıcı.IsInRole(Roller.admin))
        {
            if (string.IsNullOrEmpty(hayvan.sahip_id) || !await _context.Users.AnyAsync(k => k.Id == hayvan.sahip_id))
            {
                return Sonuç<Evcil_Hayvan>.hata(Sonuç_Türü.Geçersiz, "Hayvan sahibi seçilmelidir.");
            }
        }
        else
        {
            hayvan.sahip_id = Erişim_Servisi.kullanıcı_id(kullanıcı);
        }

        if (hayvan.doğum_tarihi.Date > DateTime.Today)
        {
            return Sonuç<Evcil_Hayvan>.hata(Sonuç_Türü.Geçersiz, "Doğum tarihi ileri bir tarih olamaz.");
        }

        hayvan.id = 0;
        hayvan.ad = hayvan.ad.Trim();
        hayvan.tür = hayvan.tür.Trim();
        hayvan.doğum_tarihi = hayvan.doğum_tarihi.Date;

        _context.evcil_hayvanlar.Add(hayvan);
        await _context.SaveChangesAsync();

        return Sonuç<Evcil_Hayvan>.başarılı(hayvan, hayvan.ad + " kaydedildi.");
    }

    public async Task<Sonuç<Evcil_Hayvan>> güncelle(ClaimsPrincipal kullanıcı, int id, Evcil_Hayvan yeni, bool fotoğrafı_da_güncelle = false)
    {
        if (sadece_veteriner_mi(kullanıcı))
        {
            return Sonuç<Evcil_Hayvan>.hata(Sonuç_Türü.Yetkisiz, "Veterinerler evcil hayvan bilgilerini değiştiremez.");
        }

        var hayvan = await _erişim.hayvanlar(kullanıcı).FirstOrDefaultAsync(h => h.id == id);
        if (hayvan == null)
        {
            return Sonuç<Evcil_Hayvan>.hata(Sonuç_Türü.Bulunamadı, "Evcil hayvan bulunamadı.");
        }

        if (yeni.doğum_tarihi.Date > DateTime.Today)
        {
            return Sonuç<Evcil_Hayvan>.hata(Sonuç_Türü.Geçersiz, "Doğum tarihi ileri bir tarih olamaz.");
        }

        if (kullanıcı.IsInRole(Roller.admin) && !string.IsNullOrEmpty(yeni.sahip_id) && yeni.sahip_id != hayvan.sahip_id)
        {
            if (!await _context.Users.AnyAsync(k => k.Id == yeni.sahip_id))
            {
                return Sonuç<Evcil_Hayvan>.hata(Sonuç_Türü.Geçersiz, "Seçilen hayvan sahibi bulunamadı.");
            }

            hayvan.sahip_id = yeni.sahip_id;
        }

        hayvan.ad = yeni.ad.Trim();
        hayvan.tür = yeni.tür.Trim();
        hayvan.ırk = yeni.ırk;
        hayvan.doğum_tarihi = yeni.doğum_tarihi.Date;
        hayvan.kilo = yeni.kilo;
        hayvan.cinsiyet = yeni.cinsiyet;

        if (fotoğrafı_da_güncelle)
        {
            hayvan.fotoğraf_yolu = yeni.fotoğraf_yolu;
        }

        await _context.SaveChangesAsync();

        return Sonuç<Evcil_Hayvan>.başarılı(hayvan, hayvan.ad + " güncellendi.");
    }

    public async Task<Sonuç<Evcil_Hayvan>> sil(ClaimsPrincipal kullanıcı, int id)
    {
        if (sadece_veteriner_mi(kullanıcı))
        {
            return Sonuç<Evcil_Hayvan>.hata(Sonuç_Türü.Yetkisiz, "Veterinerler evcil hayvan kaydını silemez.");
        }

        var hayvan = await _erişim.hayvanlar(kullanıcı).FirstOrDefaultAsync(h => h.id == id);
        if (hayvan == null)
        {
            return Sonuç<Evcil_Hayvan>.hata(Sonuç_Türü.Bulunamadı, "Evcil hayvan bulunamadı.");
        }

        DateTime şimdi = DateTime.Now;
        bool aktif_randevu_var_mı = await _context.randevular.AnyAsync(r => r.evcil_hayvan_id == id
            && (r.durum == Randevu_Durumu.Bekliyor || r.durum == Randevu_Durumu.Onaylandı)
            && r.başlangıç > şimdi);
        if (aktif_randevu_var_mı)
        {
            return Sonuç<Evcil_Hayvan>.hata(Sonuç_Türü.Çakışma, hayvan.ad + " için ileri tarihli aktif bir randevu var. Önce randevuyu iptal ediniz.");
        }

        _context.evcil_hayvanlar.Remove(hayvan);
        await _context.SaveChangesAsync();

        return Sonuç<Evcil_Hayvan>.başarılı(hayvan, hayvan.ad + " silindi.");
    }
}
