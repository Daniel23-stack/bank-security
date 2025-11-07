import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-alerts',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="container">
      <h2>Fraud Alerts</h2>
      <div class="card">
        <p>Alerts will be displayed here when fraud is detected.</p>
        <p style="color: #666; margin-top: 10px;">
          This feature requires the Fraud Decision API to be running and processing transactions.
        </p>
      </div>
    </div>
  `
})
export class AlertsComponent {}

