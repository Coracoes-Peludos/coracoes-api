using System.Text.Json.Serialization;

namespace CoracoesPeludos.Classes.Address.Commands;

public class AddressCommand
{
    [JsonPropertyName("id")]
    public Guid? Id { get; set; }

    [JsonPropertyName("cep")]
    public string Cep { get; set; } = string.Empty;

    [JsonPropertyName("logradouro")]
    public string Logradouro { get; set; } = string.Empty;

    [JsonPropertyName("numero")]
    public string? Numero { get; set; }

    [JsonPropertyName("no_numero")]
    public bool NoNumero { get; set; }

    [JsonPropertyName("complemento")]
    public string? Complemento { get; set; }

    [JsonPropertyName("bairro")]
    public string Bairro { get; set; } = string.Empty;

    [JsonPropertyName("cidade")]
    public string Cidade { get; set; } = string.Empty;

    [JsonPropertyName("uf")]
    public string Uf { get; set; } = string.Empty;

    [JsonPropertyName("geo")]
    public string? Geo { get; set; }
}
