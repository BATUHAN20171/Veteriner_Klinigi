using System.ComponentModel.DataAnnotations;

namespace Veteriner_Kliniği.Models;

public class Muayene_Notu
{
    public int id { get; set; }

    public int randevu_id { get; set; }
    public Randevu? randevu { get; set; }

    [Required(ErrorMessage = "{0} boş bırakılamaz.")]
    [StringLength(200, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
    [Display(Name = "Tanı")]
    public string tanı { get; set; } = "";

    [StringLength(500, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
    [Display(Name = "Tedavi")]
    public string? tedavi { get; set; }

    [StringLength(500, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
    [Display(Name = "Açıklama")]
    public string? açıklama { get; set; }

    [Range(typeof(decimal), "0.01", "500", ErrorMessage = "{0} {1} ile {2} arasında olmalıdır.")]
    [Display(Name = "Ölçülen Kilo (kg)")]
    public decimal? ölçülen_kilo { get; set; }

    [Display(Name = "Eklenme Tarihi")]
    public DateTime eklenme_tarihi { get; set; } = DateTime.Now;
}
