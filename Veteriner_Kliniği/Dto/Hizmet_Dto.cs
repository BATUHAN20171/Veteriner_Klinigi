using System.ComponentModel.DataAnnotations;

namespace Veteriner_Kliniği.Dto;

public class Hizmet_Dto
{
    public int id { get; set; }
    public string ad { get; set; } = "";
    public string? açıklama { get; set; }
    public int süre_dakika { get; set; }
    public decimal ücret { get; set; }
    public bool aktif_mi { get; set; }
}

public class Hizmet_Girdi_Dto
{
    [Required(ErrorMessage = "{0} boş bırakılamaz.")]
    [StringLength(80, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
    [Display(Name = "Hizmet Adı")]
    public string? ad { get; set; }

    [StringLength(300, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
    [Display(Name = "Açıklama")]
    public string? açıklama { get; set; }

    [Required(ErrorMessage = "{0} boş bırakılamaz.")]
    [Range(5, 480, ErrorMessage = "{0} {1} ile {2} dakika arasında olmalıdır.")]
    [Display(Name = "Süre (dk)")]
    public int? süre_dakika { get; set; }

    [Required(ErrorMessage = "{0} boş bırakılamaz.")]
    [Range(typeof(decimal), "0", "100000", ErrorMessage = "{0} {1} ile {2} arasında olmalıdır.")]
    [Display(Name = "Ücret (₺)")]
    public decimal? ücret { get; set; }

    [Display(Name = "Aktif")]
    public bool aktif_mi { get; set; } = true;
}
