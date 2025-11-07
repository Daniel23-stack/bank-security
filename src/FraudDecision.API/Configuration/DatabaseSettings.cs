namespace FraudDecision.API.Configuration;

public class DatabaseSettings
{
    public string ConnectionString { get; set; } = "mongodb://localhost:27017";
    public string DatabaseName { get; set; } = "FraudDetection";
    public string TransactionsCollectionName { get; set; } = "Transactions";
    public string AlertsCollectionName { get; set; } = "FraudAlerts";
}


