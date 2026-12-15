using Microsoft.EntityFrameworkCore;
using Veteriner_Kliniği.Models;
using Veteriner_Kliniği.Veri;

namespace Veteriner_Kliniği.Servisler;

public class Hizmet_Raporu
{
    public int hizmet_id { get; set; }
    public string hizmet { get; set; } = "";
    public decimal güncel_ücret { get; set; }
    public int randevu_sayısı { get; set; }
    public int bekleyen { get; set; }
    public int onaylanan { get; set; }
    public int tamamlanan { get; set; }
    public int reddedilen { get; set; }
    public int iptal_edilen { get; set; }
    public decimal ciro { get; set; }
}

public class Veteriner_Raporu
{
    public int veteriner_id { get; set; }
    public string veteriner { get; set; } = "";
    public int randevu_sayısı { get; set; }
    public int bekleyen { get; set; }
    public int onaylanan { get; set; }
    public int tamamlanan { get; set; }
    public decimal ciro { get; set; }
}

public class Rapor_Servisi
{
    private readonly Uygulama_Context _context;

    public Rapor_Servisi(Uygulama_Context context)
    {
        _context = context;
    }

    private IQueryable<Randevu> tarih_aralığı(DateTime? ilk_tarih, DateTime? son_tarih)
    {
        var sorgu = _context.randevular.AsQueryable();

        if (ilk_tarih.HasValue)
        {
            var ilk = ilk_tarih.Value.Date;
            sorgu = sorgu.Where(r => r.başlangıç >= ilk);
        }

        if (son_tarih.HasValue)
        {
            var sınır = son_tarih.Value.Date.AddDays(1);
            sorgu = sorgu.Where(r => r.başlangıç < sınır);
        }

        return sorgu;
    }

    public async Task<List<Hizmet_Raporu>> hizmet_raporu(DateTime? ilk_tarih = null, DateTime? son_tarih = null)
    {
        var randevular = await tarih_aralığı(ilk_tarih, son_tarih)
            .Select(r => new { r.hizmet_id, r.durum, r.ücret })
            .ToListAsync();

        var hizmetler = await _context.hizmetler.ToListAsync();

        var rapor = from h in hizmetler
                    join r in randevular on h.id equals r.hizmet_id into grup
                    select new Hizmet_Raporu
                    {
                        hizmet_id = h.id,
                        hizmet = h.ad,
                        güncel_ücret = h.ücret,
                        randevu_sayısı = grup.Count(),
                        bekleyen = grup.Count(r => r.durum == Randevu_Durumu.Bekliyor),
                        onaylanan = grup.Count(r => r.durum == Randevu_Durumu.Onaylandı),
                        tamamlanan = grup.Count(r => r.durum == Randevu_Durumu.Tamamlandı),
                        reddedilen = grup.Count(r => r.durum == Randevu_Durumu.Reddedildi),
                        iptal_edilen = grup.Count(r => r.durum == Randevu_Durumu.İptal),
                        ciro = grup.Where(r => r.durum == Randevu_Durumu.Tamamlandı).Sum(r => r.ücret)
                    };

        return rapor.OrderByDescending(x => x.ciro).ThenByDescending(x => x.randevu_sayısı).ThenBy(x => x.hizmet).ToList();
    }

    public async Task<List<Veteriner_Raporu>> veteriner_raporu(DateTime? ilk_tarih = null, DateTime? son_tarih = null)
    {
        var randevular = await tarih_aralığı(ilk_tarih, son_tarih)
            .Select(r => new { r.veteriner_id, r.durum, r.ücret })
            .ToListAsync();

        var veterinerler = await _context.veterinerler.ToListAsync();

        List<Veteriner_Raporu> rapor = new List<Veteriner_Raporu>();
        foreach (var v in veterinerler)
        {
            Veteriner_Raporu satır = new Veteriner_Raporu();
            satır.veteriner_id = v.id;
            satır.veteriner = v.tam_ad;

            foreach (var r in randevular)
            {
                if (r.veteriner_id != v.id)
                {
                    continue;
                }

                satır.randevu_sayısı++;

                switch (r.durum)
                {
                    case Randevu_Durumu.Bekliyor:
                        satır.bekleyen++;
                        break;
                    case Randevu_Durumu.Onaylandı:
                        satır.onaylanan++;
                        break;
                    case Randevu_Durumu.Tamamlandı:
                        satır.tamamlanan++;
                        satır.ciro = satır.ciro + r.ücret;
                        break;
                }
            }

            rapor.Add(satır);
        }

        return rapor.OrderByDescending(x => x.randevu_sayısı).ThenBy(x => x.veteriner).ToList();
    }
}
