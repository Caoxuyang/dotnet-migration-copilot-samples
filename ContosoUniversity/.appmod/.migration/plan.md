# Migration Plan: MSMQ to Azure Service Bus

## Project Context
- **Project**: ContosoUniversity
- **Framework**: .NET Framework 4.8 (ASP.NET MVC Web Application)  
- **Current Messaging**: MSMQ (System.Messaging)
- **Target**: Azure Service Bus with Managed Identity
- **Migration Branch**: appmod/dotnet-migration-msmq-to-servicebus-20251014121032
- **Timestamp**: 20251014121032

## Current MSMQ Implementation Analysis

### Files Using MSMQ:
1. `Services/NotificationService.cs` - Main MSMQ implementation
2. `ContosoUniversity.csproj` - Contains System.Messaging reference
3. `Models/Notification.cs` - Contains Notification model and EntityOperation enum

### MSMQ Usage Pattern:
- **Queue Path**: Configured via `NotificationQueuePath` app setting, defaults to `.\Private$\ContosoUniversityNotifications`
- **Message Format**: JSON serialized Notification objects using XmlMessageFormatter
- **Operations**: SendNotification (CREATE/UPDATE/DELETE operations), ReceiveNotification
- **Integration Points**: Used by BaseController and inherited by all entity controllers (Courses, Departments, Instructors, Students)

### Required Dependencies:
- **Azure.Messaging.ServiceBus**: Version 7.19.0
- **Azure.Identity**: Version 1.14.0

## Migration Topology Design

### Service Bus Architecture:
- **Namespace**: Will be configured via appsettings (`AzureServiceBus:FullyQualifiedNamespace`)
- **Queue Name**: `contoso-university-notifications` (replacing MSMQ queue)
- **Authentication**: Azure Managed Identity (DefaultAzureCredential)
- **Message Format**: JSON (maintain compatibility with existing Notification model)

## Migration Tasks

### Phase 1: Add Azure Service Bus Dependencies
1. Remove System.Messaging reference from ContosoUniversity.csproj
2. Add Azure Service Bus NuGet packages (Azure.Messaging.ServiceBus, Azure.Identity)
3. Update packages.config if needed

### Phase 2: Update Configuration
1. Add Azure Service Bus configuration section to Web.config
2. Remove or update MSMQ-related configuration

### Phase 3: Migrate NotificationService
1. Replace System.Messaging imports with Azure.Messaging.ServiceBus
2. Replace MessageQueue with ServiceBusClient and ServiceBusSender
3. Update constructor to use DefaultAzureCredential for authentication
4. Migrate SendNotification method to use ServiceBusMessage
5. Migrate ReceiveNotification method to use ServiceBusReceiver
6. Maintain same public API contract for backward compatibility

### Phase 4: Verification
1. Ensure all MSMQ references are removed
2. Verify project compiles successfully
3. Check that all notification calls in controllers still work
4. Run CVE vulnerability check on new packages

## Backward Compatibility Notes
- Maintain same public method signatures in NotificationService
- Keep Notification model unchanged
- Preserve EntityOperation enum
- Ensure controllers don't need modification