import { Component, Input } from '@angular/core';

type BadgeKind = 'status' | 'priority' | 'active' | 'role';

@Component({
  selector: 'app-status-badge',
  standalone: true,
  template: `
    <span class="badge" [class]="badgeClass">{{ label }}</span>
  `,
  styles: [`
    .badge {
      display: inline-flex;
      align-items: center;
      padding: 0.2rem 0.65rem;
      border-radius: 999px;
      font-size: 0.75rem;
      font-weight: 600;
      letter-spacing: 0.02em;
      text-transform: capitalize;
      white-space: nowrap;
      transition: transform 0.15s ease, box-shadow 0.15s ease;
    }

    .badge:hover {
      transform: translateY(-1px);
    }

    .open { background: #dbeafe; color: #1d4ed8; }
    .inprogress { background: #fef3c7; color: #b45309; }
    .resolved { background: #d1fae5; color: #047857; }
    .closed { background: #e2e8f0; color: #475569; }

    .low { background: #f1f5f9; color: #64748b; }
    .medium { background: #e0e7ff; color: #4338ca; }
    .high { background: #ffedd5; color: #c2410c; }
    .critical { background: #fee2e2; color: #b91c1c; }

    .active-yes { background: #d1fae5; color: #047857; }
    .active-no { background: #fee2e2; color: #b91c1c; }
  `]
})
export class StatusBadgeComponent {
  @Input({ required: true }) label!: string;
  @Input() kind: BadgeKind = 'status';

  get badgeClass(): string {
    const key = this.label.replace(/\s+/g, '').toLowerCase();
    if (this.kind === 'active') {
      return this.label === 'Yes' || this.label === 'Active' ? 'active-yes' : 'active-no';
    }
    if (this.kind === 'role') {
      return key === 'admin' ? 'high' : 'medium';
    }
    if (this.kind === 'priority') {
      return key;
    }
    return key;
  }
}
