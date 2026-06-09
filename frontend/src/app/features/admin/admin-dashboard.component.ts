import { CommonModule } from '@angular/common';
import { Component, signal } from '@angular/core';

@Component({
  selector: 'tri-admin-dashboard',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './admin-dashboard.component.html',
  styleUrl: './admin-dashboard.component.scss'
})
export class AdminDashboardComponent {
  readonly metrics = signal([
    { label: 'Visitors', value: '12,840', delta: '+18%' },
    { label: 'Leads', value: '486', delta: '+11%' },
    { label: 'Conversion', value: '3.78%', delta: '+4%' },
    { label: 'Downloads', value: '220', delta: '+29%' }
  ]);

  readonly workstreams = signal([
    { label: 'CMS Updates', value: 72 },
    { label: 'CRM Sync', value: 91 },
    { label: 'Booking Flow', value: 64 },
    { label: 'AI Knowledge Base', value: 58 }
  ]);
}

