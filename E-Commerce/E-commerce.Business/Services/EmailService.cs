using MailKit.Net.Smtp;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using MimeKit;

public class EmailService : IEmailService
{
    private readonly IConfiguration _config;

    public EmailService(IConfiguration config)
    {
        _config = config;
    }

    public async Task SendEmailAsync(string email, string subject, string message)
    {
        var emailSettings = _config.GetSection("MailSettings");
        var emailMessage = new MimeMessage();

        // От кого
        emailMessage.From.Add(
            new MailboxAddress(emailSettings["DisplayName"], "no-reply@myapp.com")
        );
        // Кому
        emailMessage.To.Add(new MailboxAddress("", email));
        // Тема
        emailMessage.Subject = subject;
        // Тело письма (HTML поддержка)
        emailMessage.Body = new TextPart(MimeKit.Text.TextFormat.Html) { Text = message };

        using (var client = new SmtpClient())
        {
            // Подключаемся к Mailtrap
            await client.ConnectAsync(
                emailSettings["Host"],
                int.Parse(emailSettings["Port"]),
                MailKit.Security.SecureSocketOptions.StartTls
            );

            // Авторизуемся
            await client.AuthenticateAsync(emailSettings["UserName"], emailSettings["Password"]);

            // Отправляем
            await client.SendAsync(emailMessage);

            // Отключаемся
            await client.DisconnectAsync(true);
        }
    }
}
