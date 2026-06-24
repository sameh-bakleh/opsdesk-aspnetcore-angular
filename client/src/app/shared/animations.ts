import { trigger, transition, style, animate, query, stagger } from '@angular/animations';

export const pageFadeIn = trigger('pageFadeIn', [
  transition(':enter', [
    style({ opacity: 0, transform: 'translateY(12px)' }),
    animate('320ms cubic-bezier(0.22, 1, 0.36, 1)', style({ opacity: 1, transform: 'translateY(0)' }))
  ])
]);

export const staggerCards = trigger('staggerCards', [
  transition('* => *', [
    query('.stat-card, .ops-card-item', [
      style({ opacity: 0, transform: 'translateY(16px)' }),
      stagger(70, animate('300ms cubic-bezier(0.22, 1, 0.36, 1)', style({ opacity: 1, transform: 'translateY(0)' })))
    ], { optional: true })
  ])
]);

export const listRowAnimation = trigger('listRowAnimation', [
  transition(':enter', [
    style({ opacity: 0, transform: 'translateX(-8px)' }),
    animate('250ms ease-out', style({ opacity: 1, transform: 'translateX(0)' }))
  ])
]);
