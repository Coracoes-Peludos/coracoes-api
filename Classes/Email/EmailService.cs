using System.Text;
using System.Text.Json;

using Microsoft.Extensions.Options;

namespace CoracoesPeludos.Classes.Email;

public class EmailService(
    IOptions<EmailSettings> emailSettings,
    IWebHostEnvironment env)
    : IEmailService
{
    private readonly EmailSettings _emailSettings = emailSettings.Value;
    private readonly IWebHostEnvironment _env = env;

    // URL oficial da API v3 da Brevo
    private const string BrevoApiUrl = "https://api.brevo.com/v3/smtp/email";

    private async Task<string> LoadTemplateAsync(string templateName)
    {
        var templatePath = Path.Combine(
            _env.ContentRootPath,
            "Classes",
            "Email",
            "Resources",
            templateName
        );

        if (!System.IO.File.Exists(templatePath))
        {
            throw new FileNotFoundException($"Template de e-mail não encontrado: {templateName} em {templatePath}.");
        }

        return await System.IO.File.ReadAllTextAsync(templatePath);
    }

    // Este é o método principal que substitui o SMTP e o SendGrid
    private async Task SendEmailBrevoAsync(string toEmail, string subject, string bodyHtml)
    {
        var apiKey = _emailSettings.Password;

        var emailData = new BrevoEmailModel
        {
            sender = new Sender
            {
                name = _emailSettings.DisplayName ?? "Corações Peludos",
                email = _emailSettings.From
            },
            to = [new To { email = toEmail }],
            subject = subject,
            htmlContent = bodyHtml
        };

        using var client = new HttpClient();
        client.DefaultRequestHeaders.Add("api-key", apiKey);
        client.DefaultRequestHeaders.Add("accept", "application/json");

        var jsonOptions = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
        var jsonContent = JsonSerializer.Serialize(emailData, jsonOptions);
        var httpContent = new StringContent(jsonContent, Encoding.UTF8, "application/json");

        try
        {
            Console.WriteLine($"[Brevo] Tentando enviar email para: {toEmail}");
            var response = await client.PostAsync(BrevoApiUrl, httpContent);

            if (!response.IsSuccessStatusCode)
            {
                var errorMsg = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"[Brevo] Erro: {errorMsg}");
                throw new Exception(
                    $"Falha ao enviar e-mail via Brevo. Status: {response.StatusCode}. Detalhes: {errorMsg}");
            }

            Console.WriteLine("[Brevo] Email enviado com sucesso!");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[Brevo] Exception: {ex.Message}");
            throw; // Repassa o erro para o controller tratar
        }
    }

    // ---------------------------------------------------------
    // Métodos de Negócio (Agora todos chamam o SendEmailBrevoAsync)
    // ---------------------------------------------------------

    public async Task SendOngApprovalEmailAsync(string to, string nomeOng, string codigoAcesso, string linkLogin)
    {
        var htmlTemplate = await LoadTemplateAsync("OngApprovalEmail.html");

        var body = htmlTemplate
            .Replace("{{NomeOng}}", nomeOng)
            .Replace("{{CodigoAcesso}}", codigoAcesso)
            .Replace("{{LinkLogin}}", linkLogin);

        // Unificado para usar Brevo
        await SendEmailBrevoAsync(to, "🎉 Sua ONG foi aprovada – bem-vindo(a) ao Corações Peludos!", body);
    }

    public async Task SendOngRejectionEmailAsync(string to, string reason, string nomeOng)
    {
        var htmlTemplate = await LoadTemplateAsync("OngRejectEmail.html");

        var body = htmlTemplate
            .Replace("{{NomeOng}}", nomeOng)
            .Replace("{{Reason}}", reason);

        await SendEmailBrevoAsync(to, "Resultado da análise do cadastro da sua ONG", body);
    }

    public async Task SendOngEnableEmailAsync(string to, string nomeOng)
    {
        var htmlTemplate = await LoadTemplateAsync("OngEnabledEmail.html");

        var body = htmlTemplate
            .Replace("{{NomeOng}}", nomeOng);

        await SendEmailBrevoAsync(to, "Sua ONG foi ativada no sistema Corações Peludos", body);
    }

    public async Task SendOngDisableEmailAsync(string to, string nomeOng, string reason)
    {
        var htmlTemplate = await LoadTemplateAsync("OngDisabledEmail.html");

        var body = htmlTemplate
            .Replace("{{NomeOng}}", nomeOng)
            .Replace("{{Reason}}", reason);

        await SendEmailBrevoAsync(to, "Sua ONG foi desativada no sistema Corações Peludos", body);
    }

    public async Task SendAdoptionApprovalEmailAsync(string to, string nomeAdotante, string nomeAnimal)
    {
        var htmlTemplate = await LoadTemplateAsync("AdoptionApprovedEmail.html");

        var body = htmlTemplate
            .Replace("{{NomeAdotante}}", nomeAdotante)
            .Replace("{{NomeAnimal}}", nomeAnimal);

        await SendEmailBrevoAsync(to, "Adoção Aprovada – Parabéns! 🐾", body);
    }

    public async Task SendAdoptionCanceledEmailAsync(string to, string nomeAdotante, string nomeAnimal,
        string motivoCancelamento)
    {
        var htmlTemplate = await LoadTemplateAsync("CancelAnimalAdoptionEmail.html");

        var body = htmlTemplate
            .Replace("{{NomeAdotante}}", nomeAdotante)
            .Replace("{{NomeAnimal}}", nomeAnimal)
            .Replace("{{MotivoCancelamento}}", motivoCancelamento);

        await SendEmailBrevoAsync(to, "Adoção Cancelada – Informações Importantes", body);
    }

    public async Task SendPasswordResetEmailAsync(string to, string nome, string resetToken, string resetLink)
    {
        var htmlTemplate = await LoadTemplateAsync("PasswordResetEmail.html");

        var body = htmlTemplate
            .Replace("{{Nome}}", nome)
            .Replace("{{ResetToken}}", resetToken)
            .Replace("{{ResetLink}}", resetLink);

        await SendEmailBrevoAsync(to, "Redefinição de Senha - Corações Peludos", body);
    }
}
