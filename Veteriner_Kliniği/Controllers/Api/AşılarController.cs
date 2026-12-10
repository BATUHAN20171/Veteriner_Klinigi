using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Veteriner_Kliniği.Dto;
using Veteriner_Kliniği.Models;
using Veteriner_Kliniği.Servisler;

namespace Veteriner_Kliniği.Controllers.Api;

[ApiController]
[Authorize(Policy = "Api")]
[Route("api/asilar")]
public class AşılarController : Api_TemelController
{
    private readonly Aşı_Servisi _aşı_servisi;
    private readonly Hayvan_Servisi _hayvan_servisi;

    public AşılarController(Aşı_Servisi aşı_servisi, Hayvan_Servisi hayvan_servisi)
    {
        _aşı_servisi = aşı_servisi;
        _hayvan_servisi = hayvan_servisi;
    }

    [HttpGet]
    public async Task<ActionResult<List<Aşı_Dto>>> Listele([FromQuery] int? hayvan_id, [FromQuery] string? ara)
    {
        if (hayvan_id.HasValue && await _hayvan_servisi.getir(User, hayvan_id.Value) == null)
        {
            return bulunamadı("Evcil hayvan bulunamadı.");
        }

        var satırlar = await _aşı_servisi.listele(User, hayvan_id, ara);
        return satırlar.Select(Dto_Dönüştürücü.aşı).ToList();
    }

    [HttpGet("yaklasan")]
    public async Task<ActionResult<List<Aşı_Dto>>> Yaklaşan([FromQuery(Name = "gun")] int gün = Aşı_Servisi.yakın_gün)
    {
        if (gün < 1 || gün > 365)
        {
            return geçersiz("gun değeri 1 ile 365 arasında olmalıdır.");
        }

        var satırlar = await _aşı_servisi.yaklaşan_aşılar(User, gün);
        return satırlar.Select(Dto_Dönüştürücü.aşı).ToList();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Aşı_Dto>> Getir(int id)
    {
        var kayıt = await _aşı_servisi.getir(User, id);
        if (kayıt == null)
        {
            return bulunamadı("Aşı kaydı bulunamadı.");
        }

        var satır = await _aşı_servisi.satır_getir(kayıt);
        return Dto_Dönüştürücü.aşı(satır);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<Aşı_Dto>> Güncelle(int id, Aşı_Girdi_Dto girdi)
    {
        var kayıt = await _aşı_servisi.getir(User, id);
        if (kayıt == null)
        {
            return bulunamadı("Aşı kaydı bulunamadı.");
        }

        var yeni = new Aşı_Kaydı
        {
            evcil_hayvan_id = kayıt.evcil_hayvan_id,
            aşı_adı = girdi.aşı_adı!,
            yapıldığı_tarih = girdi.yapıldığı_tarih!.Value,
            sonraki_doz_tarihi = girdi.sonraki_doz_tarihi,
            açıklama = girdi.açıklama
        };

        var sonuç = await _aşı_servisi.güncelle(User, id, yeni);
        if (!sonuç.başarılı_mı)
        {
            return hata_döndür(sonuç);
        }

        var satır = await _aşı_servisi.satır_getir(sonuç.veri!);
        return Dto_Dönüştürücü.aşı(satır);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Sil(int id)
    {
        var sonuç = await _aşı_servisi.sil(User, id);
        if (!sonuç.başarılı_mı)
        {
            return hata_döndür(sonuç);
        }

        return NoContent();
    }
}
