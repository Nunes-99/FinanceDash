import { Component, Inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';

export interface ConfirmDialogData {
  title: string;
  message: string;
  confirmText?: string;
  isDestructive?: boolean;
}

@Component({
  selector: 'app-confirm-dialog',
  standalone: true,
  imports: [CommonModule, MatDialogModule, MatButtonModule, MatIconModule],
  template: `
    <div class="confirm-dialog">
      <div class="icon-container" [class.destructive]="data.isDestructive">
        <mat-icon>{{ data.isDestructive ? 'warning' : 'help_outline' }}</mat-icon>
      </div>
      <h2>{{ data.title }}</h2>
      <p>{{ data.message }}</p>
      <div class="actions">
        <button mat-stroked-button (click)="dialogRef.close(false)">Cancelar</button>
        <button mat-raised-button [color]="data.isDestructive ? 'warn' : 'primary'" (click)="dialogRef.close(true)">
          {{ data.confirmText || 'Confirmar' }}
        </button>
      </div>
    </div>
  `,
  styles: [`
    .confirm-dialog {
      display: flex; flex-direction: column; align-items: center;
      text-align: center; padding: 24px 32px;
    }
    .icon-container {
      width: 64px; height: 64px; border-radius: 50%;
      display: flex; align-items: center; justify-content: center;
      margin-bottom: 16px; background: #dbeafe;
    }
    .icon-container mat-icon {
      font-size: 32px; width: 32px; height: 32px; color: #1e40af;
    }
    .icon-container.destructive {
      background: #fee2e2;
    }
    .icon-container.destructive mat-icon {
      color: #dc2626;
    }
    h2 {
      margin: 0 0 8px; font-size: 18px; font-weight: 600; color: #1e1e1e;
    }
    p {
      margin: 0 0 24px; font-size: 14px; color: #666; line-height: 1.5;
    }
    .actions {
      display: flex; gap: 12px; width: 100%;
    }
    .actions button {
      flex: 1; height: 42px;
    }
  `]
})
export class ConfirmDialogComponent {
  constructor(public dialogRef: MatDialogRef<ConfirmDialogComponent>, @Inject(MAT_DIALOG_DATA) public data: ConfirmDialogData) {}
}
