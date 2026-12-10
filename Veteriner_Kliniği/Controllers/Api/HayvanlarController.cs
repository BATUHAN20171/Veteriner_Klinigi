using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Veteriner_Kliniği.Dto;
using Veteriner_Kliniği.Models;
using Veteriner_Kliniği.Servisler;

namespace Veteriner_Kliniği.Controllers.Api;

[ApiController]
[Authorize(Policy = "Api")]
[Route("api/hayvanlar")]
public class HayvanlarController : Api_TemelController
{
    private readonly Hayvan_Servisi _hayvan_servisi;
    private readonly Aşı_Servisi _aşı_servisi;
    private readonly Fotoğraf_Servisi _fotoğraf_servisi;

    public HayvanlarController(Hayvan_Servisi hayvan_servisi, Aşı_Servisi aşı_servisi, Fotoğraf_Servisi fotoğraf_servisi)
    {
        _hayvan_servisi = hayvan_servisi;
        _aşı_servisi = aşı_servisi;
        _fotoğraf_servisi = fotoğraf_servisi;
    }

    private static Evcil_Hayvan hayvana_çevir(Hayvan_Girdi_Dto girdi)
    {
        return new Evcil_Hayvan
        {
            sahip_id = girdi.sahip_id ?? "",
            ad = girdi.ad!.Trim(),
            tür = girdi.tür!.Trim(),
            ırk = string.IsNullOrWhiteSpace(girdi.ırk) ? null : girdi.ırk.Trim(),
            cinsiyet = string.IsNullOrWhiteSpace(girdi.cinsiyet) ? null : girdi.cinsiyet.Trim(),
            doğum_tarihi = girdi.doğum_tarihi!.Value,
            kilo = girdi.kilo!.Value
        };
    }

    [HttpGet]
    public async Task<ActionResult<List<Hayvan_Dto>>> Listele([FromQuery(Name = "tur")] string? tür, [FromQuery] string? ara)
    {
        var hayvanlar = await _hayvan_servisi.listele(User, tür, ara);
        return hayvanlar.Select(Dto_Dönüştürücü.hayvan).ToList();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Hayvan_Dto>> Getir(int id)
    {
        var hayvan = await _hayvan_servisi.getir(User, id);
        if (hayvan == null)
        {
            return bulunamadı("Evcil hayvan bulunamadı.");
        }

        return Dto_Dönüştürücü.hayvan(hayvan);
    }

    [HttpPost]
    public async Task<ActionResult<Hayvan_Dto>> Ekle(Hayvan_Girdi_Dto girdi)
    {
        var sonuç = await _hayvan_servisi.ekle(User, hayvana_çevir(girdi));
        if (!sonuç.başarılı_mı)
        {
            return hata_döndür(sonuç);
        }

        var hayvan = await _hayvan_servisi.getir(User, sonuç.veri!.id);
        return CreatedAtAction(nameof(Getir), new { id = sonuç.veri.id }, Dto_Dönüştürücü.hayvan(hayvan ?? sonuç.veri));
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<Hayvan_Dto>> Güncelle(int id, Hayvan_Girdi_Dto girdi)
    {
        var sonuç = await _hayvan_servisi.güncelle(User, id, hayvana_çevir(girdi));
        if (!sonuç.başarılı_mı)
        {
            return hata_döndür(sonuç);
        }

        var hayvan = await _hayvan_servisi.getir(User, id);
        return Dto_Dönüştürücü.hayvan(hayvan ?? sonuç.veri!);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Sil(int id)
    {
        var sonuç = await _hayvan_servisi.sil(User, id);
        if (!sonuç.başarılı_mı)
        {
            return hata_döndür(sonuç);
        }

        _fotoğraf_servisi.sil(sonuç.veri!.fotoğraf_yolu);
        return NoContent();
    }

    [HttpGet("{id}/asilar")]
    public async Task<ActionResult<Aşı_Takvimi_Dto>> Aşılar(int id)
    {
        var takvim = await _aşı_servisi.takvim_getir(User, id);
        if (takvim == null)
        {
            return bulunamadı("Evcil hayvan bulunamadı.");
        }

        return Dto_Dönüştürücü.aşı_takvimi(takvim);
    }

    [HttpPost("{id}/asilar")]
    public async Task<ActionResult<Aşı_Dto>> Aşı_Ekle(int id, Aşı_Girdi_Dto girdi)
    {
        var kayıt = new Aşı_Kaydı
        {
            evcil_hayvan_id = id,
            aşı_adı = girdi.aşı_adı!,
            yapıldığı_tarih = girdi.yapıldığı_tarih!.Value,
            sonraki_doz_tarihi = girdi.sonraki_doz_tarihi,
            açıklama = girdi.açıklama
        };

        var sonuç = await _aşı_servisi.ekle(User, kayıt);
        if (!sonuç.başarılı_mı)
        {
            return hata_döndür(sonuç);
        }

        var eklenen = await _aşı_servisi.getir(User, sonuç.veri!.id);
        var satır = await _aşı_servisi.satır_getir(eklenen ?? sonuç.veri);
        return CreatedAtAction("Getir", "Aşılar", new { id = sonuç.veri.id }, Dto_Dönüştürücü.aşı(satır));
    }
}
