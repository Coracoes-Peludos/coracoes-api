namespace CoracoesPeludos.Classes.Email;

public interface IEmailService
{
    Task SendOngApprovalEmailAsync(string to, string nomeOng, string codigoAcesso, string linkLogin);
    Task SendOngRejectionEmailAsync(string to, string reason, string nameOng);
    Task SendOngEnableEmailAsync(string to, string nomeOng);
    Task SendOngDisableEmailAsync(string to, string nomeOng, string reason);
    Task SendAdoptionApprovalEmailAsync(string to, string nomeAdotante, string nomeAnimal);
    Task SendAdoptionCanceledEmailAsync(string to, string nomeAdotante, string nomeAnimal,
        string motivoCancelamento);
    Task SendPasswordResetEmailAsync(string to, string nome, string resetToken, string resetLink);
}
