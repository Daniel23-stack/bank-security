# AI-Driven Financial Fraud Detection Platform

A production-ready, microservices-based financial fraud detection system built with .NET 9, Angular 17, Python FastAPI, MongoDB, and RabbitMQ.

## 🏗️ Architecture

The platform consists of multiple microservices working together to detect fraudulent transactions in real-time:

```
┌─────────────┐       ┌──────────────────┐       ┌─────────────┐
│   Angular   │ <───> │   .NET Web API   │ <───> │  MongoDB    │
│  Dashboard  │       │  (Transactions)  │       │ (Data Store)│
└─────────────┘       └────────┬─────────┘       └─────────────┘
                               │
                        Publish to Queue
                               │
                        ┌──────▼──────┐
                        │  RabbitMQ   │
                        └──────┬──────┘
                               │
                      Consume Transactions
                               │
                      ┌────────▼────────┐
                      │  Python ML      │
                      │  Microservice   │
                      └────────┬────────┘
                               │
                     Return Fraud Score
                               │
                     ┌─────────▼─────────┐
                     │ .NET Fraud Engine │
                     └───────────────────┘
```

## 🚀 Tech Stack

### Backend Services
- **.NET 9** - Core Web API with Minimal APIs
- **MongoDB** - Document database for transaction storage
- **RabbitMQ** - Message queue for asynchronous communication
- **Serilog** - Structured logging
- **Docker** - Containerization

### Frontend
- **Angular 17** - Modern web framework (to be implemented)

### AI/ML
- **Python FastAPI** - ML microservice (to be implemented)
- **scikit-learn / PyTorch** - Machine learning models (to be implemented)

## 📁 Project Structure

```
CIT/
├── src/
│   ├── Transactions.API/          # .NET Web API service (Transaction ingestion)
│   ├── FraudDecision.API/        # .NET Fraud Decision Service (Business rules)
│   ├── Notification.API/         # .NET Notification Service (Alerts)
│   └── ml-service/               # Python FastAPI ML microservice
│       ├── main.py                # FastAPI application
│       ├── requirements.txt      # Python dependencies
│       └── Dockerfile            # Container definition
├── docker-compose.yml             # Local development setup
└── README.md                      # This file
```

## 🛠️ Getting Started

### Prerequisites

- .NET 9 SDK
- MongoDB (local or Docker)
- RabbitMQ (local or Docker)
- Docker & Docker Compose (optional, for containerized services)

### Running the Complete Platform

#### Option 1: Docker Compose (Recommended)

1. **Start all services**
   ```bash
   docker-compose up -d
   ```

   This will start:
   - MongoDB (port 27017)
   - RabbitMQ (ports 5672, 15672 for management UI)
   - Transactions API (port 5256)
   - Fraud Decision API (port 5257)
   - Notification API (port 5258)
   - ML Service (port 8000)

2. **Access services**
   - Transactions API: `http://localhost:5256/swagger`
   - Fraud Decision API: `http://localhost:5257/swagger`
   - Notification API: `http://localhost:5258/swagger`
   - ML Service: `http://localhost:8000/docs`
   - RabbitMQ Management: `http://localhost:15672` (guest/guest)

#### Option 2: Run Services Individually

1. **Start MongoDB and RabbitMQ**
   ```bash
   docker-compose up -d mongodb rabbitmq
   ```

2. **Run each service**
   ```bash
   # Transactions API
   cd src/Transactions.API
   dotnet run

   # Fraud Decision API (new terminal)
   cd src/FraudDecision.API
   dotnet run

   # Notification API (new terminal)
   cd src/Notification.API
   dotnet run

   # ML Service (new terminal)
   cd src/ml-service
   pip install -r requirements.txt
   python main.py
   ```

## 📡 API Endpoints

### Transactions

- `POST /api/transactions` - Create a new transaction
  ```json
  {
    "userId": "user123",
    "merchant": "Amazon",
    "amount": 150.00,
    "currency": "USD",
    "transactionType": "Purchase",
    "location": "New York, NY",
    "ipAddress": "192.168.1.1",
    "deviceId": "device123"
  }
  ```

- `GET /api/transactions` - Get all transactions (paginated)
  - Query parameters: `page`, `pageSize`

- `GET /api/transactions/{id}` - Get transaction by ID

- `GET /api/transactions/user/{userId}` - Get transactions by user ID
  - Query parameters: `page`, `pageSize`

### Health Checks

- `GET /health` - Health check endpoint (checks MongoDB connectivity)

## 🔄 Complete Transaction Flow

1. **Transaction Creation**: Client sends transaction to Transactions API
2. **Database Storage**: Transaction saved to MongoDB with status "Pending"
3. **Message Publishing**: Transaction published to RabbitMQ (`transaction.created`)
4. **ML Processing**: Python ML microservice consumes message from queue
5. **Fraud Detection**: Isolation Forest model calculates fraud score (0-1)
6. **Score Publishing**: ML service publishes fraud score to RabbitMQ (`fraud.score.calculated`)
7. **Decision Making**: Fraud Decision Service consumes score and applies business rules:
   - Score ≥ 0.8: Blocked or Suspicious
   - Score ≥ 0.5: Under Review
   - Score < 0.5: Approved
8. **Status Update**: Transaction status updated in MongoDB
9. **Alert Creation**: Fraud alerts created for high-risk transactions
10. **Notification**: Notification Service sends email/SMS alerts

## 🧪 Testing

```bash
cd src/Transactions.API
dotnet test
```

## 🐳 Docker

Build and run the API container:

```bash
cd src/Transactions.API
docker build -t transactions-api .
docker run -p 8080:8080 transactions-api
```

## 📊 Monitoring & Logging

- **Logging**: Serilog with console and file sinks
- **Health Checks**: Built-in health check endpoints
- **Error Handling**: Global exception handling middleware

Logs are written to:
- Console (structured JSON)
- File: `logs/transactions-api-{date}.log`

## 🔐 Production Considerations

- [ ] Add authentication/authorization (JWT, OAuth2)
- [ ] Implement rate limiting
- [ ] Add request validation
- [ ] Configure CORS policies
- [ ] Set up SSL/TLS certificates
- [ ] Implement retry policies for RabbitMQ
- [ ] Add distributed tracing (OpenTelemetry)
- [ ] Set up monitoring dashboards (Prometheus/Grafana)

## 🚧 Roadmap

- [x] .NET Transactions API with Minimal APIs
- [x] MongoDB integration
- [x] RabbitMQ message publishing
- [x] Error handling and logging
- [x] Health checks
- [x] Python ML microservice (FastAPI + Isolation Forest)
- [x] Fraud Decision Service (.NET)
- [x] Notification Service (.NET)
- [x] Docker Compose configuration
- [ ] Angular Dashboard
- [ ] Unit and integration tests
- [ ] Kubernetes manifests
- [ ] CI/CD pipelines
- [ ] Monitoring setup

## 📝 License

This project is part of a portfolio demonstration.

## 👤 Author

Built as a demonstration of:
- Microservices architecture
- Event-driven design
- AI/ML integration
- Production-ready .NET development
- Modern web development practices

