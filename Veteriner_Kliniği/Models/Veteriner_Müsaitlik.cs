using System.ComponentModel.DataAnnotations;

namespace Veteriner_Kliniği.Models;

public class Veteriner_Müsaitlik
{
    public int id { get; set; }

    public int veteriner_id { get; set; }
    public Veteriner? veteriner { get; set; }

    [Required(ErrorMessage = "{0} seçilmelidir.")]
    [Display(Name = "Gün")]
    public Gün gün { get; set; }

    [Required(ErrorMessage = "{0} boş bırakılamaz.")]
    [DataType(DataType.Time)]
    [Display(Name = "Başlangıç")]
    public TimeOnly başlangıç { get; set; }

    [Required(ErrorMessage = "{0} boş bırakılamaz.")]
    [DataType(DataType.Time)]
    [Display(Name = "Bitiş")]
    public TimeOnly bitiş { get; set; }
}
