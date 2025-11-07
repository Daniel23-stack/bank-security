using System.Text;
using System.Text.Json;
using FraudDecision.API.Configuration;
using FraudDecision.API.Models;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace FraudDecision.API.Services;

public class RabbitMqConsumer : IHostedService
{
    private readonly RabbitMqSettings _settings;
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<RabbitMqConsumer> _logger;
    private IConnection? _connection;
    private IModel? _channel;

    public RabbitMqConsumer(
        IOptions<RabbitMqSettings> settings,
        IServiceProvider serviceProvider,
        ILogger<RabbitMqConsumer> logger)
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

            // Declare exchange
            _channel.ExchangeDeclare(
                exchange: _settings.ExchangeName,
                type: ExchangeType.Topic,
                durable: true,
                autoDelete: false);

            // Declare queue for fraud scores
            _channel.QueueDeclare(
                queue: _settings.FraudScoreQueueName,
                durable: true,
                exclusive: false,
                autoDelete: false);

            // Bind queue to exchange
            _channel.QueueBind(
                queue: _settings.FraudScoreQueueName,
                exchange: _settings.ExchangeName,
                routingKey: "fraud.score.calculated");

            var consumer = new EventingBasicConsumer(_channel);
            consumer.Received += async (model, ea) =>
            {
                var body = ea.Body.ToArray();
                var message = Encoding.UTF8.GetString(body);
                
                try
                {
                    var fraudScoreMessage = JsonSerializer.Deserialize<FraudScoreMessage>(message);
                    if (fraudScoreMessage != null)
                    {
                        await ProcessFraudScoreAsync(fraudScoreMessage);
                        _channel.BasicAck(ea.DeliveryTag, false);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error processing fraud score message");
                    _channel.BasicNack(ea.DeliveryTag, false, true);
                }
            };

            _channel.BasicConsume(
                queue: _settings.FraudScoreQueueName,
                autoAck: false,
                consumer: consumer);

            _logger.LogInformation("RabbitMQ consumer started, listening on queue: {QueueName}",
                _settings.FraudScoreQueueName);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to start RabbitMQ consumer");
            throw;
        }

        return Task.CompletedTask;
    }

    private async Task ProcessFraudScoreAsync(FraudScoreMessage message)
    {
        using var scope = _serviceProvider.CreateScope();
        var transactionService = scope.ServiceProvider.GetRequiredService<ITransactionService>();
        var decisionEngine = scope.ServiceProvider.GetRequiredService<IFraudDecisionEngine>();

        var transaction = await transactionService.GetTransactionAsync(message.TransactionId);
        if (transaction == null)
        {
            _logger.LogWarning("Transaction {TransactionId} not found", message.TransactionId);
            return;
        }

        var status = await decisionEngine.EvaluateTransactionAsync(transaction, message.FraudScore);
        await transactionService.UpdateTransactionStatusAsync(message.TransactionId, status, message.FraudScore);

        if (status == "Blocked" || status == "Suspicious")
        {
            var reason = $"Fraud score {message.FraudScore} exceeds threshold";
            await transactionService.CreateFraudAlertAsync(transaction, message.FraudScore, reason);
        }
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


