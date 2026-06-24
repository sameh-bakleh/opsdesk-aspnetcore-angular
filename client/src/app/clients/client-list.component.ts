import { Component, OnInit, inject } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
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
import { ClientsService } from './clients.service';
import { Client, PagedResult } from '../core/models';
import { LoadingComponent } from '../shared/loading.component';
import { ErrorBannerComponent } from '../shared/error-banner.component';
import { ConfirmDialogComponent } from '../shared/confirm-dialog.component';
import { PageHeaderComponent } from '../shared/page-header.component';
import { StatusBadgeComponent } from '../shared/status-badge.component';
import { EmptyStateComponent } from '../shared/empty-state.component';
import { pageFadeIn } from '../shared/animations';

@Component({
  selector: 'app-client-list',
  standalone: true,
  imports: [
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
  templateUrl: './client-list.component.html',
  styleUrl: './client-list.component.scss',
  animations: [pageFadeIn]
})
export class ClientListComponent implements OnInit {
  private readonly clientsService = inject(ClientsService);
  private readonly dialog = inject(MatDialog);
  private readonly router = inject(Router);
  private readonly fb = inject(FormBuilder);

  page: PagedResult<Client> | null = null;
  loading = true;
  error = '';
  displayedColumns = ['name', 'company', 'email', 'phone', 'isActive', 'actions'];

  filters = this.fb.nonNullable.group({
    search: [''],
    active: ['' as '' | 'true' | 'false'],
    sortBy: ['name'],
    sortDir: ['asc']
  });

  pageIndex = 0;
  pageSize = 10;

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.loading = true;
    this.error = '';
    const filters = this.filters.getRawValue();
    this.clientsService.getPaged({
      page: this.pageIndex + 1,
      size: this.pageSize,
      search: filters.search,
      active: filters.active === '' ? undefined : filters.active === 'true',
      sortBy: filters.sortBy,
      sortDir: filters.sortDir
    }).subscribe({
      next: (page) => {
        this.page = page;
        this.loading = false;
      },
      error: (err: { message?: string }) => {
        this.error = err.message ?? 'Failed to load clients';
        this.loading = false;
      }
    });
  }

  applyFilters(): void {
    this.pageIndex = 0;
    this.load();
  }

  clearFilters(): void {
    this.filters.reset({ search: '', active: '', sortBy: 'name', sortDir: 'asc' });
    this.applyFilters();
  }

  onPage(event: PageEvent): void {
    this.pageIndex = event.pageIndex;
    this.pageSize = event.pageSize;
    this.load();
  }

  deleteClient(client: Client): void {
    const ref = this.dialog.open(ConfirmDialogComponent, {
      panelClass: 'ops-dialog',
      data: {
        title: 'Delete client',
        message: `Delete ${client.name}? This is a soft delete.`,
        confirmText: 'Delete'
      }
    });

    ref.afterClosed().subscribe((confirmed) => {
      if (!confirmed) return;
      this.clientsService.delete(client.id).subscribe({
        next: () => this.load(),
        error: (err: { message?: string }) => (this.error = err.message ?? 'Delete failed')
      });
    });
  }
}
