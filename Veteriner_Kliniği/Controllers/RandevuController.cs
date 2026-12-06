using System.Globalization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Veteriner_Kliniği.Görünüm_Modelleri;
using Veteriner_Kliniği.Models;
using Veteriner_Kliniği.Servisler;
using Veteriner_Kliniği.Veri;
using Veteriner_Kliniği.Yardımcılar;

namespace Veteriner_Kliniği.Controllers;

[Authorize]
public class RandevuController : Controller
{
    private readonly Randevu_Servisi _randevu_servisi;
    private readonly Erişim_Servisi _erişim;
    private readonly Uygulama_Context _context;

    public RandevuController(Randevu_Servisi randevu_servisi, Erişim_Servisi erişim, Uygulama_Context context)
    {
        _randevu_servisi = randevu_servisi;
        _erişim = erişim;
        _context = context;
    }

    public async Task<IActionResult> Index(string? durum, DateTime? ilk_tarih, DateTime? son_tarih, int? veteriner_id)
    {
        Randevu_Durumu? seçili_durum = null;
        foreach (var değer in Enum.GetValues<Randevu_Durumu>())
        {
            if (Biçim.aynı_mı(değer.ToString(), durum))
            {
                seçili_durum = değer;
            }
        }

        if (!User.IsInRole(Roller.admin))
        {
            veteriner_id = null;
        }

        var randevular = await _randevu_servisi.listele(User, seçili_durum, ilk_tarih, son_tarih, veteriner_id);

        ViewBag.durum = seçili_durum?.ToString();
        ViewBag.ilk_tarih = ilk_tarih;
        ViewBag.son_tarih = son_tarih;
        ViewBag.veteriner_id = veteriner_id;

        if (User.IsInRole(Roller.admin))
        {
            var veterinerler = await _context.veterinerler.OrderBy(v => v.ad).ThenBy(v => v.soyad).ToListAsync();
            ViewBag.veterinerler = new SelectList(veterinerler, "id", "tam_ad", veteriner_id);
        }

        return View(randevular);
    }

    public async Task<IActionResult> Detay(int id)
    {
        var randevu = await _randevu_servisi.getir(User, id);
        if (randevu == null)
        {
            return NotFound();
        }

        return View(randevu);
    }

    [HttpGet]
    public async Task<IActionResult> Ekle(int? hayvan_id, int? hizmet_id, int? veteriner_id)
    {
        if (sadece_veteriner_mi())
        {
            return Forbid();
        }

        var form = new Randevu_Formu
        {
            evcil_hayvan_id = hayvan_id,
            hizmet_id = hizmet_id,
            veteriner_id = veteriner_id,
            tarih = DateTime.Today.AddDays(1)
        };
        await seçenekleri_doldur(hizmet_id);
        return View(form);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Ekle(Randevu_Formu form)
    {
        if (sadece_veteriner_mi())
        {
            return Forbid();
        }

        var başlangıç = başlangıç_bul(form);
        if (ModelState.IsValid && başlangıç == null)
        {
            ModelState.AddModelError(nameof(form.saat), "Saat SS:dd biçiminde olmalıdır.");
        }

        if (!ModelState.IsValid)
        {
            await seçenekleri_doldur(form.hizmet_id);
            return View(form);
        }

        var sonuç = await _randevu_servisi.oluştur(User, form.evcil_hayvan_id!.Value, form.hizmet_id!.Value, form.veteriner_id!.Value, başlangıç!.Value, form.sahip_notu);
        if (!sonuç.başarılı_mı)
        {
            if (sonuç.tür == Sonuç_Türü.Yetkisiz)
            {
                return Forbid();
            }

            ModelState.AddModelError(string.Empty, sonuç.mesaj);
            await seçenekleri_doldur(form.hizmet_id);
            return View(form);
        }

        TempData["başarı"] = sonuç.mesaj;
        return RedirectToAction(nameof(Detay), new { id = sonuç.veri!.id });
    }

    [HttpGet]
    public async Task<IActionResult> Düzenle(int id)
    {
        if (sadece_veteriner_mi())
        {
            return Forbid();
        }

        var randevu = await _randevu_servisi.getir(User, id);
        if (randevu == null)
        {
            return NotFound();
        }

        if (!değiştirilebilir_mi(randevu))
        {
            TempData["hata"] = "Bu randevu artık değiştirilemez.";
            return RedirectToAction(nameof(Detay), new { id });
        }

        var form = new Randevu_Formu
        {
            id = randevu.id,
            evcil_hayvan_id = randevu.evcil_hayvan_id,
            hizmet_id = randevu.hizmet_id,
            veteriner_id = randevu.veteriner_id,
            tarih = randevu.başlangıç.Date,
            saat = Biçim.saat(randevu.başlangıç),
            sahip_notu = randevu.sahip_notu
        };
        await seçenekleri_doldur(randevu.hizmet_id);
        return View(form);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Düzenle(int id, Randevu_Formu form)
    {
        if (sadece_veteriner_mi())
        {
            return Forbid();
        }

        var randevu = await _randevu_servisi.getir(User, id);
        if (randevu == null)
        {
            return NotFound();
        }

        form.id = id;
        var başlangıç = başlangıç_bul(form);
        if (ModelState.IsValid && başlangıç == null)
        {
            ModelState.AddModelError(nameof(form.saat), "Saat SS:dd biçiminde olmalıdır.");
        }

        if (!ModelState.IsValid)
        {
            await seçenekleri_doldur(form.hizmet_id);
            return View(form);
        }

        var sonuç = await _randevu_servisi.güncelle(User, id, form.evcil_hayvan_id!.Value, form.hizmet_id!.Value, form.veteriner_id!.Value, başlangıç!.Value, form.sahip_notu);
        if (!sonuç.başarılı_mı)
        {
            if (sonuç.tür == Sonuç_Türü.Yetkisiz)
            {
                return Forbid();
            }

            ModelState.AddModelError(string.Empty, sonuç.mesaj);
            await seçenekleri_doldur(form.hizmet_id);
            return View(form);
        }

        TempData["başarı"] = sonuç.mesaj;
        return RedirectToAction(nameof(Detay), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = Roller.admin_ve_veteriner)]
    public async Task<IActionResult> Onayla(int id)
    {
        return sonuca_göre_dön(await _randevu_servisi.onayla(User, id), id);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = Roller.admin_ve_veteriner)]
    public async Task<IActionResult> Reddet(int id, string? red_nedeni)
    {
        return sonuca_göre_dön(await _randevu_servisi.reddet(User, id, red_nedeni), id);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> İptal(int id)
    {
        return sonuca_göre_dön(await _randevu_servisi.iptal_et(User, id), id);
    }

    [HttpGet]
    [Authorize(Roles = Roller.admin_ve_veteriner)]
    public async Task<IActionResult> Muayene(int id)
    {
        var randevu = await _randevu_servisi.getir(User, id);
        if (randevu == null)
        {
            return NotFound();
        }

        ViewBag.randevu = randevu;

        if (randevu.durum == Randevu_Durumu.Tamamlandı && randevu.muayene_notu != null)
        {
            return View(randevu.muayene_notu);
        }

        if (randevu.durum != Randevu_Durumu.Onaylandı)
        {
            TempData["hata"] = "Muayene notu yalnızca onaylanmış randevulara girilebilir.";
            return RedirectToAction(nameof(Detay), new { id });
        }

        if (randevu.başlangıç > DateTime.Now)
        {
            TempData["hata"] = "Randevu saati gelmeden muayene notu girilemez.";
            return RedirectToAction(nameof(Detay), new { id });
        }

        return View(new Muayene_Notu { randevu_id = id, ölçülen_kilo = randevu.evcil_hayvan?.kilo });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = Roller.admin_ve_veteriner)]
    public async Task<IActionResult> Muayene(int id, [Bind("tanı,tedavi,açıklama,ölçülen_kilo")] Muayene_Notu muayene)
    {
        var randevu = await _randevu_servisi.getir(User, id);
        if (randevu == null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            ViewBag.randevu = randevu;
            muayene.randevu_id = id;
            return View(muayene);
        }

        return sonuca_göre_dön(await _randevu_servisi.muayene_notu_kaydet(User, id, muayene), id);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = Roller.admin)]
    public async Task<IActionResult> Sil(int id)
    {
        return sonuca_göre_dön(await _randevu_servisi.sil(User, id), id, true);
    }

    private IActionResult sonuca_göre_dön(Sonuç<Randevu> sonuç, int id, bool silindi_mi = false)
    {
        if (sonuç.tür == Sonuç_Türü.Bulunamadı)
        {
            return NotFound();
        }

        if (sonuç.tür == Sonuç_Türü.Yetkisiz)
        {
            return Forbid();
        }

        if (sonuç.başarılı_mı)
        {
            TempData["başarı"] = sonuç.mesaj;
            if (silindi_mi)
            {
                return RedirectToAction(nameof(Index));
            }
            return RedirectToAction(nameof(Detay), new { id });
        }

        TempData["hata"] = sonuç.mesaj;
        return RedirectToAction(nameof(Detay), new { id });
    }

    private async Task seçenekleri_doldur(int? hizmet_id)
    {
        var personel_mi = User.IsInRole(Roller.admin) || User.IsInRole(Roller.veteriner);
        var hayvanlar = await _erişim.hayvanlar(User)
            .Include(h => h.sahip)
            .OrderBy(h => h.ad)
            .ToListAsync();

        var hayvan_listesi = new List<SelectListItem>();
        foreach (var hayvan in hayvanlar)
        {
            var metin = personel_mi ? hayvan.ad + " (" + hayvan.sahip?.tam_ad + ")" : hayvan.ad + " - " + hayvan.tür;
            hayvan_listesi.Add(new SelectListItem(metin, hayvan.id.ToString()));
        }
        ViewBag.hayvanlar = hayvan_listesi;

        var hizmetler = await _context.hizmetler
            .Where(h => h.aktif_mi || h.id == hizmet_id)
            .OrderBy(h => h.ad)
            .ToListAsync();

        var hizmet_listesi = new List<SelectListItem>();
        foreach (var hizmet in hizmetler)
        {
            var metin = hizmet.ad + " (" + hizmet.süre_dakika + " dk, " + Biçim.para(hizmet.ücret) + ")";
            hizmet_listesi.Add(new SelectListItem(metin, hizmet.id.ToString()));
        }
        ViewBag.hizmetler = hizmet_listesi;

        List<Veteriner> veterinerler;
        if (hizmet_id.HasValue)
        {
            veterinerler = await _randevu_servisi.hizmeti_veren_veterinerler(hizmet_id.Value);
        }
        else
        {
            veterinerler = await _context.veterinerler.OrderBy(v => v.ad).ThenBy(v => v.soyad).ToListAsync();
        }
        ViewBag.veterinerler = new SelectList(veterinerler, "id", "tam_ad");
    }

    private static DateTime? başlangıç_bul(Randevu_Formu form)
    {
        if (form.tarih == null || string.IsNullOrWhiteSpace(form.saat))
        {
            return null;
        }

        if (!TimeOnly.TryParseExact(form.saat, "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out var zaman))
        {
            return null;
        }

        return form.tarih.Value.Date + zaman.ToTimeSpan();
    }

    private static bool değiştirilebilir_mi(Randevu r)
    {
        return (r.durum == Randevu_Durumu.Bekliyor || r.durum == Randevu_Durumu.Onaylandı) && r.başlangıç > DateTime.Now;
    }

    private bool sadece_veteriner_mi()
    {
        return User.IsInRole(Roller.veteriner) && !User.IsInRole(Roller.admin);
    }
}
