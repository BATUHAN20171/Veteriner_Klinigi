using System.ComponentModel.DataAnnotations;
using Veteriner_Kliniği.Doğrulama;

namespace Veteriner_Kliniği.Dto;

public class Hayvan_Dto
{
    public int id { get; set; }
    public string ad { get; set; } = "";
    public string tür { get; set; } = "";
    public string? ırk { get; set; }
    public string? cinsiyet { get; set; }
    public DateOnly doğum_tarihi { get; set; }
    public string yaş { get; set; } = "";
    public decimal kilo { get; set; }
    public string? fotoğraf { get; set; }
    public string sahip { get; set; } = "";
}

public class Hayvan_Girdi_Dto
{
    [Required(ErrorMessage = "{0} boş bırakılamaz.")]
    [StringLength(40, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
    [Display(Name = "Ad")]
    public string? ad { get; set; }

    [Required(ErrorMessage = "{0} boş bırakılamaz.")]
    [StringLength(30, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
    [Display(Name = "Tür")]
    public string? tür { get; set; }

    [StringLength(40, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
    [Display(Name = "Irk")]
    public string? ırk { get; set; }

    [StringLength(10, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
    [Display(Name = "Cinsiyet")]
    public string? cinsiyet { get; set; }

    [Required(ErrorMessage = "{0} boş bırakılamaz.")]
    [Gelecek_Tarih_Olamaz]
    [Display(Name = "Doğum Tarihi")]
    public DateTime? doğum_tarihi { get; set; }

    [Required(ErrorMessage = "{0} boş bırakılamaz.")]
    [Range(typeof(decimal), "0.01", "500", ErrorMessage = "{0} {1} ile {2} arasında olmalıdır.")]
    [Display(Name = "Kilo (kg)")]
    public decimal? kilo { get; set; }

    [Display(Name = "Sahip")]
    public string? sahip_id { get; set; }
}
