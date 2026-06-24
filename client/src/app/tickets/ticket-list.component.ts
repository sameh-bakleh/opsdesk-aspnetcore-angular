import { Component, OnInit, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { FormBuilder, ReactiveFormsModule } from '@angular/forms';
import { MatTableModule } from '@angular/material/table';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { MatIconModule } from '@angular/material/icon';
import { MatExpansionModule } from '@angular/material/expansion';
import { MatDialog } from '@angular/material/dialog';
import { DatePipe } from '@angular/common';
import { TicketsService } from './tickets.service';
import { PagedResult, Ticket } from '../core/models';
import { LoadingComponent } from '../shared/loading.component';
import { ErrorBannerComponent } from '../shared/error-banner.component';
import { ConfirmDialogComponent } from '../shared/confirm-dialog.component';
import { PageHeaderComponent } from '../shared/page-header.component';
import { StatusBadgeComponent } from '../shared/status-badge.component';
import { EmptyStateComponent } from '../shared/empty-state.component';
import { pageFadeIn } from '../shared/animations';

@Component({
  selector: 'app-ticket-list',
  standalone: true,
  imports: [
    DatePipe,
    RouterLink,
    ReactiveFormsModule,
    MatTableModule,
    MatButtonModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatPaginatorModule,
    MatIconModule,
    MatExpansionModule,
    LoadingComponent,
    ErrorBannerComponent,
    PageHeaderComponent,
    StatusBadgeComponent,
    EmptyStateComponent
  ],
  templateUrl: './ticket-list.component.html',
  styleUrl: './ticket-list.component.scss',
  animations: [pageFadeIn]
})
export class TicketListComponent implements OnInit {
  private readonly ticketsService = inject(TicketsService);
  private readonly dialog = inject(MatDialog);
  private readonly fb = inject(FormBuilder);

  page: PagedResult<Ticket> | null = null;
  loading = true;
  error = '';
  displayedColumns = ['title', 'status', 'priority', 'clientName', 'assignedUserEmail', 'createdAt', 'actions'];

  filters = this.fb.nonNullable.group({
    search: [''],
    status: [''],
    priority: [''],
    sortBy: ['createdAt'],
    sortDir: ['desc']
  });

  pageIndex = 0;
  pageSize = 10;

  statuses = ['Open', 'InProgress', 'Resolved', 'Closed'];
  priorities = ['Low', 'Medium', 'High', 'Critical'];

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.loading = true;
    this.error = '';
    const filters = this.filters.getRawValue();
    this.ticketsService.getPaged({
      page: this.pageIndex + 1,
      size: this.pageSize,
      search: filters.search,
      status: filters.status || undefined,
      priority: filters.priority || undefined,
      sortBy: filters.sortBy,
      sortDir: filters.sortDir
    }).subscribe({
      next: (page) => {
        this.page = page;
        this.loading = false;
      },
      error: (err: { message?: string }) => {
        this.error = err.message ?? 'Failed to load tickets';
        this.loading = false;
      }
    });
  }

  applyFilters(): void {
    this.pageIndex = 0;
    this.load();
  }

  clearFilters(): void {
    this.filters.reset({ search: '', status: '', priority: '', sortBy: 'createdAt', sortDir: 'desc' });
    this.applyFilters();
  }

  onPage(event: PageEvent): void {
    this.pageIndex = event.pageIndex;
    this.pageSize = event.pageSize;
    this.load();
  }

  deleteTicket(ticket: Ticket): void {
    const ref = this.dialog.open(ConfirmDialogComponent, {
      panelClass: 'ops-dialog',
      data: {
        title: 'Delete ticket',
        message: `Delete "${ticket.title}"?`,
        confirmText: 'Delete'
      }
    });

    ref.afterClosed().subscribe((confirmed) => {
      if (!confirmed) return;
      this.ticketsService.delete(ticket.id).subscribe({
        next: () => this.load(),
        error: (err: { message?: string }) => (this.error = err.message ?? 'Delete failed')
      });
    });
  }
}
