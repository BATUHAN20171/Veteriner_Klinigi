using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Veteriner_Kliniği.Models;
using Veteriner_Kliniği.Veri;

namespace Veteriner_Kliniği.Controllers;

[Authorize(Roles = Roller.admin)]
public class KlinikController : Controller
{
    private readonly Uygulama_Context _context;

    public KlinikController(Uygulama_Context context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var klinik = await _context.klinikler
            .Include(k => k.çalışma_saatleri.OrderBy(s => s.gün))
            .OrderBy(k => k.id)
            .FirstOrDefaultAsync();
        if (klinik == null)
        {
            return NotFound();
        }

        return View(klinik);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(Klinik form)
    {
        var klinik = await _context.klinikler
            .Include(k => k.çalışma_saatleri)
            .OrderBy(k => k.id)
            .FirstOrDefaultAsync();
        if (klinik == null)
        {
            return NotFound();
        }

        for (var i = 0; i < form.çalışma_saatleri.Count; i++)
        {
            var satır = form.çalışma_saatleri[i];
            if (satır.açık_mı && satır.kapanış <= satır.açılış)
            {
                ModelState.AddModelError("çalışma_saatleri[" + i + "].kapanış", "Kapanış saati açılış saatinden sonra olmalıdır.");
            }
        }

        if (!ModelState.IsValid)
        {
            form.id = klinik.id;
            return View(form);
        }

        klinik.ad = form.ad.Trim();
        klinik.adres = string.IsNullOrWhiteSpace(form.adres) ? null : form.adres.Trim();
        klinik.telefon = string.IsNullOrWhiteSpace(form.telefon) ? null : form.telefon.Trim();
        klinik.e_posta = string.IsNullOrWhiteSpace(form.e_posta) ? null : form.e_posta.Trim();

        foreach (var satır in form.çalışma_saatleri)
        {
            var kayıt = klinik.çalışma_saatleri.FirstOrDefault(s => s.id == satır.id);
            if (kayıt != null)
            {
                kayıt.açık_mı = satır.açık_mı;
                kayıt.açılış = satır.açılış;
                kayıt.kapanış = satır.kapanış;
            }
        }

        await _context.SaveChangesAsync();

        TempData["başarı"] = "Klinik bilgileri kaydedildi.";
        return RedirectToAction(nameof(Index));
    }
}
