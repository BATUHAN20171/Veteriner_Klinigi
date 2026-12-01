using System.ComponentModel.DataAnnotations;

namespace Veteriner_Kliniği.Görünüm_Modelleri;

public class Kayıt_Modeli
{
    [Required(ErrorMessage = "{0} boş bırakılamaz.")]
    [StringLength(50, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
    [Display(Name = "Ad")]
    public string ad { get; set; } = "";

    [Required(ErrorMessage = "{0} boş bırakılamaz.")]
    [StringLength(50, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
    [Display(Name = "Soyad")]
    public string soyad { get; set; } = "";

    [Required(ErrorMessage = "{0} boş bırakılamaz.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
    [Display(Name = "E-posta")]
    public string e_posta { get; set; } = "";

    [Phone(ErrorMessage = "Geçerli bir telefon numarası giriniz.")]
    [StringLength(20, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
    [Display(Name = "Telefon")]
    public string? telefon { get; set; }

    [Required(ErrorMessage = "{0} boş bırakılamaz.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "{0} en az {2} karakter olmalıdır.")]
    [DataType(DataType.Password)]
    [Display(Name = "Şifre")]
    public string şifre { get; set; } = "";

    [Required(ErrorMessage = "{0} boş bırakılamaz.")]
    [Compare(nameof(şifre), ErrorMessage = "Şifreler aynı değil.")]
    [DataType(DataType.Password)]
    [Display(Name = "Şifre (Tekrar)")]
    public string şifre_tekrar { get; set; } = "";
}
