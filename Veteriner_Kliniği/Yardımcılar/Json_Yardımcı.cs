using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Unicode;

namespace Veteriner_Kliniği.Yardımcılar;

public static class Json_Yardımcı
{
    public static readonly JsonSerializerOptions ayarlar = new JsonSerializerOptions
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.Create(UnicodeRanges.All),
        Converters = { new JsonStringEnumConverter() }
    };

    public static string yaz(object veri)
    {
        return JsonSerializer.Serialize(veri, ayarlar);
    }
}
