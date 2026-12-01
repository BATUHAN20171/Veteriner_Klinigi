using System.ComponentModel.DataAnnotations;

namespace Veteriner_Kliniği.Görünüm_Modelleri;

public class Profil_Modeli
{
    [Required(ErrorMessage = "{0} boş bırakılamaz.")]
    [StringLength(50, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
    [Display(Name = "Ad")]
    public string ad { get; set; } = "";

    [Required(ErrorMessage = "{0} boş bırakılamaz.")]
    [StringLength(50, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
    [Display(Name = "Soyad")]
    public string soyad { get; set; } = "";

    [Phone(ErrorMessage = "Geçerli bir telefon numarası giriniz.")]
    [StringLength(20, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
    [Display(Name = "Telefon")]
    public string? telefon { get; set; }

    [Display(Name = "E-posta")]
    public string e_posta { get; set; } = "";

    public bool anahtar_var_mı { get; set; }

    public List<string> roller { get; set; } = new();
}
