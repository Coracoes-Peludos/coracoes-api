using System.Net.Mail;
using System.Text;

using Google.Apis.Auth.OAuth2;
using Google.Apis.Gmail.v1;
using Google.Apis.Gmail.v1.Data;
using Google.Apis.Services;

using MimeKit;

namespace CoracoesPeludos.Classes.Email;

public class GmailApiEmailService
{
    private readonly GmailService _gmailService;

    public GmailApiEmailService(IConfiguration configuration)
    {
        var credentialsJson = configuration["Google:CredentialsJson"];

        if (string.IsNullOrEmpty(credentialsJson))
        {
            throw new InvalidOperationException("Google credentials JSON not configured.");
        }

        var credential = GoogleCredential.FromJson(credentialsJson)
            .CreateScoped(GmailService.Scope.GmailSend);

        _gmailService = new GmailService(new BaseClientService.Initializer()
        {
            HttpClientInitializer = credential
        });
    }

    public async Task SendViaGmailApiAsync(string to, string subject, string body)
    {
        var mailMessage = new MailMessage
        {
            From = new MailAddress(to),
            Subject = subject,
            Body = body,
            IsBodyHtml = true
        };
        mailMessage.To.Add(to);

        var mimeMessage = MimeMessage.CreateFromMailMessage(mailMessage);
        var rawMessage = Base64UrlEncode(mimeMessage.ToString());

        var message = new Message { Raw = rawMessage };

        await _gmailService.Users.Messages.Send(message, "me").ExecuteAsync();
    }

    private string Base64UrlEncode(string input)
    {
        var inputBytes = Encoding.UTF8.GetBytes(input);
        return Convert.ToBase64String(inputBytes)
            .Replace('+', '-')
            .Replace('/', '_')
            .Replace("=", "");
    }
}
