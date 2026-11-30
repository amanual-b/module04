using AddisEatsRestaurants.Api.Models.Notifications;

namespace AddisEatsRestaurants.Api.Services.NotificationServices;

public interface IEmailSender
{
    Task<string> SendAsync(EmailMessage message, CancellationToken cancellationToke);
}