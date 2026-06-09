import { CommonModule } from '@angular/common';
import { Component, signal } from '@angular/core';

@Component({
  selector: 'tri-client-portal',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './client-portal.component.html',
  styleUrl: './client-portal.component.scss'
})
export class ClientPortalComponent {
  readonly project = signal({
    name: 'Enterprise Digital Platform',
    status: 'In Progress',
    progress: 62,
    nextMilestone: 'CMS and lead scoring review'
  });

  readonly tickets = signal([
    { subject: 'API integration credentials', status: 'WaitingForClient' },
    { subject: 'Homepage content approval', status: 'Open' }
  ]);
}

