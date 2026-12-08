using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Veteriner_Kliniği.Görünüm_Modelleri;
using Veteriner_Kliniği.Models;
using Veteriner_Kliniği.Servisler;
using Veteriner_Kliniği.Veri;

namespace Veteriner_Kliniği.Controllers;

public class VeterinerController : Controller
{
    private readonly UserManager<Kullanıcı> _kullanıcı_yöneticisi;
    private readonly Uygulama_Context _context;
    private readonly Erişim_Servisi _erişim;

    public VeterinerController(UserManager<Kullanıcı> kullanıcı_yöneticisi, Uygulama_Context context, Erişim_Servisi erişim)
    {
        _kullanıcı_yöneticisi = kullanıcı_yöneticisi;
        _context = context;
        _erişim = erişim;
    }

    public async Task<IActionResult> Index(int? uzmanlık_id, int? hizmet_id)
    {
        var sorgu = _context.veterinerler
            .Include(v => v.uzmanlıklar)
            .Include(v => v.hizmetler)
            .AsSplitQuery()
            .AsQueryable();

        if (uzmanlık_id.HasValue)
        {
            var seçili_uzmanlık = uzmanlık_id.Value;
            sorgu = sorgu.Where(v => v.uzmanlıklar.Any(u => u.id == seçili_uzmanlık));
        }

        if (hizmet_id.HasValue)
        {
            var seçili_hizmet = hizmet_id.Value;
            sorgu = sorgu.Where(v => v.hizmetler.Any(h => h.id == seçili_hizmet));
        }

        var veterinerler = await sorgu
            .OrderBy(v => v.ad)
            .ThenBy(v => v.soyad)
            .ToListAsync();

        var uzmanlıklar = await _context.uzmanlıklar.OrderBy(u => u.ad).ToListAsync();
        var hizmetler = await _context.hizmetler.Where(h => h.aktif_mi).OrderBy(h => h.ad).ToListAsync();

        ViewBag.uzmanlık_listesi = new SelectList(uzmanlıklar, "id", "ad", uzmanlık_id);
        ViewBag.hizmet_listesi = new SelectList(hizmetler, "id", "ad", hizmet_id);
        ViewBag.uzmanlık_id = uzmanlık_id;
        ViewBag.hizmet_id = hizmet_id;

        return View(veterinerler);
    }

    public async Task<IActionResult> Detay(int id)
    {
        var veteriner = await _context.veterinerler
            .Include(v => v.uzmanlıklar)
            .Include(v => v.hizmetler)
            .Include(v => v.müsaitlikler)
            .AsSplitQuery()
            .FirstOrDefaultAsync(v => v.id == id);
        if (veteriner == null)
        {
            return NotFound();
        }

        return View(veteriner);
    }

    [HttpGet]
    [Authorize(Roles = Roller.admin)]
    public async Task<IActionResult> Ekle()
    {
        await seçenekleri_doldur();
        return View(new Veteriner_Formu());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = Roller.admin)]
    public async Task<IActionResult> Ekle(Veteriner_Formu form)
    {
        if (string.IsNullOrWhiteSpace(form.e_posta))
        {
            ModelState.AddModelError(nameof(form.e_posta), "Giriş E-postası boş bırakılamaz.");
        }

        if (string.IsNullOrWhiteSpace(form.şifre))
        {
            ModelState.AddModelError(nameof(form.şifre), "Şifre boş bırakılamaz.");
        }

        if (!ModelState.IsValid)
        {
            await seçenekleri_doldur();
            return View(form);
        }

        var e_posta = form.e_posta!.Trim();
        var kullanıcı = new Kullanıcı
        {
            ad = form.ad.Trim(),
            soyad = form.soyad.Trim(),
            UserName = e_posta,
            Email = e_posta,
            PhoneNumber = boşsa_null(form.telefon),
            kayıt_tarihi = DateTime.Now
        };

        var sonuç = await _kullanıcı_yöneticisi.CreateAsync(kullanıcı, form.şifre!);
        if (!sonuç.Succeeded)
        {
            foreach (var hata in sonuç.Errors.Select(h => h.Description).Distinct())
            {
                ModelState.AddModelError(string.Empty, hata);
            }
            await seçenekleri_doldur();
            return View(form);
        }

        await _kullanıcı_yöneticisi.AddToRoleAsync(kullanıcı, Roller.veteriner);

        var veteriner = new Veteriner
        {
            ad = kullanıcı.ad,
            soyad = kullanıcı.soyad,
            unvan = boşsa_null(form.unvan),
            telefon = kullanıcı.PhoneNumber,
            özgeçmiş = boşsa_null(form.özgeçmiş),
            kullanıcı_id = kullanıcı.Id
        };

        veteriner.hizmetler = await _context.hizmetler
            .Where(h => form.seçili_hizmetler.Contains(h.id))
            .ToListAsync();
        veteriner.uzmanlıklar = await _context.uzmanlıklar
            .Where(u => form.seçili_uzmanlıklar.Contains(u.id))
            .ToListAsync();

        _context.veterinerler.Add(veteriner);
        await _context.SaveChangesAsync();

        TempData["başarı"] = veteriner.tam_ad + " eklendi. Çalışma saatlerini (müsaitlik) girmeyi unutmayınız.";
        return RedirectToAction(nameof(Müsaitlik), new { id = veteriner.id });
    }

    [HttpGet]
    [Authorize(Roles = Roller.admin)]
    public async Task<IActionResult> Düzenle(int id)
    {
        var veteriner = await _context.veterinerler
            .Include(v => v.hizmetler)
            .Include(v => v.uzmanlıklar)
            .Include(v => v.kullanıcı)
            .AsSplitQuery()
            .FirstOrDefaultAsync(v => v.id == id);
        if (veteriner == null)
        {
            return NotFound();
        }

        var form = new Veteriner_Formu
        {
            id = veteriner.id,
            ad = veteriner.ad,
            soyad = veteriner.soyad,
            unvan = veteriner.unvan,
            telefon = veteriner.telefon,
            özgeçmiş = veteriner.özgeçmiş,
            e_posta = veteriner.kullanıcı?.Email,
            seçili_hizmetler = veteriner.hizmetler.Select(h => h.id).ToList(),
            seçili_uzmanlıklar = veteriner.uzmanlıklar.Select(u => u.id).ToList()
        };

        await seçenekleri_doldur();
        return View(form);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = Roller.admin)]
    public async Task<IActionResult> Düzenle(int id, Veteriner_Formu form)
    {
        var veteriner = await _context.veterinerler
            .Include(v => v.hizmetler)
            .Include(v => v.uzmanlıklar)
            .Include(v => v.kullanıcı)
            .AsSplitQuery()
            .FirstOrDefaultAsync(v => v.id == id);
        if (veteriner == null)
        {
            return NotFound();
        }

        form.id = id;
        form.e_posta = veteriner.kullanıcı?.Email;
        ModelState.Remove(nameof(form.e_posta));

        if (!ModelState.IsValid)
        {
            await seçenekleri_doldur();
            return View(form);
        }

        if (!string.IsNullOrWhiteSpace(form.şifre) && veteriner.kullanıcı != null)
        {
            var belirteç = await _kullanıcı_yöneticisi.GeneratePasswordResetTokenAsync(veteriner.kullanıcı);
            var şifre_sonucu = await _kullanıcı_yöneticisi.ResetPasswordAsync(veteriner.kullanıcı, belirteç, form.şifre);
            if (!şifre_sonucu.Succeeded)
            {
                foreach (var hata in şifre_sonucu.Errors.Select(h => h.Description).Distinct())
                {
                    ModelState.AddModelError(nameof(form.şifre), hata);
                }
                await seçenekleri_doldur();
                return View(form);
            }
        }

        veteriner.ad = form.ad.Trim();
        veteriner.soyad = form.soyad.Trim();
        veteriner.unvan = boşsa_null(form.unvan);
        veteriner.telefon = boşsa_null(form.telefon);
        veteriner.özgeçmiş = boşsa_null(form.özgeçmiş);

        veteriner.hizmetler.RemoveAll(h => !form.seçili_hizmetler.Contains(h.id));
        var mevcut_hizmetler = veteriner.hizmetler.Select(h => h.id).ToList();
        var eklenecek_hizmetler = form.seçili_hizmetler.Where(h => !mevcut_hizmetler.Contains(h)).ToList();
        veteriner.hizmetler.AddRange(await _context.hizmetler.Where(h => eklenecek_hizmetler.Contains(h.id)).ToListAsync());

        veteriner.uzmanlıklar.RemoveAll(u => !form.seçili_uzmanlıklar.Contains(u.id));
        var mevcut_uzmanlıklar = veteriner.uzmanlıklar.Select(u => u.id).ToList();
        var eklenecek_uzmanlıklar = form.seçili_uzmanlıklar.Where(u => !mevcut_uzmanlıklar.Contains(u)).ToList();
        veteriner.uzmanlıklar.AddRange(await _context.uzmanlıklar.Where(u => eklenecek_uzmanlıklar.Contains(u.id)).ToListAsync());

        if (veteriner.kullanıcı != null)
        {
            veteriner.kullanıcı.ad = veteriner.ad;
            veteriner.kullanıcı.soyad = veteriner.soyad;
            veteriner.kullanıcı.PhoneNumber = veteriner.telefon;
        }

        await _context.SaveChangesAsync();

        TempData["başarı"] = veteriner.tam_ad + " bilgileri güncellendi.";
        return RedirectToAction(nameof(Detay), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = Roller.admin)]
    public async Task<IActionResult> Sil(int id)
    {
        var veteriner = await _context.veterinerler
            .Include(v => v.kullanıcı)
            .FirstOrDefaultAsync(v => v.id == id);
        if (veteriner == null)
        {
            return NotFound();
        }

        if (await _context.randevular.AnyAsync(r => r.veteriner_id == id))
        {
            TempData["hata"] = "Bu veterinerin randevuları olduğu için silinemez.";
            return RedirectToAction(nameof(Detay), new { id });
        }

        var kullanıcı = veteriner.kullanıcı;
        _context.veterinerler.Remove(veteriner);
        await _context.SaveChangesAsync();

        if (kullanıcı != null)
        {
            await _kullanıcı_yöneticisi.DeleteAsync(kullanıcı);
        }

        TempData["başarı"] = veteriner.tam_ad + " silindi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    [Authorize(Roles = Roller.admin_ve_veteriner)]
    public async Task<IActionResult> Müsaitlik(int? id)
    {
        if (!id.HasValue)
        {
            var kendi_kaydı = await _erişim.veteriner_kaydı(User);
            if (kendi_kaydı == null)
            {
                return RedirectToAction(nameof(Index));
            }
            id = kendi_kaydı.id;
        }

        if (!await _erişim.veterineri_yönetebilir_mi(User, id.Value))
        {
            return NotFound();
        }

        if (!await müsaitlik_bilgilerini_doldur(id.Value))
        {
            return NotFound();
        }

        return View(new Veteriner_Müsaitlik
        {
            veteriner_id = id.Value,
            gün = Gün.Pazartesi,
            başlangıç = new TimeOnly(9, 0),
            bitiş = new TimeOnly(17, 0)
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = Roller.admin_ve_veteriner)]
    public async Task<IActionResult> Müsaitlik_Ekle([Bind("veteriner_id,gün,başlangıç,bitiş")] Veteriner_Müsaitlik m)
    {
        var veteriner_id = m.veteriner_id;
        if (!await _context.veterinerler.AnyAsync(v => v.id == veteriner_id))
        {
            return NotFound();
        }

        if (!await _erişim.veterineri_yönetebilir_mi(User, veteriner_id))
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            var hata = await müsaitlik_hatası(m);
            if (hata != null)
            {
                ModelState.AddModelError(string.Empty, hata);
            }
        }

        if (!ModelState.IsValid)
        {
            await müsaitlik_bilgilerini_doldur(veteriner_id);
            return View(nameof(Müsaitlik), m);
        }

        _context.müsaitlikler.Add(m);
        await _context.SaveChangesAsync();

        TempData["başarı"] = "Çalışma aralığı eklendi.";
        return RedirectToAction(nameof(Müsaitlik), new { id = veteriner_id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = Roller.admin_ve_veteriner)]
    public async Task<IActionResult> Müsaitlik_Sil(int id)
    {
        var müsaitlik = await _context.müsaitlikler.FindAsync(id);
        if (müsaitlik == null)
        {
            return NotFound();
        }

        if (!await _erişim.veterineri_yönetebilir_mi(User, müsaitlik.veteriner_id))
        {
            return NotFound();
        }

        _context.müsaitlikler.Remove(müsaitlik);
        await _context.SaveChangesAsync();

        TempData["başarı"] = "Çalışma aralığı silindi.";
        return RedirectToAction(nameof(Müsaitlik), new { id = müsaitlik.veteriner_id });
    }

    private async Task<bool> müsaitlik_bilgilerini_doldur(int veteriner_id)
    {
        var veteriner = await _context.veterinerler
            .Include(v => v.müsaitlikler)
            .FirstOrDefaultAsync(v => v.id == veteriner_id);
        if (veteriner == null)
        {
            return false;
        }

        ViewBag.veteriner = veteriner;
        ViewBag.klinik_saatleri = await _context.çalışma_saatleri
            .OrderBy(s => s.gün)
            .ToListAsync();
        return true;
    }

    private async Task<string?> müsaitlik_hatası(Veteriner_Müsaitlik m)
    {
        if (m.bitiş <= m.başlangıç)
        {
            return "Bitiş saati başlangıçtan sonra olmalıdır.";
        }

        var gün = m.gün;
        var klinik_saati = await _context.çalışma_saatleri.FirstOrDefaultAsync(s => s.gün == gün);
        if (klinik_saati == null || !klinik_saati.açık_mı || m.başlangıç < klinik_saati.açılış || m.bitiş > klinik_saati.kapanış)
        {
            return "Müsaitlik aralığı kliniğin çalışma saatleri içinde olmalıdır.";
        }

        var veteriner_id = m.veteriner_id;
        var aynı_gün = await _context.müsaitlikler
            .Where(x => x.veteriner_id == veteriner_id && x.gün == gün)
            .ToListAsync();

        foreach (var kayıt in aynı_gün)
        {
            if (m.başlangıç < kayıt.bitiş && kayıt.başlangıç < m.bitiş)
            {
                return "Bu saatler aynı gündeki başka bir çalışma aralığıyla çakışıyor.";
            }
        }

        return null;
    }

    private async Task seçenekleri_doldur()
    {
        ViewBag.hizmetler = await _context.hizmetler.OrderBy(h => h.ad).ToListAsync();
        ViewBag.uzmanlıklar = await _context.uzmanlıklar.OrderBy(u => u.ad).ToListAsync();
    }

    private static string? boşsa_null(string? metin)
    {
        if (string.IsNullOrWhiteSpace(metin))
        {
            return null;
        }

        return metin.Trim();
    }
}
