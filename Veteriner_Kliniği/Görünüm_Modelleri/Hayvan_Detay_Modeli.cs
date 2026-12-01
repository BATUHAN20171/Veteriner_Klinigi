using Veteriner_Kliniği.Models;
using Veteriner_Kliniği.Servisler;

namespace Veteriner_Kliniği.Görünüm_Modelleri;

public class Hayvan_Detay_Modeli
{
    public Evcil_Hayvan hayvan { get; set; } = null!;
    public Aşı_Takvimi? takvim { get; set; }
    public List<Randevu> randevular { get; set; } = new();
}
