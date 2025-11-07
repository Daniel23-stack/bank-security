# System Architecture

## Overview

The AI-Driven Financial Fraud Detection Platform is a microservices-based system that processes transactions in real-time, applies machine learning for fraud detection, and triggers alerts for suspicious activity.

## Services

### 1. Transactions API (.NET 9)
- **Purpose**: Transaction ingestion and storage
- **Port**: 5256
- **Responsibilities**:
  - Accept transaction requests via REST API
  - Store transactions in MongoDB
  - Publish transactions to RabbitMQ for processing
  - Provide transaction query endpoints

### 2. ML Service (Python FastAPI)
- **Purpose**: Fraud detection using machine learning
- **Port**: 8000
- **Responsibilities**:
  - Consume transactions from RabbitMQ
  - Calculate fraud scores using Isolation Forest model
  - Publish fraud scores back to RabbitMQ
  - Provide REST endpoint for direct fraud prediction

### 3. Fraud Decision API (.NET 9)
- **Purpose**: Business rules engine and decision making
- **Port**: 5257
- **Responsibilities**:
  - Consume fraud scores from RabbitMQ
  - Apply business rules (thresholds, amount limits)
  - Update transaction status in MongoDB
  - Create fraud alerts for suspicious transactions
  - Trigger notifications for blocked transactions

### 4. Notification API (.NET 9)
- **Purpose**: Alert and notification delivery
- **Port**: 5258
- **Responsibilities**:
  - Consume notification messages from RabbitMQ
  - Send email notifications
  - Send SMS notifications
  - Handle notification delivery failures

## Data Flow

```
┌─────────────┐
│   Client    │
└──────┬──────┘
       │ POST /api/transactions
       ▼
┌──────────────────┐
│ Transactions API │
└──────┬───────────┬┘
       │          │
       │ Store    │ Publish
       ▼          ▼
┌──────────┐  ┌──────────┐
│ MongoDB  │  │ RabbitMQ │
└──────────┘  └────┬─────┘
                   │ Consume
                   ▼
            ┌─────────────┐
            │ ML Service  │
            └──────┬──────┘
                   │ Calculate Score
                   │ Publish
                   ▼
            ┌──────────┐
            │ RabbitMQ │
            └────┬─────┘
                 │ Consume
                 ▼
      ┌──────────────────────┐
      │ Fraud Decision API   │
      └──────┬───────────────┬┘
             │                │
             │ Update Status  │ Create Alert
             ▼                ▼
      ┌──────────┐      ┌──────────┐
      │ MongoDB  │      │ RabbitMQ │
      └──────────┘      └────┬─────┘
                             │ Consume
                             ▼
                    ┌─────────────────┐
                    │ Notification API │
                    └──────────────────┘
```

## Message Queue Topics

- `transaction.created` - New transaction published by Transactions API
- `fraud.score.calculated` - Fraud score published by ML Service
- `fraud.alert.created` - Alert created by Fraud Decision API

## Database Collections

- **Transactions**: Transaction records with status and fraud scores
- **FraudAlerts**: Alerts generated for suspicious transactions

## Technology Stack

- **Backend**: .NET 9 Minimal APIs
- **ML Service**: Python 3.11, FastAPI, scikit-learn
- **Database**: MongoDB 7.0
- **Message Queue**: RabbitMQ 3
- **Containerization**: Docker, Docker Compose


