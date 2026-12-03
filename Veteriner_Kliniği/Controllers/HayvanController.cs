using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Veteriner_Kliniği.Görünüm_Modelleri;
using Veteriner_Kliniği.Models;
using Veteriner_Kliniği.Servisler;

namespace Veteriner_Kliniği.Controllers;

[Authorize]
public class HayvanController : Controller
{
    private readonly Hayvan_Servisi _hayvan_servisi;
    private readonly Aşı_Servisi _aşı_servisi;
    private readonly Randevu_Servisi _randevu_servisi;
    private readonly Fotoğraf_Servisi _fotoğraf_servisi;
    private readonly UserManager<Kullanıcı> _kullanıcı_yöneticisi;

    public HayvanController(Hayvan_Servisi hayvan_servisi, Aşı_Servisi aşı_servisi, Randevu_Servisi randevu_servisi, Fotoğraf_Servisi fotoğraf_servisi, UserManager<Kullanıcı> kullanıcı_yöneticisi)
    {
        _hayvan_servisi = hayvan_servisi;
        _aşı_servisi = aşı_servisi;
        _randevu_servisi = randevu_servisi;
        _fotoğraf_servisi = fotoğraf_servisi;
        _kullanıcı_yöneticisi = kullanıcı_yöneticisi;
    }

    public async Task<IActionResult> Index(string? tür, string? ara)
    {
        var hayvanlar = await _hayvan_servisi.listele(User, tür, ara);

        ViewBag.türler = await _hayvan_servisi.türler(User);
        ViewBag.tür = tür;
        ViewBag.ara = ara;
        return View(hayvanlar);
    }

    public async Task<IActionResult> Detay(int id)
    {
        var hayvan = await _hayvan_servisi.getir(User, id);
        if (hayvan == null)
        {
            return NotFound();
        }

        var model = new Hayvan_Detay_Modeli
        {
            hayvan = hayvan,
            takvim = await _aşı_servisi.takvim_getir(User, id),
            randevular = await _randevu_servisi.listele(User, evcil_hayvan_id: id)
        };
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Ekle()
    {
        if (sadece_veteriner_mi())
        {
            return Forbid();
        }

        await sahipleri_doldur(null);
        return View(new Hayvan_Formu());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Ekle(Hayvan_Formu form)
    {
        if (sadece_veteriner_mi())
        {
            return Forbid();
        }

        if (User.IsInRole(Roller.admin) && string.IsNullOrEmpty(form.sahip_id))
        {
            ModelState.AddModelError(nameof(form.sahip_id), "Hayvanın sahibini seçiniz.");
        }

        if (!ModelState.IsValid)
        {
            await sahipleri_doldur(form.sahip_id);
            return View(form);
        }

        string? yeni_yol = null;
        if (form.fotoğraf != null)
        {
            var yükleme = await _fotoğraf_servisi.kaydet(form.fotoğraf);
            if (!yükleme.başarılı_mı)
            {
                ModelState.AddModelError(nameof(form.fotoğraf), yükleme.mesaj);
                await sahipleri_doldur(form.sahip_id);
                return View(form);
            }
            yeni_yol = yükleme.veri;
        }

        var hayvan = form.hayvana_çevir();
        hayvan.fotoğraf_yolu = yeni_yol;

        var sonuç = await _hayvan_servisi.ekle(User, hayvan);
        if (!sonuç.başarılı_mı)
        {
            _fotoğraf_servisi.sil(yeni_yol);

            if (sonuç.tür == Sonuç_Türü.Yetkisiz)
            {
                return Forbid();
            }

            ModelState.AddModelError(string.Empty, sonuç.mesaj);
            await sahipleri_doldur(form.sahip_id);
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

        var hayvan = await _hayvan_servisi.getir(User, id);
        if (hayvan == null)
        {
            return NotFound();
        }

        await sahipleri_doldur(hayvan.sahip_id);
        return View(Hayvan_Formu.forma_çevir(hayvan));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Düzenle(int id, Hayvan_Formu form)
    {
        if (sadece_veteriner_mi())
        {
            return Forbid();
        }

        var hayvan = await _hayvan_servisi.getir(User, id);
        if (hayvan == null)
        {
            return NotFound();
        }

        var eski_yol = hayvan.fotoğraf_yolu;
        form.id = id;
        form.fotoğraf_yolu = eski_yol;

        if (User.IsInRole(Roller.admin) && string.IsNullOrEmpty(form.sahip_id))
        {
            ModelState.AddModelError(nameof(form.sahip_id), "Hayvanın sahibini seçiniz.");
        }

        if (!ModelState.IsValid)
        {
            await sahipleri_doldur(form.sahip_id);
            return View(form);
        }

        var yeni_yol = eski_yol;
        var fotoğraf_değişti = false;
        string? yüklenen_yol = null;

        if (form.fotoğraf != null)
        {
            var yükleme = await _fotoğraf_servisi.kaydet(form.fotoğraf);
            if (!yükleme.başarılı_mı)
            {
                ModelState.AddModelError(nameof(form.fotoğraf), yükleme.mesaj);
                await sahipleri_doldur(form.sahip_id);
                return View(form);
            }
            yüklenen_yol = yükleme.veri;
            yeni_yol = yüklenen_yol;
            fotoğraf_değişti = true;
        }
        else if (form.fotoğrafı_kaldır && eski_yol != null)
        {
            yeni_yol = null;
            fotoğraf_değişti = true;
        }

        var yeni = form.hayvana_çevir();
        yeni.fotoğraf_yolu = yeni_yol;

        var sonuç = await _hayvan_servisi.güncelle(User, id, yeni, fotoğraf_değişti);
        if (!sonuç.başarılı_mı)
        {
            _fotoğraf_servisi.sil(yüklenen_yol);

            if (sonuç.tür == Sonuç_Türü.Bulunamadı)
            {
                return NotFound();
            }

            if (sonuç.tür == Sonuç_Türü.Yetkisiz)
            {
                return Forbid();
            }

            ModelState.AddModelError(string.Empty, sonuç.mesaj);
            await sahipleri_doldur(form.sahip_id);
            return View(form);
        }

        if (fotoğraf_değişti)
        {
            _fotoğraf_servisi.sil(eski_yol);
        }

        TempData["başarı"] = sonuç.mesaj;
        return RedirectToAction(nameof(Detay), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Sil(int id)
    {
        var sonuç = await _hayvan_servisi.sil(User, id);

        if (sonuç.tür == Sonuç_Türü.Bulunamadı)
        {
            return NotFound();
        }

        if (sonuç.tür == Sonuç_Türü.Yetkisiz)
        {
            return Forbid();
        }

        if (!sonuç.başarılı_mı)
        {
            TempData["hata"] = sonuç.mesaj;
            return RedirectToAction(nameof(Detay), new { id });
        }

        _fotoğraf_servisi.sil(sonuç.veri?.fotoğraf_yolu);
        TempData["başarı"] = sonuç.mesaj;
        return RedirectToAction(nameof(Index));
    }

    private async Task sahipleri_doldur(string? seçili)
    {
        if (!User.IsInRole(Roller.admin))
        {
            return;
        }

        var üyeler = await _kullanıcı_yöneticisi.GetUsersInRoleAsync(Roller.üye);
        ViewBag.sahipler = üyeler
            .OrderBy(k => k.ad)
            .ThenBy(k => k.soyad)
            .Select(k => new SelectListItem(k.tam_ad + " - " + k.Email, k.Id, k.Id == seçili))
            .ToList();
    }

    private bool sadece_veteriner_mi()
    {
        return User.IsInRole(Roller.veteriner) && !User.IsInRole(Roller.admin);
    }
}
