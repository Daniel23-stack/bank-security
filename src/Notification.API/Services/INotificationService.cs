using Notification.API.Models;

namespace Notification.API.Services;

public interface INotificationService
{
    Task SendEmailNotificationAsync(NotificationMessage message);
    Task SendSmsNotificationAsync(NotificationMessage message);
    Task SendNotificationAsync(NotificationMessage message);
}


