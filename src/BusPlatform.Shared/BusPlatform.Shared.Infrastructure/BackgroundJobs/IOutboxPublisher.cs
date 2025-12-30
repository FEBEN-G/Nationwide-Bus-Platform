using BusPlatform.Shared.Infrastructure.Messaging;
using BusPlatform.Shared.Infrastructure.Outbox;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace BusPlatform.Shared.Infrastructure.BackgroundJobs;

public interface IOutboxPublisher
{
    Task PublishUnprocessedMessagesAsync(CancellationToken cancellationToken);
}

public class OutboxPublisher : IOutboxPublisher
{
    private readonly IOutboxRepository _outboxRepository;
    private readonly IMessageBus _messageBus;
    private readonly ILogger<OutboxPublisher> _logger;

    public OutboxPublisher(IOutboxRepository outboxRepository, IMessageBus messageBus, ILogger<OutboxPublisher> logger)
    {
        _outboxRepository = outboxRepository;
        _messageBus = messageBus;
        _logger = logger;
    }

    public async Task PublishUnprocessedMessagesAsync(CancellationToken cancellationToken)
    {
        var messages = await _outboxRepository.GetUnprocessedMessagesAsync();

        if (!messages.Any()) return;

        _logger.LogInformation("Found {Count} unprocessed outbox messages", messages.Count());

        foreach (var message in messages)
        {
            try
            {
                // Deserialize content based on Type (dynamic/generic handling might be improved)
                // For now, we rely on the MessageBus to handle JSON or implement a simple wrapper
                // Here we assume the message content IS the payload ready to be sent
                
                // Note: The MessageBus.PublishAsync<T> expects a type. 
                // Since we store JSON, we could deserialize to a base type or send as raw bytes if the bus supported it.
                // However, our RabbitMQ implementation uses generics.
                // We'll use a dynamic approach or a specific wrapper for now.
                
                // Correct approach: The OutboxMessage.Type holds the Class Name.
                // We need to resolve the Type to deserialize.
                // This requires Type resolution which might be complex in a modular monolith without shared access to all types in Shared Kernel.
                // BUT, Integration Events are in Shared Kernel or Modules depending on implementation.
                // If we assume IntegrationEvent base record is available, we might try to resolve it.
                
                // SIMPLIFICATION: We will deserialize to 'object' or dictionary and send it, 
                // BUT RabbitMQ bus uses typeof(T).Name for routing key.
                // We can use the 'Type' property from OutboxMessage as the routing key manually if we modify MessageBus,
                // OR we can use Reflection.
                
                // Let's use Reflection for now as it's robust enough for this phase.
                // We assume the Type string is fully qualified or we can find it.
                // Actually, let's just create a generic wrapper if Type resolution fails, 
                // or assume Type is the simple name if we scan assemblies.
                
                // A better approach for the bus is to accept (string eventName, object data) but our interface is generic.
                // Let's stick to the generated content.
                
                // NOTE: For this implementation, we will pass the raw content as a special message type if possible,
                // OR we use the simplest approach: Reflection to Invoke PublishAsync.
                
                var eventType = Type.GetType(message.Type); 
                if (eventType == null)
                {
                    // Fallback: try to find type in loaded assemblies
                    eventType = AppDomain.CurrentDomain.GetAssemblies()
                        .SelectMany(a => a.GetTypes())
                        .FirstOrDefault(t => t.FullName == message.Type || t.Name == message.Type);
                }

                if (eventType != null)
                {
                    var eventData = JsonSerializer.Deserialize(message.Content, eventType);
                    if (eventData != null)
                    {
                        var method = _messageBus.GetType().GetMethod("PublishAsync")?.MakeGenericMethod(eventType);
                        if (method != null)
                        {
                            await (Task)method.Invoke(_messageBus, new object[] { eventData, cancellationToken })!;
                            message.MarkAsProcessed();
                        }
                    }
                }
                else 
                {
                     message.MarkAsFailed($"Type {message.Type} not found");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to publish message {Id}", message.Id);
                message.MarkAsFailed(ex.Message);
            }
        }

        await _outboxRepository.SaveChangesAsync();
    }
}
