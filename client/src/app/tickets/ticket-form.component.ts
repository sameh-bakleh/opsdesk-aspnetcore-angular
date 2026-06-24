import { Component, OnInit, inject } from '@angular/core';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { TicketsService } from './tickets.service';
import { ClientsService } from '../clients/clients.service';
import { UsersService } from '../users/users.service';
import { Client, User } from '../core/models';
import { ErrorBannerComponent } from '../shared/error-banner.component';
import { PageHeaderComponent } from '../shared/page-header.component';
import { getErrorMessage } from '../shared/validation';
import { pageFadeIn } from '../shared/animations';

@Component({
  selector: 'app-ticket-form',
  standalone: true,
  imports: [
    RouterLink,
    ReactiveFormsModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatButtonModule,
    MatIconModule,
    ErrorBannerComponent,
    PageHeaderComponent
  ],
  templateUrl: './ticket-form.component.html',
  styleUrl: './ticket-form.component.scss',
  animations: [pageFadeIn]
})
export class TicketFormComponent implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly ticketsService = inject(TicketsService);
  private readonly clientsService = inject(ClientsService);
  private readonly usersService = inject(UsersService);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);

  ticketId: string | null = null;
  clients: Client[] = [];
  users: User[] = [];
  error = '';
  saving = false;

  statuses = ['Open', 'InProgress', 'Resolved', 'Closed'];
  priorities = ['Low', 'Medium', 'High', 'Critical'];

  form = this.fb.nonNullable.group({
    title: ['', Validators.required],
    description: ['', Validators.required],
    status: ['Open', Validators.required],
    priority: ['Medium', Validators.required],
    clientId: ['', Validators.required],
    assignedUserId: ['']
  });

  ngOnInit(): void {
    this.ticketId = this.route.snapshot.paramMap.get('id');
    this.loadLookups();

    if (this.ticketId && this.ticketId !== 'new') {
      this.ticketsService.getById(this.ticketId).subscribe({
        next: (ticket) => this.form.patchValue({
          title: ticket.title,
          description: ticket.description,
          status: ticket.status,
          priority: ticket.priority,
          clientId: ticket.clientId,
          assignedUserId: ticket.assignedUserId ?? ''
        }),
        error: (err: { message?: string }) => (this.error = err.message ?? 'Failed to load ticket')
      });
    }
  }

  isEdit(): boolean {
    return !!this.ticketId && this.ticketId !== 'new';
  }

  fieldError(name: keyof typeof this.form.controls): string {
    return getErrorMessage(this.form.get(name), name);
  }

  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.saving = true;
    this.error = '';
    const raw = this.form.getRawValue();
    const payload = {
      ...raw,
      assignedUserId: raw.assignedUserId || null
    };

    const request$ = this.isEdit()
      ? this.ticketsService.update(this.ticketId!, payload)
      : this.ticketsService.create(payload);

    request$.subscribe({
      next: () => void this.router.navigate(['/tickets']),
      error: (err: { message?: string }) => {
        this.error = err.message ?? 'Save failed';
        this.saving = false;
      },
      complete: () => (this.saving = false)
    });
  }

  private loadLookups(): void {
    this.clientsService.getPaged({ page: 1, size: 100, active: true }).subscribe({
      next: (page) => (this.clients = page.items)
    });
    this.usersService.getAll().subscribe({
      next: (users) => (this.users = users)
    });
  }
}
