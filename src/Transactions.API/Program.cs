using Serilog;
using Transactions.API.Extensions;
using Transactions.API.Middleware;
using Transactions.API.Models;
using Transactions.API.Repositories;
using Transactions.API.Services;

var builder = WebApplication.CreateBuilder(args);

// Configure Serilog
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .WriteTo.File("logs/transactions-api-.log", rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Host.UseSerilog();

// Add services
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Transactions API",
        Version = "v1",
        Description = "API for managing financial transactions and fraud detection",
        Contact = new Microsoft.OpenApi.Models.OpenApiContact
        {
            Name = "Fraud Detection Platform",
            Email = "support@frauddetection.com"
        }
    });
});

builder.Services.AddMongoDb(builder.Configuration);
builder.Services.AddRabbitMq(builder.Configuration);
builder.Services.AddHealthChecks(builder.Configuration);

var app = builder.Build();

// Configure the HTTP request pipeline
app.UseSerilogRequestLogging();
app.UseMiddleware<GlobalExceptionHandlerMiddleware>();

// Configure Swagger/OpenAPI
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Transactions API v1");
        c.RoutePrefix = "swagger"; // Swagger UI available at /swagger
    });
}

app.UseHttpsRedirection();

// Health checks
app.MapHealthChecks("/health");

// Transaction endpoints
app.MapPost("/api/transactions", async (
    CreateTransactionRequest request,
    ITransactionRepository repository,
    IMessagePublisher messagePublisher,
    ILogger<Program> logger) =>
{
    logger.LogInformation("Creating transaction for user {UserId}", request.UserId);

    var transaction = new Transaction
    {
        UserId = request.UserId,
        Merchant = request.Merchant,
        Amount = request.Amount,
        Currency = request.Currency,
        TransactionType = request.TransactionType,
        Location = request.Location,
        IpAddress = request.IpAddress,
        DeviceId = request.DeviceId,
        Timestamp = DateTime.UtcNow,
        Status = "Pending"
    };

    try
    {
        // Save to database
        var createdTransaction = await repository.CreateAsync(transaction);

        // Publish to RabbitMQ for fraud detection
        await messagePublisher.PublishTransactionAsync(createdTransaction);

        logger.LogInformation("Transaction {TransactionId} created and published", createdTransaction.Id);

        var response = new TransactionResponse(
            createdTransaction.Id!,
            createdTransaction.UserId,
            createdTransaction.Merchant,
            createdTransaction.Amount,
            createdTransaction.Currency,
            createdTransaction.Timestamp,
            createdTransaction.TransactionType,
            createdTransaction.Status,
            createdTransaction.FraudScore,
            createdTransaction.Location,
            createdTransaction.IpAddress,
            createdTransaction.DeviceId
        );

        return Results.Created($"/api/transactions/{createdTransaction.Id}", response);
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Error creating transaction");
        return Results.Problem("Failed to create transaction", statusCode: 500);
    }
})
.WithName("CreateTransaction")
.WithOpenApi()
.Produces<TransactionResponse>(StatusCodes.Status201Created)
.Produces(StatusCodes.Status500InternalServerError);

app.MapGet("/api/transactions", async (
    ITransactionRepository repository,
    int page = 1,
    int pageSize = 50) =>
{
    var transactions = await repository.GetAllAsync(page, pageSize);
    var response = transactions.Select(t => new TransactionResponse(
        t.Id!,
        t.UserId,
        t.Merchant,
        t.Amount,
        t.Currency,
        t.Timestamp,
        t.TransactionType,
        t.Status,
        t.FraudScore,
        t.Location,
        t.IpAddress,
        t.DeviceId
    ));

    return Results.Ok(response);
})
.WithName("GetAllTransactions")
.WithOpenApi()
.Produces<IEnumerable<TransactionResponse>>(StatusCodes.Status200OK);

app.MapGet("/api/transactions/{id}", async (
    string id,
    ITransactionRepository repository) =>
{
    var transaction = await repository.GetByIdAsync(id);
    
    if (transaction == null)
    {
        return Results.NotFound();
    }

    var response = new TransactionResponse(
        transaction.Id!,
        transaction.UserId,
        transaction.Merchant,
        transaction.Amount,
        transaction.Currency,
        transaction.Timestamp,
        transaction.TransactionType,
        transaction.Status,
        transaction.FraudScore,
        transaction.Location,
        transaction.IpAddress,
        transaction.DeviceId
    );

    return Results.Ok(response);
})
.WithName("GetTransactionById")
.WithOpenApi()
.Produces<TransactionResponse>(StatusCodes.Status200OK)
.Produces(StatusCodes.Status404NotFound);

app.MapGet("/api/transactions/user/{userId}", async (
    string userId,
    ITransactionRepository repository,
    int page = 1,
    int pageSize = 50) =>
{
    var transactions = await repository.GetByUserIdAsync(userId, page, pageSize);
    var response = transactions.Select(t => new TransactionResponse(
        t.Id!,
        t.UserId,
        t.Merchant,
        t.Amount,
        t.Currency,
        t.Timestamp,
        t.TransactionType,
        t.Status,
        t.FraudScore,
        t.Location,
        t.IpAddress,
        t.DeviceId
    ));

    return Results.Ok(response);
})
.WithName("GetTransactionsByUserId")
.WithOpenApi()
.Produces<IEnumerable<TransactionResponse>>(StatusCodes.Status200OK);

app.Run();
