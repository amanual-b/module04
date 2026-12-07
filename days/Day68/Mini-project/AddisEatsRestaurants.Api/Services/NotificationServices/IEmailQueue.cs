using AddisEatsRestaurants.Api.Models.Notifications;

namespace AddisEatsRestaurants.Api.Services.NotificationServices;

public interface IEmailQueue
{
    Task<string> EnqueueAsync(EmailMessage message, CancellationToken cancellationToken);

    IAsyncEnumerable<QueuedEmail> ReadAllAsync(CancellationToken cancellationToken);
}