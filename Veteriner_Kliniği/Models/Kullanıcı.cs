using Microsoft.AspNetCore.Identity;

namespace Veteriner_Kliniği.Models;

public class Kullanıcı : IdentityUser
{
    public string ad { get; set; } = "";
    public string soyad { get; set; } = "";
    public DateTime kayıt_tarihi { get; set; } = DateTime.Now;
    public string? mcp_anahtar_özeti { get; set; }

    public List<Evcil_Hayvan> evcil_hayvanlar { get; set; } = new();

    public string tam_ad => ad + " " + soyad;
}
