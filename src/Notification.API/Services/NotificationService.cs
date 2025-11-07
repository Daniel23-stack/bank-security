using Notification.API.Models;

namespace Notification.API.Services;

public class NotificationService : INotificationService
{
    private readonly ILogger<NotificationService> _logger;

    public NotificationService(ILogger<NotificationService> logger)
    {
        _logger = logger;
    }

    public async Task SendEmailNotificationAsync(NotificationMessage message)
    {
        // In production, this would integrate with an email service (SendGrid, AWS SES, etc.)
        _logger.LogInformation(
            "Sending email notification to user {UserId} for transaction {TransactionId}. " +
            "Subject: Fraud Alert - Transaction {TransactionId}",
            message.UserId, message.TransactionId, message.TransactionId);

        // Simulate email sending
        await Task.Delay(100);
        
        _logger.LogInformation("Email notification sent successfully for transaction {TransactionId}",
            message.TransactionId);
    }

    public async Task SendSmsNotificationAsync(NotificationMessage message)
    {
        // In production, this would integrate with an SMS service (Twilio, AWS SNS, etc.)
        _logger.LogInformation(
            "Sending SMS notification to user {UserId} for transaction {TransactionId}",
            message.UserId, message.TransactionId);

        // Simulate SMS sending
        await Task.Delay(100);
        
        _logger.LogInformation("SMS notification sent successfully for transaction {TransactionId}",
            message.TransactionId);
    }

    public async Task SendNotificationAsync(NotificationMessage message)
    {
        _logger.LogInformation("Processing notification for transaction {TransactionId}, type: {AlertType}",
            message.TransactionId, message.AlertType);

        // Send both email and SMS for high-priority alerts
        if (message.FraudScore >= 0.8)
        {
            await Task.WhenAll(
                SendEmailNotificationAsync(message),
                SendSmsNotificationAsync(message)
            );
        }
        else
        {
            await SendEmailNotificationAsync(message);
        }
    }
}


