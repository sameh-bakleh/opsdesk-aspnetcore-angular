import { DatePipe } from '@angular/common';
import { Component, OnInit, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatTableModule } from '@angular/material/table';
import { MatIconModule } from '@angular/material/icon';
import { DashboardService } from '../users/users.service';
import { DashboardSummary } from '../core/models';
import { LoadingComponent } from '../shared/loading.component';
import { ErrorBannerComponent } from '../shared/error-banner.component';
import { PageHeaderComponent } from '../shared/page-header.component';
import { StatusBadgeComponent } from '../shared/status-badge.component';
import { EmptyStateComponent } from '../shared/empty-state.component';
import { pageFadeIn, staggerCards } from '../shared/animations';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [
    DatePipe,
    RouterLink,
    MatCardModule,
    MatTableModule,
    MatIconModule,
    LoadingComponent,
    ErrorBannerComponent,
    PageHeaderComponent,
    StatusBadgeComponent,
    EmptyStateComponent
  ],
  templateUrl: './dashboard.component.html',
  styleUrl: './dashboard.component.scss',
  animations: [pageFadeIn, staggerCards]
})
export class DashboardComponent implements OnInit {
  private readonly dashboardService = inject(DashboardService);

  summary: DashboardSummary | null = null;
  loading = true;
  error = '';
  displayedColumns = ['title', 'status', 'priority', 'clientName', 'createdAt'];

  readonly statusIcons: Record<string, string> = {
    Open: 'radio_button_unchecked',
    InProgress: 'autorenew',
    Resolved: 'task_alt',
    Closed: 'lock'
  };

  ngOnInit(): void {
    this.dashboardService.getSummary().subscribe({
      next: (summary) => {
        this.summary = summary;
        this.loading = false;
      },
      error: (err: { message?: string }) => {
        this.error = err.message ?? 'Failed to load dashboard';
        this.loading = false;
      }
    });
  }

  statusEntries(): [string, number][] {
    if (!this.summary) return [];
    return Object.entries(this.summary.ticketCountsByStatus);
  }

  totalTickets(): number {
    return this.statusEntries().reduce((sum, [, count]) => sum + count, 0);
  }

  statusIcon(status: string): string {
    return this.statusIcons[status] ?? 'confirmation_number';
  }
}
