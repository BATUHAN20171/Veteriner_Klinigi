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
        int kod = 500;

        if (sonuç.tür == Sonuç_Türü.Geçersiz)
        {
            kod = 400;
        }
        else if (sonuç.tür == Sonuç_Türü.Bulunamadı)
        {
            kod = 404;
        }
        else if (sonuç.tür == Sonuç_Türü.Çakışma)
        {
            kod = 409;
        }
        else if (sonuç.tür == Sonuç_Türü.Yetkisiz)
        {
            kod = 403;
        }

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
