namespace Veteriner_Kliniği.Görünüm_Modelleri;

public class Kullanıcı_Satırı
{
    public string id { get; set; } = "";
    public string ad_soyad { get; set; } = "";
    public string e_posta { get; set; } = "";
    public string? telefon { get; set; }
    public string rol { get; set; } = "";
    public DateTime kayıt_tarihi { get; set; }
    public int hayvan_sayısı { get; set; }
}
