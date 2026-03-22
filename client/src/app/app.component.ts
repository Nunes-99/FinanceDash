import { Component, OnDestroy, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterOutlet, RouterLink } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatSidenavModule } from '@angular/material/sidenav';
import { MatToolbarModule } from '@angular/material/toolbar';
import { BreakpointObserver, Breakpoints } from '@angular/cdk/layout';
import { Subscription } from 'rxjs';
import { AuthService } from './core/services/auth.service';
import { ThemeService } from './core/services/theme.service';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule, RouterOutlet, RouterLink, MatButtonModule, MatIconModule, MatSidenavModule, MatToolbarModule],
  template: `
    <div class="app-shell" [class.dark-mode]="themeService.isDark$ | async">
      <nav class="top-nav" *ngIf="authService.isAuthenticated">
        <div class="nav-left">
          <button mat-icon-button class="menu-toggle" (click)="sidenavOpen = !sidenavOpen" *ngIf="isMobile">
            <mat-icon>menu</mat-icon>
          </button>
          <h1>FinanceDash</h1>
          <a routerLink="/" class="nav-link">Dashboard</a>
          <a routerLink="/categories" class="nav-link">Categorias</a>
        </div>
        <div class="nav-right">
          <button mat-icon-button (click)="themeService.toggle()" [title]="(themeService.isDark$ | async) ? 'Modo claro' : 'Modo escuro'">
            <mat-icon>{{ (themeService.isDark$ | async) ? 'light_mode' : 'dark_mode' }}</mat-icon>
          </button>
          <span class="user-name" *ngIf="authService.currentUser">{{ authService.currentUser.name }}</span>
          <button mat-icon-button (click)="authService.logout()" title="Sair">
            <mat-icon>logout</mat-icon>
          </button>
        </div>
      </nav>
      <div class="top-bar-unauthenticated" *ngIf="!authService.isAuthenticated">
        <button mat-icon-button (click)="themeService.toggle()" class="theme-toggle-float"
          [title]="(themeService.isDark$ | async) ? 'Modo claro' : 'Modo escuro'">
          <mat-icon>{{ (themeService.isDark$ | async) ? 'light_mode' : 'dark_mode' }}</mat-icon>
        </button>
      </div>
      <main [class.main-content]="authService.isAuthenticated" [class.main-fullscreen]="!authService.isAuthenticated">
        <router-outlet></router-outlet>
      </main>
    </div>
  `,
  styles: [`
    .app-shell { min-height: 100vh; background: #F1F5F9; }
    .dark-mode .app-shell, :host-context(body.dark-theme) .app-shell { background: #1a1a2e; }
    .top-nav {
      background: #1B4F9E; color: white; padding: 12px 32px;
      display: flex; justify-content: space-between; align-items: center;
    }
    .nav-left { display: flex; align-items: center; gap: 20px; }
    .nav-link { color: rgba(255,255,255,0.85); text-decoration: none; font-size: 14px; font-weight: 500; transition: color 0.2s; }
    .nav-link:hover { color: white; }
    .top-nav h1 { margin: 0; font-size: 22px; }
    .nav-right { display: flex; align-items: center; gap: 12px; }
    .user-name { font-size: 14px; opacity: 0.9; }
    .main-content { padding: 32px; max-width: 1400px; margin: 0 auto; }
    .main-fullscreen { padding: 0; }
    .menu-toggle { color: white; }
    .top-bar-unauthenticated {
      position: fixed; top: 16px; right: 16px; z-index: 1000;
    }
    .theme-toggle-float {
      color: white; background: rgba(0,0,0,0.3); border-radius: 50%;
    }

    /* Responsive */
    @media (max-width: 768px) {
      .top-nav { padding: 12px 16px; }
      .top-nav h1 { font-size: 18px; }
      .main-content { padding: 16px; }
      .user-name { display: none; }
    }

    @media (max-width: 480px) {
      .main-content { padding: 12px 8px; }
    }
  `]
})
export class AppComponent implements OnInit, OnDestroy {
  isMobile = false;
  sidenavOpen = false;
  private bpSub?: Subscription;

  constructor(
    public authService: AuthService,
    public themeService: ThemeService,
    private breakpointObserver: BreakpointObserver
  ) {}

  ngOnInit(): void {
    this.bpSub = this.breakpointObserver
      .observe([Breakpoints.Handset, Breakpoints.TabletPortrait])
      .subscribe(result => {
        this.isMobile = result.matches;
        this.sidenavOpen = !this.isMobile;
      });
  }

  ngOnDestroy(): void {
    this.bpSub?.unsubscribe();
  }
}
