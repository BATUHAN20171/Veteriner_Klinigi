using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Veteriner_Kliniği.Dto;
using Veteriner_Kliniği.Models;
using Veteriner_Kliniği.Veri;
using Veteriner_Kliniği.Yardımcılar;

namespace Veteriner_Kliniği.Controllers.Api;

[ApiController]
[Authorize(Policy = "Api")]
[Route("api/hizmetler")]
public class HizmetlerController : Api_TemelController
{
    private readonly Uygulama_Context _context;

    public HizmetlerController(Uygulama_Context context)
    {
        _context = context;
    }

    private async Task<bool> ad_kullanılıyor_mu(string ad, int hariç_id)
    {
        var adlar = await _context.hizmetler
            .Where(h => h.id != hariç_id)
            .Select(h => h.ad)
            .ToListAsync();

        return adlar.Any(a => Biçim.aynı_mı(a, ad));
    }

    [HttpGet]
    public async Task<ActionResult<List<Hizmet_Dto>>> Listele([FromQuery] bool? aktif)
    {
        var sorgu = _context.hizmetler.AsQueryable();

        if (aktif.HasValue)
        {
            sorgu = sorgu.Where(h => h.aktif_mi == aktif.Value);
        }

        var hizmetler = await sorgu.OrderBy(h => h.ad).ToListAsync();
        return hizmetler.Select(Dto_Dönüştürücü.hizmet).ToList();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Hizmet_Dto>> Getir(int id)
    {
        var hizmet = await _context.hizmetler.FirstOrDefaultAsync(h => h.id == id);
        if (hizmet == null)
        {
            return bulunamadı("Hizmet bulunamadı.");
        }

        return Dto_Dönüştürücü.hizmet(hizmet);
    }

    [HttpPost]
    [Authorize(Roles = Roller.admin)]
    public async Task<ActionResult<Hizmet_Dto>> Ekle(Hizmet_Girdi_Dto girdi)
    {
        var ad = girdi.ad!.Trim();
        if (await ad_kullanılıyor_mu(ad, 0))
        {
            return çakışma(ad + " adında bir hizmet zaten var.");
        }

        var hizmet = new Hizmet
        {
            ad = ad,
            açıklama = string.IsNullOrWhiteSpace(girdi.açıklama) ? null : girdi.açıklama.Trim(),
            süre_dakika = girdi.süre_dakika!.Value,
            ücret = girdi.ücret!.Value,
            aktif_mi = girdi.aktif_mi
        };

        _context.hizmetler.Add(hizmet);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(Getir), new { id = hizmet.id }, Dto_Dönüştürücü.hizmet(hizmet));
    }

    [HttpPut("{id}")]
    [Authorize(Roles = Roller.admin)]
    public async Task<ActionResult<Hizmet_Dto>> Güncelle(int id, Hizmet_Girdi_Dto girdi)
    {
        var hizmet = await _context.hizmetler.FirstOrDefaultAsync(h => h.id == id);
        if (hizmet == null)
        {
            return bulunamadı("Hizmet bulunamadı.");
        }

        var ad = girdi.ad!.Trim();
        if (await ad_kullanılıyor_mu(ad, id))
        {
            return çakışma(ad + " adında bir hizmet zaten var.");
        }

        hizmet.ad = ad;
        hizmet.açıklama = string.IsNullOrWhiteSpace(girdi.açıklama) ? null : girdi.açıklama.Trim();
        hizmet.süre_dakika = girdi.süre_dakika!.Value;
        hizmet.ücret = girdi.ücret!.Value;
        hizmet.aktif_mi = girdi.aktif_mi;

        await _context.SaveChangesAsync();

        return Dto_Dönüştürücü.hizmet(hizmet);
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = Roller.admin)]
    public async Task<IActionResult> Sil(int id)
    {
        var hizmet = await _context.hizmetler.FirstOrDefaultAsync(h => h.id == id);
        if (hizmet == null)
        {
            return bulunamadı("Hizmet bulunamadı.");
        }

        var randevu_sayısı = await _context.randevular.CountAsync(r => r.hizmet_id == id);
        if (randevu_sayısı > 0)
        {
            return çakışma(hizmet.ad + " hizmetine bağlı " + randevu_sayısı + " randevu var. Hizmet silinemez, pasif yapılabilir.");
        }

        _context.hizmetler.Remove(hizmet);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
