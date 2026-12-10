using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Veteriner_Kliniği.Models;
using Veteriner_Kliniği.Servisler;

namespace Veteriner_Kliniği.Controllers.Api;

[ApiController]
[Authorize(Policy = "Api")]
[Authorize(Roles = Roller.admin)]
[Route("api/raporlar")]
public class RaporlarController : Api_TemelController
{
    private readonly Rapor_Servisi _rapor_servisi;

    public RaporlarController(Rapor_Servisi rapor_servisi)
    {
        _rapor_servisi = rapor_servisi;
    }

    [HttpGet("hizmetler")]
    public async Task<ActionResult<List<Hizmet_Raporu>>> Hizmetler([FromQuery] DateTime? ilk_tarih, [FromQuery] DateTime? son_tarih)
    {
        if (ilk_tarih.HasValue && son_tarih.HasValue && ilk_tarih.Value.Date > son_tarih.Value.Date)
        {
            return geçersiz("İlk tarih son tarihten sonra olamaz.");
        }

        return await _rapor_servisi.hizmet_raporu(ilk_tarih, son_tarih);
    }

    [HttpGet("veterinerler")]
    public async Task<ActionResult<List<Veteriner_Raporu>>> Veterinerler([FromQuery] DateTime? ilk_tarih, [FromQuery] DateTime? son_tarih)
    {
        if (ilk_tarih.HasValue && son_tarih.HasValue && ilk_tarih.Value.Date > son_tarih.Value.Date)
        {
            return geçersiz("İlk tarih son tarihten sonra olamaz.");
        }

        return await _rapor_servisi.veteriner_raporu(ilk_tarih, son_tarih);
    }
}
