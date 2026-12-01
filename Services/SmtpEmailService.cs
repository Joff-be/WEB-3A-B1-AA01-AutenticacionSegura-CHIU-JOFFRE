using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace AA01_AutenticacionSegura.Services;

public class SmtpEmailService : IEmailService
{
    private readonly IConfiguration _config;
    private readonly ILogger<SmtpEmailService> _logger;

    public SmtpEmailService(IConfiguration config, ILogger<SmtpEmailService> logger)
    {
        _config = config;
        _logger = logger;
    }

    public async Task SendAsync(string to, string subject, string htmlBody)
    {
        var host = _config["Email:Host"];
        var user = _config["Email:User"];
        var password = _config["Email:Password"];
        var from = _config["Email:From"];

        if (string.IsNullOrWhiteSpace(host) || string.IsNullOrWhiteSpace(user) ||
            string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(from))
        {
            throw new InvalidOperationException(
                "Configure Email:Host, User, Password y From mediante User Secrets o variables de entorno.");
        }

        var message = new MimeMessage();
        message.From.Add(new MailboxAddress(_config["Email:FromName"] ?? "AA01", from));
        message.To.Add(MailboxAddress.Parse(to));
        message.Subject = subject;
        message.Body = new BodyBuilder { HtmlBody = htmlBody }.ToMessageBody();

        using var client = new SmtpClient();
        var port = int.TryParse(_config["Email:Port"], out var configuredPort) ? configuredPort : 587;
        await client.ConnectAsync(host, port, SecureSocketOptions.StartTls);
        await client.AuthenticateAsync(user, password);
        await client.SendAsync(message);
        await client.DisconnectAsync(true);

        _logger.LogInformation("Correo enviado a {Recipient}", to);
    }
}
