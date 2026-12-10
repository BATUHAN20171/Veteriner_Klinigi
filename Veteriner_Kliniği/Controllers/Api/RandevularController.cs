using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Veteriner_Kliniği.Dto;
using Veteriner_Kliniği.Models;
using Veteriner_Kliniği.Servisler;
using Veteriner_Kliniği.Yardımcılar;

namespace Veteriner_Kliniği.Controllers.Api;

[ApiController]
[Authorize(Policy = "Api")]
[Route("api/randevular")]
public class RandevularController : Api_TemelController
{
    private readonly Randevu_Servisi _randevu_servisi;

    public RandevularController(Randevu_Servisi randevu_servisi)
    {
        _randevu_servisi = randevu_servisi;
    }

    private async Task<ActionResult<Randevu_Dto>> randevu_döndür(Sonuç<Randevu> sonuç)
    {
        if (!sonuç.başarılı_mı)
        {
            return hata_döndür(sonuç);
        }

        var randevu = await _randevu_servisi.getir(User, sonuç.veri!.id);
        return Dto_Dönüştürücü.randevu(randevu ?? sonuç.veri);
    }

    [HttpGet]
    public async Task<ActionResult<List<Randevu_Dto>>> Listele([FromQuery] string? durum, [FromQuery] DateTime? ilk_tarih, [FromQuery] DateTime? son_tarih, [FromQuery] int? veteriner_id, [FromQuery] int? hayvan_id)
    {
        Randevu_Durumu? seçili_durum = null;

        if (!string.IsNullOrWhiteSpace(durum))
        {
            var eşleşenler = Enum.GetValues<Randevu_Durumu>().Where(d => Biçim.aynı_mı(d.ToString(), durum)).ToList();
            if (eşleşenler.Count == 0)
            {
                return geçersiz("Geçerli durumlar: " + string.Join(", ", Enum.GetNames<Randevu_Durumu>()));
            }

            seçili_durum = eşleşenler[0];
        }

        if (ilk_tarih.HasValue && son_tarih.HasValue && ilk_tarih.Value.Date > son_tarih.Value.Date)
        {
            return geçersiz("İlk tarih son tarihten sonra olamaz.");
        }

        var randevular = await _randevu_servisi.listele(User, seçili_durum, ilk_tarih, son_tarih, veteriner_id, hayvan_id);
        return randevular.Select(Dto_Dönüştürücü.randevu).ToList();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Randevu_Dto>> Getir(int id)
    {
        var randevu = await _randevu_servisi.getir(User, id);
        if (randevu == null)
        {
            return bulunamadı("Randevu bulunamadı.");
        }

        return Dto_Dönüştürücü.randevu(randevu);
    }

    [HttpPost]
    public async Task<ActionResult<Randevu_Dto>> Ekle(Randevu_Girdi_Dto girdi)
    {
        var sonuç = await _randevu_servisi.oluştur(User, girdi.hayvan_id!.Value, girdi.hizmet_id!.Value, girdi.veteriner_id!.Value, girdi.başlangıç!.Value, girdi.sahip_notu);
        if (!sonuç.başarılı_mı)
        {
            return hata_döndür(sonuç);
        }

        var randevu = await _randevu_servisi.getir(User, sonuç.veri!.id);
        return CreatedAtAction(nameof(Getir), new { id = sonuç.veri.id }, Dto_Dönüştürücü.randevu(randevu ?? sonuç.veri));
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<Randevu_Dto>> Güncelle(int id, Randevu_Girdi_Dto girdi)
    {
        var sonuç = await _randevu_servisi.güncelle(User, id, girdi.hayvan_id!.Value, girdi.hizmet_id!.Value, girdi.veteriner_id!.Value, girdi.başlangıç!.Value, girdi.sahip_notu);
        return await randevu_döndür(sonuç);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = Roller.admin)]
    public async Task<IActionResult> Sil(int id)
    {
        var sonuç = await _randevu_servisi.sil(User, id);
        if (!sonuç.başarılı_mı)
        {
            return hata_döndür(sonuç);
        }

        return NoContent();
    }

    [HttpPost("{id:int}/onayla")]
    [Authorize(Roles = Roller.admin_ve_veteriner)]
    public async Task<ActionResult<Randevu_Dto>> Onayla(int id)
    {
        var sonuç = await _randevu_servisi.onayla(User, id);
        return await randevu_döndür(sonuç);
    }

    [HttpPost("{id:int}/reddet")]
    [Authorize(Roles = Roller.admin_ve_veteriner)]
    public async Task<ActionResult<Randevu_Dto>> Reddet(int id, Red_Dto girdi)
    {
        var sonuç = await _randevu_servisi.reddet(User, id, girdi.neden);
        return await randevu_döndür(sonuç);
    }

    [HttpPost("{id:int}/iptal")]
    public async Task<ActionResult<Randevu_Dto>> İptal(int id)
    {
        var sonuç = await _randevu_servisi.iptal_et(User, id);
        return await randevu_döndür(sonuç);
    }
}
