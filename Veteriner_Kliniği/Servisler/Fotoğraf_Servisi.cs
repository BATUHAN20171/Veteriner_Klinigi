namespace Veteriner_Kliniği.Servisler;

public class Fotoğraf_Servisi
{
    public const long en_büyük_boyut = 2 * 1024 * 1024;
    private static readonly string[] izinli_uzantılar = { ".jpg", ".jpeg", ".png", ".webp" };
    private const string klasör_adı = "yuklemeler";

    private readonly IWebHostEnvironment _ortam;

    public Fotoğraf_Servisi(IWebHostEnvironment ortam)
    {
        _ortam = ortam;
    }

    public async Task<Sonuç<string>> kaydet(IFormFile dosya)
    {
        var uzantı = Path.GetExtension(dosya.FileName).ToLowerInvariant();

        if (!izinli_uzantılar.Contains(uzantı))
        {
            return Sonuç<string>.hata(Sonuç_Türü.Geçersiz, "Fotoğraf jpg, png ya da webp biçiminde olmalıdır.");
        }

        if (dosya.Length == 0)
        {
            return Sonuç<string>.hata(Sonuç_Türü.Geçersiz, "Seçilen dosya boş.");
        }

        if (dosya.Length > en_büyük_boyut)
        {
            return Sonuç<string>.hata(Sonuç_Türü.Geçersiz, "Fotoğraf en fazla 2 MB olabilir.");
        }

        var klasör = Path.Combine(_ortam.WebRootPath, klasör_adı);
        Directory.CreateDirectory(klasör);

        var dosya_adı = Guid.NewGuid().ToString("N") + uzantı;
        using (var akış = new FileStream(Path.Combine(klasör, dosya_adı), FileMode.Create))
        {
            await dosya.CopyToAsync(akış);
        }

        return Sonuç<string>.başarılı("/" + klasör_adı + "/" + dosya_adı, "Fotoğraf yüklendi.");
    }

    public void sil(string? yol)
    {
        if (string.IsNullOrEmpty(yol) || !yol.StartsWith("/" + klasör_adı + "/"))
        {
            return;
        }

        var tam_yol = Path.Combine(_ortam.WebRootPath, klasör_adı, Path.GetFileName(yol));
        if (File.Exists(tam_yol))
        {
            File.Delete(tam_yol);
        }
    }
}
