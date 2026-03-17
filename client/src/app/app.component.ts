import { Component } from '@angular/core';
import { RouterOutlet } from '@angular/router';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RouterOutlet],
  template: `
    <div class="app-shell">
      <nav class="top-nav">
        <h1>FinanceDash</h1>
      </nav>
      <main class="main-content">
        <router-outlet></router-outlet>
      </main>
    </div>
  `,
  styles: [`
    .app-shell { min-height: 100vh; background: #F1F5F9; }
    .top-nav { background: #1B4F9E; color: white; padding: 16px 32px; }
    .top-nav h1 { margin: 0; font-size: 22px; }
    .main-content { padding: 32px; max-width: 1400px; margin: 0 auto; }
  `]
})
export class AppComponent {}
