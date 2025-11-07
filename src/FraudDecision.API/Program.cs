using Serilog;
using FraudDecision.API.Extensions;
using FraudDecision.API.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Configure Serilog
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .WriteTo.File("logs/fraud-decision-api-.log", rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Host.UseSerilog();

// Add services
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Fraud Decision API",
        Version = "v1",
        Description = "API for fraud decision processing and business rules engine"
    });
});

builder.Services.AddMongoDb(builder.Configuration);
builder.Services.AddRabbitMq(builder.Configuration);
builder.Services.AddFraudDecision(builder.Configuration);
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
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Fraud Decision API v1");
        c.RoutePrefix = "swagger";
    });
}

app.UseHttpsRedirection();

// Health checks
app.MapHealthChecks("/health");

// API endpoints
app.MapGet("/api/alerts", async (
    FraudDecision.API.Services.ITransactionService transactionService) =>
{
    // This would typically query the alerts collection
    return Results.Ok(new { message = "Alerts endpoint - to be implemented" });
})
.WithName("GetAlerts")
.WithOpenApi();

app.Run();
