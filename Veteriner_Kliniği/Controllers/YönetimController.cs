using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Veteriner_Kliniği.Görünüm_Modelleri;
using Veteriner_Kliniği.Models;
using Veteriner_Kliniği.Servisler;
using Veteriner_Kliniği.Veri;

namespace Veteriner_Kliniği.Controllers;

[Authorize(Roles = Roller.admin)]
public class YönetimController : Controller
{
    private readonly Uygulama_Context _context;
    private readonly UserManager<Kullanıcı> _kullanıcı_yöneticisi;
    private readonly Rapor_Servisi _rapor_servisi;

    public YönetimController(Uygulama_Context context, UserManager<Kullanıcı> kullanıcı_yöneticisi, Rapor_Servisi rapor_servisi)
    {
        _context = context;
        _kullanıcı_yöneticisi = kullanıcı_yöneticisi;
        _rapor_servisi = rapor_servisi;
    }

    public async Task<IActionResult> Index(DateTime? ilk_tarih, DateTime? son_tarih)
    {
        var bugün = DateTime.Today;
        var yarın = bugün.AddDays(1);
        var şimdi = DateTime.Now;

        var model = new Yönetim_Özeti
        {
            üye_sayısı = (await _kullanıcı_yöneticisi.GetUsersInRoleAsync(Roller.üye)).Count,
            veteriner_sayısı = await _context.veterinerler.CountAsync(),
            hayvan_sayısı = await _context.evcil_hayvanlar.CountAsync(),
            hizmet_sayısı = await _context.hizmetler.CountAsync(h => h.aktif_mi),
            bugünkü_randevu = await _context.randevular.CountAsync(r => r.başlangıç >= bugün && r.başlangıç < yarın
                && r.durum != Randevu_Durumu.Reddedildi && r.durum != Randevu_Durumu.İptal),
            bekleyen_randevu = await _context.randevular.CountAsync(r => r.durum == Randevu_Durumu.Bekliyor),
            hizmet_raporu = await _rapor_servisi.hizmet_raporu(ilk_tarih, son_tarih),
            veteriner_raporu = await _rapor_servisi.veteriner_raporu(ilk_tarih, son_tarih),
            ilk_tarih = ilk_tarih,
            son_tarih = son_tarih
        };

        decimal toplam = 0;
        foreach (var satır in model.hizmet_raporu)
        {
            toplam = toplam + satır.ciro;
        }
        model.toplam_ciro = toplam;

        ViewBag.bekleyenler = await _context.randevular
            .Include(r => r.evcil_hayvan)
            .Include(r => r.hizmet)
            .Include(r => r.veteriner)
            .Where(r => r.durum == Randevu_Durumu.Bekliyor && r.başlangıç >= şimdi)
            .OrderBy(r => r.başlangıç)
            .Take(5)
            .ToListAsync();

        return View(model);
    }
}
