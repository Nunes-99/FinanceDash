import { Component, EventEmitter, Input, Output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatTableModule } from '@angular/material/table';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { Transaction } from '../../../../core/models/transaction.model';
import { StatusBadgeComponent } from '../../../../shared/components/status-badge/status-badge.component';
import { EmptyStateComponent } from '../../../../shared/components/empty-state/empty-state.component';
import { CurrencyBrlPipe } from '../../../../shared/pipes/currency-brl.pipe';

@Component({
  selector: 'app-transaction-table',
  standalone: true,
  imports: [CommonModule, MatTableModule, MatButtonModule, MatIconModule, MatPaginatorModule,
    StatusBadgeComponent, EmptyStateComponent, CurrencyBrlPipe],
  template: `
    <div class="table-container">
      <app-empty-state *ngIf="transactions.length === 0" icon="receipt_long"
        title="Nenhuma transação encontrada" subtitle="Adicione uma nova transação"></app-empty-state>
      <table mat-table [dataSource]="transactions" *ngIf="transactions.length > 0">
        <ng-container matColumnDef="date">
          <th mat-header-cell *matHeaderCellDef>Data</th>
          <td mat-cell *matCellDef="let t">{{ t.date | date:'dd/MM/yyyy' }}</td>
        </ng-container>
        <ng-container matColumnDef="description">
          <th mat-header-cell *matHeaderCellDef>Descrição</th>
          <td mat-cell *matCellDef="let t">{{ t.description }}</td>
        </ng-container>
        <ng-container matColumnDef="category">
          <th mat-header-cell *matHeaderCellDef>Categoria</th>
          <td mat-cell *matCellDef="let t">
            <div class="cat-cell"><mat-icon [style.color]="t.categoryColor">{{ t.categoryIcon }}</mat-icon> {{ t.categoryName }}</div>
          </td>
        </ng-container>
        <ng-container matColumnDef="type">
          <th mat-header-cell *matHeaderCellDef>Tipo</th>
          <td mat-cell *matCellDef="let t">
            <app-status-badge [label]="t.type === 'Income' ? 'Receita' : 'Despesa'" [color]="t.type === 'Income' ? 'green' : 'red'"></app-status-badge>
          </td>
        </ng-container>
        <ng-container matColumnDef="amount">
          <th mat-header-cell *matHeaderCellDef>Valor</th>
          <td mat-cell *matCellDef="let t" [class.income]="t.type==='Income'" [class.expense]="t.type==='Expense'">
            {{ t.amount | currencyBrl }}
          </td>
        </ng-container>
        <ng-container matColumnDef="actions">
          <th mat-header-cell *matHeaderCellDef></th>
          <td mat-cell *matCellDef="let t">
            <button mat-icon-button (click)="onEdit.emit(t)"><mat-icon>edit</mat-icon></button>
            <button mat-icon-button color="warn" (click)="onDelete.emit(t.id)"><mat-icon>delete</mat-icon></button>
          </td>
        </ng-container>
        <tr mat-header-row *matHeaderRowDef="columns"></tr>
        <tr mat-row *matRowDef="let row; columns: columns;"></tr>
      </table>
      <mat-paginator *ngIf="totalCount > 0" [length]="totalCount" [pageSize]="pageSize"
        [pageIndex]="currentPage - 1" (page)="onPageChange.emit($event)" showFirstLastButtons></mat-paginator>
    </div>
  `,
  styles: [`
    .table-container { background: white; border-radius: 12px; overflow: hidden; box-shadow: 0 1px 3px rgba(0,0,0,0.08); }
    table { width: 100%; }
    .cat-cell { display: flex; align-items: center; gap: 8px; }
    .cat-cell mat-icon { font-size: 18px; width: 18px; height: 18px; }
    .income { color: #10b981; font-weight: 600; }
    .expense { color: #ef4444; font-weight: 600; }
  `]
})
export class TransactionTableComponent {
  @Input() transactions: Transaction[] = [];
  @Input() totalCount = 0;
  @Input() currentPage = 1;
  @Input() pageSize = 10;
  @Output() onEdit = new EventEmitter<Transaction>();
  @Output() onDelete = new EventEmitter<number>();
  @Output() onPageChange = new EventEmitter<PageEvent>();
  columns = ['date', 'description', 'category', 'type', 'amount', 'actions'];
}
