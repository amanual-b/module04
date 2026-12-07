using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace AddisEatsRestaurants.Api.Services.NotificationServices;

public class EmailBackgroundWorker : BackgroundService
{
    private readonly IEmailQueue _queue;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<EmailBackgroundWorker> _logger;
    
    public EmailBackgroundWorker(IEmailQueue queue, IServiceScopeFactory scopeFactory, ILogger<EmailBackgroundWorker> loggar)
    {
        _queue = queue;
        _scopeFactory = scopeFactory;
        _logger = loggar;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach(var job in _queue.ReadAllAsync(stoppingToken))
        {
            try
            {
                _logger.LogInformation(
                    "Email job {IobId} received at {Time}. Waiting 1 minute...",
                    job.Id,
                    DateTime.Now);

                await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);

                _logger.LogInformation(
                    "Processing email job {JobId} at {Time}",
                    job.Id,
                    DateTime.Now);

                using var scope = _scopeFactory.CreateScope();

                var emailSender = scope.ServiceProvider.GetRequiredService<IEmailSender>();

                var fileName = await emailSender.SendAsync(
                    job.Message,
                    stoppingToken);

                _logger.LogInformation(
                    "Email job {IobId} Completed File {FileName}",
                    job.Id,
                    fileName);

            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch(Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Email job {jobId} failed",
                    job.Id);
            }
        }
    }
}