import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { TransactionService } from '../services/transaction.service';
import { Transaction } from '../models/transaction.model';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="container">
      <h2>Dashboard</h2>
      
      <div class="stats-grid">
        <div class="stat-card">
          <h3>Total Transactions</h3>
          <p class="stat-value">{{ totalTransactions }}</p>
        </div>
        <div class="stat-card">
          <h3>Pending Review</h3>
          <p class="stat-value">{{ pendingCount }}</p>
        </div>
        <div class="stat-card">
          <h3>Blocked</h3>
          <p class="stat-value danger">{{ blockedCount }}</p>
        </div>
        <div class="stat-card">
          <h3>Approved</h3>
          <p class="stat-value success">{{ approvedCount }}</p>
        </div>
      </div>

      <div class="card">
        <h3>Recent Transactions</h3>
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
            <tr *ngFor="let transaction of recentTransactions">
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
  `,
  styles: [`
    .stats-grid {
      display: grid;
      grid-template-columns: repeat(auto-fit, minmax(200px, 1fr));
      gap: 20px;
      margin-bottom: 30px;
    }
    .stat-card {
      background: white;
      padding: 20px;
      border-radius: 8px;
      box-shadow: 0 2px 4px rgba(0,0,0,0.1);
    }
    .stat-card h3 {
      font-size: 14px;
      color: #666;
      margin-bottom: 10px;
    }
    .stat-value {
      font-size: 32px;
      font-weight: 600;
      color: #333;
    }
    .stat-value.success {
      color: #28a745;
    }
    .stat-value.danger {
      color: #dc3545;
    }
  `]
})
export class DashboardComponent implements OnInit {
  transactions: Transaction[] = [];
  recentTransactions: Transaction[] = [];
  totalTransactions = 0;
  pendingCount = 0;
  blockedCount = 0;
  approvedCount = 0;

  constructor(private transactionService: TransactionService) {}

  ngOnInit() {
    this.loadTransactions();
  }

  loadTransactions() {
    this.transactionService.getTransactions(1, 50).subscribe({
      next: (data) => {
        this.transactions = data;
        this.recentTransactions = data.slice(0, 10);
        this.calculateStats();
      },
      error: (error) => {
        console.error('Error loading transactions:', error);
      }
    });
  }

  calculateStats() {
    this.totalTransactions = this.transactions.length;
    this.pendingCount = this.transactions.filter(t => t.status === 'Pending' || t.status === 'UnderReview').length;
    this.blockedCount = this.transactions.filter(t => t.status === 'Blocked' || t.status === 'Suspicious').length;
    this.approvedCount = this.transactions.filter(t => t.status === 'Approved').length;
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

