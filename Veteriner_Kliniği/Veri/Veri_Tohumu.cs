using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Veteriner_Kliniği.Models;

namespace Veteriner_Kliniği.Veri;

public static class Veri_Tohumu
{
    public static async Task başlat(IServiceProvider servisler)
    {
        using var kapsam = servisler.CreateScope();
        var context = kapsam.ServiceProvider.GetRequiredService<Uygulama_Context>();
        var kullanıcı_yöneticisi = kapsam.ServiceProvider.GetRequiredService<UserManager<Kullanıcı>>();
        var rol_yöneticisi = kapsam.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

        await context.Database.MigrateAsync();

        foreach (var rol in new[] { Roller.admin, Roller.veteriner, Roller.üye })
        {
            if (!await rol_yöneticisi.RoleExistsAsync(rol))
            {
                await rol_yöneticisi.CreateAsync(new IdentityRole(rol));
            }
        }

        await kullanıcı_ekle(kullanıcı_yöneticisi, "b241210061@sakarya.edu.tr", "sau", "Batuhan", "Özkan", Roller.admin);

        if (await context.hizmetler.AnyAsync())
        {
            return;
        }

        var elif_hesabı = await kullanıcı_ekle(kullanıcı_yöneticisi, "elif@kayserihayvan.com", "vet123", "Elif", "Yıldırım", Roller.veteriner);
        var murat_hesabı = await kullanıcı_ekle(kullanıcı_yöneticisi, "murat@kayserihayvan.com", "vet123", "Murat", "Kaya", Roller.veteriner);
        var zeynep_hesabı = await kullanıcı_ekle(kullanıcı_yöneticisi, "zeynep@kayserihayvan.com", "vet123", "Zeynep", "Arslan", Roller.veteriner);
        var ayşe = await kullanıcı_ekle(kullanıcı_yöneticisi, "ayse@ornek.com", "uye123", "Ayşe", "Demir", Roller.üye);
        var mehmet = await kullanıcı_ekle(kullanıcı_yöneticisi, "mehmet@ornek.com", "uye123", "Mehmet", "Çelik", Roller.üye);

        var klinik = new Klinik
        {
            ad = "Kayseri Hayvan Hastanesi",
            adres = "Sahabiye Mah. Ahmet Paşa Cad. No:12 Kocasinan/Kayseri",
            telefon = "0352 555 12 34",
            e_posta = "iletisim@kayserihayvan.com"
        };

        foreach (var gün in Enum.GetValues<Gün>())
        {
            var saat = new Çalışma_Saati
            {
                gün = gün,
                açık_mı = gün != Gün.Pazar,
                açılış = new TimeOnly(9, 0),
                kapanış = new TimeOnly(19, 0)
            };

            if (gün == Gün.Cumartesi)
            {
                saat.açılış = new TimeOnly(10, 0);
                saat.kapanış = new TimeOnly(16, 0);
            }

            klinik.çalışma_saatleri.Add(saat);
        }

        context.klinikler.Add(klinik);

        var muayene = new Hizmet { ad = "Genel Muayene", açıklama = "Genel sağlık kontrolü, kilo ve ateş ölçümü.", süre_dakika = 30, ücret = 750 };
        var aşı = new Hizmet { ad = "Aşı Uygulaması", açıklama = "Karma, kuduz ve parazit aşıları.", süre_dakika = 15, ücret = 500 };
        var kısırlaştırma = new Hizmet { ad = "Kısırlaştırma", açıklama = "Kedi ve köpekler için kısırlaştırma operasyonu.", süre_dakika = 120, ücret = 6000 };
        var diş = new Hizmet { ad = "Diş Temizliği", açıklama = "Diş taşı temizliği ve ağız bakımı.", süre_dakika = 60, ücret = 2500 };
        var tıraş = new Hizmet { ad = "Tıraş ve Bakım", açıklama = "Tüy kesimi, tırnak kesimi ve banyo.", süre_dakika = 60, ücret = 1200 };
        context.hizmetler.AddRange(muayene, aşı, kısırlaştırma, diş, tıraş);

        var küçük_hayvan = new Uzmanlık { ad = "Küçük Hayvan" };
        var egzotik = new Uzmanlık { ad = "Egzotik Hayvan" };
        var cerrahi = new Uzmanlık { ad = "Cerrahi" };
        var dermatoloji = new Uzmanlık { ad = "Dermatoloji" };
        context.uzmanlıklar.AddRange(küçük_hayvan, egzotik, cerrahi, dermatoloji);

        var elif = new Veteriner
        {
            ad = "Elif",
            soyad = "Yıldırım",
            unvan = "Vet. Hek.",
            telefon = "0532 111 22 33",
            özgeçmiş = "Kedi ve köpeklerde iç hastalıkları ve deri hastalıkları üzerine çalışmaktadır.",
            kullanıcı_id = elif_hesabı.Id,
            uzmanlıklar = { küçük_hayvan, dermatoloji },
            hizmetler = { muayene, aşı, tıraş }
        };
        müsaitlik_ekle(elif, new TimeOnly(9, 0), new TimeOnly(17, 0), Gün.Pazartesi, Gün.Salı, Gün.Çarşamba, Gün.Perşembe, Gün.Cuma);

        var murat = new Veteriner
        {
            ad = "Murat",
            soyad = "Kaya",
            unvan = "Dr. Vet. Hek.",
            telefon = "0533 222 33 44",
            özgeçmiş = "Yumuşak doku cerrahisi ve diş tedavisi konusunda 10 yıllık deneyime sahiptir.",
            kullanıcı_id = murat_hesabı.Id,
            uzmanlıklar = { küçük_hayvan, cerrahi },
            hizmetler = { muayene, kısırlaştırma, diş }
        };
        müsaitlik_ekle(murat, new TimeOnly(10, 0), new TimeOnly(18, 0), Gün.Pazartesi, Gün.Çarşamba, Gün.Cuma);
        müsaitlik_ekle(murat, new TimeOnly(10, 0), new TimeOnly(14, 0), Gün.Cumartesi);

        var zeynep = new Veteriner
        {
            ad = "Zeynep",
            soyad = "Arslan",
            unvan = "Uzm. Vet. Hek.",
            telefon = "0535 333 44 55",
            özgeçmiş = "Kuş, tavşan ve sürüngen gibi egzotik hayvanların tedavisiyle ilgilenmektedir.",
            kullanıcı_id = zeynep_hesabı.Id,
            uzmanlıklar = { egzotik, küçük_hayvan },
            hizmetler = { muayene, aşı }
        };
        müsaitlik_ekle(zeynep, new TimeOnly(9, 0), new TimeOnly(15, 0), Gün.Salı, Gün.Perşembe);
        müsaitlik_ekle(zeynep, new TimeOnly(10, 0), new TimeOnly(16, 0), Gün.Cumartesi);

        context.veterinerler.AddRange(elif, murat, zeynep);

        var pamuk = new Evcil_Hayvan { ad = "Pamuk", tür = "Kedi", ırk = "Van Kedisi", cinsiyet = "Dişi", kilo = 4.2m, doğum_tarihi = new DateTime(2021, 5, 10), sahip_id = ayşe.Id };
        var limon = new Evcil_Hayvan { ad = "Limon", tür = "Kuş", ırk = "Muhabbet Kuşu", cinsiyet = "Erkek", kilo = 0.04m, doğum_tarihi = new DateTime(2024, 2, 3), sahip_id = ayşe.Id };
        var karabaş = new Evcil_Hayvan { ad = "Karabaş", tür = "Köpek", ırk = "Kangal", cinsiyet = "Erkek", kilo = 38.5m, doğum_tarihi = new DateTime(2019, 8, 22), sahip_id = mehmet.Id };
        context.evcil_hayvanlar.AddRange(pamuk, limon, karabaş);

        var r1 = randevu_oluştur(pamuk, aşı, elif, önceki_gün(DayOfWeek.Tuesday, 2).AddHours(10), Randevu_Durumu.Tamamlandı, "Yıllık aşı zamanı geldi.");
        r1.muayene_notu = new Muayene_Notu
        {
            tanı = "Genel durumu iyi, iç parazit uygulaması yapıldı.",
            tedavi = "Ek tedavi gerekmedi.",
            açıklama = "Bir sonraki karma aşı için hatırlatma yapılacak.",
            ölçülen_kilo = 4.2m,
            eklenme_tarihi = r1.bitiş
        };

        var r2 = randevu_oluştur(karabaş, muayene, murat, önceki_gün(DayOfWeek.Monday, 3).AddHours(11), Randevu_Durumu.Tamamlandı, "Kulağını çok kaşıyor.");
        r2.muayene_notu = new Muayene_Notu
        {
            tanı = "Kulak enfeksiyonu (otitis externa)",
            tedavi = "Kulak damlası 7 gün, günde 2 kez",
            açıklama = "Bir hafta sonra kontrol önerildi.",
            ölçülen_kilo = 38.5m,
            eklenme_tarihi = r2.bitiş
        };

        var r3 = randevu_oluştur(limon, muayene, zeynep, önceki_gün(DayOfWeek.Thursday, 1).AddHours(13), Randevu_Durumu.Tamamlandı, "Tüyleri dökülüyor.");
        r3.muayene_notu = new Muayene_Notu
        {
            tanı = "Mevsimsel tüy dökümü",
            tedavi = "Vitamin takviyesi 2 hafta",
            açıklama = "Kafes temizliği ve beslenme hakkında bilgi verildi.",
            ölçülen_kilo = 0.04m,
            eklenme_tarihi = r3.bitiş
        };

        var r4 = randevu_oluştur(pamuk, tıraş, elif, önceki_gün(DayOfWeek.Friday, 1).AddHours(15), Randevu_Durumu.İptal);
        var r5 = randevu_oluştur(pamuk, muayene, elif, sonraki_gün(DayOfWeek.Monday).AddHours(10), Randevu_Durumu.Onaylandı, "Genel kontrol.");
        var r6 = randevu_oluştur(karabaş, diş, murat, sonraki_gün(DayOfWeek.Wednesday).AddHours(14), Randevu_Durumu.Bekliyor);
        var r7 = randevu_oluştur(karabaş, kısırlaştırma, murat, sonraki_gün(DayOfWeek.Friday).AddHours(10), Randevu_Durumu.Reddedildi);
        r7.red_nedeni = "Kısırlaştırma öncesi kan tahlili gerekli, önce genel muayene randevusu alınız.";
        var r8 = randevu_oluştur(limon, aşı, zeynep, sonraki_gün(DayOfWeek.Tuesday).AddHours(11), Randevu_Durumu.Bekliyor);
        var r9 = randevu_oluştur(pamuk, aşı, elif, sonraki_gün(DayOfWeek.Thursday).AddHours(9).AddMinutes(30), Randevu_Durumu.Bekliyor, "Kuduz aşısı gecikti.");
        context.randevular.AddRange(r1, r2, r3, r4, r5, r6, r7, r8, r9);

        var bugün = DateTime.Today;
        context.aşı_kayıtları.AddRange(
            new Aşı_Kaydı { evcil_hayvan = pamuk, aşı_adı = "Karma Aşı (FVRCP)", yapıldığı_tarih = bugün.AddDays(-345), sonraki_doz_tarihi = bugün.AddDays(20) },
            new Aşı_Kaydı { evcil_hayvan = pamuk, aşı_adı = "Kuduz", yapıldığı_tarih = bugün.AddDays(-380), sonraki_doz_tarihi = bugün.AddDays(-15) },
            new Aşı_Kaydı { evcil_hayvan = pamuk, aşı_adı = "İç Parazit", yapıldığı_tarih = r1.başlangıç.Date, sonraki_doz_tarihi = r1.başlangıç.Date.AddDays(90), açıklama = "Muayene sırasında yapıldı." },
            new Aşı_Kaydı { evcil_hayvan = karabaş, aşı_adı = "Karma Aşı (DHPPi+L)", yapıldığı_tarih = bugün.AddDays(-400), sonraki_doz_tarihi = bugün.AddDays(-35) },
            new Aşı_Kaydı { evcil_hayvan = karabaş, aşı_adı = "Karma Aşı (DHPPi+L)", yapıldığı_tarih = bugün.AddDays(-30), sonraki_doz_tarihi = bugün.AddDays(335) },
            new Aşı_Kaydı { evcil_hayvan = karabaş, aşı_adı = "Kuduz", yapıldığı_tarih = bugün.AddDays(-100), sonraki_doz_tarihi = bugün.AddDays(265) },
            new Aşı_Kaydı { evcil_hayvan = karabaş, aşı_adı = "Lyme", yapıldığı_tarih = bugün.AddDays(-20), açıklama = "Tek doz uygulandı." },
            new Aşı_Kaydı { evcil_hayvan = limon, aşı_adı = "Polyomavirüs", yapıldığı_tarih = bugün.AddDays(-50), sonraki_doz_tarihi = bugün.AddDays(10) });

        await context.SaveChangesAsync();
    }

    private static async Task<Kullanıcı> kullanıcı_ekle(UserManager<Kullanıcı> yönetici, string e_posta, string şifre, string ad, string soyad, string rol)
    {
        var kullanıcı = await yönetici.FindByEmailAsync(e_posta);

        if (kullanıcı == null)
        {
            kullanıcı = new Kullanıcı
            {
                UserName = e_posta,
                Email = e_posta,
                EmailConfirmed = true,
                ad = ad,
                soyad = soyad
            };

            var sonuç = await yönetici.CreateAsync(kullanıcı, şifre);
            if (!sonuç.Succeeded)
            {
                throw new Exception(e_posta + " oluşturulamadı: " + string.Join(", ", sonuç.Errors.Select(e => e.Description)));
            }
        }

        if (!await yönetici.IsInRoleAsync(kullanıcı, rol))
        {
            await yönetici.AddToRoleAsync(kullanıcı, rol);
        }

        return kullanıcı;
    }

    private static void müsaitlik_ekle(Veteriner veteriner, TimeOnly başlangıç, TimeOnly bitiş, params Gün[] günler)
    {
        foreach (var gün in günler)
        {
            veteriner.müsaitlikler.Add(new Veteriner_Müsaitlik { gün = gün, başlangıç = başlangıç, bitiş = bitiş });
        }
    }

    private static DateTime önceki_gün(DayOfWeek gün, int kaç_hafta_önce)
    {
        var tarih = DateTime.Today.AddDays(-1);
        while (tarih.DayOfWeek != gün)
        {
            tarih = tarih.AddDays(-1);
        }

        return tarih.AddDays(-7 * (kaç_hafta_önce - 1));
    }

    private static DateTime sonraki_gün(DayOfWeek gün)
    {
        var tarih = DateTime.Today.AddDays(1);
        while (tarih.DayOfWeek != gün)
        {
            tarih = tarih.AddDays(1);
        }

        return tarih;
    }

    private static Randevu randevu_oluştur(Evcil_Hayvan hayvan, Hizmet hizmet, Veteriner veteriner, DateTime başlangıç, Randevu_Durumu durum, string? not = null)
    {
        return new Randevu
        {
            evcil_hayvan = hayvan,
            hizmet = hizmet,
            veteriner = veteriner,
            başlangıç = başlangıç,
            bitiş = başlangıç.AddMinutes(hizmet.süre_dakika),
            süre_dakika = hizmet.süre_dakika,
            ücret = hizmet.ücret,
            durum = durum,
            sahip_notu = not,
            oluşturma_tarihi = (başlangıç < DateTime.Now ? başlangıç : DateTime.Now).AddDays(-2)
        };
    }
}
