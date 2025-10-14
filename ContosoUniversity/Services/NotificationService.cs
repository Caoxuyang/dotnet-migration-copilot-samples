using System;
using Azure.Messaging.ServiceBus;
using Azure.Identity;
using Microsoft.Extensions.Configuration;
using ContosoUniversity.Models;
using Newtonsoft.Json;
using System.Threading.Tasks;

namespace ContosoUniversity.Services
{
    public class NotificationService
    {
        private readonly string _queueName;
        private readonly ServiceBusClient _serviceBusClient;
        private readonly ServiceBusSender _sender;

        public NotificationService(IConfiguration configuration)
        {
            // Get Service Bus configuration from .NET Core configuration
            var fullyQualifiedNamespace = configuration["AzureServiceBus:FullyQualifiedNamespace"];
            _queueName = configuration["AzureServiceBus:QueueName"] ?? "contoso-university-notifications";
            
            if (string.IsNullOrEmpty(fullyQualifiedNamespace))
            {
                throw new InvalidOperationException("AzureServiceBus:FullyQualifiedNamespace configuration is required");
            }

            // Initialize Service Bus client with Managed Identity
            var credential = new DefaultAzureCredential();
            _serviceBusClient = new ServiceBusClient(fullyQualifiedNamespace, credential);
            _sender = _serviceBusClient.CreateSender(_queueName);
        }

        public async Task SendNotificationAsync(string entityType, string entityId, EntityOperation operation, string userName = null)
        {
            await SendNotificationAsync(entityType, entityId, null, operation, userName);
        }

        public async Task SendNotificationAsync(string entityType, string entityId, string entityDisplayName, EntityOperation operation, string userName = null)
        {
            try
            {
                var notification = new Notification
                {
                    EntityType = entityType,
                    EntityId = entityId,
                    Operation = operation.ToString(),
                    Message = GenerateMessage(entityType, entityId, entityDisplayName, operation),
                    CreatedAt = DateTime.Now,
                    CreatedBy = userName ?? "System",
                    IsRead = false
                };

                var jsonMessage = JsonConvert.SerializeObject(notification);
                var serviceBusMessage = new ServiceBusMessage(jsonMessage)
                {
                    Subject = $"{entityType} {operation}",
                    MessageId = Guid.NewGuid().ToString()
                };

                await _sender.SendMessageAsync(serviceBusMessage);
            }
            catch (Exception ex)
            {
                // Log error but don't break the main operation
                System.Diagnostics.Debug.WriteLine($"Failed to send notification: {ex.Message}");
            }
        }

        // Backward compatibility - synchronous wrappers for existing code
        public void SendNotification(string entityType, string entityId, EntityOperation operation, string userName = null)
        {
            SendNotificationAsync(entityType, entityId, operation, userName).GetAwaiter().GetResult();
        }

        public void SendNotification(string entityType, string entityId, string entityDisplayName, EntityOperation operation, string userName = null)
        {
            SendNotificationAsync(entityType, entityId, entityDisplayName, operation, userName).GetAwaiter().GetResult();
        }

        public async Task<Notification> ReceiveNotificationAsync()
        {
            try
            {
                var receiver = _serviceBusClient.CreateReceiver(_queueName);
                var receivedMessage = await receiver.ReceiveMessageAsync(TimeSpan.FromSeconds(1));
                
                if (receivedMessage != null)
                {
                    var jsonContent = receivedMessage.Body.ToString();
                    await receiver.CompleteMessageAsync(receivedMessage);
                    return JsonConvert.DeserializeObject<Notification>(jsonContent);
                }
                
                return null;
            }
            catch (ServiceBusException ex) when (ex.Reason == ServiceBusFailureReason.MessagingEntityNotFound)
            {
                // Queue doesn't exist yet
                return null;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Failed to receive notification: {ex.Message}");
                return null;
            }
        }

        // Backward compatibility - synchronous wrapper for existing code
        public Notification ReceiveNotification()
        {
            return ReceiveNotificationAsync().GetAwaiter().GetResult();
        }

        public void MarkAsRead(int notificationId)
        {
            // In a real implementation, you might want to store notifications in database as well
            // for persistence and tracking read status
        }

        private string GenerateMessage(string entityType, string entityId, string entityDisplayName, EntityOperation operation)
        {
            var displayText = !string.IsNullOrWhiteSpace(entityDisplayName) 
                ? $"{entityType} '{entityDisplayName}'" 
                : $"{entityType} (ID: {entityId})";

            switch (operation)
            {
                case EntityOperation.CREATE:
                    return $"New {displayText} has been created";
                case EntityOperation.UPDATE:
                    return $"{displayText} has been updated";
                case EntityOperation.DELETE:
                    return $"{displayText} has been deleted";
                default:
                    return $"{displayText} operation: {operation}";
            }
        }

        public void Dispose()
        {
            _sender?.DisposeAsync().GetAwaiter().GetResult();
            _serviceBusClient?.DisposeAsync().GetAwaiter().GetResult();
        }
    }
}
