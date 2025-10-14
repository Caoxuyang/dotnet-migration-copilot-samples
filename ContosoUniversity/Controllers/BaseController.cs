using System;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using ContosoUniversity.Services;
using ContosoUniversity.Models;
using ContosoUniversity.Data;
using System.Security.Claims;

namespace ContosoUniversity.Controllers
{
    [Authorize]
    public abstract class BaseController : Controller
    {
        protected readonly SchoolContext db;
        protected readonly NotificationService notificationService;

        public BaseController(SchoolContext context, NotificationService notification)
        {
            db = context ?? throw new ArgumentNullException(nameof(context));
            notificationService = notification ?? throw new ArgumentNullException(nameof(notification));
        }

        protected string GetCurrentUserName()
        {
            // Get user name from Microsoft Entra ID claims
            return User?.Identity?.Name ?? User?.FindFirst(ClaimTypes.Name)?.Value ?? "System";
        }

        protected string GetCurrentUserId()
        {
            // Get user ID from Microsoft Entra ID claims
            return User?.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? 
                   User?.FindFirst("http://schemas.microsoft.com/identity/claims/objectidentifier")?.Value ??
                   "unknown";
        }

        protected void SendEntityNotification(string entityType, string entityId, EntityOperation operation)
        {
            SendEntityNotification(entityType, entityId, null, operation);
        }

        protected void SendEntityNotification(string entityType, string entityId, string entityDisplayName, EntityOperation operation)
        {
            try
            {
                var userName = GetCurrentUserName();
                notificationService.SendNotification(entityType, entityId, entityDisplayName, operation, userName);
            }
            catch (Exception ex)
            {
                // Log the error but don't break the main operation
                System.Diagnostics.Debug.WriteLine($"Failed to send notification: {ex.Message}");
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                // Context and NotificationService are managed by DI container, don't dispose manually
            }
            base.Dispose(disposing);
        }
    }
}
