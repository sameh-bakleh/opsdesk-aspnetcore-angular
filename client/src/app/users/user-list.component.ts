import { Component, OnInit, inject } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatTableModule } from '@angular/material/table';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatIconModule } from '@angular/material/icon';
import { MatDialog } from '@angular/material/dialog';
import { DatePipe } from '@angular/common';
import { UsersService } from './users.service';
import { User } from '../core/models';
import { LoadingComponent } from '../shared/loading.component';
import { ErrorBannerComponent } from '../shared/error-banner.component';
import { ConfirmDialogComponent } from '../shared/confirm-dialog.component';
import { PageHeaderComponent } from '../shared/page-header.component';
import { StatusBadgeComponent } from '../shared/status-badge.component';
import { EmptyStateComponent } from '../shared/empty-state.component';
import { getErrorMessage } from '../shared/validation';
import { pageFadeIn } from '../shared/animations';

@Component({
  selector: 'app-user-list',
  standalone: true,
  imports: [
    DatePipe,
    ReactiveFormsModule,
    MatTableModule,
    MatButtonModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatIconModule,
    LoadingComponent,
    ErrorBannerComponent,
    PageHeaderComponent,
    StatusBadgeComponent,
    EmptyStateComponent
  ],
  templateUrl: './user-list.component.html',
  styleUrl: './user-list.component.scss',
  animations: [pageFadeIn]
})
export class UserListComponent implements OnInit {
  private readonly usersService = inject(UsersService);
  private readonly dialog = inject(MatDialog);
  private readonly fb = inject(FormBuilder);

  users: User[] = [];
  loading = true;
  error = '';
  saving = false;
  displayedColumns = ['email', 'role', 'createdAt', 'actions'];

  form = this.fb.nonNullable.group({
    email: ['', [Validators.required, Validators.email]],
    password: ['', [Validators.required, Validators.minLength(8)]],
    role: ['Agent', Validators.required]
  });

  ngOnInit(): void {
    this.load();
  }

  fieldError(name: keyof typeof this.form.controls): string {
    return getErrorMessage(this.form.get(name), name);
  }

  load(): void {
    this.loading = true;
    this.usersService.getAll().subscribe({
      next: (users) => {
        this.users = users;
        this.loading = false;
      },
      error: (err: { message?: string }) => {
        this.error = err.message ?? 'Failed to load users';
        this.loading = false;
      }
    });
  }

  createUser(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.saving = true;
    this.usersService.create(this.form.getRawValue()).subscribe({
      next: () => {
        this.form.reset({ email: '', password: '', role: 'Agent' });
        this.saving = false;
        this.load();
      },
      error: (err: { message?: string }) => {
        this.error = err.message ?? 'Create failed';
        this.saving = false;
      }
    });
  }

  deleteUser(user: User): void {
    const ref = this.dialog.open(ConfirmDialogComponent, {
      panelClass: 'ops-dialog',
      data: {
        title: 'Delete user',
        message: `Delete ${user.email}?`,
        confirmText: 'Delete'
      }
    });

    ref.afterClosed().subscribe((confirmed) => {
      if (!confirmed) return;
      this.usersService.delete(user.id).subscribe({
        next: () => this.load(),
        error: (err: { message?: string }) => (this.error = err.message ?? 'Delete failed')
      });
    });
  }
}
