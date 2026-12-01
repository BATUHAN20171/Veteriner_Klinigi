namespace Veteriner_Kliniği.Dto;

public class Kısa_Dto
{
    public int id { get; set; }
    public string ad { get; set; } = "";
}

public class Müsaitlik_Dto
{
    public string gün { get; set; } = "";
    public string başlangıç { get; set; } = "";
    public string bitiş { get; set; } = "";
}

public class Veteriner_Dto
{
    public int id { get; set; }
    public string ad { get; set; } = "";
    public string soyad { get; set; } = "";
    public string? unvan { get; set; }
    public string tam_ad { get; set; } = "";
    public string? telefon { get; set; }
    public string? özgeçmiş { get; set; }
    public List<string> uzmanlıklar { get; set; } = new();
    public List<Kısa_Dto> hizmetler { get; set; } = new();
    public List<Müsaitlik_Dto> müsaitlikler { get; set; } = new();
}

public class Uygun_Veteriner_Dto
{
    public int veteriner_id { get; set; }
    public string veteriner { get; set; } = "";
    public List<string> uzmanlıklar { get; set; } = new();
    public List<string> saatler { get; set; } = new();
}

public class Uygun_Saatler_Dto
{
    public int hizmet_id { get; set; }
    public string hizmet { get; set; } = "";
    public DateOnly tarih { get; set; }
    public int süre_dakika { get; set; }
    public decimal ücret { get; set; }
    public List<Uygun_Veteriner_Dto> veterinerler { get; set; } = new();
}
