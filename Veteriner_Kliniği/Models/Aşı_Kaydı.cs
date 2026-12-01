using System.ComponentModel.DataAnnotations;
using Veteriner_Kliniği.Doğrulama;

namespace Veteriner_Kliniği.Models;

public class Aşı_Kaydı : IValidatableObject
{
    public int id { get; set; }

    [Required(ErrorMessage = "{0} seçilmelidir.")]
    [Display(Name = "Evcil Hayvan")]
    public int evcil_hayvan_id { get; set; }
    public Evcil_Hayvan? evcil_hayvan { get; set; }

    [Required(ErrorMessage = "{0} boş bırakılamaz.")]
    [StringLength(60, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
    [Display(Name = "Aşı Adı")]
    public string aşı_adı { get; set; } = "";

    [Required(ErrorMessage = "{0} boş bırakılamaz.")]
    [DataType(DataType.Date)]
    [Gelecek_Tarih_Olamaz]
    [Display(Name = "Yapıldığı Tarih")]
    public DateTime yapıldığı_tarih { get; set; } = DateTime.Today;

    [DataType(DataType.Date)]
    [Display(Name = "Sonraki Doz Tarihi")]
    public DateTime? sonraki_doz_tarihi { get; set; }

    [StringLength(250, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
    [Display(Name = "Açıklama")]
    public string? açıklama { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (sonraki_doz_tarihi.HasValue && sonraki_doz_tarihi.Value.Date <= yapıldığı_tarih.Date)
        {
            yield return new ValidationResult("Sonraki doz tarihi, aşının yapıldığı tarihten sonra olmalıdır.", new[] { nameof(sonraki_doz_tarihi) });
        }
    }
}
