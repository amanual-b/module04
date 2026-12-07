using AddisEatsRestaurants.Api.Models.Notifications;

namespace AddisEatsRestaurants.Api.Services.NotificationServices;

public class OrderConfirmationEmailService
{
    //private readonly IEmailSender _emailSender;
    private readonly EmailTemplateRenderer _renderer;
    private readonly IEmailQueue _queue;

    public OrderConfirmationEmailService(IEmailQueue queue, EmailTemplateRenderer renderer)
    {
        //_emailSender = emailSender;
        _renderer = renderer;
        _queue = queue;
    }

    public async Task<string> SendTestAsync(CancellationToken cancellationToken)
    {
        var customerName = "Almaz Bekele";

        decimal totalEtb = 538.50m;

        int orderId = 91;

        var placedOnUtc = DateTime.UtcNow;

        var timezone = TimeZoneInfo.FindSystemTimeZoneById("Africa/Addis_Ababa");

        var localTime = TimeZoneInfo.ConvertTimeFromUtc(placedOnUtc, timezone);

        var values = new Dictionary<string, string>
        {
            ["CustomerName"] = customerName,

            ["OrderReference"] = $"AE-{localTime:yyyy}-{orderId:D4}",

            ["TotalEtb"] = $"{totalEtb:N2} ETB",

            ["OrderTime"] = localTime.ToString("HH:mm, d MMM yyyy")
        };

        //var htmlBody = await _renderer.RenderHtmlAsync("order-confirmed.en", values, cancellationToken);

        //var textBody = await _renderer.RenderHtmlAsync("order-confirmed.en", values, cancellationToken);

        var htmlTask = _renderer.RenderHtmlAsync(
            "order-confirmed.en",
            values,
            cancellationToken);

        var textTask = _renderer.RenderTextAsync(
            "order-confirmed.en",
            values,
            cancellationToken);

        await Task.WhenAll(htmlTask, textTask);

        var htmlBody = await htmlTask;

        var textBody = await textTask;

        var message = new EmailMessage(
            "almaz@example.com", 
            "Your Addis Eats order is confirmed", 
            htmlBody, 
            textBody);

        //return await _emailSender.SendAsync(message, cancellationToken);
    
        var jobId = await _queue.EnqueueAsync(message, cancellationToken);

        return jobId;
    }
}