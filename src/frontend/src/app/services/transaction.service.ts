import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Transaction, CreateTransactionRequest } from '../models/transaction.model';

@Injectable({
  providedIn: 'root'
})
export class TransactionService {
  private apiUrl = 'http://localhost:5256/api/transactions';

  constructor(private http: HttpClient) {}

  getTransactions(page: number = 1, pageSize: number = 50): Observable<Transaction[]> {
    return this.http.get<Transaction[]>(`${this.apiUrl}?page=${page}&pageSize=${pageSize}`);
  }

  getTransactionById(id: string): Observable<Transaction> {
    return this.http.get<Transaction>(`${this.apiUrl}/${id}`);
  }

  getTransactionsByUserId(userId: string, page: number = 1, pageSize: number = 50): Observable<Transaction[]> {
    return this.http.get<Transaction[]>(`${this.apiUrl}/user/${userId}?page=${page}&pageSize=${pageSize}`);
  }

  createTransaction(request: CreateTransactionRequest): Observable<Transaction> {
    return this.http.post<Transaction>(this.apiUrl, request);
  }
}

