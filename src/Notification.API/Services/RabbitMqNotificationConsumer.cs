using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Options;
using Notification.API.Configuration;
using Notification.API.Models;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace Notification.API.Services;

public class RabbitMqNotificationConsumer : IHostedService
{
    private readonly RabbitMqSettings _settings;
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<RabbitMqNotificationConsumer> _logger;
    private IConnection? _connection;
    private IModel? _channel;

    public RabbitMqNotificationConsumer(
        IOptions<RabbitMqSettings> settings,
        IServiceProvider serviceProvider,
        ILogger<RabbitMqNotificationConsumer> logger)
    {
        _settings = settings.Value;
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    public Task StartAsync(CancellationToken cancellationToken)
    {
        try
        {
            var factory = new ConnectionFactory
            {
                HostName = _settings.HostName,
                Port = _settings.Port,
                UserName = _settings.UserName,
                Password = _settings.Password
            };

            _connection = factory.CreateConnection();
            _channel = _connection.CreateModel();

            _channel.ExchangeDeclare(
                exchange: _settings.ExchangeName,
                type: ExchangeType.Topic,
                durable: true,
                autoDelete: false);

            _channel.QueueDeclare(
                queue: _settings.NotificationQueueName,
                durable: true,
                exclusive: false,
                autoDelete: false);

            _channel.QueueBind(
                queue: _settings.NotificationQueueName,
                exchange: _settings.ExchangeName,
                routingKey: "fraud.alert.created");

            var consumer = new EventingBasicConsumer(_channel);
            consumer.Received += async (model, ea) =>
            {
                var body = ea.Body.ToArray();
                var message = Encoding.UTF8.GetString(body);

                try
                {
                    var notificationMessage = JsonSerializer.Deserialize<NotificationMessage>(message);
                    if (notificationMessage != null)
                    {
                        using var scope = _serviceProvider.CreateScope();
                        var notificationService = scope.ServiceProvider.GetRequiredService<INotificationService>();
                        await notificationService.SendNotificationAsync(notificationMessage);
                        _channel.BasicAck(ea.DeliveryTag, false);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error processing notification message");
                    _channel.BasicNack(ea.DeliveryTag, false, true);
                }
            };

            _channel.BasicConsume(
                queue: _settings.NotificationQueueName,
                autoAck: false,
                consumer: consumer);

            _logger.LogInformation("Notification consumer started, listening on queue: {QueueName}",
                _settings.NotificationQueueName);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to start notification consumer");
            throw;
        }

        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        _channel?.Close();
        _channel?.Dispose();
        _connection?.Close();
        _connection?.Dispose();
        return Task.CompletedTask;
    }
}


