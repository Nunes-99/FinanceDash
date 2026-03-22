import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { forkJoin } from 'rxjs';
import { MatSelectModule } from '@angular/material/select';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { PageEvent } from '@angular/material/paginator';
import { PageHeaderComponent } from '../../shared/components/page-header/page-header.component';
import { KpiCardComponent } from '../../shared/components/kpi-card/kpi-card.component';
import { LoadingSkeletonComponent } from '../../shared/components/loading-skeleton/loading-skeleton.component';
import { ConfirmDialogComponent } from '../../shared/components/confirm-dialog/confirm-dialog.component';
import { LineChartComponent } from './components/line-chart/line-chart.component';
import { DonutChartComponent } from './components/donut-chart/donut-chart.component';
import { TransactionTableComponent } from './components/transaction-table/transaction-table.component';
import { NewTransactionDialogComponent } from './dialogs/new-transaction-dialog/new-transaction-dialog.component';
import { DashboardService } from '../../core/services/dashboard.service';
import { TransactionService } from '../../core/services/transaction.service';
import { DashboardSummary, MonthlyChart, CategoryTotal } from '../../core/models/dashboard.model';
import { Transaction } from '../../core/models/transaction.model';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule, FormsModule, MatSelectModule, MatFormFieldModule, MatDialogModule, MatSnackBarModule,
    PageHeaderComponent, KpiCardComponent, LoadingSkeletonComponent, LineChartComponent, DonutChartComponent,
    TransactionTableComponent],
  template: `
    <app-page-header title="Dashboard Financeiro" actionLabel="Nova Transação" (actionClick)="openNewTransaction()">
      <mat-form-field appearance="outline" class="filter-field">
        <mat-label>Mês</mat-label>
        <mat-select [(ngModel)]="selectedMonth" (selectionChange)="loadData()">
          <mat-option *ngFor="let m of months; let i = index" [value]="i + 1">{{ m }}</mat-option>
        </mat-select>
      </mat-form-field>
      <mat-form-field appearance="outline" class="filter-field">
        <mat-label>Ano</mat-label>
        <mat-select [(ngModel)]="selectedYear" (selectionChange)="loadData()">
          <mat-option *ngFor="let y of years" [value]="y">{{ y }}</mat-option>
        </mat-select>
      </mat-form-field>
    </app-page-header>

    <app-loading-skeleton *ngIf="loading" [rows]="4" type="card"></app-loading-skeleton>

    <div *ngIf="!loading">
      <div class="kpi-grid">
        <app-kpi-card title="Receitas" [value]="summary?.totalIncome || 0" icon="trending_up" color="green"
          [comparePercent]="summary?.compareLastMonthPercent ?? null"></app-kpi-card>
        <app-kpi-card title="Despesas" [value]="summary?.totalExpenses || 0" icon="trending_down" color="red"></app-kpi-card>
        <app-kpi-card title="Lucro Líquido" [value]="summary?.netProfit || 0" icon="account_balance" color="blue"></app-kpi-card>
        <app-kpi-card title="Transações" [value]="summary?.transactionCount || 0" icon="receipt" color="purple" [isCurrency]="false"></app-kpi-card>
      </div>

      <div class="charts-row">
        <div class="chart-line"><app-line-chart [data]="monthlyData"></app-line-chart></div>
        <div class="chart-donut"><app-donut-chart [data]="summary?.expensesByCategory || []"></app-donut-chart></div>
      </div>

      <app-transaction-table [transactions]="transactions" [totalCount]="totalCount"
        [currentPage]="page" [pageSize]="pageSize"
        (onEdit)="editTransaction($event)" (onDelete)="deleteTransaction($event)" (onPageChange)="onPage($event)">
      </app-transaction-table>
    </div>
  `,
  styles: [`
    .filter-field { width: 120px; }
    .kpi-grid { display: grid; grid-template-columns: repeat(4, 1fr); gap: 20px; margin-bottom: 24px; }
    @media (max-width: 1024px) { .kpi-grid { grid-template-columns: repeat(2, 1fr); } }
    @media (max-width: 600px) { .kpi-grid { grid-template-columns: 1fr; } }
    .charts-row { display: grid; grid-template-columns: 60% 40%; gap: 20px; margin-bottom: 24px; }
    @media (max-width: 900px) { .charts-row { grid-template-columns: 1fr; } }
    .chart-line, .chart-donut { min-height: 350px; }
  `]
})
export class DashboardComponent implements OnInit {
  loading = true;
  selectedMonth = new Date().getMonth() + 1;
  selectedYear = new Date().getFullYear();
  months = ['Janeiro','Fevereiro','Março','Abril','Maio','Junho','Julho','Agosto','Setembro','Outubro','Novembro','Dezembro'];
  years = [2024, 2025, 2026, 2027];
  summary: DashboardSummary | null = null;
  monthlyData: MonthlyChart[] = [];
  transactions: Transaction[] = [];
  totalCount = 0;
  page = 1;
  pageSize = 10;

  constructor(
    private dashboardService: DashboardService,
    private transactionService: TransactionService,
    private dialog: MatDialog,
    private snackBar: MatSnackBar
  ) {}

  ngOnInit(): void { this.loadData(); }

  loadData(): void {
    this.loading = true;
    forkJoin({
      summary: this.dashboardService.getSummary(this.selectedMonth, this.selectedYear),
      monthly: this.dashboardService.getMonthlyChart(this.selectedYear),
      transactions: this.transactionService.getAll({
        page: this.page, pageSize: this.pageSize,
        month: this.selectedMonth, year: this.selectedYear
      })
    }).subscribe({
      next: (res) => {
        this.summary = res.summary;
        this.monthlyData = res.monthly;
        this.transactions = res.transactions.items;
        this.totalCount = res.transactions.totalCount;
        this.loading = false;
      },
      error: () => this.loading = false
    });
  }

  openNewTransaction(): void {
    const ref = this.dialog.open(NewTransactionDialogComponent, { width: '500px', data: null });
    ref.afterClosed().subscribe(result => { if (result) this.loadData(); });
  }

  editTransaction(transaction: Transaction): void {
    const ref = this.dialog.open(NewTransactionDialogComponent, { width: '500px', data: transaction });
    ref.afterClosed().subscribe(result => { if (result) this.loadData(); });
  }

  deleteTransaction(id: number): void {
    const ref = this.dialog.open(ConfirmDialogComponent, {
      data: { title: 'Atenção', message: 'Deseja realmente excluir esta transação?', confirmText: 'Excluir', isDestructive: true }
    });
    ref.afterClosed().subscribe(confirmed => {
      if (confirmed) {
        this.transactionService.delete(id).subscribe({
          next: () => { this.snackBar.open('Transação excluída', 'Fechar', { duration: 2000 }); this.loadData(); }
        });
      }
    });
  }

  onPage(event: PageEvent): void {
    this.page = event.pageIndex + 1;
    this.pageSize = event.pageSize;
    this.loadData();
  }
}
