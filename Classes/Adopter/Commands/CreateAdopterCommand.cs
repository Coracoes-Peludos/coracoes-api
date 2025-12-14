using System.Text.RegularExpressions;

using CoracoesPeludos.Shared.Commands;
using CoracoesPeludos.Shared.Validation;

using Shared.Notifications;

namespace CoracoesPeludos.Classes.Adopter.Commands;

public class CreateAdopterCommand : Notifiable, ICommand
{
    public Guid AnimalId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Cpf { get; set; } = string.Empty;
    public DateOnly BirthDate { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Address { get; set; } = null!;
    public bool agreesToTerms { get; set; }
    public bool lgpdConsent { get; set; }

    public bool Validate()
    {
        var cleanedCpf = Regex.Replace(Cpf ?? "", "[^0-9]", "");
        AddNotifications(new ValidationContract()
            .IsNotNullOrEmpty(Name.Trim(), "Adopter", "O nome deve ser informado.")
            .HasMaxLen(Name.Trim(), 150, "Adopter", "O nome deve ter no máximo 150 caracteres.")
            .IsNotNullOrEmpty(cleanedCpf, "Adopter", "O CPF deve ser informado.")
            .HasLen(cleanedCpf, 11, "Adopter", "O CPF deve ter 11 dígitos.")
            .IsNotNullOrEmpty(Email.Trim(), "Adopter", "O e-mail deve ser informado.")
            .IsEmail(Email.Trim(), "Adopter", "O e-mail informado não é válido.")
            .HasMaxLen(Email.Trim(), 150, "Adopter",
                "O e-mail deve ter no máximo 150 caracteres."));

        return Valid;
    }
}
