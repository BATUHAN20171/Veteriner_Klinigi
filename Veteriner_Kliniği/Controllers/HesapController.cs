using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Veteriner_Kliniği.Görünüm_Modelleri;
using Veteriner_Kliniği.Models;
using Veteriner_Kliniği.Servisler;
using Veteriner_Kliniği.Veri;

namespace Veteriner_Kliniği.Controllers;

public class HesapController : Controller
{
    private readonly UserManager<Kullanıcı> _kullanıcı_yöneticisi;
    private readonly SignInManager<Kullanıcı> _giriş_yöneticisi;
    private readonly Uygulama_Context _context;
    private readonly Mcp_Anahtar_Servisi _anahtar_servisi;

    public HesapController(UserManager<Kullanıcı> kullanıcı_yöneticisi, SignInManager<Kullanıcı> giriş_yöneticisi, Uygulama_Context context, Mcp_Anahtar_Servisi anahtar_servisi)
    {
        _kullanıcı_yöneticisi = kullanıcı_yöneticisi;
        _giriş_yöneticisi = giriş_yöneticisi;
        _context = context;
        _anahtar_servisi = anahtar_servisi;
    }

    [HttpGet]
    public IActionResult Giriş(string? dönüş_adresi = null)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Anasayfa");
        }

        ViewBag.dönüş_adresi = dönüş_adresi;
        return View(new Giriş_Modeli());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Giriş(Giriş_Modeli model, string? dönüş_adresi = null)
    {
        ViewBag.dönüş_adresi = dönüş_adresi;

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var sonuç = await _giriş_yöneticisi.PasswordSignInAsync(model.e_posta.Trim(), model.şifre, model.beni_hatırla, false);
        if (!sonuç.Succeeded)
        {
            ModelState.AddModelError(string.Empty, "E-posta ya da şifre hatalı.");
            return View(model);
        }

        if (Url.IsLocalUrl(dönüş_adresi))
        {
            return LocalRedirect(dönüş_adresi);
        }

        return RedirectToAction("Index", "Anasayfa");
    }

    [HttpGet]
    public IActionResult Kayıt()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Anasayfa");
        }

        return View(new Kayıt_Modeli());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Kayıt(Kayıt_Modeli model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var e_posta = model.e_posta.Trim();
        var kullanıcı = new Kullanıcı
        {
            ad = model.ad.Trim(),
            soyad = model.soyad.Trim(),
            UserName = e_posta,
            Email = e_posta,
            PhoneNumber = string.IsNullOrWhiteSpace(model.telefon) ? null : model.telefon.Trim(),
            kayıt_tarihi = DateTime.Now
        };

        var sonuç = await _kullanıcı_yöneticisi.CreateAsync(kullanıcı, model.şifre);
        if (!sonuç.Succeeded)
        {
            foreach (var hata in sonuç.Errors.Select(h => h.Description).Distinct())
            {
                ModelState.AddModelError(string.Empty, hata);
            }
            return View(model);
        }

        await _kullanıcı_yöneticisi.AddToRoleAsync(kullanıcı, Roller.üye);
        await _giriş_yöneticisi.SignInAsync(kullanıcı, false);

        TempData["başarı"] = "Hoş geldiniz " + kullanıcı.ad + ", kaydınız tamamlandı.";
        return RedirectToAction("Index", "Anasayfa");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Çıkış()
    {
        await _giriş_yöneticisi.SignOutAsync();
        return RedirectToAction("Index", "Anasayfa");
    }

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> Profil()
    {
        var kullanıcı = await _kullanıcı_yöneticisi.GetUserAsync(User);
        if (kullanıcı == null)
        {
            return NotFound();
        }

        var model = new Profil_Modeli
        {
            ad = kullanıcı.ad,
            soyad = kullanıcı.soyad,
            telefon = kullanıcı.PhoneNumber
        };
        await profil_bilgilerini_doldur(model, kullanıcı);
        return View(model);
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Profil(Profil_Modeli model)
    {
        var kullanıcı = await _kullanıcı_yöneticisi.GetUserAsync(User);
        if (kullanıcı == null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            await profil_bilgilerini_doldur(model, kullanıcı);
            return View(model);
        }

        kullanıcı.ad = model.ad.Trim();
        kullanıcı.soyad = model.soyad.Trim();
        kullanıcı.PhoneNumber = string.IsNullOrWhiteSpace(model.telefon) ? null : model.telefon.Trim();

        var sonuç = await _kullanıcı_yöneticisi.UpdateAsync(kullanıcı);
        if (!sonuç.Succeeded)
        {
            foreach (var hata in sonuç.Errors.Select(h => h.Description).Distinct())
            {
                ModelState.AddModelError(string.Empty, hata);
            }
            await profil_bilgilerini_doldur(model, kullanıcı);
            return View(model);
        }

        var veteriner = await _context.veterinerler.FirstOrDefaultAsync(v => v.kullanıcı_id == kullanıcı.Id);
        if (veteriner != null)
        {
            veteriner.ad = kullanıcı.ad;
            veteriner.soyad = kullanıcı.soyad;
            veteriner.telefon = kullanıcı.PhoneNumber;
            await _context.SaveChangesAsync();
        }

        TempData["başarı"] = "Profil bilgileriniz güncellendi.";
        return RedirectToAction(nameof(Profil));
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Anahtar_Üret()
    {
        var kullanıcı = await _kullanıcı_yöneticisi.GetUserAsync(User);
        if (kullanıcı == null)
        {
            return NotFound();
        }

        TempData["yeni_anahtar"] = await _anahtar_servisi.üret(kullanıcı);
        TempData["başarı"] = "Yeni MCP anahtarınız oluşturuldu. Bu anahtar bir daha gösterilmeyecek, güvenli bir yere kaydediniz.";
        return RedirectToAction(nameof(Profil));
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Anahtar_Sil()
    {
        var kullanıcı = await _kullanıcı_yöneticisi.GetUserAsync(User);
        if (kullanıcı == null)
        {
            return NotFound();
        }

        await _anahtar_servisi.sil(kullanıcı);
        TempData["başarı"] = "MCP anahtarınız silindi.";
        return RedirectToAction(nameof(Profil));
    }

    public IActionResult Erişim_Engellendi()
    {
        Response.StatusCode = 403;
        return View();
    }

    private async Task profil_bilgilerini_doldur(Profil_Modeli model, Kullanıcı kullanıcı)
    {
        model.e_posta = kullanıcı.Email ?? "";
        model.anahtar_var_mı = !string.IsNullOrEmpty(kullanıcı.mcp_anahtar_özeti);
        model.roller = (await _kullanıcı_yöneticisi.GetRolesAsync(kullanıcı)).ToList();
    }
}
