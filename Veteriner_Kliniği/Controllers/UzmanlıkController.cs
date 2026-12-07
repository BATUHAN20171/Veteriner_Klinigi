using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Veteriner_Kliniği.Models;
using Veteriner_Kliniği.Veri;

namespace Veteriner_Kliniği.Controllers;

[Authorize(Roles = Roller.admin)]
public class UzmanlıkController : Controller
{
    private readonly Uygulama_Context _context;

    public UzmanlıkController(Uygulama_Context context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        await listeyi_doldur();
        return View(new Uzmanlık());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Ekle([Bind("ad")] Uzmanlık uzmanlık)
    {
        if (ModelState.IsValid)
        {
            uzmanlık.ad = uzmanlık.ad.Trim();
            var ad = uzmanlık.ad;
            if (await _context.uzmanlıklar.AnyAsync(u => u.ad == ad))
            {
                ModelState.AddModelError(nameof(uzmanlık.ad), "Bu uzmanlık zaten kayıtlı.");
            }
        }

        if (!ModelState.IsValid)
        {
            await listeyi_doldur();
            return View(nameof(Index), uzmanlık);
        }

        _context.uzmanlıklar.Add(uzmanlık);
        await _context.SaveChangesAsync();

        TempData["başarı"] = uzmanlık.ad + " eklendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Düzenle(int id)
    {
        var uzmanlık = await _context.uzmanlıklar.FindAsync(id);
        if (uzmanlık == null)
        {
            return NotFound();
        }

        return View(uzmanlık);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Düzenle(int id, [Bind("id,ad")] Uzmanlık form)
    {
        var uzmanlık = await _context.uzmanlıklar.FindAsync(id);
        if (uzmanlık == null)
        {
            return NotFound();
        }

        form.id = id;

        if (ModelState.IsValid)
        {
            form.ad = form.ad.Trim();
            var ad = form.ad;
            if (await _context.uzmanlıklar.AnyAsync(u => u.ad == ad && u.id != id))
            {
                ModelState.AddModelError(nameof(form.ad), "Bu uzmanlık zaten kayıtlı.");
            }
        }

        if (!ModelState.IsValid)
        {
            return View(form);
        }

        uzmanlık.ad = form.ad;
        await _context.SaveChangesAsync();

        TempData["başarı"] = uzmanlık.ad + " güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Sil(int id)
    {
        var uzmanlık = await _context.uzmanlıklar
            .Include(u => u.veterinerler)
            .FirstOrDefaultAsync(u => u.id == id);
        if (uzmanlık == null)
        {
            return NotFound();
        }

        if (uzmanlık.veterinerler.Count > 0)
        {
            TempData["hata"] = uzmanlık.ad + " alanında çalışan veterinerler olduğu için silinemez.";
            return RedirectToAction(nameof(Index));
        }

        _context.uzmanlıklar.Remove(uzmanlık);
        await _context.SaveChangesAsync();

        TempData["başarı"] = uzmanlık.ad + " silindi.";
        return RedirectToAction(nameof(Index));
    }

    private async Task listeyi_doldur()
    {
        ViewBag.uzmanlıklar = await _context.uzmanlıklar
            .Include(u => u.veterinerler)
            .OrderBy(u => u.ad)
            .ToListAsync();
    }
}
