using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Veteriner_Kliniği.Dto;
using Veteriner_Kliniği.Servisler;

namespace Veteriner_Kliniği.Controllers.Api;

[ApiController]
[Authorize(Policy = "Api")]
public abstract class Api_TemelController : ControllerBase
{
    protected ObjectResult hata_döndür<T>(Sonuç<T> sonuç)
    {
        var kod = sonuç.tür switch
        {
            Sonuç_Türü.Geçersiz => StatusCodes.Status400BadRequest,
            Sonuç_Türü.Bulunamadı => StatusCodes.Status404NotFound,
            Sonuç_Türü.Çakışma => StatusCodes.Status409Conflict,
            Sonuç_Türü.Yetkisiz => StatusCodes.Status403Forbidden,
            _ => StatusCodes.Status500InternalServerError
        };

        return StatusCode(kod, new Hata_Dto { hata = sonuç.mesaj });
    }

    protected ObjectResult bulunamadı(string mesaj)
    {
        return NotFound(new Hata_Dto { hata = mesaj });
    }

    protected ObjectResult geçersiz(string mesaj)
    {
        return BadRequest(new Hata_Dto { hata = mesaj });
    }

    protected ObjectResult çakışma(string mesaj)
    {
        return Conflict(new Hata_Dto { hata = mesaj });
    }
}
