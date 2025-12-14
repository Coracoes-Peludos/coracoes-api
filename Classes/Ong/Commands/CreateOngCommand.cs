using System.Text.Json.Serialization;

using CoracoesPeludos.Classes.Address.Commands;
using CoracoesPeludos.Classes.Phone.Commands;
using CoracoesPeludos.Enums;
using CoracoesPeludos.Shared.Commands;
using CoracoesPeludos.Shared.Validation;

using Shared.Notifications;

namespace CoracoesPeludos.Classes.Ong.Commands;

// Representa o objeto "coordenador"
public class CoordenadorCommand
{
    [JsonPropertyName("id")]
    public Guid? Id { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("email")]
    public string Email { get; set; } = string.Empty;

    [JsonPropertyName("tel")]
    public string Tel { get; set; } = string.Empty;

    [JsonPropertyName("isWhatsapp")]
    public bool IsWhatsapp { get; set; }
}

// Representa o objeto "ong"
public class OngDataCommand
{
    [JsonPropertyName("id")]
    public Guid? Id { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("created_date")]
    public DateOnly CreatedDate { get; set; }

    [JsonPropertyName("email")]
    public string Email { get; set; } = string.Empty;

    [JsonPropertyName("tel")]
    public string? Tel { get; set; } = string.Empty;

    [JsonPropertyName("isWhatsapp")]
    public bool? IsWhatsapp { get; set; }

    [JsonPropertyName("description")]
    public string Description { get; set; } = string.Empty;

    [JsonPropertyName("completedCad")]
    public bool CompletedCad { get; set; }

    [JsonPropertyName("hasBranches")]
    public bool HasBranches { get; set; }

    [JsonPropertyName("status")]
    public StatusCadastroOng Status { get; set; }

    [JsonPropertyName("stepProgress")]
    public byte StepProgress { get; set; }

    [JsonPropertyName("phones")]
    public List<PhoneCommand?> Phones { get; set; } = new();

    public Guid? ProfilePictureId { get; set; }
}

public class BranchCommand
{
    [JsonPropertyName("id")]
    public Guid? Id { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("description")]
    public string? Description { get; set; }

    [JsonPropertyName("active")]
    public bool Active { get; set; } = true;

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

    [JsonPropertyName("phones")]
    public List<PhoneCommand> Phones { get; set; } = new();

    [JsonPropertyName("socials")]
    public List<SocialCommand> Socials { get; set; } = new();

    // Propriedade para o endereço (para facilitar o mapeamento)
    public AddressCommand Address => new()
    {
        Cep = Cep,
        Logradouro = Logradouro,
        Numero = Numero,
        NoNumero = NoNumero,
        Complemento = Complemento,
        Bairro = Bairro,
        Cidade = Cidade,
        Uf = Uf,
        Geo = Geo
    };
}

// Representa um item na lista "socials"
public class SocialCommand
{
    [JsonPropertyName("id")]
    public Guid? Id { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("link")]
    public string Link { get; set; } = string.Empty;
}

public class CreateOngCommand : Notifiable, ICommand
{
    [JsonPropertyName("coordenador")]
    public required CoordenadorCommand Coordenador { get; set; }

    [JsonPropertyName("ong")]
    public required OngDataCommand Ong { get; set; }

    [JsonPropertyName("socials")]
    public List<SocialCommand> Socials { get; set; } = new();

    [JsonPropertyName("address")]
    public AddressCommand? Address { get; set; }

    public bool Validate()
    {
        // 🔸 Validação dos dados da ONG
        AddNotifications(new ValidationContract()
            .IsNotNullOrEmpty(Ong.Name?.Trim() ?? "", "Ong.Name",
                "Por favor, insira o nome da ONG.")
            .HasMaxLen(Ong.Name?.Trim() ?? "", 150, "Ong.Name",
                "O nome da ONG deve ter no máximo 150 caracteres.")
            .IsEmail(Ong.Email ?? "", "Ong.Email",
                "Por favor, insira um e-mail válido para a ONG.")
            .IsNotNullOrEmpty(Ong.Description?.Trim() ?? "", "Ong.Description",
                "Por favor, insira a descrição da ONG.")
        );

        // 🔸 Validação dos dados do Coordenador
        AddNotifications(new ValidationContract()
            .IsNotNullOrEmpty(Coordenador.Name?.Trim() ?? "", "Coordenador.Name",
                "Por favor, insira o nome do coordenador.")
            .IsEmail(Coordenador.Email ?? "", "Coordenador.Email",
                "Por favor, insira um e-mail válido para o coordenador.")
        );

        return Valid;
    }
}

public class UpdateOngCommand : Notifiable, ICommand
{
    [JsonPropertyName("coordenador")]
    public required CoordenadorCommand Coordenador { get; set; }

    [JsonPropertyName("ong")]
    public required OngDataCommand Ong { get; set; }

    [JsonPropertyName("socials")]
    public List<SocialCommand> Socials { get; set; } = new();

    [JsonPropertyName("address")]
    public AddressCommand? Address { get; set; }

    [JsonPropertyName("branches")]
    public List<BranchCommand> Branches { get; set; } = new();

    [JsonPropertyName("profilePicture")]
    public IFormFile? ProfilePicture { get; set; }

    public bool Validate()
    {
        AddNotifications(new ValidationContract()
            .IsNotNullOrEmpty(Ong.Name?.Trim() ?? "", "Ong.Name",
                "Por favor, insira o nome da ONG.")
            .HasMaxLen(Ong.Name?.Trim() ?? "", 150, "Ong.Name",
                "O nome da ONG deve ter no máximo 150 caracteres.")
            .IsEmail(Ong.Email ?? "", "Ong.Email",
                "Por favor, insira um e-mail válido para a ONG.")
            .IsNotNullOrEmpty(Ong.Description?.Trim() ?? "", "Ong.Description",
                "Por favor, insira a descrição da ONG.")
        );

        AddNotifications(new ValidationContract()
            .IsNotNullOrEmpty(Coordenador.Name?.Trim() ?? "", "Coordenador.Name",
                "Por favor, insira o nome do coordenador.")
            .IsEmail(Coordenador.Email ?? "", "Coordenador.Email",
                "Por favor, insira um e-mail válido para o coordenador.")
        );

        return Valid;
    }
}
