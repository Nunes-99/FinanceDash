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
  selector: 'app-register',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink, MatCardModule, MatFormFieldModule,
    MatInputModule, MatButtonModule, MatIconModule, MatSnackBarModule],
  template: `
    <div class="register-container" [class.dark]="themeService.isDark$ | async">
      <mat-card class="register-card">
        <mat-card-header>
          <mat-card-title>Criar Conta</mat-card-title>
          <mat-card-subtitle>Preencha os dados para se cadastrar</mat-card-subtitle>
        </mat-card-header>
        <mat-card-content>
          <form (ngSubmit)="onSubmit()" class="register-form">
            <mat-form-field appearance="outline" class="full-width">
              <mat-label>Nome</mat-label>
              <input matInput type="text" [(ngModel)]="name" name="name" required>
              <mat-icon matPrefix>person</mat-icon>
            </mat-form-field>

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
              {{ loading ? 'Cadastrando...' : 'Cadastrar' }}
            </button>
          </form>

          <div class="login-link">
            <span>Ja tem uma conta?</span>
            <a routerLink="/login">Faca login</a>
          </div>
        </mat-card-content>
      </mat-card>
    </div>
  `,
  styles: [`
    .register-container {
      display: flex; justify-content: center; align-items: center;
      min-height: 100vh; background: linear-gradient(135deg, #1B4F9E 0%, #0D2B5E 100%);
      padding: 16px;
    }
    .register-card {
      width: 100%; max-width: 420px; padding: 32px;
    }
    mat-card-header { display: flex; flex-direction: column; align-items: center; margin-bottom: 24px; }
    mat-card-title { font-size: 28px !important; font-weight: 700; color: #1B4F9E; }
    mat-card-subtitle { margin-top: 8px !important; font-size: 14px; }
    .register-form { display: flex; flex-direction: column; gap: 4px; }
    .full-width { width: 100%; }
    .submit-btn { height: 48px; font-size: 16px; margin-top: 8px; }
    .login-link {
      margin-top: 16px; text-align: center; font-size: 14px;
    }
    .login-link span { color: #666; margin-right: 4px; }
    .login-link a { color: #1B4F9E; text-decoration: none; font-weight: 500; }
    .login-link a:hover { text-decoration: underline; }

    /* Dark mode */
    .register-container.dark {
      background: linear-gradient(135deg, #0f0f23 0%, #1a1a2e 100%);
    }
    .register-container.dark .register-card {
      background: #2d2d44 !important;
    }
    .register-container.dark mat-card-title {
      color: #90caf9 !important;
    }
    .register-container.dark mat-card-subtitle {
      color: #b0b0c0 !important;
    }
    .register-container.dark .login-link span {
      color: #b0b0c0;
    }
    .register-container.dark .login-link a {
      color: #90caf9;
    }
  `]
})
export class RegisterComponent {
  name = '';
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

  onSubmit(): void {
    if (!this.name || !this.email || !this.password) return;
    this.loading = true;

    this.authService.register({ name: this.name, email: this.email, password: this.password }).subscribe({
      next: () => {
        this.router.navigate(['/']);
      },
      error: (err) => {
        this.loading = false;
        const message = err.error?.error || 'Erro ao cadastrar';
        this.snackBar.open(message, 'Fechar', { duration: 3000 });
      }
    });
  }
}
