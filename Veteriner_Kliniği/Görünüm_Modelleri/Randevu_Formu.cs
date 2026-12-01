using System.ComponentModel.DataAnnotations;

namespace Veteriner_Kliniği.Görünüm_Modelleri;

public class Randevu_Formu
{
    public int id { get; set; }

    [Required(ErrorMessage = "{0} seçilmelidir.")]
    [Display(Name = "Evcil Hayvan")]
    public int? evcil_hayvan_id { get; set; }

    [Required(ErrorMessage = "{0} seçilmelidir.")]
    [Display(Name = "Hizmet")]
    public int? hizmet_id { get; set; }

    [Required(ErrorMessage = "{0} seçilmelidir.")]
    [Display(Name = "Veteriner")]
    public int? veteriner_id { get; set; }

    [Required(ErrorMessage = "{0} seçilmelidir.")]
    [DataType(DataType.Date)]
    [Display(Name = "Tarih")]
    public DateTime? tarih { get; set; }

    [Required(ErrorMessage = "{0} seçilmelidir.")]
    [RegularExpression(@"^([01]\d|2[0-3]):[0-5]\d$", ErrorMessage = "Saat SS:dd biçiminde olmalıdır.")]
    [Display(Name = "Saat")]
    public string saat { get; set; } = "";

    [StringLength(300, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
    [Display(Name = "Notunuz")]
    public string? sahip_notu { get; set; }
}
