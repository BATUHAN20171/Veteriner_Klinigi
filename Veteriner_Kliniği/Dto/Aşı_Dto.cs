using System.ComponentModel.DataAnnotations;
using Veteriner_Kliniği.Doğrulama;

namespace Veteriner_Kliniği.Dto;

public class Aşı_Dto
{
    public int id { get; set; }
    public int hayvan_id { get; set; }
    public string hayvan { get; set; } = "";
    public string aşı_adı { get; set; } = "";
    public DateOnly yapıldığı_tarih { get; set; }
    public DateOnly? sonraki_doz_tarihi { get; set; }
    public string durum { get; set; } = "";
    public int? kalan_gün { get; set; }
    public string? açıklama { get; set; }
}

public class Aşı_Takvimi_Dto
{
    public int hayvan_id { get; set; }
    public string hayvan { get; set; } = "";
    public string tür { get; set; } = "";
    public List<Aşı_Dto> geçmiş { get; set; } = new();
    public List<Aşı_Dto> yaklaşan { get; set; } = new();
}

public class Aşı_Girdi_Dto
{
    [Required(ErrorMessage = "{0} boş bırakılamaz.")]
    [StringLength(60, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
    [Display(Name = "Aşı Adı")]
    public string? aşı_adı { get; set; }

    [Required(ErrorMessage = "{0} boş bırakılamaz.")]
    [Gelecek_Tarih_Olamaz]
    [Display(Name = "Yapıldığı Tarih")]
    public DateTime? yapıldığı_tarih { get; set; }

    [Display(Name = "Sonraki Doz Tarihi")]
    public DateTime? sonraki_doz_tarihi { get; set; }

    [StringLength(250, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
    [Display(Name = "Açıklama")]
    public string? açıklama { get; set; }
}
