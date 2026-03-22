import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { CurrencyBrlPipe } from '../../pipes/currency-brl.pipe';

@Component({
  selector: 'app-kpi-card',
  standalone: true,
  imports: [CommonModule, MatCardModule, MatIconModule, CurrencyBrlPipe],
  template: `
    <mat-card class="kpi-card" [ngClass]="color">
      <div class="kpi-icon"><mat-icon>{{ icon }}</mat-icon></div>
      <div class="kpi-info">
        <span class="kpi-value">{{ isCurrency ? (value | currencyBrl) : value }}</span>
        <span class="kpi-title">{{ title }}</span>
        <span class="kpi-compare" *ngIf="comparePercent !== null"
          [class.positive]="comparePercent! > 0" [class.negative]="comparePercent! < 0">
          {{ comparePercent! > 0 ? '+' : '' }}{{ comparePercent }}% vs mês anterior
        </span>
      </div>
    </mat-card>
  `,
  styles: [`
    .kpi-card {
      padding: 20px; border-radius: 12px;
      display: flex; flex-direction: column; align-items: center;
      text-align: center; gap: 8px;
    }
    .kpi-icon { width: 48px; height: 48px; border-radius: 12px; display: flex; align-items: center; justify-content: center; }
    .kpi-card.green .kpi-icon { background: #dcfce7; color: #166534; }
    .kpi-card.red .kpi-icon { background: #fee2e2; color: #991b1b; }
    .kpi-card.blue .kpi-icon { background: #dbeafe; color: #1e40af; }
    .kpi-card.purple .kpi-icon { background: #f3e8ff; color: #6b21a8; }
    .kpi-info { display: flex; flex-direction: column; align-items: center; }
    .kpi-value { font-size: 22px; font-weight: 700; color: #1e1e1e; }
    .kpi-title { font-size: 13px; color: #666; }
    .kpi-compare { font-size: 12px; margin-top: 4px; }
    .kpi-compare.positive { color: #10b981; }
    .kpi-compare.negative { color: #ef4444; }
  `]
})
export class KpiCardComponent {
  @Input() title = '';
  @Input() value: number = 0;
  @Input() icon = '';
  @Input() color: 'green' | 'red' | 'blue' | 'purple' = 'blue';
  @Input() comparePercent: number | null = null;
  @Input() isCurrency: boolean = true;
}
