import { Component, Input } from '@angular/core';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';

@Component({
  selector: 'app-loading',
  standalone: true,
  imports: [MatProgressSpinnerModule],
  template: `
    <div class="loading" role="status" aria-live="polite">
      <div class="spinner-wrap">
        <mat-spinner diameter="44"></mat-spinner>
      </div>
      <p>{{ message }}</p>
      <div class="skeleton-lines">
        <span></span><span></span><span></span>
      </div>
    </div>
  `,
  styles: [`
    .loading {
      display: flex;
      flex-direction: column;
      align-items: center;
      gap: 1rem;
      padding: 2.5rem 1rem;
      color: var(--ops-text-muted);
    }

    .spinner-wrap {
      animation: pulse-soft 1.5s ease-in-out infinite;
    }

    p {
      margin: 0;
      font-size: 0.9rem;
      font-weight: 500;
    }

    .skeleton-lines {
      display: flex;
      flex-direction: column;
      gap: 0.5rem;
      width: min(100%, 320px);
    }

    .skeleton-lines span {
      display: block;
      height: 10px;
      border-radius: 999px;
      background: linear-gradient(90deg, #e2e8f0 0%, #f1f5f9 50%, #e2e8f0 100%);
      background-size: 200% 100%;
      animation: shimmer 1.4s ease-in-out infinite;
    }

    .skeleton-lines span:nth-child(2) { width: 85%; }
    .skeleton-lines span:nth-child(3) { width: 70%; }
  `]
})
export class LoadingComponent {
  @Input() message = 'Loading...';
}
