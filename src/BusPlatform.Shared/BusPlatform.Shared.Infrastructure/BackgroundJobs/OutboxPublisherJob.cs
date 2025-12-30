using Quartz;
using Microsoft.Extensions.Logging;

namespace BusPlatform.Shared.Infrastructure.BackgroundJobs;

[DisallowConcurrentExecution]
public class OutboxPublisherJob : IJob
{
    private readonly IOutboxPublisher _publisher;
    private readonly ILogger<OutboxPublisherJob> _logger;

    public OutboxPublisherJob(IOutboxPublisher publisher, ILogger<OutboxPublisherJob> logger)
    {
        _publisher = publisher;
        _logger = logger;
    }

    public async Task Execute(IJobExecutionContext context)
    {
        _logger.LogInformation("Starting Outbox Publisher Job");
        await _publisher.PublishUnprocessedMessagesAsync(context.CancellationToken);
        _logger.LogInformation("Completed Outbox Publisher Job");
    }
}
