import { Component, ElementRef, Input, OnChanges, ViewChild } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Chart, registerables } from 'chart.js';
import { CategoryTotal } from '../../../../core/models/dashboard.model';
import { CurrencyBrlPipe } from '../../../../shared/pipes/currency-brl.pipe';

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
    .chart-wrapper { position: relative; height: 100%; display: flex; align-items: center; justify-content: center; }
    canvas { max-height: 300px; }
    .center-text { position: absolute; display: flex; flex-direction: column; align-items: center; }
    .center-value { font-size: 18px; font-weight: 700; color: #1e1e1e; }
    .center-label { font-size: 12px; color: #666; }
  `]
})
export class DonutChartComponent implements OnChanges {
  @ViewChild('chartCanvas', { static: true }) canvas!: ElementRef<HTMLCanvasElement>;
  @Input() data: CategoryTotal[] = [];
  private chart?: Chart;

  get total(): number { return this.data.reduce((sum, c) => sum + c.total, 0); }

  ngOnChanges(): void {
    if (this.chart) this.chart.destroy();
    this.chart = new Chart(this.canvas.nativeElement, {
      type: 'doughnut',
      data: {
        labels: this.data.map(d => d.categoryName),
        datasets: [{ data: this.data.map(d => d.total), backgroundColor: this.data.map(d => d.categoryColor), borderWidth: 0 }]
      },
      options: { responsive: true, maintainAspectRatio: false, cutout: '65%', plugins: { legend: { position: 'right' } } }
    });
  }
}
