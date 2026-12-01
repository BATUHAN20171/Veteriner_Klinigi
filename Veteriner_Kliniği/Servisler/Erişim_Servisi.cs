using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Veteriner_Kliniği.Models;
using Veteriner_Kliniği.Veri;

namespace Veteriner_Kliniği.Servisler;

public class Erişim_Servisi
{
    private readonly Uygulama_Context _context;

    public Erişim_Servisi(Uygulama_Context context)
    {
        _context = context;
    }

    public static string kullanıcı_id(ClaimsPrincipal kullanıcı)
    {
        return kullanıcı.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
    }

    public IQueryable<Evcil_Hayvan> hayvanlar(ClaimsPrincipal kullanıcı)
    {
        var id = kullanıcı_id(kullanıcı);

        if (kullanıcı.IsInRole(Roller.admin))
        {
            return _context.evcil_hayvanlar;
        }

        if (kullanıcı.IsInRole(Roller.veteriner))
        {
            return _context.evcil_hayvanlar.Where(h => h.randevular.Any(r => r.veteriner!.kullanıcı_id == id));
        }

        return _context.evcil_hayvanlar.Where(h => h.sahip_id == id);
    }

    public IQueryable<Randevu> randevular(ClaimsPrincipal kullanıcı)
    {
        var id = kullanıcı_id(kullanıcı);

        if (kullanıcı.IsInRole(Roller.admin))
        {
            return _context.randevular;
        }

        if (kullanıcı.IsInRole(Roller.veteriner))
        {
            return _context.randevular.Where(r => r.veteriner!.kullanıcı_id == id);
        }

        return _context.randevular.Where(r => r.evcil_hayvan!.sahip_id == id);
    }

    public IQueryable<Aşı_Kaydı> aşı_kayıtları(ClaimsPrincipal kullanıcı)
    {
        var izinli_hayvanlar = hayvanlar(kullanıcı).Select(h => h.id);
        return _context.aşı_kayıtları.Where(a => izinli_hayvanlar.Contains(a.evcil_hayvan_id));
    }

    public async Task<Veteriner?> veteriner_kaydı(ClaimsPrincipal kullanıcı)
    {
        var id = kullanıcı_id(kullanıcı);
        return await _context.veterinerler.FirstOrDefaultAsync(v => v.kullanıcı_id == id);
    }

    public async Task<bool> veterineri_yönetebilir_mi(ClaimsPrincipal kullanıcı, int veteriner_id)
    {
        if (kullanıcı.IsInRole(Roller.admin))
        {
            return true;
        }

        var veteriner = await veteriner_kaydı(kullanıcı);
        return veteriner != null && veteriner.id == veteriner_id;
    }
}
