import { Component, ElementRef, Input, OnChanges, ViewChild } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Chart, registerables } from 'chart.js';
import { MonthlyChart } from '../../../../core/models/dashboard.model';

Chart.register(...registerables);

@Component({
  selector: 'app-line-chart',
  standalone: true,
  imports: [CommonModule],
  template: `<div class="chart-container"><canvas #chartCanvas></canvas></div>`,
  styles: [`.chart-container { background: white; border-radius: 12px; padding: 20px; box-shadow: 0 1px 3px rgba(0,0,0,0.08); height: 350px; }`]
})
export class LineChartComponent implements OnChanges {
  @ViewChild('chartCanvas', { static: true }) canvas!: ElementRef<HTMLCanvasElement>;
  @Input() data: MonthlyChart[] = [];
  private chart?: Chart;
  private months = ['Jan','Fev','Mar','Abr','Mai','Jun','Jul','Ago','Set','Out','Nov','Dez'];

  ngOnChanges(): void {
    if (this.chart) this.chart.destroy();
    this.chart = new Chart(this.canvas.nativeElement, {
      type: 'line',
      data: {
        labels: this.data.map(d => this.months[d.month - 1]),
        datasets: [
          { label: 'Receitas', data: this.data.map(d => d.income), borderColor: '#10B981', backgroundColor: 'rgba(16,185,129,0.1)', fill: true, tension: 0.4 },
          { label: 'Despesas', data: this.data.map(d => d.expenses), borderColor: '#EF4444', backgroundColor: 'rgba(239,68,68,0.1)', fill: true, tension: 0.4 },
          { label: 'Lucro', data: this.data.map(d => d.profit), borderColor: '#1B4F9E', borderDash: [5,5], tension: 0.4 }
        ]
      },
      options: { responsive: true, maintainAspectRatio: false, plugins: { legend: { position: 'top' } } }
    });
  }
}
