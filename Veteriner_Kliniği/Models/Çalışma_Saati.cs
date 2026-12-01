using System.ComponentModel.DataAnnotations;

namespace Veteriner_Kliniği.Models;

public class Çalışma_Saati
{
    public int id { get; set; }

    public int klinik_id { get; set; }
    public Klinik? klinik { get; set; }

    [Display(Name = "Gün")]
    public Gün gün { get; set; }

    [Display(Name = "Açık")]
    public bool açık_mı { get; set; }

    [Required(ErrorMessage = "{0} boş bırakılamaz.")]
    [DataType(DataType.Time)]
    [Display(Name = "Açılış")]
    public TimeOnly açılış { get; set; }

    [Required(ErrorMessage = "{0} boş bırakılamaz.")]
    [DataType(DataType.Time)]
    [Display(Name = "Kapanış")]
    public TimeOnly kapanış { get; set; }
}
