namespace FraudDecision.API.Configuration;

public class RabbitMqSettings
{
    public string HostName { get; set; } = "localhost";
    public int Port { get; set; } = 5672;
    public string UserName { get; set; } = "guest";
    public string Password { get; set; } = "guest";
    public string FraudScoreQueueName { get; set; } = "fraud_score_queue";
    public string NotificationQueueName { get; set; } = "notification_queue";
    public string ExchangeName { get; set; } = "fraud_detection_exchange";
}


