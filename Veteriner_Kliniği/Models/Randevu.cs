using System.ComponentModel.DataAnnotations;

namespace Veteriner_Kliniği.Models;

public class Randevu
{
    public int id { get; set; }

    [Display(Name = "Evcil Hayvan")]
    public int evcil_hayvan_id { get; set; }
    public Evcil_Hayvan? evcil_hayvan { get; set; }

    [Display(Name = "Hizmet")]
    public int hizmet_id { get; set; }
    public Hizmet? hizmet { get; set; }

    [Display(Name = "Veteriner")]
    public int veteriner_id { get; set; }
    public Veteriner? veteriner { get; set; }

    [Display(Name = "Başlangıç")]
    public DateTime başlangıç { get; set; }

    [Display(Name = "Bitiş")]
    public DateTime bitiş { get; set; }

    [Display(Name = "Süre (dk)")]
    public int süre_dakika { get; set; }

    [Display(Name = "Ücret (₺)")]
    public decimal ücret { get; set; }

    [Display(Name = "Durum")]
    public Randevu_Durumu durum { get; set; } = Randevu_Durumu.Bekliyor;

    [StringLength(300, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
    [Display(Name = "Sahibin Notu")]
    public string? sahip_notu { get; set; }

    [StringLength(300, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
    [Display(Name = "Red Nedeni")]
    public string? red_nedeni { get; set; }

    [Display(Name = "Oluşturulma Tarihi")]
    public DateTime oluşturma_tarihi { get; set; } = DateTime.Now;

    public Muayene_Notu? muayene_notu { get; set; }
}
