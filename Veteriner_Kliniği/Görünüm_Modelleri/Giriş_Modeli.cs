using System.ComponentModel.DataAnnotations;

namespace Veteriner_Kliniği.Görünüm_Modelleri;

public class Giriş_Modeli
{
    [Required(ErrorMessage = "{0} boş bırakılamaz.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
    [Display(Name = "E-posta")]
    public string e_posta { get; set; } = "";

    [Required(ErrorMessage = "{0} boş bırakılamaz.")]
    [DataType(DataType.Password)]
    [Display(Name = "Şifre")]
    public string şifre { get; set; } = "";

    [Display(Name = "Beni hatırla")]
    public bool beni_hatırla { get; set; }
}
