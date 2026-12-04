using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Veteriner_Kliniği.Models;
using Veteriner_Kliniği.Servisler;

namespace Veteriner_Kliniği.Controllers;

[Authorize]
public class AşıController : Controller
{
    private readonly Aşı_Servisi _aşı_servisi;
    private readonly Erişim_Servisi _erişim;

    public AşıController(Aşı_Servisi aşı_servisi, Erişim_Servisi erişim)
    {
        _aşı_servisi = aşı_servisi;
        _erişim = erişim;
    }

    public async Task<IActionResult> Index(int? hayvan_id, string? ara)
    {
        var satırlar = await _aşı_servisi.listele(User, hayvan_id, ara);

        ViewBag.yaklaşanlar = await _aşı_servisi.yaklaşan_aşılar(User, Aşı_Servisi.yakın_gün);
        ViewBag.hayvan_id = hayvan_id;
        ViewBag.ara = ara;
        await hayvanları_doldur(hayvan_id);
        return View(satırlar);
    }

    [HttpGet]
    public async Task<IActionResult> Ekle(int? hayvan_id)
    {
        var kayıt = new Aşı_Kaydı();
        if (hayvan_id.HasValue)
        {
            kayıt.evcil_hayvan_id = hayvan_id.Value;
        }

        await hayvanları_doldur(hayvan_id);
        return View(kayıt);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Ekle([Bind("evcil_hayvan_id,aşı_adı,yapıldığı_tarih,sonraki_doz_tarihi,açıklama")] Aşı_Kaydı kayıt)
    {
        hayvan_seçimini_denetle(kayıt);

        if (!ModelState.IsValid)
        {
            await hayvanları_doldur(kayıt.evcil_hayvan_id);
            return View(kayıt);
        }

        var sonuç = await _aşı_servisi.ekle(User, kayıt);
        if (!sonuç.başarılı_mı)
        {
            if (sonuç.tür == Sonuç_Türü.Bulunamadı)
            {
                return NotFound();
            }

            if (sonuç.tür == Sonuç_Türü.Yetkisiz)
            {
                return Forbid();
            }

            ModelState.AddModelError(string.Empty, sonuç.mesaj);
            await hayvanları_doldur(kayıt.evcil_hayvan_id);
            return View(kayıt);
        }

        TempData["başarı"] = sonuç.mesaj;
        return RedirectToAction("Detay", "Hayvan", new { id = kayıt.evcil_hayvan_id });
    }

    [HttpGet]
    public async Task<IActionResult> Düzenle(int id)
    {
        var kayıt = await _aşı_servisi.getir(User, id);
        if (kayıt == null)
        {
            return NotFound();
        }

        await hayvanları_doldur(kayıt.evcil_hayvan_id);
        return View(kayıt);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Düzenle(int id, [Bind("id,evcil_hayvan_id,aşı_adı,yapıldığı_tarih,sonraki_doz_tarihi,açıklama")] Aşı_Kaydı kayıt)
    {
        var mevcut = await _aşı_servisi.getir(User, id);
        if (mevcut == null)
        {
            return NotFound();
        }

        kayıt.id = id;
        hayvan_seçimini_denetle(kayıt);

        if (!ModelState.IsValid)
        {
            await hayvanları_doldur(kayıt.evcil_hayvan_id);
            return View(kayıt);
        }

        var sonuç = await _aşı_servisi.güncelle(User, id, kayıt);
        if (!sonuç.başarılı_mı)
        {
            if (sonuç.tür == Sonuç_Türü.Bulunamadı)
            {
                return NotFound();
            }

            if (sonuç.tür == Sonuç_Türü.Yetkisiz)
            {
                return Forbid();
            }

            ModelState.AddModelError(string.Empty, sonuç.mesaj);
            await hayvanları_doldur(kayıt.evcil_hayvan_id);
            return View(kayıt);
        }

        TempData["başarı"] = sonuç.mesaj;
        return RedirectToAction("Detay", "Hayvan", new { id = kayıt.evcil_hayvan_id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Sil(int id, int? hayvan_id)
    {
        var sonuç = await _aşı_servisi.sil(User, id);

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
        }
        else
        {
            TempData["hata"] = sonuç.mesaj;
        }

        if (hayvan_id.HasValue)
        {
            return RedirectToAction("Detay", "Hayvan", new { id = hayvan_id.Value });
        }

        return RedirectToAction(nameof(Index));
    }

    private void hayvan_seçimini_denetle(Aşı_Kaydı kayıt)
    {
        if (kayıt.evcil_hayvan_id == 0)
        {
            ModelState.Remove(nameof(kayıt.evcil_hayvan_id));
            ModelState.AddModelError(nameof(kayıt.evcil_hayvan_id), "Evcil Hayvan seçilmelidir.");
        }
    }

    private async Task hayvanları_doldur(int? seçili)
    {
        var personel_mi = User.IsInRole(Roller.admin) || User.IsInRole(Roller.veteriner);

        var hayvanlar = await _erişim.hayvanlar(User)
            .Include(h => h.sahip)
            .OrderBy(h => h.ad)
            .ToListAsync();

        ViewBag.hayvanlar = hayvanlar
            .Select(h => new SelectListItem(
                personel_mi ? h.ad + " (" + h.sahip?.tam_ad + ")" : h.ad + " - " + h.tür,
                h.id.ToString(),
                h.id == seçili))
            .ToList();
    }
}
