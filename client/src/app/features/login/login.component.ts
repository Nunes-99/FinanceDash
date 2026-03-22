import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { AuthService } from '../../core/services/auth.service';
import { ThemeService } from '../../core/services/theme.service';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink, MatCardModule, MatFormFieldModule,
    MatInputModule, MatButtonModule, MatIconModule, MatSnackBarModule],
  template: `
    <div class="login-container" [class.dark]="themeService.isDark$ | async">
      <mat-card class="login-card">
        <mat-card-header>
          <mat-card-title>FinanceDash</mat-card-title>
          <mat-card-subtitle>Faca login para acessar o dashboard</mat-card-subtitle>
        </mat-card-header>
        <mat-card-content>
          <form (ngSubmit)="onSubmit()" class="login-form">
            <mat-form-field appearance="outline" class="full-width">
              <mat-label>Email</mat-label>
              <input matInput type="email" [(ngModel)]="email" name="email" required>
              <mat-icon matPrefix>email</mat-icon>
            </mat-form-field>

            <mat-form-field appearance="outline" class="full-width">
              <mat-label>Senha</mat-label>
              <input matInput [type]="hidePassword ? 'password' : 'text'" [(ngModel)]="password" name="password" required>
              <mat-icon matPrefix>lock</mat-icon>
              <button mat-icon-button matSuffix type="button" (click)="hidePassword = !hidePassword">
                <mat-icon>{{ hidePassword ? 'visibility_off' : 'visibility' }}</mat-icon>
              </button>
            </mat-form-field>

            <button mat-raised-button color="primary" type="submit" class="full-width submit-btn" [disabled]="loading">
              {{ loading ? 'Entrando...' : 'Entrar' }}
            </button>
          </form>

          <div class="demo-credentials">
            <p>Credenciais demo:</p>
            <code (click)="fillDemo()">admin&#64;demo.com / Admin&#64;123</code>
          </div>

          <div class="register-link">
            <span>Nao tem uma conta?</span>
            <a routerLink="/register">Cadastre-se</a>
          </div>
        </mat-card-content>
      </mat-card>
    </div>
  `,
  styles: [`
    .login-container {
      display: flex; justify-content: center; align-items: center;
      min-height: 100vh; background: linear-gradient(135deg, #1B4F9E 0%, #0D2B5E 100%);
      padding: 16px;
    }
    .login-card {
      width: 100%; max-width: 420px; padding: 32px;
    }
    mat-card-header { display: flex; flex-direction: column; align-items: center; margin-bottom: 24px; }
    mat-card-title { font-size: 28px !important; font-weight: 700; color: #1B4F9E; }
    mat-card-subtitle { margin-top: 8px !important; font-size: 14px; }
    .login-form { display: flex; flex-direction: column; gap: 4px; }
    .full-width { width: 100%; }
    .submit-btn { height: 48px; font-size: 16px; margin-top: 8px; }
    .demo-credentials {
      margin-top: 20px; padding: 12px; background: #f0f4ff; border-radius: 8px;
      text-align: center; font-size: 13px;
    }
    .demo-credentials p { margin: 0 0 4px; color: #666; }
    .demo-credentials code { cursor: pointer; color: #1B4F9E; font-weight: 500; }
    .demo-credentials code:hover { text-decoration: underline; }
    .register-link {
      margin-top: 16px; text-align: center; font-size: 14px;
    }
    .register-link span { color: #666; margin-right: 4px; }
    .register-link a { color: #1B4F9E; text-decoration: none; font-weight: 500; }
    .register-link a:hover { text-decoration: underline; }

    /* Dark mode */
    .login-container.dark {
      background: linear-gradient(135deg, #0f0f23 0%, #1a1a2e 100%);
    }
    .login-container.dark .login-card {
      background: #2d2d44 !important;
    }
    .login-container.dark mat-card-title {
      color: #90caf9 !important;
    }
    .login-container.dark mat-card-subtitle {
      color: #b0b0c0 !important;
    }
    .login-container.dark .demo-credentials {
      background: #1a1a2e;
    }
    .login-container.dark .demo-credentials p {
      color: #b0b0c0;
    }
    .login-container.dark .demo-credentials code {
      color: #90caf9;
    }
    .login-container.dark .register-link span {
      color: #b0b0c0;
    }
    .login-container.dark .register-link a {
      color: #90caf9;
    }
  `]
})
export class LoginComponent {
  email = '';
  password = '';
  loading = false;
  hidePassword = true;

  constructor(
    private authService: AuthService,
    private router: Router,
    private snackBar: MatSnackBar,
    public themeService: ThemeService
  ) {}

  fillDemo(): void {
    this.email = 'admin@demo.com';
    this.password = 'Admin@123';
  }

  onSubmit(): void {
    if (!this.email || !this.password) return;
    this.loading = true;

    this.authService.login({ email: this.email, password: this.password }).subscribe({
      next: () => {
        this.router.navigate(['/']);
      },
      error: (err) => {
        this.loading = false;
        const message = err.error?.error || 'Erro ao fazer login';
        this.snackBar.open(message, 'Fechar', { duration: 3000 });
      }
    });
  }
}
