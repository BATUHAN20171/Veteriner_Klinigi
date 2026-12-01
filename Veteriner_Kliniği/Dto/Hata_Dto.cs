using System.Text.Json.Serialization;

namespace Veteriner_Kliniği.Dto;

public class Hata_Dto
{
    public string hata { get; set; } = "";

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Dictionary<string, List<string>>? alanlar { get; set; }
}
