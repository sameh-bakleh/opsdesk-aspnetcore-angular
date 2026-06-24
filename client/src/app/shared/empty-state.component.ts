import { Component, Input } from '@angular/core';
import { MatIconModule } from '@angular/material/icon';

@Component({
  selector: 'app-empty-state',
  standalone: true,
  imports: [MatIconModule],
  template: `
    <div class="empty">
      <mat-icon>{{ icon }}</mat-icon>
      <h3>{{ title }}</h3>
      <p>{{ message }}</p>
    </div>
  `,
  styles: [`
    .empty {
      text-align: center;
      padding: 3rem 1.5rem;
      color: var(--ops-text-muted);
      animation: pageEnter 0.4s ease both;
    }

    mat-icon {
      font-size: 3rem;
      width: 3rem;
      height: 3rem;
      color: var(--ops-primary-light);
      margin-bottom: 0.75rem;
    }

    h3 {
      margin: 0 0 0.35rem;
      color: var(--ops-text);
      font-size: 1.1rem;
    }

    p {
      margin: 0;
      font-size: 0.95rem;
    }
  `]
})
export class EmptyStateComponent {
  @Input() icon = 'inbox';
  @Input() title = 'Nothing here yet';
  @Input() message = 'Try adjusting your filters or create a new record.';
}
