import { Component, inject, signal } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { BreakpointObserver, Breakpoints } from '@angular/cdk/layout';
import { MatToolbarModule } from '@angular/material/toolbar';
import { MatSidenavModule } from '@angular/material/sidenav';
import { MatListModule } from '@angular/material/list';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';
import { MatChipsModule } from '@angular/material/chips';
import { AuthService } from '../core/auth.service';

@Component({
  selector: 'app-shell',
  standalone: true,
  imports: [
    RouterOutlet,
    RouterLink,
    RouterLinkActive,
    MatToolbarModule,
    MatSidenavModule,
    MatListModule,
    MatIconModule,
    MatButtonModule,
    MatChipsModule
  ],
  templateUrl: './shell.component.html',
  styleUrl: './shell.component.scss'
})
export class ShellComponent {
  readonly auth = inject(AuthService);
  private readonly breakpoint = inject(BreakpointObserver);

  readonly sidenavMode = signal<'side' | 'over'>('side');
  readonly sidenavOpened = signal(true);

  constructor() {
    this.breakpoint.observe([Breakpoints.Handset, Breakpoints.TabletPortrait]).subscribe((state) => {
      const mobile = state.matches;
      this.sidenavMode.set(mobile ? 'over' : 'side');
      this.sidenavOpened.set(!mobile);
    });
  }

  toggleNav(): void {
    this.sidenavOpened.update((v) => !v);
  }

  closeNavOnMobile(): void {
    if (this.sidenavMode() === 'over') {
      this.sidenavOpened.set(false);
    }
  }

  logout(): void {
    this.auth.logout();
  }

  userInitials(): string {
    const email = this.auth.currentUser()?.email ?? '';
    return email.slice(0, 2).toUpperCase() || 'OP';
  }
}
