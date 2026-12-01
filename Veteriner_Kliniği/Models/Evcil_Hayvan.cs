using System.ComponentModel.DataAnnotations;
using Veteriner_Kliniği.Doğrulama;

namespace Veteriner_Kliniği.Models;

public class Evcil_Hayvan
{
    public int id { get; set; }

    [Required(ErrorMessage = "{0} boş bırakılamaz.")]
    [StringLength(40, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
    [Display(Name = "Ad")]
    public string ad { get; set; } = "";

    [Required(ErrorMessage = "{0} boş bırakılamaz.")]
    [StringLength(30, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
    [Display(Name = "Tür")]
    public string tür { get; set; } = "";

    [StringLength(40, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
    [Display(Name = "Irk")]
    public string? ırk { get; set; }

    [Required(ErrorMessage = "{0} boş bırakılamaz.")]
    [DataType(DataType.Date)]
    [Gelecek_Tarih_Olamaz]
    [Display(Name = "Doğum Tarihi")]
    public DateTime doğum_tarihi { get; set; }

    [Required(ErrorMessage = "{0} boş bırakılamaz.")]
    [Range(typeof(decimal), "0.01", "500", ErrorMessage = "{0} {1} ile {2} arasında olmalıdır.")]
    [Display(Name = "Kilo (kg)")]
    public decimal kilo { get; set; }

    [StringLength(10, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
    [Display(Name = "Cinsiyet")]
    public string? cinsiyet { get; set; }

    [Display(Name = "Fotoğraf")]
    public string? fotoğraf_yolu { get; set; }

    public string sahip_id { get; set; } = "";
    public Kullanıcı? sahip { get; set; }

    public List<Aşı_Kaydı> aşı_kayıtları { get; set; } = new();
    public List<Randevu> randevular { get; set; } = new();
}
