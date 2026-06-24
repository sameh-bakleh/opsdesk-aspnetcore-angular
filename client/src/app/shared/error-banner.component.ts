import { Component, Input } from '@angular/core';
import { MatIconModule } from '@angular/material/icon';

@Component({
  selector: 'app-error-banner',
  standalone: true,
  imports: [MatIconModule],
  template: `
    @if (message) {
      <div class="error-banner" role="alert">
        <mat-icon>error_outline</mat-icon>
        <span>{{ message }}</span>
      </div>
    }
  `,
  styles: [`
    .error-banner {
      display: flex;
      align-items: flex-start;
      gap: 0.65rem;
      margin-bottom: 1rem;
      padding: 0.85rem 1rem;
      border-radius: var(--ops-radius-sm);
      border: 1px solid #fecaca;
      background: linear-gradient(135deg, #fef2f2, #fff1f2);
      color: #991b1b;
      font-size: 0.9rem;
      animation: pageEnter 0.3s ease both;
    }

    mat-icon {
      font-size: 1.25rem;
      width: 1.25rem;
      height: 1.25rem;
      flex-shrink: 0;
    }
  `]
})
export class ErrorBannerComponent {
  @Input() message = '';
}
