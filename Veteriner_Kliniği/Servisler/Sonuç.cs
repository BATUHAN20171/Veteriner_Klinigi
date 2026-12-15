namespace Veteriner_Kliniği.Servisler;

public enum Sonuç_Türü
{
    Başarılı,
    Geçersiz,
    Bulunamadı,
    Çakışma,
    Yetkisiz
}

public class Sonuç<T>
{
    public Sonuç_Türü tür { get; set; }
    public string mesaj { get; set; } = "";
    public T? veri { get; set; }

    public bool başarılı_mı
    {
        get
        {
            return tür == Sonuç_Türü.Başarılı;
        }
    }

    public static Sonuç<T> başarılı(T veri, string mesaj)
    {
        return new Sonuç<T> { tür = Sonuç_Türü.Başarılı, veri = veri, mesaj = mesaj };
    }

    public static Sonuç<T> hata(Sonuç_Türü tür, string mesaj)
    {
        return new Sonuç<T> { tür = tür, mesaj = mesaj };
    }
}
