namespace CoracoesPeludos.Classes.Ong.Dtos;

public class OngAddressDto
{
    public Guid? Id { get; set; }
    public string? Cep { get; set; }
    public string? Uf { get; set; }
    public bool NoNumero { get; set; }
    public string City { get; set; } = string.Empty;
    public string Neighborhood { get; set; } = string.Empty;
    public string Street { get; set; } = string.Empty;
    public string? Number { get; set; }
    public string? Complement { get; set; }
    public string? Geo { get; set; }
}
