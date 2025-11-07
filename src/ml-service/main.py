from fastapi import FastAPI, HTTPException
from pydantic import BaseModel
from typing import Optional
import pika
import json
import logging
from datetime import datetime
import os
from sklearn.ensemble import IsolationForest
import numpy as np
import joblib

# Configure logging
logging.basicConfig(
    level=logging.INFO,
    format='%(asctime)s - %(name)s - %(levelname)s - %(message)s'
)
logger = logging.getLogger(__name__)

app = FastAPI(title="Fraud Detection ML Service", version="1.0.0")

# ML Model (Isolation Forest for anomaly detection)
model = None

class Transaction(BaseModel):
    id: Optional[str] = None
    userId: str
    merchant: str
    amount: float
    currency: str = "USD"
    timestamp: str
    transactionType: str = "Purchase"
    location: Optional[str] = None
    ipAddress: Optional[str] = None
    deviceId: Optional[str] = None

class FraudScoreResponse(BaseModel):
    transactionId: str
    fraudScore: float
    timestamp: str
    modelVersion: str = "1.0.0"

def initialize_model():
    """Initialize or load the fraud detection model"""
    global model
    try:
        # Try to load a saved model
        if os.path.exists("fraud_model.pkl"):
            model = joblib.load("fraud_model.pkl")
            logger.info("Loaded saved fraud detection model")
        else:
            # Initialize a new Isolation Forest model
            model = IsolationForest(
                contamination=0.1,  # Expect 10% anomalies
                random_state=42,
                n_estimators=100
            )
            # Train on dummy data (in production, use real historical data)
            dummy_data = np.random.rand(1000, 5)  # 5 features
            model.fit(dummy_data)
            joblib.dump(model, "fraud_model.pkl")
            logger.info("Initialized new fraud detection model")
    except Exception as e:
        logger.error(f"Error initializing model: {e}")
        model = None

def extract_features(transaction: Transaction) -> np.ndarray:
    """Extract features from transaction for ML model"""
    # Feature engineering
    amount = transaction.amount
    hour = datetime.fromisoformat(transaction.timestamp.replace('Z', '+00:00')).hour
    day_of_week = datetime.fromisoformat(transaction.timestamp.replace('Z', '+00:00')).weekday()
    
    # Normalize features (simple normalization)
    features = np.array([
        amount / 10000.0,  # Normalized amount
        hour / 24.0,  # Normalized hour
        day_of_week / 7.0,  # Normalized day
        1.0 if transaction.location else 0.0,  # Has location
        1.0 if transaction.ipAddress else 0.0  # Has IP
    ])
    
    return features.reshape(1, -1)

def calculate_fraud_score(transaction: Transaction) -> float:
    """Calculate fraud score using ML model"""
    if model is None:
        # Fallback: simple rule-based scoring
        score = 0.0
        if transaction.amount > 5000:
            score += 0.3
        if not transaction.location:
            score += 0.2
        if not transaction.ipAddress:
            score += 0.2
        return min(score, 1.0)
    
    try:
        features = extract_features(transaction)
        # Isolation Forest returns -1 for anomalies, 1 for normal
        prediction = model.predict(features)[0]
        anomaly_score = model.score_samples(features)[0]
        
        # Convert to fraud score (0-1 scale)
        # Lower anomaly_score means more anomalous (higher fraud risk)
        fraud_score = 1.0 / (1.0 + np.exp(-anomaly_score))  # Sigmoid transformation
        
        return float(fraud_score)
    except Exception as e:
        logger.error(f"Error calculating fraud score: {e}")
        return 0.5  # Default medium risk

@app.on_event("startup")
async def startup_event():
    """Initialize model on startup"""
    initialize_model()
    start_rabbitmq_consumer()

def start_rabbitmq_consumer():
    """Start RabbitMQ consumer in background"""
    import threading
    
    def consume_messages():
        try:
            connection = pika.BlockingConnection(
                pika.ConnectionParameters(
                    host=os.getenv("RABBITMQ_HOST", "localhost"),
                    port=int(os.getenv("RABBITMQ_PORT", "5672")),
                    credentials=pika.PlainCredentials(
                        os.getenv("RABBITMQ_USER", "guest"),
                        os.getenv("RABBITMQ_PASSWORD", "guest")
                    )
                )
            )
            channel = connection.channel()
            
            # Declare exchange
            channel.exchange_declare(
                exchange=os.getenv("RABBITMQ_EXCHANGE", "fraud_detection_exchange"),
                exchange_type="topic",
                durable=True
            )
            
            # Declare queue
            queue_name = os.getenv("RABBITMQ_QUEUE", "transaction_queue")
            channel.queue_declare(queue=queue_name, durable=True)
            
            # Bind queue
            channel.queue_bind(
                exchange=os.getenv("RABBITMQ_EXCHANGE", "fraud_detection_exchange"),
                queue=queue_name,
                routing_key="transaction.created"
            )
            
            # Declare fraud score queue
            fraud_score_queue = os.getenv("FRAUD_SCORE_QUEUE", "fraud_score_queue")
            channel.queue_declare(queue=fraud_score_queue, durable=True)
            
            def callback(ch, method, properties, body):
                try:
                    transaction_data = json.loads(body)
                    transaction = Transaction(**transaction_data)
                    
                    # Calculate fraud score
                    fraud_score = calculate_fraud_score(transaction)
                    
                    # Publish fraud score result
                    fraud_score_message = {
                        "transactionId": transaction.id or transaction_data.get("_id", ""),
                        "fraudScore": fraud_score,
                        "timestamp": datetime.utcnow().isoformat() + "Z",
                        "modelVersion": "1.0.0"
                    }
                    
                    channel.basic_publish(
                        exchange=os.getenv("RABBITMQ_EXCHANGE", "fraud_detection_exchange"),
                        routing_key="fraud.score.calculated",
                        body=json.dumps(fraud_score_message),
                        properties=pika.BasicProperties(delivery_mode=2)  # Make message persistent
                    )
                    
                    logger.info(f"Processed transaction {transaction.id}, fraud score: {fraud_score:.4f}")
                    ch.basic_ack(delivery_tag=method.delivery_tag)
                except Exception as e:
                    logger.error(f"Error processing message: {e}")
                    ch.basic_nack(delivery_tag=method.delivery_tag, requeue=True)
            
            channel.basic_consume(
                queue=queue_name,
                on_message_callback=callback
            )
            
            logger.info("RabbitMQ consumer started")
            channel.start_consuming()
        except Exception as e:
            logger.error(f"RabbitMQ consumer error: {e}")
    
    thread = threading.Thread(target=consume_messages, daemon=True)
    thread.start()

@app.get("/health")
async def health_check():
    """Health check endpoint"""
    return {
        "status": "healthy",
        "service": "ML Fraud Detection",
        "model_loaded": model is not None
    }

@app.post("/predict", response_model=FraudScoreResponse)
async def predict_fraud(transaction: Transaction):
    """Calculate fraud score for a transaction"""
    try:
        fraud_score = calculate_fraud_score(transaction)
        
        return FraudScoreResponse(
            transactionId=transaction.id or "unknown",
            fraudScore=fraud_score,
            timestamp=datetime.utcnow().isoformat() + "Z",
            modelVersion="1.0.0"
        )
    except Exception as e:
        logger.error(f"Error in predict endpoint: {e}")
        raise HTTPException(status_code=500, detail=str(e))

if __name__ == "__main__":
    import uvicorn
    uvicorn.run(app, host="0.0.0.0", port=8000)


