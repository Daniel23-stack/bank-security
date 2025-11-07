export interface Transaction {
  id: string;
  userId: string;
  merchant: string;
  amount: number;
  currency: string;
  timestamp: string;
  transactionType: string;
  status: string;
  fraudScore?: number;
  location?: string;
  ipAddress?: string;
  deviceId?: string;
}

export interface CreateTransactionRequest {
  userId: string;
  merchant: string;
  amount: number;
  currency?: string;
  transactionType?: string;
  location?: string;
  ipAddress?: string;
  deviceId?: string;
}

