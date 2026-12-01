using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Veteriner_Kliniği.Models;
using Veteriner_Kliniği.Veri;

namespace Veteriner_Kliniği.Servisler;

public class Mcp_Anahtar_Servisi
{
    private readonly Uygulama_Context _context;
    private readonly UserManager<Kullanıcı> _kullanıcı_yöneticisi;

    public Mcp_Anahtar_Servisi(Uygulama_Context context, UserManager<Kullanıcı> kullanıcı_yöneticisi)
    {
        _context = context;
        _kullanıcı_yöneticisi = kullanıcı_yöneticisi;
    }

    public static string özet_al(string anahtar)
    {
        var baytlar = SHA256.HashData(Encoding.UTF8.GetBytes(anahtar));
        return Convert.ToHexString(baytlar).ToLowerInvariant();
    }

    public async Task<string> üret(Kullanıcı kullanıcı)
    {
        var anahtar = "vk_" + Convert.ToHexString(RandomNumberGenerator.GetBytes(24)).ToLowerInvariant();
        kullanıcı.mcp_anahtar_özeti = özet_al(anahtar);
        await _kullanıcı_yöneticisi.UpdateAsync(kullanıcı);
        return anahtar;
    }

    public async Task sil(Kullanıcı kullanıcı)
    {
        kullanıcı.mcp_anahtar_özeti = null;
        await _kullanıcı_yöneticisi.UpdateAsync(kullanıcı);
    }

    public async Task<Kullanıcı?> kullanıcıyı_bul(string anahtar)
    {
        if (string.IsNullOrWhiteSpace(anahtar) || !anahtar.StartsWith("vk_"))
        {
            return null;
        }

        var özet = özet_al(anahtar.Trim());
        return await _context.Users.FirstOrDefaultAsync(k => k.mcp_anahtar_özeti == özet);
    }
}
