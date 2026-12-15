using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Veteriner_Kliniği.Models;
using Veteriner_Kliniği.Veri;

namespace Veteriner_Kliniği.Controllers;

[Authorize(Roles = Roller.admin)]
public class HizmetController : Controller
{
    private readonly Uygulama_Context _context;

    public HizmetController(Uygulama_Context context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string? ara)
    {
        var sorgu = _context.hizmetler.AsQueryable();

        if (!string.IsNullOrWhiteSpace(ara))
        {
            var aranan = "%" + ara.Trim() + "%";
            sorgu = sorgu.Where(h => EF.Functions.Like(h.ad, aranan));
        }

        List<Hizmet> hizmetler = await sorgu.OrderBy(h => h.ad).ToListAsync();

        Dictionary<int, int> sayılar = await _context.randevular
            .GroupBy(r => r.hizmet_id)
            .Select(g => new { hizmet_id = g.Key, sayı = g.Count() })
            .ToDictionaryAsync(x => x.hizmet_id, x => x.sayı);

        ViewBag.randevu_sayıları = sayılar;
        ViewBag.ara = ara;

        return View(hizmetler);
    }

    [HttpGet]
    public IActionResult Ekle()
    {
        return View(new Hizmet());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Ekle([Bind("ad,açıklama,süre_dakika,ücret,aktif_mi")] Hizmet hizmet)
    {
        if (ModelState.IsValid)
        {
            hizmet.ad = hizmet.ad.Trim();
            string ad = hizmet.ad;
            bool aynı_isim_var = await _context.hizmetler.AnyAsync(h => h.ad == ad);
            if (aynı_isim_var)
            {
                ModelState.AddModelError(nameof(hizmet.ad), "Bu isimde bir hizmet zaten var.");
            }
        }

        if (!ModelState.IsValid)
        {
            return View(hizmet);
        }

        hizmet.açıklama = hizmet.açıklama?.Trim();
        _context.hizmetler.Add(hizmet);
        await _context.SaveChangesAsync();

        TempData["başarı"] = hizmet.ad + " hizmeti eklendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Düzenle(int id)
    {
        var hizmet = await _context.hizmetler.FindAsync(id);
        if (hizmet == null)
        {
            return NotFound();
        }

        return View(hizmet);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Düzenle(int id, [Bind("id,ad,açıklama,süre_dakika,ücret,aktif_mi")] Hizmet form)
    {
        var hizmet = await _context.hizmetler.FindAsync(id);
        if (hizmet == null)
        {
            return NotFound();
        }

        form.id = id;

        if (ModelState.IsValid)
        {
            form.ad = form.ad.Trim();
            var ad = form.ad;
            if (await _context.hizmetler.AnyAsync(h => h.ad == ad && h.id != id))
            {
                ModelState.AddModelError(nameof(form.ad), "Bu isimde bir hizmet zaten var.");
            }
        }

        if (!ModelState.IsValid)
        {
            return View(form);
        }

        hizmet.ad = form.ad;
        hizmet.açıklama = form.açıklama?.Trim();
        hizmet.süre_dakika = form.süre_dakika;
        hizmet.ücret = form.ücret;
        hizmet.aktif_mi = form.aktif_mi;
        await _context.SaveChangesAsync();

        TempData["başarı"] = hizmet.ad + " hizmeti güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Sil(int id)
    {
        var hizmet = await _context.hizmetler.FindAsync(id);
        if (hizmet == null) return NotFound();

        int randevu_sayısı = await _context.randevular.CountAsync(r => r.hizmet_id == id);
        if (randevu_sayısı > 0)
        {
            TempData["hata"] = hizmet.ad + " hizmetine ait randevular olduğu için silinemez. Bunun yerine hizmeti pasif yapabilirsiniz.";
            return RedirectToAction(nameof(Index));
        }

        _context.hizmetler.Remove(hizmet);
        await _context.SaveChangesAsync();

        TempData["başarı"] = hizmet.ad + " hizmeti silindi.";
        return RedirectToAction(nameof(Index));
    }
}
