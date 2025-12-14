using CoracoesPeludos.Shared.Commands;
using CoracoesPeludos.Shared.Validation;

using Shared.Notifications;

namespace CoracoesPeludos.Classes.Address.Commands;

public class CreateEditAddressCommand : Notifiable, ICommand
{
  public Guid? Id { get; set; }
  public Guid? EntityId  { get; set; }
  public string EntityType { get; set; }
  public required string Cep { get; set; }
  public required string Uf { get; set; }
  public required string City { get; set; }
  public required string Neighborhood { get; set; }
  public required string Street { get; set; }
  public string? Number { get; set; }
  public string? Complement { get; set; }
  public string? Geo { get; set; }

  public bool Validate()
  {
    AddNotifications(new ValidationContract()
      .IsNotNullOrEmpty(Cep.Trim(), "Address", "O CEP deve ser informado.")
      .HasMaxLen(Cep.Trim(), 9, "Address", "O CEP deve ter no máximo 9 caracteres.")
      .IsNotNullOrEmpty(Uf.Trim(), "Address", "O campo UF deve ser informado.")
      .IsNotNullOrEmpty(City.Trim(), "Address", "A cidade deve ser informada.")
      .HasMaxLen(City.Trim(), 120, "Address",
        "O nome da cidade deve ter no máximo 120 caracteres.")
      .IsNotNullOrEmpty(Neighborhood.Trim(), "Address", "O bairro deve ser informado.")
      .HasMaxLen(Neighborhood.Trim(), 120, "Address",
        "O nome do bairro deve ter no máximo 120 caracteres.")
      .IsNotNullOrEmpty(Street.Trim(), "Address", "A rua deve ser informada.")
      .HasMaxLen(Street.Trim(), 200, "Address",
        "O nome da rua deve ter no máximo 200 caracteres.")
    );

    return Valid;
  }
}
