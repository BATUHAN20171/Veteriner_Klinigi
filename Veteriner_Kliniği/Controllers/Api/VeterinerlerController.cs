using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Veteriner_Kliniği.Dto;
using Veteriner_Kliniği.Models;
using Veteriner_Kliniği.Servisler;
using Veteriner_Kliniği.Veri;

namespace Veteriner_Kliniği.Controllers.Api;

[ApiController]
[Authorize(Policy = "Api")]
[Route("api/veterinerler")]
public class VeterinerlerController : Api_TemelController
{
    private readonly Uygulama_Context _context;
    private readonly Randevu_Servisi _randevu_servisi;

    public VeterinerlerController(Uygulama_Context context, Randevu_Servisi randevu_servisi)
    {
        _context = context;
        _randevu_servisi = randevu_servisi;
    }

    [HttpGet]
    public async Task<ActionResult<List<Veteriner_Dto>>> Listele([FromQuery] int? hizmet_id, [FromQuery(Name = "uzmanlik_id")] int? uzmanlık_id)
    {
        var sorgu = detaylı_sorgu();

        if (hizmet_id.HasValue)
        {
            sorgu = sorgu.Where(v => v.hizmetler.Any(h => h.id == hizmet_id.Value));
        }

        if (uzmanlık_id.HasValue)
        {
            sorgu = sorgu.Where(v => v.uzmanlıklar.Any(u => u.id == uzmanlık_id.Value));
        }

        List<Veteriner> veterinerler = await sorgu.OrderBy(v => v.ad).ThenBy(v => v.soyad).ToListAsync();

        var liste = new List<Veteriner_Dto>();
        for (int i = 0; i < veterinerler.Count; i++)
        {
            liste.Add(Dto_Dönüştürücü.veteriner(veterinerler[i]));
        }

        return liste;
    }

    private IQueryable<Veteriner> detaylı_sorgu()
    {
        return _context.veterinerler
            .Include(v => v.uzmanlıklar)
            .Include(v => v.hizmetler)
            .Include(v => v.müsaitlikler)
            .AsSplitQuery();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Veteriner_Dto>> Getir(int id)
    {
        var veteriner = await detaylı_sorgu().FirstOrDefaultAsync(v => v.id == id);
        if (veteriner == null)
        {
            return bulunamadı("Veteriner bulunamadı.");
        }

        return Dto_Dönüştürücü.veteriner(veteriner);
    }

    [HttpGet("uygun")]
    [AllowAnonymous]
    public async Task<ActionResult<Uygun_Saatler_Dto>> Uygun([FromQuery] int? hizmet_id, [FromQuery] DateTime? tarih, [FromQuery] int? veteriner_id, [FromQuery] int? randevu_id)
    {
        if (!hizmet_id.HasValue)
        {
            return geçersiz("hizmet_id değeri girilmelidir.");
        }

        if (!tarih.HasValue)
        {
            return geçersiz("tarih değeri yyyy-MM-dd biçiminde girilmelidir.");
        }

        var hizmet = await _context.hizmetler.FirstOrDefaultAsync(h => h.id == hizmet_id.Value && h.aktif_mi);
        if (hizmet == null)
        {
            return bulunamadı("Hizmet bulunamadı.");
        }

        if (veteriner_id.HasValue && !await _context.veterinerler.AnyAsync(v => v.id == veteriner_id.Value))
        {
            return bulunamadı("Veteriner bulunamadı.");
        }

        int? hariç_tutulan = null;
        if (randevu_id.HasValue)
        {
            var randevu = await _randevu_servisi.getir(User, randevu_id.Value);
            if (randevu != null)
            {
                hariç_tutulan = randevu.id;
            }
        }

        DateTime gün = tarih.Value.Date;
        var liste = await _randevu_servisi.uygun_saatler(hizmet.id, gün, veteriner_id, hariç_tutulan);
        return Dto_Dönüştürücü.uygun_saatler(hizmet, gün, liste);
    }
}
