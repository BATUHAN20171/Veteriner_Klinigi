using System.ComponentModel.DataAnnotations;
using Veteriner_Kliniği.Doğrulama;
using Veteriner_Kliniği.Models;

namespace Veteriner_Kliniği.Görünüm_Modelleri;

public class Hayvan_Formu
{
    public int id { get; set; }

    [Display(Name = "Sahibi")]
    public string? sahip_id { get; set; }

    [Required(ErrorMessage = "{0} boş bırakılamaz.")]
    [StringLength(40, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
    [Display(Name = "Adı")]
    public string ad { get; set; } = "";

    [Required(ErrorMessage = "{0} boş bırakılamaz.")]
    [StringLength(30, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
    [Display(Name = "Türü")]
    public string tür { get; set; } = "";

    [StringLength(40, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
    [Display(Name = "Irkı")]
    public string? ırk { get; set; }

    [StringLength(10, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
    [Display(Name = "Cinsiyeti")]
    public string? cinsiyet { get; set; }

    [Required(ErrorMessage = "{0} boş bırakılamaz.")]
    [DataType(DataType.Date)]
    [Gelecek_Tarih_Olamaz]
    [Display(Name = "Doğum Tarihi")]
    public DateTime? doğum_tarihi { get; set; }

    [Required(ErrorMessage = "{0} boş bırakılamaz.")]
    [Range(typeof(decimal), "0.01", "500", ErrorMessage = "{0} {1} ile {2} arasında olmalıdır.")]
    [Display(Name = "Kilo (kg)")]
    public decimal? kilo { get; set; }

    [Display(Name = "Fotoğraf")]
    public IFormFile? fotoğraf { get; set; }

    public string? fotoğraf_yolu { get; set; }

    [Display(Name = "Fotoğrafı kaldır")]
    public bool fotoğrafı_kaldır { get; set; }

    public Evcil_Hayvan hayvana_çevir()
    {
        return new Evcil_Hayvan
        {
            id = id,
            sahip_id = sahip_id ?? "",
            ad = ad.Trim(),
            tür = tür.Trim(),
            ırk = string.IsNullOrWhiteSpace(ırk) ? null : ırk.Trim(),
            cinsiyet = string.IsNullOrWhiteSpace(cinsiyet) ? null : cinsiyet.Trim(),
            doğum_tarihi = doğum_tarihi ?? DateTime.Today,
            kilo = kilo ?? 0,
            fotoğraf_yolu = fotoğraf_yolu
        };
    }

    public static Hayvan_Formu forma_çevir(Evcil_Hayvan hayvan)
    {
        return new Hayvan_Formu
        {
            id = hayvan.id,
            sahip_id = hayvan.sahip_id,
            ad = hayvan.ad,
            tür = hayvan.tür,
            ırk = hayvan.ırk,
            cinsiyet = hayvan.cinsiyet,
            doğum_tarihi = hayvan.doğum_tarihi,
            kilo = hayvan.kilo,
            fotoğraf_yolu = hayvan.fotoğraf_yolu
        };
    }
}
