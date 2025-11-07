using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using Transactions.API.Configuration;
using Transactions.API.Models;

namespace Transactions.API.Services;

public class RabbitMqMessagePublisher : IMessagePublisher, IDisposable
{
    private readonly RabbitMqSettings _settings;
    private readonly ILogger<RabbitMqMessagePublisher> _logger;
    private IConnection? _connection;
    private IModel? _channel;

    public RabbitMqMessagePublisher(IOptions<RabbitMqSettings> settings, ILogger<RabbitMqMessagePublisher> logger)
    {
        _settings = settings.Value;
        _logger = logger;
        InitializeConnection();
    }

    private void InitializeConnection()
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

            // Declare queue
            _channel.QueueDeclare(
                queue: _settings.TransactionQueueName,
                durable: true,
                exclusive: false,
                autoDelete: false);

            // Bind queue to exchange
            _channel.QueueBind(
                queue: _settings.TransactionQueueName,
                exchange: _settings.ExchangeName,
                routingKey: "transaction.created");

            _logger.LogInformation("RabbitMQ connection initialized successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to initialize RabbitMQ connection");
            throw;
        }
    }

    public async Task PublishTransactionAsync(Transaction transaction)
    {
        if (_channel == null || _channel.IsClosed)
        {
            _logger.LogWarning("RabbitMQ channel is not available, reinitializing...");
            InitializeConnection();
        }

        try
        {
            var message = JsonSerializer.Serialize(transaction);
            var body = Encoding.UTF8.GetBytes(message);

            var properties = _channel!.CreateBasicProperties();
            properties.Persistent = true;
            properties.MessageId = transaction.Id ?? Guid.NewGuid().ToString();
            properties.Timestamp = new AmqpTimestamp(DateTimeOffset.UtcNow.ToUnixTimeSeconds());

            _channel.BasicPublish(
                exchange: _settings.ExchangeName,
                routingKey: "transaction.created",
                basicProperties: properties,
                body: body);

            _logger.LogInformation("Transaction {TransactionId} published to RabbitMQ", transaction.Id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to publish transaction {TransactionId} to RabbitMQ", transaction.Id);
            throw;
        }

        await Task.CompletedTask;
    }

    public void Dispose()
    {
        _channel?.Close();
        _channel?.Dispose();
        _connection?.Close();
        _connection?.Dispose();
    }
}

