import { Component, OnInit, inject } from '@angular/core';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { ClientsService } from './clients.service';
import { ErrorBannerComponent } from '../shared/error-banner.component';
import { PageHeaderComponent } from '../shared/page-header.component';
import { getErrorMessage } from '../shared/validation';
import { pageFadeIn } from '../shared/animations';

@Component({
  selector: 'app-client-form',
  standalone: true,
  imports: [
    RouterLink,
    ReactiveFormsModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatCheckboxModule,
    MatButtonModule,
    MatIconModule,
    ErrorBannerComponent,
    PageHeaderComponent
  ],
  templateUrl: './client-form.component.html',
  styleUrl: './client-form.component.scss',
  animations: [pageFadeIn]
})
export class ClientFormComponent implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly clientsService = inject(ClientsService);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);

  clientId: string | null = null;
  error = '';
  saving = false;

  form = this.fb.nonNullable.group({
    name: ['', Validators.required],
    company: ['', Validators.required],
    email: ['', [Validators.required, Validators.email]],
    phone: ['', Validators.required],
    notes: [''],
    isActive: [true]
  });

  ngOnInit(): void {
    this.clientId = this.route.snapshot.paramMap.get('id');
    if (this.clientId && this.clientId !== 'new') {
      this.clientsService.getById(this.clientId).subscribe({
        next: (client) => this.form.patchValue(client),
        error: (err: { message?: string }) => (this.error = err.message ?? 'Failed to load client')
      });
    }
  }

  isEdit(): boolean {
    return !!this.clientId && this.clientId !== 'new';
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
    const payload = this.form.getRawValue();
    const request$ = this.isEdit()
      ? this.clientsService.update(this.clientId!, payload)
      : this.clientsService.create(payload);

    request$.subscribe({
      next: () => void this.router.navigate(['/clients']),
      error: (err: { message?: string }) => {
        this.error = err.message ?? 'Save failed';
        this.saving = false;
      },
      complete: () => (this.saving = false)
    });
  }
}
