# Veteriner Kliniği Randevu ve Hasta Takip Sistemi

- **Öğrenci No:** B241210061
- **Ad Soyad:** Batuhan Özkan
- **Ders Grubu:** 1B
- **GitHub:** https://github.com/BATUHAN20171/Veteriner_Klinigi

Web Programlama dersi (2026-2027 Güz) dönem projesi raporudur.

## İçindekiler

1. [Giriş](#1-giriş)
2. [Kullanılan Teknolojiler](#2-kullanılan-teknolojiler)
3. [Proje Yapısı](#3-proje-yapısı)
4. [Veritabanı Modeli (ER Diyagramı)](#4-veritabanı-modeli-er-diyagramı)
5. [Roller ve Yetkiler](#5-roller-ve-yetkiler)
6. [Önemli İş Kuralları](#6-önemli-iş-kuralları)
7. [Kurulum ve Çalıştırma](#7-kurulum-ve-çalıştırma)
8. [Ekran Görüntüleri](#8-ekran-görüntüleri)
9. [REST API](#9-rest-api)
10. [MCP Sunucusu](#10-mcp-sunucusu)

## 1. Giriş

Bu projede tek bir veteriner kliniği ("Kayseri Hayvan Hastanesi") için bir randevu ve hasta takip sistemi geliştirdim. Uygulama ASP.NET Core MVC ile yazıldı ve üç tür kullanıcıya hizmet veriyor:

- **Hayvan sahibi (Üye):** Siteye kayıt olur, evcil hayvanlarını (tür, ırk, doğum tarihi, kilo, isteğe bağlı fotoğraf) ekler, aşı kayıtlarını tutar ve hizmet, hayvan ve veteriner seçerek randevu talebi oluşturur.
- **Veteriner:** Kendi müsaitlik saatlerini girer, kendisine gelen randevu taleplerini onaylar ya da reddeder, randevu saati geldikten sonra muayene notu yazar. Not girilince randevu "Tamamlandı" olur.
- **Yönetici (Admin):** Hizmetleri, uzmanlık alanlarını, veterinerleri, klinik bilgilerini ve çalışma saatlerini, kullanıcıları ve bütün kayıtları yönetir. Yönetim panelinde hizmet ve veteriner bazında randevu sayısı ve ciro raporlarını görür.

Randevu alınırken sistem; klinik çalışma saatlerini, veterinerin o günkü müsaitliğini, veterinerin o hizmeti verip vermediğini ve hizmet süresini hesaba katarak çakışmaları kontrol eder. Uygun olmayan bir saat seçilirse kullanıcıya nedenini açıklayan bir mesaj gösterilir. Uygun saatler randevu formunda REST API'den jQuery ile çekilip düğme olarak listelenir.

Projede ayrıca iki dış arayüz var:

- **REST API (`/api/...`):** Hizmet, veteriner, hayvan, aşı, randevu ve rapor uçları. Veriler DTO olarak döner, filtreleme LINQ ile yapılır.
- **MCP sunucusu (`/mcp`):** Bir yapay zekâ asistanının çağırabileceği araçlar sunar. Örneğin hayvan sahibi asistana "Pamuk'un bir sonraki aşısı ne zaman?" diye sorduğunda asistan cevabı `asi_takvimi` aracıyla doğrudan bu uygulamadan alır. MCP araçları, MVC sayfaları ve REST API aynı servis katmanını kullandığı için iş kuralları tek yerde yazılıdır.

## 2. Kullanılan Teknolojiler

| Alan | Teknoloji |
|---|---|
| Dil ve çatı | C#, ASP.NET Core MVC (.NET 10) |
| Veritabanı | SQLite, Entity Framework Core 10 (Code First, Migration), LINQ |
| Kimlik ve yetki | ASP.NET Core Identity (rol tabanlı yetkilendirme) |
| API | ASP.NET Core Web API (`[ApiController]`, DTO'lar) |
| MCP | ModelContextProtocol.AspNetCore 2.4.0 (Streamable HTTP) |
| Ön yüz | Razor görünümleri, Bootstrap 5, Bootstrap Icons, HTML5, CSS3, JavaScript, jQuery |
| Doğrulama | Data Annotations (sunucu tarafı), jQuery Validation + Unobtrusive (istemci tarafı) |

## 3. Proje Yapısı

```text
Veteriner_Klinigi/
├── README.md
├── Veteriner_Kliniği.slnx
├── dotnet-tools.json            dotnet-ef aracı
└── Veteriner_Kliniği/
    ├── Controllers/             MVC denetleyicileri (11 adet)
    │   └── Api/                 REST API denetleyicileri
    ├── Doğrulama/               özel doğrulama özniteliği (Gelecek_Tarih_Olamaz)
    ├── Dto/                     API ve MCP için veri aktarım nesneleri
    ├── Görünüm_Modelleri/       form ve sayfa modelleri
    ├── Mcp/                     MCP araçları (Klinik_Araçları)
    ├── Models/                  varlık sınıfları
    ├── Servisler/               iş kuralları (Randevu, Hayvan, Aşı, Rapor, Erişim, Fotoğraf, MCP anahtarı)
    ├── Veri/                    DbContext, migration ve tohum verisi
    ├── Views/                   Razor görünümleri
    ├── Yardımcılar/             tarih, para ve saat biçimlendirme
    ├── Yetkilendirme/           MCP anahtar doğrulayıcı, Türkçe Identity hata mesajları
    ├── wwwroot/                 css, js ve kütüphaneler
    └── Program.cs
```

Katmanlar şöyle çalışıyor: denetleyiciler (MVC ve API) ile MCP araçları doğrudan veritabanına yazmaz, `Servisler` klasöründeki sınıfları çağırır. Örneğin randevu çakışma kontrolü yalnız `Randevu_Servisi` içinde yazılıdır; randevu formdan, API'den ya da MCP'den alınsa da aynı kurallar uygulanır. Servisler sonucu `Sonuç<T>` nesnesiyle döner (Başarılı, Geçersiz, Bulunamadı, Çakışma, Yetkisiz). MVC tarafı bunu ekranda mesaja, API tarafı da HTTP durum koduna çevirir.

## 4. Veritabanı Modeli (ER Diyagramı)

Veritabanı EF Core Code First ile oluşturuldu (migration: `İlk_Kurulum`). Diyagramın her ortamda düzgün çizilmesi için içinde Türkçe karakter kullanmadım; gerçek sınıf ve tablo adları diyagramın altındaki tabloda yazılı.

```mermaid
erDiagram
    Kullanici ||--o{ Evcil_Hayvan : "sahibidir"
    Kullanici ||--o{ AspNetUserRoles : ""
    AspNetRoles ||--o{ AspNetUserRoles : ""
    Kullanici |o--o| Veteriner : "giriş hesabı"
    Evcil_Hayvan ||--o{ Asi_Kaydi : "aşı geçmişi"
    Evcil_Hayvan ||--o{ Randevu : ""
    Hizmet ||--o{ Randevu : ""
    Veteriner ||--o{ Randevu : ""
    Randevu ||--o| Muayene_Notu : "muayene notu"
    Veteriner ||--o{ Veteriner_Musaitlik : "müsaitlik"
    Veteriner ||--o{ Veteriner_Hizmetleri : ""
    Hizmet ||--o{ Veteriner_Hizmetleri : ""
    Veteriner ||--o{ Veteriner_Uzmanliklari : ""
    Uzmanlik ||--o{ Veteriner_Uzmanliklari : ""
    Klinik ||--o{ Calisma_Saati : "çalışma saatleri"

    Kullanici {
        string Id PK
        string Email
        string PhoneNumber
        string PasswordHash
        string ad
        string soyad
        DateTime kayit_tarihi
        string mcp_anahtar_ozeti
    }
    AspNetRoles {
        string Id PK
        string Name
    }
    AspNetUserRoles {
        string UserId PK, FK
        string RoleId PK, FK
    }
    Evcil_Hayvan {
        int id PK
        string ad
        string tur
        string irk
        DateTime dogum_tarihi
        decimal kilo
        string cinsiyet
        string fotograf_yolu
        string sahip_id FK
    }
    Asi_Kaydi {
        int id PK
        int evcil_hayvan_id FK
        string asi_adi
        DateTime yapildigi_tarih
        DateTime sonraki_doz_tarihi
        string aciklama
    }
    Hizmet {
        int id PK
        string ad UK
        string aciklama
        int sure_dakika
        decimal ucret
        bool aktif_mi
    }
    Uzmanlik {
        int id PK
        string ad UK
    }
    Veteriner {
        int id PK
        string ad
        string soyad
        string unvan
        string telefon
        string ozgecmis
        string kullanici_id FK, UK
    }
    Veteriner_Hizmetleri {
        int hizmetlerid PK, FK
        int veterinerlerid PK, FK
    }
    Veteriner_Uzmanliklari {
        int uzmanliklarid PK, FK
        int veterinerlerid PK, FK
    }
    Veteriner_Musaitlik {
        int id PK
        int veteriner_id FK
        int gun
        TimeOnly baslangic
        TimeOnly bitis
    }
    Randevu {
        int id PK
        int evcil_hayvan_id FK
        int hizmet_id FK
        int veteriner_id FK
        DateTime baslangic
        DateTime bitis
        int sure_dakika
        decimal ucret
        string durum
        string sahip_notu
        string red_nedeni
        DateTime olusturma_tarihi
    }
    Muayene_Notu {
        int id PK
        int randevu_id FK, UK
        string tani
        string tedavi
        string aciklama
        decimal olculen_kilo
        DateTime eklenme_tarihi
    }
    Klinik {
        int id PK
        string ad
        string adres
        string telefon
        string e_posta
    }
    Calisma_Saati {
        int id PK
        int klinik_id FK
        int gun
        bool acik_mi
        TimeOnly acilis
        TimeOnly kapanis
    }
```

| Model sınıfı | Tablo | Açıklama |
|---|---|---|
| `Kullanıcı` (IdentityUser) | `AspNetUsers` | Üye, veteriner ve yönetici hesapları. Identity alanlarına ek olarak `ad`, `soyad`, `kayıt_tarihi`, `mcp_anahtar_özeti` |
| (Identity) | `AspNetRoles`, `AspNetUserRoles` | Roller: Admin, Veteriner, Üye |
| `Evcil_Hayvan` | `evcil_hayvanlar` | `ad`, `tür`, `ırk`, `doğum_tarihi`, `kilo`, `cinsiyet`, `fotoğraf_yolu`, `sahip_id` |
| `Aşı_Kaydı` | `aşı_kayıtları` | `aşı_adı`, `yapıldığı_tarih`, `sonraki_doz_tarihi`, `açıklama` |
| `Hizmet` | `hizmetler` | `ad` (benzersiz), `açıklama`, `süre_dakika`, `ücret`, `aktif_mi` |
| `Uzmanlık` | `uzmanlıklar` | `ad` (benzersiz) |
| `Veteriner` | `veterinerler` | `ad`, `soyad`, `unvan`, `telefon`, `özgeçmiş`, `kullanıcı_id` (benzersiz) |
| (ara tablo) | `veteriner_hizmetleri` | Veteriner ile Hizmet arasındaki çoka çok ilişki |
| (ara tablo) | `veteriner_uzmanlıkları` | Veteriner ile Uzmanlık arasındaki çoka çok ilişki |
| `Veteriner_Müsaitlik` | `veteriner_müsaitlikleri` | `gün`, `başlangıç`, `bitiş` |
| `Randevu` | `randevular` | `başlangıç`, `bitiş`, `süre_dakika`, `ücret`, `durum`, `sahip_notu`, `red_nedeni`, `oluşturma_tarihi` |
| `Muayene_Notu` | `muayene_notları` | `tanı`, `tedavi`, `açıklama`, `ölçülen_kilo`, `eklenme_tarihi` (her randevuya en fazla bir not) |
| `Klinik` | `klinikler` | `ad`, `adres`, `telefon`, `e_posta` |
| `Çalışma_Saati` | `çalışma_saatleri` | `gün`, `açık_mı`, `açılış`, `kapanış` (her gün için bir kayıt) |

Model ile ilgili bazı notlar:

- `Gün` bir enum'dur (Pazartesi = 1 … Pazar = 7) ve veritabanında sayı olarak tutulur. `Randevu.durum` ise `Randevu_Durumu` enum'udur (Bekliyor, Onaylandı, Reddedildi, Tamamlandı, İptal) ve metin olarak saklanır.
- Randevudaki `süre_dakika` ve `ücret`, randevu alındığı andaki hizmetten kopyalanır. Böylece hizmetin ücreti sonradan değişse de eski randevuların ücreti ve ciro raporu bozulmaz.
- Randevu ile Hizmet ve Randevu ile Veteriner ilişkileri `Restrict` silme davranışındadır: randevusu olan bir hizmet ya da veteriner silinemez. Diğer ilişkiler `Cascade`'dir (örneğin bir hayvan silinince aşı kayıtları ve randevuları da silinir).
- `Hizmet.ad`, `Uzmanlık.ad`, `Veteriner.kullanıcı_id` ve `Çalışma_Saati(klinik_id, gün)` alanlarında benzersiz indeks vardır.
- SQLite `decimal` türünü desteklemediği için para ve kilo alanları veritabanında `double` olarak saklanır (`HasConversion<double>()`).
- MCP anahtarının kendisi saklanmaz, yalnız SHA-256 özeti `mcp_anahtar_özeti` alanında tutulur.

## 5. Roller ve Yetkiler

Sistemde üç rol var: **Admin**, **Veteriner** ve **Üye**. Yeni kayıt olan herkes Üye rolünü alır. Veteriner hesaplarını yönetici, veteriner formundan giriş e-postası ve şifre vererek oluşturur.

| İşlem | Üye | Veteriner | Admin |
|---|---|---|---|
| Anasayfa, veteriner listesi ve veteriner detayı (giriş yapmadan da açılır) | ✓ | ✓ | ✓ |
| Evcil hayvan ekleme, düzenleme, silme | Yalnız kendi hayvanları | – | Bütün hayvanlar |
| Hayvanları görme | Yalnız kendi hayvanları | Kendi randevularındaki hayvanlar | Hepsi |
| Aşı kaydı ekleme, düzenleme, silme | Kendi hayvanları için | Randevusundaki hayvanlar için | Hepsi |
| Randevu talebi oluşturma, değiştirme, iptal | Kendi hayvanları için | – | ✓ |
| Randevu onaylama ve reddetme | – | Yalnız kendi randevuları | Hepsi |
| Muayene notu girme | – | Yalnız kendi randevuları | ✓ |
| Müsaitlik saatleri | – | Yalnız kendi saatleri | Bütün veterinerler |
| Hizmet, uzmanlık, veteriner, klinik ve kullanıcı yönetimi | – | – | ✓ |
| Yönetim paneli ve raporlar | – | – | ✓ |
| MCP anahtarı üretme (Profil) | ✓ | ✓ | ✓ |

Yetkilendirme iki katmanda yapılıyor:

1. **Rol kontrolü:** Denetleyicilerde `[Authorize]` ve `[Authorize(Roles = ...)]` öznitelikleri var. Yetkisi olmayan kullanıcı MVC'de "Erişim Engellendi" sayfasına yönlenir, API'de `403` alır. Giriş yapmamış kullanıcı MVC'de giriş sayfasına yönlenir, API'de `401` alır.
2. **Kayıt sahipliği kontrolü:** `Erişim_Servisi` her sorguyu kullanıcının rolüne göre süzer. Admin her şeyi görür, veteriner yalnız kendi randevularını ve o randevulardaki hayvanları görür, üye yalnız kendi kayıtlarını görür. Bu yüzden bir üye adres çubuğunda id değiştirerek başka birinin hayvanını, randevusunu ya da aşı kaydını açmaya çalışırsa kayıt "bulunamadı" (`404`) olarak döner. Böylece başka bir kaydın var olup olmadığı da belli olmaz.

Örnek: Ayşe, Mehmet'in köpeği Karabaş'ın (id = 3) kaydını API'den istediğinde:

İstek (Üye Ayşe hesabıyla):

```http
GET /api/hayvanlar/3
```

Yanıt: `404 Not Found`

```json
{
  "hata": "Evcil hayvan bulunamadı."
}
```

## 6. Önemli İş Kuralları

**Randevu**

- Randevu her zaman "Bekliyor" durumunda oluşur. Veteriner ya da yönetici onaylar veya reddeder; reddederken neden yazmak zorunludur.
- Randevu saatleri 15 dakikalık adımlarla seçilir. Bitiş saati, hizmetin süresi eklenerek hesaplanır.
- Bir saat şu durumlarda kabul edilmez ve kullanıcıya nedeni gösterilir:
  - geçmiş bir tarih ya da saat seçilmişse,
  - klinik o gün kapalıysa ya da hizmet klinik kapanmadan bitmiyorsa,
  - seçilen veteriner o hizmeti vermiyorsa,
  - veteriner o gün çalışmıyorsa ya da hizmet süresi müsaitlik aralığına sığmıyorsa,
  - veterinerin aynı saatlere denk gelen bekleyen ya da onaylı başka bir randevusu varsa (hizmet süresi hesaba katılır),
  - aynı hayvanın aynı saatlerde başka bir randevusu varsa.
- Üye, ileri tarihli bekleyen ya da onaylı randevusunu değiştirebilir; değişiklikten sonra randevu yeniden onay bekler. Saati geçmemiş randevular iptal edilebilir.
- Muayene notu yalnız onaylı ve saati gelmiş randevuya girilir. Not kaydedilince randevu "Tamamlandı" olur. Ciro raporunda yalnız tamamlanan randevuların ücreti toplanır.

**Aşı takvimi**

Her aşı kaydının durumu sonraki doz tarihine göre hesaplanır:

| Durum | Anlamı |
|---|---|
| Tek doz | Sonraki doz tarihi girilmemiş |
| Yenilendi | Aynı aşı daha sonra tekrar yapılmış |
| Gecikti | Sonraki doz tarihi geçmiş |
| Yaklaşıyor | Sonraki doza 30 gün ya da daha az kalmış |
| Planlandı | Sonraki doza 30 günden fazla var |

Anasayfada giriş yapan kullanıcı için yaklaşan aşılar ve yaklaşan randevular listelenir.

**Doğrulama**

- Modellerde Data Annotations ile Türkçe hata mesajları tanımlı (`Required`, `StringLength`, `Range`, `EmailAddress` vb.). Aşı ve doğum tarihi için ileri tarih girilmesini engelleyen özel bir öznitelik (`Gelecek_Tarih_Olamaz`) yazdım. Aşı kaydında sonraki doz tarihinin yapıldığı tarihten sonra olması `IValidatableObject` ile kontrol ediliyor.
- Formlarda aynı kurallar jQuery Validation ile tarayıcıda da çalışır; sunucu tarafı kontrol her durumda tekrar yapılır.
- Hayvan fotoğrafı en fazla 2 MB olabilir ve `wwwroot/yuklemeler` klasörüne kaydedilir.

## 7. Kurulum ve Çalıştırma

Gereksinim: .NET 10 SDK.

```bash
git clone https://github.com/BATUHAN20171/Veteriner_Klinigi.git
cd Veteriner_Klinigi
dotnet tool restore
cd Veteriner_Kliniği
dotnet run
```

Uygulama `http://localhost:5080` adresinde açılır. Ayrı bir veritabanı kurmak gerekmez: ilk açılışta proje klasöründe `veteriner_klinigi.db` adında bir SQLite dosyası oluşur, migration otomatik uygulanır ve veritabanı boşsa örnek veriler yüklenir. Temiz veriyle başlamak için uygulama kapalıyken bu dosyayı silmek yeterli.

`dotnet tool restore` komutu `dotnet-ef` aracını kurar. Migration'ı elle uygulamak isterseniz proje klasöründe `dotnet ef database update` komutu da kullanılabilir.

**Test hesapları**

| Rol | E-posta | Şifre |
|---|---|---|
| Admin | b241210061@sakarya.edu.tr | sau |
| Veteriner | elif@kayserihayvan.com, murat@kayserihayvan.com, zeynep@kayserihayvan.com | vet123 |
| Üye | ayse@ornek.com, mehmet@ornek.com | uye123 |

**Örnek veriler:** "Kayseri Hayvan Hastanesi" (hafta içi 09:00-19:00, cumartesi 10:00-16:00, pazar kapalı); 5 hizmet (Genel Muayene, Aşı Uygulaması, Kısırlaştırma, Diş Temizliği, Tıraş ve Bakım); 4 uzmanlık alanı; 3 veteriner (Elif Yıldırım, Murat Kaya, Zeynep Arslan); 3 evcil hayvan (Ayşe'nin kedisi Pamuk ve muhabbet kuşu Limon, Mehmet'in köpeği Karabaş); 9 randevu ve 8 aşı kaydı. Örnek randevu ve aşı tarihleri, uygulamanın ilk açıldığı güne göre ayarlanır.

## 8. Ekran Görüntüleri

Ekran görüntüleri `docs/ekran_goruntuleri/` klasöründedir.

| No | Dosya | Sayfa | Hesap |
|---|---|---|---|
| 1 | `01_anasayfa.png` | Anasayfa (`/`) | Giriş yapmadan |
| 2 | `02_giris.png` | Giriş sayfası (`/Hesap/Giriş`) | Giriş yapmadan |
| 3 | `03_kayit_dogrulama.png` | Kayıt sayfası, boş gönderilince çıkan doğrulama mesajları (`/Hesap/Kayıt`) | Giriş yapmadan |
| 4 | `04_veterinerler.png` | Veterinerlerimiz listesi, uzmanlık ve hizmet filtresi (`/Veteriner`) | Giriş yapmadan |
| 5 | `05_veteriner_detay.png` | Veteriner detayı (`/Veteriner/Detay/1`) | Giriş yapmadan |
| 6 | `06_uye_anasayfa.png` | Üyenin anasayfası: yaklaşan aşılar ve randevular | Ayşe |
| 7 | `07_hayvanlarim.png` | Hayvanlarım listesi (`/Hayvan`) | Ayşe |
| 8 | `08_hayvan_ekle.png` | Hayvan ekleme formu, fotoğraf yükleme (`/Hayvan/Ekle`) | Ayşe |
| 9 | `09_hayvan_detay.png` | Hayvan detayı: aşı takvimi ve randevular (`/Hayvan/Detay/1`) | Ayşe |
| 10 | `10_asi_takvimi.png` | Aşı takvimi (`/Aşı`) | Ayşe |
| 11 | `11_randevu_al.png` | Randevu alma formu, uygun saat düğmeleri (`/Randevu/Ekle`) | Ayşe |
| 12 | `12_randevu_cakisma.png` | Dolu bir saat seçilince çıkan çakışma uyarısı | Ayşe |
| 13 | `13_randevularim.png` | Randevularım listesi (`/Randevu`) | Ayşe |
| 14 | `14_erisim_engellendi.png` | Üyenin yönetim sayfasını açmaya çalışması (`/Yönetim`) | Ayşe |
| 15 | `15_veteriner_randevular.png` | Veterinerin randevuları: onaylama ve reddetme (`/Randevu`) | Elif |
| 16 | `16_muayene_notu.png` | Muayene notu formu (`/Randevu/Muayene/<id>`) | Elif |
| 17 | `17_musaitlik.png` | Müsaitlik saatleri (`/Veteriner/Müsaitlik`) | Elif |
| 18 | `18_yonetim_paneli.png` | Yönetim paneli ve raporlar (`/Yönetim`) | Admin |
| 19 | `19_hizmetler.png` | Hizmet yönetimi (`/Hizmet`) | Admin |
| 20 | `20_veteriner_formu.png` | Veteriner ekleme formu, hizmet ve uzmanlık seçimi (`/Veteriner/Ekle`) | Admin |
| 21 | `21_uzmanliklar.png` | Uzmanlık alanları (`/Uzmanlık`) | Admin |
| 22 | `22_klinik_bilgileri.png` | Klinik bilgileri ve çalışma saatleri (`/Klinik`) | Admin |
| 23 | `23_kullanicilar.png` | Kullanıcı yönetimi ve rol değiştirme (`/Kullanıcı`) | Admin |
| 24 | `24_profil_mcp_anahtari.png` | Profil sayfası ve MCP anahtarı üretme (`/Hesap/Profil`) | Ayşe |
| 25 | `25_mcp_istemci.png` | MCP istemcisinden araç çağrısı (bkz. [MCP Sunucusu](#10-mcp-sunucusu)) | Ayşe'nin anahtarı |

**Anasayfa**

![Anasayfa](docs/ekran_goruntuleri/01_anasayfa.png)

**Giriş ve kayıt**

![Giriş sayfası](docs/ekran_goruntuleri/02_giris.png)
![Kayıt sayfası doğrulama mesajları](docs/ekran_goruntuleri/03_kayit_dogrulama.png)

**Veterinerler**

![Veterinerlerimiz](docs/ekran_goruntuleri/04_veterinerler.png)
![Veteriner detayı](docs/ekran_goruntuleri/05_veteriner_detay.png)

**Üye sayfaları**

![Üye anasayfası](docs/ekran_goruntuleri/06_uye_anasayfa.png)
![Hayvanlarım](docs/ekran_goruntuleri/07_hayvanlarim.png)
![Hayvan ekleme](docs/ekran_goruntuleri/08_hayvan_ekle.png)
![Hayvan detayı](docs/ekran_goruntuleri/09_hayvan_detay.png)
![Aşı takvimi](docs/ekran_goruntuleri/10_asi_takvimi.png)
![Randevu alma](docs/ekran_goruntuleri/11_randevu_al.png)
![Randevu çakışma uyarısı](docs/ekran_goruntuleri/12_randevu_cakisma.png)
![Randevularım](docs/ekran_goruntuleri/13_randevularim.png)
![Erişim engellendi](docs/ekran_goruntuleri/14_erisim_engellendi.png)

**Veteriner sayfaları**

![Veterinerin randevuları](docs/ekran_goruntuleri/15_veteriner_randevular.png)
![Muayene notu](docs/ekran_goruntuleri/16_muayene_notu.png)
![Müsaitlik saatleri](docs/ekran_goruntuleri/17_musaitlik.png)

**Yönetici sayfaları**

![Yönetim paneli](docs/ekran_goruntuleri/18_yonetim_paneli.png)
![Hizmet yönetimi](docs/ekran_goruntuleri/19_hizmetler.png)
![Veteriner formu](docs/ekran_goruntuleri/20_veteriner_formu.png)
![Uzmanlık alanları](docs/ekran_goruntuleri/21_uzmanliklar.png)
![Klinik bilgileri](docs/ekran_goruntuleri/22_klinik_bilgileri.png)
![Kullanıcı yönetimi](docs/ekran_goruntuleri/23_kullanicilar.png)

**Profil ve MCP anahtarı**

![Profil ve MCP anahtarı](docs/ekran_goruntuleri/24_profil_mcp_anahtari.png)

## 9. REST API

### 9.1 Genel bilgiler

- Bütün uçlar `/api` ile başlar ve JSON döner. JSON alan adları Türkçedir.
- Kimlik doğrulama: Siteye giriş yapınca oluşan çerez ya da Profil sayfasından üretilen MCP anahtarı (`Authorization: Bearer <anahtar>`) kabul edilir. Yalnız `GET /api/veterinerler/uygun` giriş yapmadan kullanılabilir, çünkü randevu formu da bu ucu kullanıyor.
- Varlıklar doğrudan dönmez; her uç `Dto/` klasöründeki DTO sınıflarını döner.
- Filtreleme ve raporlar LINQ sorgularıyla yapılır.
- Hatalarda gövde `{ "hata": "...", "alanlar": { ... } }` biçimindedir (`Hata_Dto`).

Kullanılan durum kodları:

| Kod | Ne zaman |
|---|---|
| 200 | Okuma, güncelleme, onaylama, reddetme, iptal |
| 201 | Yeni kayıt oluşturuldu |
| 204 | Kayıt silindi |
| 400 | Doğrulama hatası |
| 401 | Giriş yapılmamış |
| 403 | Rol yetkisi yok |
| 404 | Kayıt yok ya da başka bir kullanıcıya ait |
| 409 | Çakışma (dolu saat, aynı adlı hizmet, randevusu olan hizmeti silme) |

Örnek `curl` çağrısı (anahtar Profil sayfasından alınır):

```bash
curl -H "Authorization: Bearer vk_..." http://localhost:5080/api/hayvanlar
```

Aşağıdaki örnekler uygulama tohum verisiyle çalışırken alınmış gerçek çıktılardır.

### 9.2 Uç listesi

| Metot | Yol | Açıklama | Yetki |
|---|---|---|---|
| GET | `/api/hizmetler?aktif=` | Hizmetleri listeler, `aktif=true` ile yalnız aktifler | Giriş yapmış herkes |
| GET | `/api/hizmetler/{id}` | Tek hizmet | Giriş yapmış herkes |
| POST | `/api/hizmetler` | Hizmet ekler | Admin |
| PUT | `/api/hizmetler/{id}` | Hizmeti günceller | Admin |
| DELETE | `/api/hizmetler/{id}` | Hizmeti siler (randevusu varsa 409) | Admin |
| GET | `/api/veterinerler?hizmet_id=&uzmanlik_id=` | Bütün veterinerler, hizmete ve uzmanlığa göre filtre | Giriş yapmış herkes |
| GET | `/api/veterinerler/{id}` | Tek veteriner | Giriş yapmış herkes |
| GET | `/api/veterinerler/uygun?hizmet_id=&tarih=&veteriner_id=` | Seçilen tarihte hizmeti verebilecek veterinerler ve boş saatleri | Herkes |
| GET | `/api/hayvanlar?tur=&ara=` | Hayvanları listeler (türe ve ada göre) | Giriş yapmış herkes (kendi kayıtları) |
| GET | `/api/hayvanlar/{id}` | Tek hayvan | Sahibi, ilgili veteriner, Admin |
| POST | `/api/hayvanlar` | Hayvan ekler | Üye, Admin |
| PUT | `/api/hayvanlar/{id}` | Hayvanı günceller | Sahibi, Admin |
| DELETE | `/api/hayvanlar/{id}` | Hayvanı siler | Sahibi, Admin |
| GET | `/api/hayvanlar/{id}/asilar` | Hayvanın aşı geçmişi ve yaklaşan dozları | Sahibi, ilgili veteriner, Admin |
| POST | `/api/hayvanlar/{id}/asilar` | Hayvana aşı kaydı ekler | Sahibi, ilgili veteriner, Admin |
| GET | `/api/asilar?hayvan_id=&ara=` | Aşı kayıtlarını listeler | Giriş yapmış herkes (kendi kayıtları) |
| GET | `/api/asilar/yaklasan?gun=30` | Sonraki dozu verilen gün içinde olan ya da gecikmiş aşılar | Giriş yapmış herkes (kendi kayıtları) |
| GET | `/api/asilar/{id}` | Tek aşı kaydı | Kaydı görebilenler |
| PUT | `/api/asilar/{id}` | Aşı kaydını günceller | Kaydı görebilenler |
| DELETE | `/api/asilar/{id}` | Aşı kaydını siler | Kaydı görebilenler |
| GET | `/api/randevular?durum=&ilk_tarih=&son_tarih=&veteriner_id=&hayvan_id=` | Randevuları filtreleyerek listeler | Giriş yapmış herkes (kendi kayıtları) |
| GET | `/api/randevular/{id}` | Tek randevu | Kaydı görebilenler |
| POST | `/api/randevular` | Randevu talebi oluşturur ("Bekliyor") | Üye, Admin |
| PUT | `/api/randevular/{id}` | Randevuyu değiştirir | Üye (kendi randevusu), Admin |
| DELETE | `/api/randevular/{id}` | Randevuyu siler | Admin |
| POST | `/api/randevular/{id}/onayla` | Randevuyu onaylar | Veteriner (kendi randevusu), Admin |
| POST | `/api/randevular/{id}/reddet` | Randevuyu nedeniyle reddeder | Veteriner (kendi randevusu), Admin |
| POST | `/api/randevular/{id}/iptal` | Randevuyu iptal eder | Üye (kendi randevusu), Admin |
| GET | `/api/raporlar/hizmetler?ilk_tarih=&son_tarih=` | Hizmet türüne göre randevu sayısı ve ciro | Admin |
| GET | `/api/raporlar/veterinerler?ilk_tarih=&son_tarih=` | Veteriner bazında randevu sayısı ve ciro | Admin |


### 9.3 Örnek istek ve yanıt

**GET `/api/hayvanlar`** – Giriş yapan kullanıcının görebildiği hayvanlar. `tur` ve `ara` ile filtrelenebilir.

İstek (Üye Ayşe hesabıyla):

```http
GET /api/hayvanlar
```

Yanıt: `200 OK`

```json
[
  {
    "id": 2,
    "ad": "Limon",
    "tür": "Kuş",
    "ırk": "Muhabbet Kuşu",
    "cinsiyet": "Erkek",
    "doğum_tarihi": "2024-02-03",
    "yaş": "2 yaş 9 ay",
    "kilo": 0.04,
    "fotoğraf": null,
    "sahip": "Ayşe Demir"
  },
  {
    "id": 1,
    "ad": "Pamuk",
    "tür": "Kedi",
    "ırk": "Van Kedisi",
    "cinsiyet": "Dişi",
    "doğum_tarihi": "2021-05-10",
    "yaş": "5 yaş 6 ay",
    "kilo": 4.2,
    "fotoğraf": null,
    "sahip": "Ayşe Demir"
  }
]
```

**POST `/api/hayvanlar`** – Yeni hayvan ekler. Üye eklediğinde sahibi kendisi olur; Admin eklerken `sahip_id` gönderir.

İstek (Üye Ayşe hesabıyla):

```http
POST /api/hayvanlar
Content-Type: application/json

{
  "ad": "Boncuk",
  "tür": "Kuş",
  "ırk": "Muhabbet Kuşu",
  "cinsiyet": "Erkek",
  "doğum_tarihi": "2025-04-10",
  "kilo": 0.05
}
```

Yanıt: `201 Created`

```json
{
  "id": 4,
  "ad": "Boncuk",
  "tür": "Kuş",
  "ırk": "Muhabbet Kuşu",
  "cinsiyet": "Erkek",
  "doğum_tarihi": "2025-04-10",
  "yaş": "1 yaş 7 ay",
  "kilo": 0.05,
  "fotoğraf": null,
  "sahip": "Ayşe Demir"
}
```

Boş gövdeyle gönderilirse doğrulama hataları döner:

İstek (Üye Ayşe hesabıyla):

```http
POST /api/hayvanlar
Content-Type: application/json

{}
```

Yanıt: `400 Bad Request`

```json
{
  "hata": "Gönderilen bilgiler geçersiz.",
  "alanlar": {
    "ad": ["Ad boş bırakılamaz."],
    "tür": ["Tür boş bırakılamaz."],
    "kilo": ["Kilo (kg) boş bırakılamaz."],
    "doğum_tarihi": ["Doğum Tarihi boş bırakılamaz."]
  }
}
```

## 10. MCP Sunucusu

Uygulama, Model Context Protocol (MCP) sunucusu da içeriyor. Bu sayede VS Code gibi MCP destekleyen bir istemcideki yapay zekâ asistanı, kullanıcının hesabıyla uygulamadaki araçları çağırabiliyor. Sunucu resmî `ModelContextProtocol.AspNetCore` paketiyle yazıldı, araçlar `Mcp/Klinik_Araçları.cs` dosyasında.

### 10.1 Bağlantı ve kimlik doğrulama

- **Adres:** `http://localhost:5080/mcp` (Streamable HTTP)
- **Anahtar alma:** Siteye giriş yapıp **Profilim** sayfasındaki "MCP Anahtarı" bölümünden **Anahtar Üret** düğmesine basılır. Anahtar `vk_` ile başlar ve yalnız bir kez gösterilir. Veritabanında anahtarın kendisi değil, SHA-256 özeti tutulur. Aynı sayfadan anahtar yenilenebilir ya da silinebilir.
- **Kullanım:** Her istekte `Authorization: Bearer <anahtar>` başlığı gönderilir. Anahtarsız ya da yanlış anahtarla gelen istek `401` alır.
- Araçlar anahtarın sahibi olan kullanıcı adına çalışır ve REST API ile aynı servisleri kullanır. Bu yüzden bir üye MCP üzerinden de yalnız kendi hayvanlarını ve randevularını görür.

VS Code için örnek ayar (`.vscode/mcp.json`):

```json
{
  "servers": {
    "veteriner-klinigi": {
      "type": "http",
      "url": "http://localhost:5080/mcp",
      "headers": {
        "Authorization": "Bearer vk_..."
      }
    }
  }
}
```

MCP Inspector ile denemek için de bağlantı türü "Streamable HTTP", adres `http://localhost:5080/mcp` seçilip aynı `Authorization` başlığı eklenir.

Anahtarsız istek:

```bash
curl -i -X POST http://localhost:5080/mcp -H "Content-Type: application/json" -H "Accept: application/json, text/event-stream" -d '{"jsonrpc":"2.0","id":1,"method":"tools/list","params":{}}'
```

Yanıt: `401 Unauthorized`

Anahtarlı bir araç çağrısı:

```bash
curl -X POST http://localhost:5080/mcp \
  -H "Content-Type: application/json" \
  -H "Accept: application/json, text/event-stream" \
  -H "Authorization: Bearer vk_..." \
  -d '{"jsonrpc":"2.0","id":3,"method":"tools/call","params":{"name":"asi_takvimi","arguments":{"hayvan_adi":"Pamuk"}}}'
```

Sunucu yanıtı `text/event-stream` biçiminde döner (`event: message` ve `data: {...}` satırları). Aracın sonucu `result.content[0].text` alanındaki JSON metnidir. Aşağıdaki örneklerde bu metni okunaklı olsun diye biçimlendirdim.

### 10.2 Araçlar

| Araç | Girdiler | Ne yapar | Tür |
|---|---|---|---|
| `hizmet_listesi` | – | Aktif hizmetleri süre ve ücretiyle listeler | Okuma |
| `hayvanlarim` | – | Kullanıcının evcil hayvanlarını listeler | Okuma |
| `uygun_saatler` | `hizmet_id`, `tarih` (yyyy-MM-dd), isteğe bağlı `veteriner_id` | O gün boş olan veterinerleri ve saatleri listeler | Okuma |
| `asi_takvimi` | isteğe bağlı `hayvan_adi` | Hayvanın aşı geçmişini ve yaklaşan dozlarını döner | Okuma |
| `randevularim` | isteğe bağlı `durum` | Kullanıcının randevularını listeler | Okuma |
| `randevu_olustur` | `hayvan_adi` (ad ya da id), `hizmet_id`, `veteriner_id`, `tarih_saat` (yyyy-MM-dd HH:mm), isteğe bağlı `not` | "Bekliyor" durumunda randevu oluşturur; çakışma varsa nedenini ve o günün boş saatlerini döner | Yazma |

Aşağıdaki örnek Ayşe'nin (Üye) hesabıyla üretilen anahtarla alınmıştır.

### 10.3 Örnek araç çağrısı

**`asi_takvimi`** – "Pamuk'un bir sonraki aşısı ne zaman?" sorusunun cevabı buradan gelir.

Girdi (`arguments`):

```json
{"hayvan_adi": "Pamuk"}
```

Aracın döndürdüğü metin:

```json
[
  {
    "hayvan_id": 1,
    "hayvan": "Pamuk",
    "tür": "Kedi",
    "geçmiş": [
      {
        "id": 3,
        "hayvan_id": 1,
        "hayvan": "Pamuk",
        "aşı_adı": "İç Parazit",
        "yapıldığı_tarih": "2026-11-17",
        "sonraki_doz_tarihi": "2027-02-15",
        "durum": "Planlandı",
        "kalan_gün": 76,
        "açıklama": "Muayene sırasında yapıldı."
      },
      {
        "id": 1,
        "hayvan_id": 1,
        "hayvan": "Pamuk",
        "aşı_adı": "Karma Aşı (FVRCP)",
        "yapıldığı_tarih": "2025-12-21",
        "sonraki_doz_tarihi": "2026-12-21",
        "durum": "Yaklaşıyor",
        "kalan_gün": 20,
        "açıklama": null
      },
      {
        "id": 2,
        "hayvan_id": 1,
        "hayvan": "Pamuk",
        "aşı_adı": "Kuduz",
        "yapıldığı_tarih": "2025-11-16",
        "sonraki_doz_tarihi": "2026-11-16",
        "durum": "Gecikti",
        "kalan_gün": -15,
        "açıklama": null
      }
    ],
    "yaklaşan": [
      {
        "id": 2,
        "hayvan_id": 1,
        "hayvan": "Pamuk",
        "aşı_adı": "Kuduz",
        "yapıldığı_tarih": "2025-11-16",
        "sonraki_doz_tarihi": "2026-11-16",
        "durum": "Gecikti",
        "kalan_gün": -15,
        "açıklama": null
      },
      {
        "id": 1,
        "hayvan_id": 1,
        "hayvan": "Pamuk",
        "aşı_adı": "Karma Aşı (FVRCP)",
        "yapıldığı_tarih": "2025-12-21",
        "sonraki_doz_tarihi": "2026-12-21",
        "durum": "Yaklaşıyor",
        "kalan_gün": 20,
        "açıklama": null
      },
      {
        "id": 3,
        "hayvan_id": 1,
        "hayvan": "Pamuk",
        "aşı_adı": "İç Parazit",
        "yapıldığı_tarih": "2026-11-17",
        "sonraki_doz_tarihi": "2027-02-15",
        "durum": "Planlandı",
        "kalan_gün": 76,
        "açıklama": "Muayene sırasında yapıldı."
      }
    ]
  }
]
```

### 10.4 MCP istemcisinden kullanım

Aşağıdaki görüntüde bir MCP istemcisine uygulama bağlanmış ve araçlar soru sorularak çağrılmıştır.

![MCP istemcisinden araç çağrısı](docs/ekran_goruntuleri/25_mcp_istemci.png)
