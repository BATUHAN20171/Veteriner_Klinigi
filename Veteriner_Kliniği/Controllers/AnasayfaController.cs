using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Veteriner_Kliniği.Görünüm_Modelleri;
using Veteriner_Kliniği.Models;
using Veteriner_Kliniği.Servisler;
using Veteriner_Kliniği.Veri;

namespace Veteriner_Kliniği.Controllers;

public class AnasayfaController : Controller
{
    private readonly Uygulama_Context _context;
    private readonly Erişim_Servisi _erişim;
    private readonly Aşı_Servisi _aşı_servisi;

    public AnasayfaController(Uygulama_Context context, Erişim_Servisi erişim, Aşı_Servisi aşı_servisi)
    {
        _context = context;
        _erişim = erişim;
        _aşı_servisi = aşı_servisi;
    }

    public async Task<IActionResult> Index()
    {
        var model = new Anasayfa_Modeli();
        model.klinik = await _context.klinikler.OrderBy(k => k.id).FirstOrDefaultAsync();

        if (model.klinik != null)
        {
            var klinik_id = model.klinik.id;
            model.saatler = await _context.çalışma_saatleri
                .Where(s => s.klinik_id == klinik_id)
                .OrderBy(s => s.gün)
                .ToListAsync();
        }

        model.hizmetler = await _context.hizmetler
            .Where(h => h.aktif_mi)
            .OrderBy(h => h.ad)
            .ToListAsync();

        model.veterinerler = await _context.veterinerler
            .Include(v => v.uzmanlıklar)
            .OrderBy(v => v.ad).ThenBy(v => v.soyad)
            .ToListAsync();

        if (User.Identity != null && User.Identity.IsAuthenticated)
        {
            DateTime şimdi = DateTime.Now;

            model.yaklaşan_randevular = await _erişim.randevular(User)
                .Include(r => r.evcil_hayvan)
                .Include(r => r.hizmet)
                .Include(r => r.veteriner)
                .Where(r => (r.durum == Randevu_Durumu.Bekliyor || r.durum == Randevu_Durumu.Onaylandı) && r.başlangıç >= şimdi)
                .OrderBy(r => r.başlangıç)
                .Take(5)
                .ToListAsync();

            model.yaklaşan_aşılar = (await _aşı_servisi.yaklaşan_aşılar(User, Aşı_Servisi.yakın_gün)).Take(5).ToList();
            model.hayvan_sayısı = await _erişim.hayvanlar(User).CountAsync();
            model.bekleyen_randevu_sayısı = await _erişim.randevular(User).CountAsync(r => r.durum == Randevu_Durumu.Bekliyor);
        }

        return View(model);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Hata()
    {
        string istek_no = HttpContext.TraceIdentifier;
        if (Activity.Current != null && Activity.Current.Id != null)
        {
            istek_no = Activity.Current.Id;
        }

        ViewBag.istek_no = istek_no;
        return View();
    }

    public IActionResult Durum(int kod)
    {
        ViewBag.kod = kod;

        if (kod == 404)
        {
            ViewBag.mesaj = "Aradığınız sayfa bulunamadı.";
        }
        else if (kod == 403)
        {
            ViewBag.mesaj = "Bu sayfaya erişim yetkiniz yok.";
        }
        else
        {
            ViewBag.mesaj = "Bir hata oluştu.";
        }

        return View();
    }
}
