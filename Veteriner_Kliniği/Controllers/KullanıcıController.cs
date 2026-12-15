using System.Globalization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Veteriner_Kliniği.Görünüm_Modelleri;
using Veteriner_Kliniği.Models;
using Veteriner_Kliniği.Servisler;
using Veteriner_Kliniği.Veri;
using Veteriner_Kliniği.Yardımcılar;

namespace Veteriner_Kliniği.Controllers;

[Authorize(Roles = Roller.admin)]
public class KullanıcıController : Controller
{
    private readonly UserManager<Kullanıcı> _kullanıcı_yöneticisi;
    private readonly Uygulama_Context _context;
    private readonly Fotoğraf_Servisi _fotoğraf_servisi;

    public KullanıcıController(UserManager<Kullanıcı> kullanıcı_yöneticisi, Uygulama_Context context, Fotoğraf_Servisi fotoğraf_servisi)
    {
        _kullanıcı_yöneticisi = kullanıcı_yöneticisi;
        _context = context;
        _fotoğraf_servisi = fotoğraf_servisi;
    }

    public async Task<IActionResult> Index(string? ara, string? rol)
    {
        var kullanıcılar = await _context.Users
            .Include(k => k.evcil_hayvanlar)
            .OrderBy(k => k.ad)
            .ThenBy(k => k.soyad)
            .ToListAsync();

        var roller = await _context.UserRoles
            .Join(_context.Roles, ur => ur.RoleId, r => r.Id, (ur, r) => new { ur.UserId, r.Name })
            .ToListAsync();

        List<Kullanıcı_Satırı> satırlar = new List<Kullanıcı_Satırı>();
        foreach (var kullanıcı in kullanıcılar)
        {
            var kullanıcı_rolü = roller.FirstOrDefault(r => r.UserId == kullanıcı.Id);

            string rol_adı = "";
            if (kullanıcı_rolü != null && kullanıcı_rolü.Name != null)
            {
                rol_adı = kullanıcı_rolü.Name;
            }

            satırlar.Add(new Kullanıcı_Satırı
            {
                id = kullanıcı.Id,
                ad_soyad = kullanıcı.tam_ad,
                e_posta = kullanıcı.Email ?? "",
                telefon = kullanıcı.PhoneNumber,
                rol = rol_adı,
                kayıt_tarihi = kullanıcı.kayıt_tarihi,
                hayvan_sayısı = kullanıcı.evcil_hayvanlar.Count
            });
        }


        if (!string.IsNullOrWhiteSpace(ara))
        {
            string aranan = ara.Trim();
            List<Kullanıcı_Satırı> liste = new List<Kullanıcı_Satırı>();
            foreach (var satır in satırlar)
            {
                bool adında_var = Biçim.türkçe.CompareInfo.IndexOf(satır.ad_soyad, aranan, CompareOptions.IgnoreCase) >= 0;
                bool epostada_var = Biçim.türkçe.CompareInfo.IndexOf(satır.e_posta, aranan, CompareOptions.IgnoreCase) >= 0;
                if (adında_var || epostada_var)
                {
                    liste.Add(satır);
                }
            }
            satırlar = liste;
        }

        if (!string.IsNullOrWhiteSpace(rol))
        {
            satırlar = satırlar.Where(s => s.rol == rol).ToList();
        }

        ViewBag.ara = ara;
        ViewBag.rol = rol;
        ViewBag.benim_id = _kullanıcı_yöneticisi.GetUserId(User);

        return View(satırlar);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Rol_Değiştir(string id)
    {
        var kullanıcı = await _kullanıcı_yöneticisi.FindByIdAsync(id);
        if (kullanıcı == null)
        {
            return NotFound();
        }

        if (kullanıcı.Id == _kullanıcı_yöneticisi.GetUserId(User))
        {
            TempData["hata"] = "Kendi rolünüzü değiştiremezsiniz.";
            return RedirectToAction(nameof(Index));
        }

        if (await _kullanıcı_yöneticisi.IsInRoleAsync(kullanıcı, Roller.veteriner))
        {
            TempData["hata"] = "Veteriner hesaplarının rolü buradan değiştirilemez.";
            return RedirectToAction(nameof(Index));
        }

        if (await _kullanıcı_yöneticisi.IsInRoleAsync(kullanıcı, Roller.admin))
        {
            await _kullanıcı_yöneticisi.RemoveFromRoleAsync(kullanıcı, Roller.admin);
            await _kullanıcı_yöneticisi.AddToRoleAsync(kullanıcı, Roller.üye);
            TempData["başarı"] = kullanıcı.tam_ad + " artık üye.";
        }
        else
        {
            if (await _kullanıcı_yöneticisi.IsInRoleAsync(kullanıcı, Roller.üye))
            {
                await _kullanıcı_yöneticisi.RemoveFromRoleAsync(kullanıcı, Roller.üye);
            }
            await _kullanıcı_yöneticisi.AddToRoleAsync(kullanıcı, Roller.admin);
            TempData["başarı"] = kullanıcı.tam_ad + " artık yönetici.";
        }

        await _kullanıcı_yöneticisi.UpdateSecurityStampAsync(kullanıcı);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Sil(string id)
    {
        var kullanıcı = await _kullanıcı_yöneticisi.FindByIdAsync(id);
        if (kullanıcı == null)
        {
            return NotFound();
        }

        if (kullanıcı.Id == _kullanıcı_yöneticisi.GetUserId(User))
        {
            TempData["hata"] = "Kendi hesabınızı silemezsiniz.";
            return RedirectToAction(nameof(Index));
        }

        if (await _kullanıcı_yöneticisi.IsInRoleAsync(kullanıcı, Roller.veteriner))
        {
            TempData["hata"] = "Veteriner hesapları Veterinerler sayfasından silinir.";
            return RedirectToAction(nameof(Index));
        }

        var fotoğraflar = await _context.evcil_hayvanlar
            .Where(h => h.sahip_id == id && h.fotoğraf_yolu != null)
            .Select(h => h.fotoğraf_yolu)
            .ToListAsync();

        var sonuç = await _kullanıcı_yöneticisi.DeleteAsync(kullanıcı);
        if (!sonuç.Succeeded)
        {
            TempData["hata"] = "Kullanıcı silinemedi.";
            return RedirectToAction(nameof(Index));
        }

        foreach (var yol in fotoğraflar)
        {
            _fotoğraf_servisi.sil(yol);
        }

        TempData["başarı"] = kullanıcı.tam_ad + " silindi.";
        return RedirectToAction(nameof(Index));
    }
}
