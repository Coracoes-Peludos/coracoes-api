using System.Text.Json.Serialization;

using CoracoesPeludos.Enums;

namespace CoracoesPeludos.Classes.Phone.Commands;

public class PhoneCommand
{
    [JsonPropertyName("id")]
    public Guid? Id { get; set; }

    [JsonPropertyName("number")]
    public string Number { get; set; } = string.Empty;

    [JsonPropertyName("isWhatsapp")]
    public bool IsWhatsapp { get; set; }

    [JsonPropertyName("label")]
    public EntityTypeEnum Label { get; set; }
}
