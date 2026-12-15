# Veteriner Kliniği Randevu ve Hasta Takip Sistemi

- Öğrenci No: B241210061
- Ad Soyad: Batuhan Özkan
- Ders Grubu: 1B
- GitHub: https://github.com/BATUHAN20171/Veteriner_Klinigi

Web Programlama dersi (2026-2027 Güz) dönem projesi raporu.

## Giriş

Bu projede bir veteriner kliniği ("Kayseri Hayvan Hastanesi") için randevu ve hasta takip sistemi yaptım. Uygulama ASP.NET Core MVC ile yazıldı. Sistemde üç tür kullanıcı var:

- Hayvan sahibi (Üye): siteye kayıt olur, evcil hayvanlarını ekler (tür, ırk, doğum tarihi, kilo, istenirse fotoğraf), aşı kayıtlarını tutar, hizmet/hayvan/veteriner seçip randevu talebi oluşturur.
- Veteriner: kendi müsaitlik saatlerini girer, gelen randevuları onaylar ya da reddeder, randevu saati geçince muayene notu yazar. Not girilince randevu "Tamamlandı" olur.
- Yönetici (Admin): hizmetleri, uzmanlıkları, veterinerleri, klinik bilgilerini ve çalışma saatlerini, kullanıcıları yönetir. Yönetim panelinde hizmet ve veteriner bazında randevu sayısı ve ciro raporu görür.

Randevu alınırken klinik çalışma saatleri, veterinerin o günkü müsaitliği, veterinerin o hizmeti verip vermediği ve hizmet süresi kontrol ediliyor. Uygun olmayan saat seçilirse nedeni ekrana yazılıyor. Randevu formundaki boş saatler REST API'den jQuery ile çekilip düğme olarak gösteriliyor.

Bunlardan başka projede iki arayüz daha var:

- REST API (`/api/...`): hizmet, veteriner, hayvan, aşı, randevu ve rapor uçları. Veriler DTO olarak dönüyor, filtreleme LINQ ile yapılıyor.
- MCP sunucusu (`/mcp`): MCP destekleyen bir istemciden (ör. VS Code) çağrılabilen araçlar. Örneğin kullanıcı istemciye "Pamuk'un bir sonraki aşısı ne zaman?" diye sorduğunda cevap `asi_takvimi` aracıyla bu uygulamadan geliyor.

MVC sayfaları, API ve MCP araçları aynı servis sınıflarını kullanıyor, yani iş kurallarını bir kere yazdım.

## Kullanılan Teknolojiler

- C#, ASP.NET Core MVC (.NET 10)
- SQLite, Entity Framework Core 10 (Code First, migration), LINQ
- ASP.NET Core Identity (rol tabanlı yetkilendirme)
- ASP.NET Core Web API (`[ApiController]`, DTO'lar)
- ModelContextProtocol.AspNetCore 2.4.0 (Streamable HTTP) ile MCP sunucusu
- Razor görünümleri, Bootstrap 5, Bootstrap Icons, HTML5, CSS3, JavaScript, jQuery
- Doğrulama için Data Annotations (sunucu tarafı) ve jQuery Validation + Unobtrusive (istemci tarafı)

## Proje Yapısı

```text
Veteriner_Klinigi/
├── README.md
├── Veteriner_Kliniği.slnx
├── dotnet-tools.json            dotnet-ef aracı
└── Veteriner_Kliniği/
    ├── Controllers/             MVC denetleyicileri (11 adet)
    │   └── Api/                 REST API denetleyicileri
    ├── Doğrulama/               Gelecek_Tarih_Olamaz özniteliği
    ├── Dto/                     API ve MCP için DTO'lar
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

Denetleyiciler (MVC ve API) ve MCP araçları veritabanına doğrudan yazmıyor, `Servisler` klasöründeki sınıfları çağırıyor. Mesela randevu çakışma kontrolü sadece `Randevu_Servisi` içinde var; randevu formdan da API'den de MCP'den de alınsa aynı kontrol çalışıyor. Servisler sonucu `Sonuç<T>` ile döndürüyor (Başarılı, Geçersiz, Bulunamadı, Çakışma, Yetkisiz). MVC tarafı bunu ekrana mesaj olarak, API tarafı HTTP durum kodu olarak veriyor.

## Veritabanı (ER Diyagramı)

Veritabanını EF Core Code First ile oluşturdum (migration adı `İlk_Kurulum`). Diyagram her yerde düzgün çizilsin diye içinde Türkçe karakter kullanmadım, gerçek sınıf ve tablo adları alttaki tabloda.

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

Model ile ilgili notlar:

- `Gün` bir enum (Pazartesi = 1 ... Pazar = 7), veritabanında sayı olarak duruyor. `Randevu.durum` da `Randevu_Durumu` enum'u (Bekliyor, Onaylandı, Reddedildi, Tamamlandı, İptal), bu metin olarak saklanıyor.
- Randevudaki `süre_dakika` ve `ücret` randevu alındığı anda hizmetten kopyalanıyor. Hizmetin ücreti sonra değişirse eski randevular ve ciro raporu etkilenmiyor.
- Randevu-Hizmet ve Randevu-Veteriner ilişkileri `Restrict`, yani randevusu olan hizmet ya da veteriner silinemiyor. Diğer ilişkiler `Cascade` (hayvan silinince aşı kayıtları ve randevuları da siliniyor).
- `Hizmet.ad`, `Uzmanlık.ad`, `Veteriner.kullanıcı_id` ve `Çalışma_Saati(klinik_id, gün)` için benzersiz indeks var.
- SQLite `decimal` desteklemediği için para ve kilo alanlarını `HasConversion<double>()` ile `double` olarak sakladım.
- MCP anahtarının kendisi saklanmıyor, sadece SHA-256 özeti `mcp_anahtar_özeti` alanında tutuluyor.

## Roller ve Yetkiler

Üç rol var: Admin, Veteriner ve Üye. Siteye kayıt olan herkes Üye oluyor. Veteriner hesaplarını yönetici, veteriner formunda giriş e-postası ve şifre vererek açıyor.

| İşlem | Üye | Veteriner | Admin |
|---|---|---|---|
| Anasayfa, veteriner listesi ve detayı (giriş yapmadan da açılır) | Evet | Evet | Evet |
| Evcil hayvan ekleme, düzenleme, silme | Kendi hayvanları | Yok | Bütün hayvanlar |
| Hayvanları görme | Kendi hayvanları | Kendi randevularındaki hayvanlar | Hepsi |
| Aşı kaydı ekleme, düzenleme, silme | Kendi hayvanları için | Randevusundaki hayvanlar için | Hepsi |
| Randevu talebi oluşturma, değiştirme, iptal | Kendi hayvanları için | Yok | Evet |
| Randevu onaylama ve reddetme | Yok | Kendi randevuları | Hepsi |
| Muayene notu girme | Yok | Kendi randevuları | Evet |
| Müsaitlik saatleri | Yok | Kendi saatleri | Bütün veterinerler |
| Hizmet, uzmanlık, veteriner, klinik, kullanıcı yönetimi | Yok | Yok | Evet |
| Yönetim paneli ve raporlar | Yok | Yok | Evet |
| MCP anahtarı üretme (Profil) | Evet | Evet | Evet |

Yetki kontrolü iki yerde yapılıyor:

1. Rol kontrolü: denetleyicilerde `[Authorize]` ve `[Authorize(Roles = ...)]` var. Yetkisi olmayan kullanıcı MVC'de "Erişim Engellendi" sayfasına gidiyor, API'de `403` alıyor. Giriş yapmamış kullanıcı MVC'de giriş sayfasına yönleniyor, API'de `401` alıyor.
2. Kayıt sahipliği: `Erişim_Servisi` sorguları kullanıcının rolüne göre süzüyor. Admin her şeyi, veteriner kendi randevularını ve o randevulardaki hayvanları, üye sadece kendi kayıtlarını görüyor. Bir üye adres çubuğunda id değiştirip başkasının hayvanını, randevusunu ya da aşı kaydını açmaya çalışırsa "bulunamadı" (`404`) alıyor. Böylece öyle bir kaydın olup olmadığı da anlaşılmıyor.

Örnek: Ayşe (Üye) API'den Mehmet'in köpeği Karabaş'ı (id = 3) isterse:

```http
GET /api/hayvanlar/3
```

Yanıt `404 Not Found`:

```json
{
  "hata": "Evcil hayvan bulunamadı."
}
```

## Önemli İş Kuralları

Randevu:

- Randevu her zaman "Bekliyor" olarak oluşuyor. Veteriner ya da yönetici onaylıyor veya reddediyor, reddederken neden yazmak zorunlu.
- Saatler 15 dakikalık adımlarla seçiliyor. Bitiş saati hizmet süresi eklenerek bulunuyor.
- Şu durumlarda saat kabul edilmiyor ve nedeni gösteriliyor:
  - geçmiş bir tarih/saat seçildiyse,
  - klinik o gün kapalıysa ya da hizmet kapanıştan önce bitmiyorsa,
  - seçilen veteriner o hizmeti vermiyorsa,
  - veteriner o gün çalışmıyorsa ya da hizmet müsaitlik aralığına sığmıyorsa,
  - veterinerin aynı saate denk gelen bekleyen ya da onaylı başka randevusu varsa (hizmet süresi de hesaba katılıyor),
  - aynı hayvanın aynı saatlerde başka randevusu varsa.
- Üye ileri tarihli bekleyen ya da onaylı randevusunu değiştirebiliyor, değişince randevu tekrar onay bekliyor. Saati geçmemiş randevu iptal edilebiliyor.
- Muayene notu sadece onaylı ve saati gelmiş randevuya girilebiliyor. Not kaydedilince randevu "Tamamlandı" oluyor. Ciro raporunda sadece tamamlanan randevuların ücreti toplanıyor.

Aşı takvimi - her aşı kaydının durumu sonraki doz tarihine göre hesaplanıyor:

- Tek doz: sonraki doz tarihi girilmemiş
- Yenilendi: aynı aşı daha sonra tekrar yapılmış
- Gecikti: sonraki doz tarihi geçmiş
- Yaklaşıyor: sonraki doza 30 gün ya da daha az var
- Planlandı: sonraki doza 30 günden fazla var

Giriş yapan kullanıcının anasayfasında yaklaşan aşılar ve yaklaşan randevular listeleniyor.

Doğrulama:

- Modellerde Data Annotations ile Türkçe hata mesajları var (`Required`, `StringLength`, `Range`, `EmailAddress` vb.). Aşı ve doğum tarihine ileri tarih girilmesin diye `Gelecek_Tarih_Olamaz` diye bir öznitelik yazdım. Aşı kaydında sonraki doz tarihinin yapıldığı tarihten sonra olmasını `IValidatableObject` ile kontrol ediyorum.
- Aynı kurallar jQuery Validation ile tarayıcıda da çalışıyor, sunucu tarafında yine kontrol ediliyor.
- Hayvan fotoğrafı en fazla 2 MB olabiliyor, `wwwroot/yuklemeler` klasörüne kaydediliyor.

## Kurulum ve Çalıştırma

.NET 10 SDK gerekiyor.

```bash
git clone https://github.com/BATUHAN20171/Veteriner_Klinigi.git
cd Veteriner_Klinigi
dotnet tool restore
cd Veteriner_Kliniği
dotnet run
```

Uygulama `http://localhost:5080` adresinde açılıyor. Ayrıca veritabanı kurmaya gerek yok: ilk açılışta proje klasöründe `veteriner_klinigi.db` adında SQLite dosyası oluşuyor, migration kendiliğinden uygulanıyor ve veritabanı boşsa örnek veriler ekleniyor. Temiz veriyle başlamak için uygulama kapalıyken bu dosyayı silmek yetiyor.

`dotnet tool restore` komutu `dotnet-ef` aracını kuruyor. İstenirse migration proje klasöründe `dotnet ef database update` ile elle de uygulanabilir.

Test hesapları:

| Rol | E-posta | Şifre |
|---|---|---|
| Admin | b241210061@sakarya.edu.tr | sau |
| Veteriner | elif@kayserihayvan.com, murat@kayserihayvan.com, zeynep@kayserihayvan.com | vet123 |
| Üye | ayse@ornek.com, mehmet@ornek.com | uye123 |

Örnek veriler: "Kayseri Hayvan Hastanesi" (hafta içi 09:00-19:00, cumartesi 10:00-16:00, pazar kapalı), 5 hizmet (Genel Muayene, Aşı Uygulaması, Kısırlaştırma, Diş Temizliği, Tıraş ve Bakım), 4 uzmanlık alanı, 3 veteriner (Elif Yıldırım, Murat Kaya, Zeynep Arslan), 3 evcil hayvan (Ayşe'nin kedisi Pamuk ve muhabbet kuşu Limon, Mehmet'in köpeği Karabaş), 9 randevu ve 8 aşı kaydı. Örnek randevu ve aşı tarihleri uygulamanın ilk açıldığı güne göre ayarlanıyor.

## Ekran Görüntüleri

Görüntüler `docs/ekran_goruntuleri/` klasöründe:

1. `01_anasayfa.png` - Anasayfa (`/`), giriş yapmadan
2. `02_giris.png` - Giriş sayfası (`/Hesap/Giriş`)
3. `03_kayit_dogrulama.png` - Kayıt sayfası, boş gönderince çıkan doğrulama mesajları (`/Hesap/Kayıt`)
4. `04_veterinerler.png` - Veterinerlerimiz listesi, uzmanlık ve hizmet filtresi (`/Veteriner`)
5. `05_veteriner_detay.png` - Veteriner detayı (`/Veteriner/Detay/1`)
6. `06_uye_anasayfa.png` - Üyenin anasayfası, yaklaşan aşılar ve randevular (Ayşe)
7. `07_hayvanlarim.png` - Hayvanlarım listesi (`/Hayvan`, Ayşe)
8. `08_hayvan_ekle.png` - Hayvan ekleme formu ve fotoğraf yükleme (`/Hayvan/Ekle`, Ayşe)
9. `09_hayvan_detay.png` - Hayvan detayı, aşı takvimi ve randevular (`/Hayvan/Detay/1`, Ayşe)
10. `10_asi_takvimi.png` - Aşı takvimi (`/Aşı`, Ayşe)
11. `11_randevu_al.png` - Randevu alma formu ve uygun saat düğmeleri (`/Randevu/Ekle`, Ayşe)
12. `12_randevu_cakisma.png` - Dolu saat seçilince çıkan çakışma uyarısı (Ayşe)
13. `13_randevularim.png` - Randevularım (`/Randevu`, Ayşe)
14. `14_erisim_engellendi.png` - Üye yönetim sayfasını açmaya çalışınca (`/Yönetim`, Ayşe)
15. `15_veteriner_randevular.png` - Veterinerin randevuları, onaylama ve reddetme (`/Randevu`, Elif)
16. `16_muayene_notu.png` - Muayene notu formu (`/Randevu/Muayene/<id>`, Elif)
17. `17_musaitlik.png` - Müsaitlik saatleri (`/Veteriner/Müsaitlik`, Elif)
18. `18_yonetim_paneli.png` - Yönetim paneli ve raporlar (`/Yönetim`, Admin)
19. `19_hizmetler.png` - Hizmet yönetimi (`/Hizmet`, Admin)
20. `20_veteriner_formu.png` - Veteriner ekleme formu, hizmet ve uzmanlık seçimi (`/Veteriner/Ekle`, Admin)
21. `21_uzmanliklar.png` - Uzmanlık alanları (`/Uzmanlık`, Admin)
22. `22_klinik_bilgileri.png` - Klinik bilgileri ve çalışma saatleri (`/Klinik`, Admin)
23. `23_kullanicilar.png` - Kullanıcı yönetimi ve rol değiştirme (`/Kullanıcı`, Admin)
24. `24_profil_mcp_anahtari.png` - Profil sayfası ve MCP anahtarı üretme (`/Hesap/Profil`, Ayşe)
25. `25_mcp_istemci.png` - MCP istemcisinden araç çağrısı (Ayşe'nin anahtarıyla, MCP bölümünde)

Anasayfa:

![Anasayfa](docs/ekran_goruntuleri/01_anasayfa.png)

Giriş ve kayıt:

![Giriş sayfası](docs/ekran_goruntuleri/02_giris.png)
![Kayıt sayfası doğrulama mesajları](docs/ekran_goruntuleri/03_kayit_dogrulama.png)

Veterinerler:

![Veterinerlerimiz](docs/ekran_goruntuleri/04_veterinerler.png)
![Veteriner detayı](docs/ekran_goruntuleri/05_veteriner_detay.png)

Üye sayfaları:

![Üye anasayfası](docs/ekran_goruntuleri/06_uye_anasayfa.png)
![Hayvanlarım](docs/ekran_goruntuleri/07_hayvanlarim.png)
![Hayvan ekleme](docs/ekran_goruntuleri/08_hayvan_ekle.png)
![Hayvan detayı](docs/ekran_goruntuleri/09_hayvan_detay.png)
![Aşı takvimi](docs/ekran_goruntuleri/10_asi_takvimi.png)
![Randevu alma](docs/ekran_goruntuleri/11_randevu_al.png)
![Randevu çakışma uyarısı](docs/ekran_goruntuleri/12_randevu_cakisma.png)
![Randevularım](docs/ekran_goruntuleri/13_randevularim.png)
![Erişim engellendi](docs/ekran_goruntuleri/14_erisim_engellendi.png)

Veteriner sayfaları:

![Veterinerin randevuları](docs/ekran_goruntuleri/15_veteriner_randevular.png)
![Muayene notu](docs/ekran_goruntuleri/16_muayene_notu.png)
![Müsaitlik saatleri](docs/ekran_goruntuleri/17_musaitlik.png)

Yönetici sayfaları:

![Yönetim paneli](docs/ekran_goruntuleri/18_yonetim_paneli.png)
![Hizmet yönetimi](docs/ekran_goruntuleri/19_hizmetler.png)
![Veteriner formu](docs/ekran_goruntuleri/20_veteriner_formu.png)
![Uzmanlık alanları](docs/ekran_goruntuleri/21_uzmanliklar.png)
![Klinik bilgileri](docs/ekran_goruntuleri/22_klinik_bilgileri.png)
![Kullanıcı yönetimi](docs/ekran_goruntuleri/23_kullanicilar.png)

Profil ve MCP anahtarı:

![Profil ve MCP anahtarı](docs/ekran_goruntuleri/24_profil_mcp_anahtari.png)

## REST API

Genel bilgiler:

- Bütün uçlar `/api` ile başlıyor ve JSON döndürüyor, JSON alan adları Türkçe.
- Kimlik doğrulama için siteye giriş yapınca oluşan çerez ya da Profil sayfasından üretilen MCP anahtarı (`Authorization: Bearer <anahtar>`) kullanılabiliyor. Sadece `GET /api/veterinerler/uygun` girişsiz çalışıyor, çünkü randevu formu da bu ucu kullanıyor.
- Varlıkları doğrudan döndürmüyorum, her uç `Dto/` klasöründeki DTO sınıflarını döndürüyor.
- Filtreleme ve raporlar LINQ sorgularıyla yapılıyor.
- Hata olunca gövde `{ "hata": "...", "alanlar": { ... } }` biçiminde dönüyor (`Hata_Dto`).

Durum kodları: 200 okuma, güncelleme, onaylama, reddetme ve iptal; 201 yeni kayıt; 204 silme; 400 doğrulama hatası; 401 giriş yapılmamış; 403 rol yetkisi yok; 404 kayıt yok ya da başkasına ait; 409 çakışma (dolu saat, aynı adlı hizmet, randevusu olan hizmeti silme).

Örnek `curl` çağrısı (anahtar Profil sayfasından alınıyor):

```bash
curl -H "Authorization: Bearer vk_..." http://localhost:5080/api/hayvanlar
```

### Uç listesi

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

### Örnek istek ve yanıtlar

Aşağıdaki çıktıları uygulama örnek verilerle çalışırken aldım.

GET `/api/hayvanlar` - giriş yapan kullanıcının görebildiği hayvanlar, `tur` ve `ara` ile filtrelenebiliyor. Ayşe'nin hesabıyla:

```http
GET /api/hayvanlar
```

Yanıt `200 OK`:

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

POST `/api/hayvanlar` - yeni hayvan ekler. Üye eklerse sahibi kendisi oluyor, Admin eklerken `sahip_id` gönderiyor. Ayşe'nin hesabıyla:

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

Yanıt `201 Created`:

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

Boş gövde gönderilirse doğrulama hataları dönüyor:

```http
POST /api/hayvanlar
Content-Type: application/json

{}
```

Yanıt `400 Bad Request`:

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

## MCP Sunucusu

Uygulamada bir de Model Context Protocol (MCP) sunucusu var. MCP destekleyen bir istemci (ör. VS Code) kullanıcının hesabıyla uygulamadaki araçları çağırabiliyor. Sunucuyu `ModelContextProtocol.AspNetCore` paketiyle yazdım, araçlar `Mcp/Klinik_Araçları.cs` dosyasında.

### Bağlantı ve kimlik doğrulama

- Adres: `http://localhost:5080/mcp` (Streamable HTTP)
- Anahtar almak için siteye girip Profilim sayfasındaki "MCP Anahtarı" bölümünden "Anahtar Üret" düğmesine basılıyor. Anahtar `vk_` ile başlıyor ve sadece bir kere gösteriliyor. Veritabanında anahtarın kendisi değil SHA-256 özeti tutuluyor. Aynı sayfadan anahtar yenilenebilir ya da silinebilir.
- Her istekte `Authorization: Bearer <anahtar>` başlığı gönderiliyor. Anahtarsız ya da yanlış anahtarla gelen istek `401` alıyor.
- Araçlar anahtarın sahibi olan kullanıcı adına çalışıyor ve REST API ile aynı servisleri kullanıyor. Yani bir üye MCP'den de sadece kendi hayvanlarını ve randevularını görüyor.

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

MCP Inspector ile denerken bağlantı türü "Streamable HTTP", adres `http://localhost:5080/mcp` seçilip aynı `Authorization` başlığı ekleniyor.

Anahtarsız istek `401 Unauthorized` dönüyor:

```bash
curl -i -X POST http://localhost:5080/mcp -H "Content-Type: application/json" -H "Accept: application/json, text/event-stream" -d '{"jsonrpc":"2.0","id":1,"method":"tools/list","params":{}}'
```

Anahtarlı araç çağrısı:

```bash
curl -X POST http://localhost:5080/mcp \
  -H "Content-Type: application/json" \
  -H "Accept: application/json, text/event-stream" \
  -H "Authorization: Bearer vk_..." \
  -d '{"jsonrpc":"2.0","id":3,"method":"tools/call","params":{"name":"asi_takvimi","arguments":{"hayvan_adi":"Pamuk"}}}'
```

Yanıt `text/event-stream` olarak geliyor (`event: message` ve `data: {...}` satırları). Aracın sonucu `result.content[0].text` alanındaki JSON metni. Aşağıda okunsun diye bu metni biçimlendirdim.

### Araçlar

| Araç | Girdiler | Ne yapar | Tür |
|---|---|---|---|
| `hizmet_listesi` | yok | Aktif hizmetleri süre ve ücretiyle listeler | Okuma |
| `hayvanlarim` | yok | Kullanıcının evcil hayvanlarını listeler | Okuma |
| `uygun_saatler` | `hizmet_id`, `tarih` (yyyy-MM-dd), isteğe bağlı `veteriner_id` | O gün boş olan veterinerleri ve saatleri listeler | Okuma |
| `asi_takvimi` | isteğe bağlı `hayvan_adi` | Hayvanın aşı geçmişini ve yaklaşan dozlarını döner | Okuma |
| `randevularim` | isteğe bağlı `durum` | Kullanıcının randevularını listeler | Okuma |
| `randevu_olustur` | `hayvan_adi` (ad ya da id), `hizmet_id`, `veteriner_id`, `tarih_saat` (yyyy-MM-dd HH:mm), isteğe bağlı `not` | "Bekliyor" durumunda randevu oluşturur, çakışma varsa nedenini ve o günün boş saatlerini döner | Yazma |

### Örnek: asi_takvimi

Ayşe'nin (Üye) anahtarıyla aldım. "Pamuk'un bir sonraki aşısı ne zaman?" sorusunun cevabı bu araçtan geliyor.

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

### MCP istemcisinden kullanım

Aşağıdaki görüntüde uygulama bir MCP istemcisine bağlı ve araçlar soru sorularak çağrılıyor.

![MCP istemcisinden araç çağrısı](docs/ekran_goruntuleri/25_mcp_istemci.png)
