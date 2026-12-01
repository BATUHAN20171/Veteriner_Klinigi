using System.ComponentModel.DataAnnotations;

namespace Veteriner_Kliniği.Models;

public class Veteriner
{
    public int id { get; set; }

    [Required(ErrorMessage = "{0} boş bırakılamaz.")]
    [StringLength(50, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
    [Display(Name = "Ad")]
    public string ad { get; set; } = "";

    [Required(ErrorMessage = "{0} boş bırakılamaz.")]
    [StringLength(50, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
    [Display(Name = "Soyad")]
    public string soyad { get; set; } = "";

    [StringLength(40, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
    [Display(Name = "Unvan")]
    public string? unvan { get; set; }

    [StringLength(20, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
    [Display(Name = "Telefon")]
    public string? telefon { get; set; }

    [StringLength(500, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
    [Display(Name = "Özgeçmiş")]
    public string? özgeçmiş { get; set; }

    public string? kullanıcı_id { get; set; }
    public Kullanıcı? kullanıcı { get; set; }

    public List<Uzmanlık> uzmanlıklar { get; set; } = new();
    public List<Hizmet> hizmetler { get; set; } = new();
    public List<Veteriner_Müsaitlik> müsaitlikler { get; set; } = new();
    public List<Randevu> randevular { get; set; } = new();

    public string tam_ad => string.IsNullOrWhiteSpace(unvan) ? ad + " " + soyad : unvan + " " + ad + " " + soyad;
}
