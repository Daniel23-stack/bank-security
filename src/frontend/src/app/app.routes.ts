import { Routes } from '@angular/router';
import { DashboardComponent } from './components/dashboard.component';
import { TransactionsComponent } from './components/transactions.component';
import { AlertsComponent } from './components/alerts.component';

export const routes: Routes = [
  { path: '', redirectTo: '/dashboard', pathMatch: 'full' },
  { path: 'dashboard', component: DashboardComponent },
  { path: 'transactions', component: TransactionsComponent },
  { path: 'alerts', component: AlertsComponent }
];

