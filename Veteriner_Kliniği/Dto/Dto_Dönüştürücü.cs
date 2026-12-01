using Veteriner_Kliniği.Models;
using Veteriner_Kliniği.Servisler;
using Veteriner_Kliniği.Yardımcılar;

namespace Veteriner_Kliniği.Dto;

public static class Dto_Dönüştürücü
{
    public static Hizmet_Dto hizmet(Hizmet hizmet)
    {
        return new Hizmet_Dto
        {
            id = hizmet.id,
            ad = hizmet.ad,
            açıklama = hizmet.açıklama,
            süre_dakika = hizmet.süre_dakika,
            ücret = hizmet.ücret,
            aktif_mi = hizmet.aktif_mi
        };
    }

    public static Veteriner_Dto veteriner(Veteriner veteriner)
    {
        return new Veteriner_Dto
        {
            id = veteriner.id,
            ad = veteriner.ad,
            soyad = veteriner.soyad,
            unvan = veteriner.unvan,
            tam_ad = veteriner.tam_ad,
            telefon = veteriner.telefon,
            özgeçmiş = veteriner.özgeçmiş,
            uzmanlıklar = veteriner.uzmanlıklar.Select(u => u.ad).OrderBy(a => a).ToList(),
            hizmetler = veteriner.hizmetler
                .OrderBy(h => h.ad)
                .Select(h => new Kısa_Dto { id = h.id, ad = h.ad })
                .ToList(),
            müsaitlikler = veteriner.müsaitlikler
                .OrderBy(m => m.gün).ThenBy(m => m.başlangıç)
                .Select(m => new Müsaitlik_Dto
                {
                    gün = m.gün.ToString(),
                    başlangıç = m.başlangıç.ToString("HH:mm"),
                    bitiş = m.bitiş.ToString("HH:mm")
                })
                .ToList()
        };
    }

    public static Hayvan_Dto hayvan(Evcil_Hayvan hayvan)
    {
        return new Hayvan_Dto
        {
            id = hayvan.id,
            ad = hayvan.ad,
            tür = hayvan.tür,
            ırk = hayvan.ırk,
            cinsiyet = hayvan.cinsiyet,
            doğum_tarihi = DateOnly.FromDateTime(hayvan.doğum_tarihi),
            yaş = Biçim.yaş(hayvan.doğum_tarihi),
            kilo = hayvan.kilo,
            fotoğraf = hayvan.fotoğraf_yolu,
            sahip = hayvan.sahip?.tam_ad ?? ""
        };
    }

    public static Aşı_Dto aşı(Aşı_Satırı satır)
    {
        var kayıt = satır.kayıt;
        return new Aşı_Dto
        {
            id = kayıt.id,
            hayvan_id = kayıt.evcil_hayvan_id,
            hayvan = kayıt.evcil_hayvan?.ad ?? "",
            aşı_adı = kayıt.aşı_adı,
            yapıldığı_tarih = DateOnly.FromDateTime(kayıt.yapıldığı_tarih),
            sonraki_doz_tarihi = kayıt.sonraki_doz_tarihi.HasValue ? DateOnly.FromDateTime(kayıt.sonraki_doz_tarihi.Value) : null,
            durum = satır.durum,
            kalan_gün = satır.kalan_gün,
            açıklama = kayıt.açıklama
        };
    }

    public static Aşı_Takvimi_Dto aşı_takvimi(Aşı_Takvimi takvim)
    {
        return new Aşı_Takvimi_Dto
        {
            hayvan_id = takvim.hayvan.id,
            hayvan = takvim.hayvan.ad,
            tür = takvim.hayvan.tür,
            geçmiş = takvim.geçmiş.Select(aşı).ToList(),
            yaklaşan = takvim.yaklaşan.Select(aşı).ToList()
        };
    }

    public static Randevu_Dto randevu(Randevu randevu)
    {
        Muayene_Notu_Dto? not = null;
        if (randevu.muayene_notu != null)
        {
            not = new Muayene_Notu_Dto
            {
                tanı = randevu.muayene_notu.tanı,
                tedavi = randevu.muayene_notu.tedavi,
                açıklama = randevu.muayene_notu.açıklama,
                ölçülen_kilo = randevu.muayene_notu.ölçülen_kilo,
                eklenme_tarihi = randevu.muayene_notu.eklenme_tarihi
            };
        }

        return new Randevu_Dto
        {
            id = randevu.id,
            hayvan_id = randevu.evcil_hayvan_id,
            hayvan = randevu.evcil_hayvan?.ad ?? "",
            sahip = randevu.evcil_hayvan?.sahip?.tam_ad ?? "",
            hizmet_id = randevu.hizmet_id,
            hizmet = randevu.hizmet?.ad ?? "",
            veteriner_id = randevu.veteriner_id,
            veteriner = randevu.veteriner?.tam_ad ?? "",
            başlangıç = randevu.başlangıç,
            bitiş = randevu.bitiş,
            süre_dakika = randevu.süre_dakika,
            ücret = randevu.ücret,
            durum = randevu.durum.ToString(),
            sahip_notu = randevu.sahip_notu,
            red_nedeni = randevu.red_nedeni,
            oluşturma_tarihi = randevu.oluşturma_tarihi,
            muayene_notu = not
        };
    }

    public static Uygun_Veteriner_Dto uygun_veteriner(Veteriner_Saatleri satır)
    {
        return new Uygun_Veteriner_Dto
        {
            veteriner_id = satır.veteriner.id,
            veteriner = satır.veteriner.tam_ad,
            uzmanlıklar = satır.veteriner.uzmanlıklar.Select(u => u.ad).OrderBy(a => a).ToList(),
            saatler = satır.saatler.Select(s => s.ToString("HH:mm")).ToList()
        };
    }

    public static Uygun_Saatler_Dto uygun_saatler(Hizmet hizmet, DateTime tarih, List<Veteriner_Saatleri> liste)
    {
        return new Uygun_Saatler_Dto
        {
            hizmet_id = hizmet.id,
            hizmet = hizmet.ad,
            tarih = DateOnly.FromDateTime(tarih),
            süre_dakika = hizmet.süre_dakika,
            ücret = hizmet.ücret,
            veterinerler = liste.Select(uygun_veteriner).ToList()
        };
    }
}
