import { Component, ElementRef, Input, OnChanges, OnDestroy, OnInit, ViewChild } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Chart, registerables } from 'chart.js';
import { Subscription } from 'rxjs';
import { CategoryTotal } from '../../../../core/models/dashboard.model';
import { CurrencyBrlPipe } from '../../../../shared/pipes/currency-brl.pipe';
import { ThemeService } from '../../../../core/services/theme.service';

Chart.register(...registerables);

@Component({
  selector: 'app-donut-chart',
  standalone: true,
  imports: [CommonModule, CurrencyBrlPipe],
  template: `
    <div class="chart-container">
      <div class="chart-wrapper">
        <canvas #chartCanvas></canvas>
        <div class="center-text">
          <span class="center-value">{{ total | currencyBrl }}</span>
          <span class="center-label">Total</span>
        </div>
      </div>
    </div>
  `,
  styles: [`
    .chart-container { background: white; border-radius: 12px; padding: 20px; box-shadow: 0 1px 3px rgba(0,0,0,0.08); height: 350px; }
    .chart-wrapper { position: relative; height: 100%; }
    canvas { width: 100% !important; height: 100% !important; }
    .center-text {
      position: absolute; top: 50%; left: 0; right: 30%;
      transform: translateY(-50%);
      display: flex; flex-direction: column; align-items: center;
      pointer-events: none;
    }
    .center-value { font-size: 18px; font-weight: 700; }
    .center-label { font-size: 12px; color: #999; }
  `]
})
export class DonutChartComponent implements OnChanges, OnInit, OnDestroy {
  @ViewChild('chartCanvas', { static: true }) canvas!: ElementRef<HTMLCanvasElement>;
  @Input() data: CategoryTotal[] = [];
  private chart?: Chart;
  private themeSub?: Subscription;

  constructor(private themeService: ThemeService) {}

  get total(): number { return this.data.reduce((sum, c) => sum + c.total, 0); }

  ngOnInit(): void {
    this.themeSub = this.themeService.isDark$.subscribe(() => {
      this.buildChart();
    });
  }

  ngOnChanges(): void {
    this.buildChart();
  }

  ngOnDestroy(): void {
    this.themeSub?.unsubscribe();
    this.chart?.destroy();
  }

  private buildChart(): void {
    if (this.chart) this.chart.destroy();
    const isDark = this.themeService.isDark;
    const textColor = isDark ? '#e0e0e0' : '#666';

    this.chart = new Chart(this.canvas.nativeElement, {
      type: 'doughnut',
      data: {
        labels: this.data.map(d => d.categoryName),
        datasets: [{ data: this.data.map(d => d.total), backgroundColor: this.data.map(d => d.categoryColor), borderWidth: 0 }]
      },
      options: {
        responsive: true,
        maintainAspectRatio: false,
        cutout: '65%',
        plugins: {
          legend: {
            position: 'right',
            labels: { color: textColor }
          }
        }
      }
    });
  }
}
