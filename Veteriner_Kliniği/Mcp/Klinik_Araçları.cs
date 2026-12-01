using System.ComponentModel;
using System.Globalization;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using ModelContextProtocol.Server;
using Veteriner_Kliniği.Dto;
using Veteriner_Kliniği.Models;
using Veteriner_Kliniği.Servisler;
using Veteriner_Kliniği.Veri;
using Veteriner_Kliniği.Yardımcılar;

namespace Veteriner_Kliniği.Mcp;

[McpServerToolType]
public class Klinik_Araçları
{
    private static readonly string[] tarih_biçimleri = { "yyyy-MM-dd HH:mm", "yyyy-MM-ddTHH:mm", "yyyy-MM-dd HH:mm:ss", "yyyy-MM-ddTHH:mm:ss" };

    private readonly Uygulama_Context _context;
    private readonly Randevu_Servisi _randevu_servisi;
    private readonly Aşı_Servisi _aşı_servisi;
    private readonly Hayvan_Servisi _hayvan_servisi;
    private readonly IHttpContextAccessor _http;

    public Klinik_Araçları(Uygulama_Context context, Randevu_Servisi randevu_servisi, Aşı_Servisi aşı_servisi, Hayvan_Servisi hayvan_servisi, IHttpContextAccessor http)
    {
        _context = context;
        _randevu_servisi = randevu_servisi;
        _aşı_servisi = aşı_servisi;
        _hayvan_servisi = hayvan_servisi;
        _http = http;
    }

    private ClaimsPrincipal çağıran()
    {
        return _http.HttpContext!.User;
    }

    [McpServerTool(Name = "hizmet_listesi", ReadOnly = true, Destructive = false, Idempotent = true)]
    [Description("Klinikte verilen aktif hizmetleri süre ve ücret bilgisiyle listeler. Randevu alırken gereken hizmet_id değeri buradan bulunur.")]
    public async Task<string> hizmet_listesi()
    {
        var hizmetler = await _context.hizmetler
            .Where(h => h.aktif_mi)
            .OrderBy(h => h.ad)
            .ToListAsync();

        return Json_Yardımcı.yaz(hizmetler.Select(Dto_Dönüştürücü.hizmet).ToList());
    }

    [McpServerTool(Name = "hayvanlarim", ReadOnly = true, Destructive = false, Idempotent = true)]
    [Description("Giriş yapan kullanıcının evcil hayvanlarını listeler. Hayvan sahibi yalnızca kendi hayvanlarını görür.")]
    public async Task<string> hayvanlarim()
    {
        var hayvanlar = await _hayvan_servisi.listele(çağıran());
        return Json_Yardımcı.yaz(hayvanlar.Select(Dto_Dönüştürücü.hayvan).ToList());
    }

    [McpServerTool(Name = "uygun_saatler", ReadOnly = true, Destructive = false, Idempotent = true)]
    [Description("Bir hizmet için seçilen gündeki boş randevu saatlerini veteriner veteriner getirir.")]
    public async Task<string> uygun_saatler(
        [Description("Hizmet numarası (hizmet_listesi aracından alınır)")] int hizmet_id,
        [Description("Tarih, yyyy-MM-dd biçiminde. Örnek: 2026-12-03")] string tarih,
        [Description("İsteğe bağlı veteriner numarası")] int? veteriner_id = null)
    {
        if (!DateTime.TryParseExact(tarih.Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var gün))
        {
            return Json_Yardımcı.yaz(new { başarılı = false, neden = "Tarih yyyy-MM-dd biçiminde olmalıdır." });
        }

        var hizmet = await _context.hizmetler.FirstOrDefaultAsync(h => h.id == hizmet_id && h.aktif_mi);
        if (hizmet == null)
        {
            return Json_Yardımcı.yaz(new { başarılı = false, neden = "Hizmet bulunamadı." });
        }

        var liste = await _randevu_servisi.uygun_saatler(hizmet_id, gün, veteriner_id);
        return Json_Yardımcı.yaz(Dto_Dönüştürücü.uygun_saatler(hizmet, gün, liste));
    }

    [McpServerTool(Name = "asi_takvimi", ReadOnly = true, Destructive = false, Idempotent = true)]
    [Description("Evcil hayvanların aşı geçmişini ve yaklaşan dozlarını getirir. Örneğin Pamuk'un bir sonraki aşısı ne zaman sorusu için kullanılır.")]
    public async Task<string> asi_takvimi(
        [Description("İsteğe bağlı hayvan adı. Boş bırakılırsa bütün hayvanların takvimi gelir.")] string? hayvan_adi = null)
    {
        var takvimler = await _aşı_servisi.takvimler(çağıran(), hayvan_adi);
        if (takvimler.Count == 0)
        {
            var neden = string.IsNullOrWhiteSpace(hayvan_adi) ? "Kayıtlı evcil hayvanınız yok." : "Bu isimde kayıtlı bir evcil hayvanınız yok.";
            return Json_Yardımcı.yaz(new { başarılı = false, neden });
        }

        return Json_Yardımcı.yaz(takvimler.Select(Dto_Dönüştürücü.aşı_takvimi).ToList());
    }

    [McpServerTool(Name = "randevularim", ReadOnly = true, Destructive = false, Idempotent = true)]
    [Description("Kullanıcının randevularını listeler. Durum verilirse yalnızca o durumdaki randevular gelir.")]
    public async Task<string> randevularim(
        [Description("İsteğe bağlı durum: Bekliyor, Onaylandı, Reddedildi, Tamamlandı ya da İptal")] string? durum = null)
    {
        Randevu_Durumu? seçili_durum = null;

        if (!string.IsNullOrWhiteSpace(durum))
        {
            var eşleşenler = Enum.GetValues<Randevu_Durumu>().Where(d => Biçim.aynı_mı(d.ToString(), durum)).ToList();
            if (eşleşenler.Count == 0)
            {
                return Json_Yardımcı.yaz(new { başarılı = false, neden = "Geçerli durumlar: " + string.Join(", ", Enum.GetNames<Randevu_Durumu>()) });
            }

            seçili_durum = eşleşenler[0];
        }

        var randevular = await _randevu_servisi.listele(çağıran(), seçili_durum);
        return Json_Yardımcı.yaz(randevular.Select(Dto_Dönüştürücü.randevu).ToList());
    }

    [McpServerTool(Name = "randevu_olustur", ReadOnly = false, Destructive = false, Idempotent = false)]
    [Description("Evcil hayvan için yeni randevu talebi oluşturur. Talep Bekliyor durumunda kaydedilir, veteriner ya da yönetici onaylar. Saat uygun değilse nedenini ve o günün boş saatlerini döner.")]
    public async Task<string> randevu_olustur(
        [Description("Evcil hayvanın adı ya da numarası")] string hayvan_adi,
        [Description("Hizmet numarası (hizmet_listesi aracından alınır)")] int hizmet_id,
        [Description("Veteriner numarası (uygun_saatler aracından alınır)")] int veteriner_id,
        [Description("Randevu tarihi ve saati, yyyy-MM-dd HH:mm biçiminde. Örnek: 2026-12-03 10:30")] string tarih_saat,
        [Description("İsteğe bağlı, veterinere iletilecek not")] string? not = null)
    {
        var kullanıcı = çağıran();
        var hayvanlar = await _hayvan_servisi.listele(kullanıcı);

        List<Evcil_Hayvan> eşleşenler;
        if (int.TryParse(hayvan_adi, out var hayvan_id))
        {
            eşleşenler = hayvanlar.Where(h => h.id == hayvan_id).ToList();
        }
        else
        {
            eşleşenler = hayvanlar.Where(h => Biçim.aynı_mı(h.ad, hayvan_adi)).ToList();
        }

        if (eşleşenler.Count == 0)
        {
            return Json_Yardımcı.yaz(new { başarılı = false, neden = hayvan_adi + " adında kayıtlı bir evcil hayvanınız bulunamadı." });
        }

        if (eşleşenler.Count > 1)
        {
            return Json_Yardımcı.yaz(new
            {
                başarılı = false,
                neden = "Bu isimde birden fazla hayvan var, hayvan_adi alanına id değerini yazınız.",
                hayvanlar = eşleşenler.Select(h => new { h.id, h.ad, h.tür, sahip = h.sahip?.tam_ad }).ToList()
            });
        }

        if (!DateTime.TryParseExact(tarih_saat.Trim(), tarih_biçimleri, CultureInfo.InvariantCulture, DateTimeStyles.None, out var başlangıç))
        {
            return Json_Yardımcı.yaz(new { başarılı = false, neden = "Tarih ve saat yyyy-MM-dd HH:mm biçiminde olmalıdır. Örnek: 2026-12-03 10:30" });
        }

        var sonuç = await _randevu_servisi.oluştur(kullanıcı, eşleşenler[0].id, hizmet_id, veteriner_id, başlangıç, not);

        if (!sonuç.başarılı_mı)
        {
            if (sonuç.tür == Sonuç_Türü.Çakışma)
            {
                var boş_saatler = await _randevu_servisi.uygun_saatler(hizmet_id, başlangıç.Date);
                return Json_Yardımcı.yaz(new
                {
                    başarılı = false,
                    neden = sonuç.mesaj,
                    uygun_saatler = boş_saatler.Select(Dto_Dönüştürücü.uygun_veteriner).ToList()
                });
            }

            return Json_Yardımcı.yaz(new { başarılı = false, neden = sonuç.mesaj });
        }

        var randevu = await _randevu_servisi.getir(kullanıcı, sonuç.veri!.id);

        return Json_Yardımcı.yaz(new
        {
            başarılı = true,
            mesaj = sonuç.mesaj,
            randevu = Dto_Dönüştürücü.randevu(randevu!)
        });
    }
}
