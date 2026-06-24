import { Component, inject } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { AuthService } from '../core/auth.service';
import { ErrorBannerComponent } from '../shared/error-banner.component';
import { getErrorMessage } from '../shared/validation';
import { pageFadeIn } from '../shared/animations';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [
    ReactiveFormsModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatIconModule,
    MatProgressSpinnerModule,
    ErrorBannerComponent
  ],
  templateUrl: './login.component.html',
  styleUrl: './login.component.scss',
  animations: [pageFadeIn]
})
export class LoginComponent {
  private readonly fb = inject(FormBuilder);
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);

  error = '';
  loading = false;
  hidePassword = true;

  form = this.fb.nonNullable.group({
    email: ['admin@opsdesk.local', [Validators.required, Validators.email]],
    password: ['Admin123!', [Validators.required, Validators.minLength(8)]]
  });

  errorMessage(controlName: 'email' | 'password'): string {
    return getErrorMessage(this.form.get(controlName), controlName === 'email' ? 'Email' : 'Password');
  }

  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.loading = true;
    this.error = '';
    this.auth.login(this.form.getRawValue()).subscribe({
      next: () => void this.router.navigate(['/dashboard']),
      error: (err: { message?: string }) => {
        this.error = err.message ?? 'Login failed';
        this.loading = false;
      },
      complete: () => (this.loading = false)
    });
  }
}
