using System.ComponentModel.DataAnnotations;

namespace Veteriner_Kliniği.Dto;

public class Muayene_Notu_Dto
{
    public string tanı { get; set; } = "";
    public string? tedavi { get; set; }
    public string? açıklama { get; set; }
    public decimal? ölçülen_kilo { get; set; }
    public DateTime eklenme_tarihi { get; set; }
}

public class Randevu_Dto
{
    public int id { get; set; }
    public int hayvan_id { get; set; }
    public string hayvan { get; set; } = "";
    public string sahip { get; set; } = "";
    public int hizmet_id { get; set; }
    public string hizmet { get; set; } = "";
    public int veteriner_id { get; set; }
    public string veteriner { get; set; } = "";
    public DateTime başlangıç { get; set; }
    public DateTime bitiş { get; set; }
    public int süre_dakika { get; set; }
    public decimal ücret { get; set; }
    public string durum { get; set; } = "";
    public string? sahip_notu { get; set; }
    public string? red_nedeni { get; set; }
    public DateTime oluşturma_tarihi { get; set; }
    public Muayene_Notu_Dto? muayene_notu { get; set; }
}

public class Randevu_Girdi_Dto
{
    [Required(ErrorMessage = "{0} seçilmelidir.")]
    [Display(Name = "Evcil Hayvan")]
    public int? hayvan_id { get; set; }

    [Required(ErrorMessage = "{0} seçilmelidir.")]
    [Display(Name = "Hizmet")]
    public int? hizmet_id { get; set; }

    [Required(ErrorMessage = "{0} seçilmelidir.")]
    [Display(Name = "Veteriner")]
    public int? veteriner_id { get; set; }

    [Required(ErrorMessage = "{0} boş bırakılamaz.")]
    [Display(Name = "Başlangıç")]
    public DateTime? başlangıç { get; set; }

    [StringLength(300, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
    [Display(Name = "Sahibin Notu")]
    public string? sahip_notu { get; set; }
}

public class Red_Dto
{
    [Required(ErrorMessage = "{0} boş bırakılamaz.")]
    [StringLength(300, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
    [Display(Name = "Red Nedeni")]
    public string? neden { get; set; }
}
