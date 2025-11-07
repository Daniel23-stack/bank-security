import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { TransactionService } from '../services/transaction.service';
import { Transaction, CreateTransactionRequest } from '../models/transaction.model';

@Component({
  selector: 'app-transactions',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <div class="container">
      <div style="display: flex; justify-content: space-between; align-items: center; margin-bottom: 20px;">
        <h2>Transactions</h2>
        <button class="btn btn-primary" (click)="showCreateForm = !showCreateForm">
          {{ showCreateForm ? 'Cancel' : 'Create Transaction' }}
        </button>
      </div>

      <div class="card" *ngIf="showCreateForm">
        <h3>Create New Transaction</h3>
        <form (ngSubmit)="createTransaction()">
          <div class="form-group">
            <label>User ID</label>
            <input [(ngModel)]="newTransaction.userId" name="userId" required>
          </div>
          <div class="form-group">
            <label>Merchant</label>
            <input [(ngModel)]="newTransaction.merchant" name="merchant" required>
          </div>
          <div class="form-group">
            <label>Amount</label>
            <input type="number" [(ngModel)]="newTransaction.amount" name="amount" step="0.01" required>
          </div>
          <div class="form-group">
            <label>Currency</label>
            <select [(ngModel)]="newTransaction.currency" name="currency">
              <option value="USD">USD</option>
              <option value="EUR">EUR</option>
              <option value="GBP">GBP</option>
            </select>
          </div>
          <div class="form-group">
            <label>Location (optional)</label>
            <input [(ngModel)]="newTransaction.location" name="location">
          </div>
          <div class="form-group">
            <label>IP Address (optional)</label>
            <input [(ngModel)]="newTransaction.ipAddress" name="ipAddress">
          </div>
          <button type="submit" class="btn btn-primary">Submit</button>
        </form>
      </div>

      <div class="card">
        <h3>Transaction List</h3>
        <table>
          <thead>
            <tr>
              <th>ID</th>
              <th>User</th>
              <th>Merchant</th>
              <th>Amount</th>
              <th>Status</th>
              <th>Fraud Score</th>
              <th>Time</th>
            </tr>
          </thead>
          <tbody>
            <tr *ngFor="let transaction of transactions">
              <td>{{ transaction.id.substring(0, 8) }}...</td>
              <td>{{ transaction.userId }}</td>
              <td>{{ transaction.merchant }}</td>
              <td>\${{ transaction.amount.toFixed(2) }}</td>
              <td>
                <span [class]="'badge badge-' + getStatusClass(transaction.status)">
                  {{ transaction.status }}
                </span>
              </td>
              <td>
                <span *ngIf="transaction.fraudScore !== null && transaction.fraudScore !== undefined">
                  {{ (transaction.fraudScore * 100).toFixed(1) }}%
                </span>
                <span *ngIf="transaction.fraudScore === null || transaction.fraudScore === undefined">-</span>
              </td>
              <td>{{ formatDate(transaction.timestamp) }}</td>
            </tr>
          </tbody>
        </table>
      </div>
    </div>
  `
})
export class TransactionsComponent implements OnInit {
  transactions: Transaction[] = [];
  showCreateForm = false;
  newTransaction: CreateTransactionRequest = {
    userId: '',
    merchant: '',
    amount: 0,
    currency: 'USD',
    transactionType: 'Purchase'
  };

  constructor(private transactionService: TransactionService) {}

  ngOnInit() {
    this.loadTransactions();
  }

  loadTransactions() {
    this.transactionService.getTransactions(1, 100).subscribe({
      next: (data) => {
        this.transactions = data;
      },
      error: (error) => {
        console.error('Error loading transactions:', error);
        alert('Error loading transactions. Make sure the API is running.');
      }
    });
  }

  createTransaction() {
    this.transactionService.createTransaction(this.newTransaction).subscribe({
      next: () => {
        alert('Transaction created successfully!');
        this.showCreateForm = false;
        this.newTransaction = {
          userId: '',
          merchant: '',
          amount: 0,
          currency: 'USD',
          transactionType: 'Purchase'
        };
        this.loadTransactions();
      },
      error: (error) => {
        console.error('Error creating transaction:', error);
        alert('Error creating transaction. Make sure MongoDB and RabbitMQ are running.');
      }
    });
  }

  getStatusClass(status: string): string {
    switch (status.toLowerCase()) {
      case 'approved': return 'success';
      case 'blocked':
      case 'suspicious': return 'danger';
      case 'pending':
      case 'underreview': return 'warning';
      default: return 'info';
    }
  }

  formatDate(dateString: string): string {
    const date = new Date(dateString);
    return date.toLocaleString();
  }
}

