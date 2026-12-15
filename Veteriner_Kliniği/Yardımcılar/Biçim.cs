using System.Globalization;
using Veteriner_Kliniği.Models;

namespace Veteriner_Kliniği.Yardımcılar;

public static class Biçim
{
    public static readonly CultureInfo türkçe = new CultureInfo("tr-TR");

    public static string para(decimal tutar)
    {
        return tutar.ToString("N2", türkçe) + " ₺";
    }

    public static string tarih(DateTime tarih)
    {
        return tarih.ToString("dd.MM.yyyy", türkçe);
    }

    public static string tarih(DateTime? tarih)
    {
        return tarih.HasValue ? Biçim.tarih(tarih.Value) : "-";
    }

    public static string tarih_saat(DateTime tarih)
    {
        return tarih.ToString("dd.MM.yyyy HH:mm", türkçe);
    }

    public static string saat(DateTime tarih)
    {
        return tarih.ToString("HH:mm", türkçe);
    }

    public static string saat(TimeOnly saat)
    {
        return saat.ToString("HH:mm", türkçe);
    }

    public static string gün_adı(DateTime tarih)
    {
        return tarih.ToString("dddd", türkçe);
    }

    public static string kilo(decimal kilo)
    {
        return kilo.ToString("0.##", türkçe) + " kg";
    }

    public static string yaş(DateTime doğum_tarihi)
    {
        var bugün = DateTime.Today;
        var ay = (bugün.Year - doğum_tarihi.Year) * 12 + bugün.Month - doğum_tarihi.Month;
        if (bugün.Day < doğum_tarihi.Day)
        {
            ay--;
        }

        if (ay < 1)
        {
            return "1 aydan küçük";
        }

        if (ay < 12)
        {
            return ay + " aylık";
        }

        int yıl = ay / 12;
        int kalan_ay = ay % 12;
        if (kalan_ay == 0)
        {
            return yıl + " yaşında";
        }
        else
        {
            return yıl + " yaş " + kalan_ay + " ay";
        }
    }

    public static string durum_rengi(Randevu_Durumu durum)
    {
        switch (durum)
        {
            case Randevu_Durumu.Bekliyor:
                return "warning";
            case Randevu_Durumu.Onaylandı:
                return "primary";
            case Randevu_Durumu.Tamamlandı:
                return "success";
            case Randevu_Durumu.Reddedildi:
                return "danger";
            default:
                return "secondary";
        }
    }

    public static string aşı_rengi(string durum)
    {
        return durum switch
        {
            "Gecikti" => "danger",
            "Yaklaşıyor" => "warning",
            "Planlandı" => "info",
            "Yenilendi" => "success",
            _ => "secondary"
        };
    }

    public static bool aynı_mı(string? birinci, string? ikinci)
    {
        return string.Compare(birinci?.Trim(), ikinci?.Trim(), türkçe, CompareOptions.IgnoreCase) == 0;
    }
}
