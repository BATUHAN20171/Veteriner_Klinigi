using System.ComponentModel.DataAnnotations;
using Veteriner_Kliniği.Servisler;

namespace Veteriner_Kliniği.Görünüm_Modelleri;

public class Yönetim_Özeti
{
    public int üye_sayısı { get; set; }
    public int veteriner_sayısı { get; set; }
    public int hayvan_sayısı { get; set; }
    public int hizmet_sayısı { get; set; }
    public int bugünkü_randevu { get; set; }
    public int bekleyen_randevu { get; set; }
    public decimal toplam_ciro { get; set; }
    public List<Hizmet_Raporu> hizmet_raporu { get; set; } = new();
    public List<Veteriner_Raporu> veteriner_raporu { get; set; } = new();

    [DataType(DataType.Date)]
    [Display(Name = "Başlangıç Tarihi")]
    public DateTime? ilk_tarih { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Bitiş Tarihi")]
    public DateTime? son_tarih { get; set; }
}
