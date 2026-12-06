using AddisEatsRestaurants.Api.Models.Notifications;

namespace AddisEatsRestaurants.Api.Services.NotificationServices;

public class EmailSender : IEmailSender
{
    private readonly string _outboxFolder;

    public EmailSender(IWebHostEnvironment environment)
    {
        _outboxFolder = Path.Combine(environment.ContentRootPath, "Outbox");

        Directory.CreateDirectory(_outboxFolder);
    }

    public async Task<string> SendAsync(EmailMessage message, CancellationToken cancellationToke)
    {
        var fileName = $"{DateTime.UtcNow:yyyyMMddHHmmssfff}-{Guid.NewGuid():N}.eml";
        var filePath = Path.Combine(_outboxFolder, fileName);

        const string boundery = "EMAIL_BOUNDARY";
        const string crlf = "\r\n";

        var plainTextBase64 = Convert.ToBase64String(
            System.Text.Encoding.UTF8.GetBytes(message.TextBody),
            Base64FormattingOptions.InsertLineBreaks);

        var htmlBase64 = Convert.ToBase64String(
            System.Text.Encoding.UTF8.GetBytes(message.TextBody),
            Base64FormattingOptions.InsertLineBreaks);

        var emailContent = string.Join(crlf,
            $"To: {message.To}",
            $"Subject:{message.Subject}",
            $"MIME-Version: 1.0",
            $"Content-Type: multipart/alternative: boundary=\"{boundery}\"",
            "",
            $"--{boundery}",
            "Content-Type: text/plain; charset=\"utf-8\"",
            "Content-Transfer-Encoding: base64",
            "",
            plainTextBase64,
            $"--{boundery}",
            "ContentType: text/html; charset=\"utf-8\"",
            "Content-Transfer-Encoding: base64",
            "",
            htmlBase64,
            $"--{boundery}--",
            ""
        );

        await File.WriteAllTextAsync(filePath, emailContent, new System.Text.UTF8Encoding(false));

        return fileName;
    }
}