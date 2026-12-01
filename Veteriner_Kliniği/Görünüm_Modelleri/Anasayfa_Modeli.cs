using Veteriner_Kliniği.Models;
using Veteriner_Kliniği.Servisler;

namespace Veteriner_Kliniği.Görünüm_Modelleri;

public class Anasayfa_Modeli
{
    public Klinik? klinik { get; set; }
    public List<Çalışma_Saati> saatler { get; set; } = new();
    public List<Hizmet> hizmetler { get; set; } = new();
    public List<Veteriner> veterinerler { get; set; } = new();
    public List<Randevu> yaklaşan_randevular { get; set; } = new();
    public List<Aşı_Satırı> yaklaşan_aşılar { get; set; } = new();
    public int hayvan_sayısı { get; set; }
    public int bekleyen_randevu_sayısı { get; set; }
}
