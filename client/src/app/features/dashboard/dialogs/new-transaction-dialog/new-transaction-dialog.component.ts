import { Component, Inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatButtonModule } from '@angular/material/button';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatNativeDateModule } from '@angular/material/core';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { TransactionService } from '../../../../core/services/transaction.service';
import { CategoryService } from '../../../../core/services/category.service';
import { Category } from '../../../../core/models/category.model';
import { Transaction } from '../../../../core/models/transaction.model';

@Component({
  selector: 'app-new-transaction-dialog',
  standalone: true,
  imports: [CommonModule, FormsModule, MatDialogModule, MatFormFieldModule, MatInputModule,
    MatSelectModule, MatButtonModule, MatDatepickerModule, MatNativeDateModule, MatSnackBarModule],
  template: `
    <h2 mat-dialog-title>{{ isEdit ? 'Editar Transação' : 'Nova Transação' }}</h2>
    <mat-dialog-content style="padding-top: 8px;">
      <mat-form-field appearance="outline" class="full-width">
        <mat-label>Descrição</mat-label>
        <input matInput [(ngModel)]="description" required maxlength="300">
      </mat-form-field>
      <mat-form-field appearance="outline" class="full-width" floatLabel="always">
        <mat-label>Valor</mat-label>
        <input matInput [value]="amountDisplay" (input)="onAmountInput($event)" required placeholder="0,00">
        <span matPrefix style="padding: 0 4px 0 12px;">R$</span>
      </mat-form-field>
      <mat-form-field appearance="outline" class="full-width">
        <mat-label>Tipo</mat-label>
        <mat-select [(ngModel)]="type">
          <mat-option [value]="0">Receita</mat-option>
          <mat-option [value]="1">Despesa</mat-option>
        </mat-select>
      </mat-form-field>
      <mat-form-field appearance="outline" class="full-width">
        <mat-label>Categoria</mat-label>
        <mat-select [(ngModel)]="categoryId">
          <mat-option *ngFor="let c of categories" [value]="c.id">{{ c.name }}</mat-option>
        </mat-select>
      </mat-form-field>
      <mat-form-field appearance="outline" class="full-width">
        <mat-label>Data</mat-label>
        <input matInput [matDatepicker]="picker" [(ngModel)]="date">
        <mat-datepicker-toggle matSuffix [for]="picker"></mat-datepicker-toggle>
        <mat-datepicker #picker></mat-datepicker>
      </mat-form-field>
    </mat-dialog-content>
    <mat-dialog-actions align="end">
      <button mat-button (click)="dialogRef.close()">Cancelar</button>
      <button mat-raised-button color="primary" (click)="save()" [disabled]="saving || !description || !amount || !categoryId">
        {{ saving ? 'Salvando...' : 'Salvar' }}
      </button>
    </mat-dialog-actions>
  `,
  styles: [`
    .full-width { width: 100%; }
  `]
})
export class NewTransactionDialogComponent implements OnInit {
  description = '';
  amount: number = 0;
  amountDisplay = '';
  type: number = 1;
  categoryId: number = 0;
  date: Date = new Date();
  categories: Category[] = [];
  saving = false;
  isEdit = false;
  editId: number | null = null;

  constructor(
    public dialogRef: MatDialogRef<NewTransactionDialogComponent>,
    @Inject(MAT_DIALOG_DATA) public data: Transaction | null,
    private transactionService: TransactionService,
    private categoryService: CategoryService,
    private snackBar: MatSnackBar
  ) {
    if (data) {
      this.isEdit = true;
      this.editId = data.id;
      this.description = data.description;
      this.amount = data.amount;
      this.amountDisplay = this.formatBrl(data.amount);
      this.type = data.type === 'Income' ? 0 : 1;
      this.date = new Date(data.date);
    }
  }

  ngOnInit(): void {
    this.categoryService.getAll().subscribe(cats => {
      this.categories = cats;
      if (this.data) {
        const match = cats.find(c => c.name === this.data!.categoryName);
        if (match) this.categoryId = match.id;
      }
    });
  }

  onAmountInput(event: Event): void {
    const input = event.target as HTMLInputElement;
    // Remove tudo que não é número
    const digits = input.value.replace(/\D/g, '');
    const cents = parseInt(digits || '0', 10);
    this.amount = cents / 100;
    this.amountDisplay = this.formatBrl(this.amount);
    input.value = this.amountDisplay;
  }

  private formatBrl(value: number): string {
    if (value === 0) return '0,00';
    return value.toLocaleString('pt-BR', { minimumFractionDigits: 2, maximumFractionDigits: 2 });
  }

  save(): void {
    this.saving = true;
    const payload = {
      date: this.date instanceof Date ? this.date.toISOString() : new Date(this.date).toISOString(),
      description: this.description,
      amount: this.amount,
      type: this.type,
      categoryId: this.categoryId
    };

    const onSuccess = () => {
      this.snackBar.open(this.isEdit ? 'Transação atualizada' : 'Transação criada', 'Fechar', { duration: 2000 });
      this.dialogRef.close(true);
    };
    const onError = (err: any) => {
      this.saving = false;
      this.snackBar.open(err.error?.error || 'Erro ao salvar', 'Fechar', { duration: 3000 });
    };

    if (this.isEdit && this.editId) {
      this.transactionService.update(this.editId, payload).subscribe({ next: onSuccess, error: onError });
    } else {
      this.transactionService.create(payload).subscribe({ next: () => onSuccess(), error: onError });
    }
  }
}
