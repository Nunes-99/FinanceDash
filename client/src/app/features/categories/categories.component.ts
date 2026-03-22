import { Component, OnInit, Inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { MatTableModule } from '@angular/material/table';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatDialog, MatDialogModule, MatDialogRef, MAT_DIALOG_DATA } from '@angular/material/dialog';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatTooltipModule } from '@angular/material/tooltip';
import { CategoryService } from '../../core/services/category.service';
import { Category } from '../../core/models/category.model';
import { ConfirmDialogComponent } from '../../shared/components/confirm-dialog/confirm-dialog.component';

@Component({
  selector: 'app-category-dialog',
  standalone: true,
  imports: [CommonModule, FormsModule, MatDialogModule, MatFormFieldModule, MatInputModule, MatButtonModule, MatIconModule],
  template: `
    <h2 mat-dialog-title>{{ data ? 'Editar Categoria' : 'Nova Categoria' }}</h2>
    <mat-dialog-content class="dialog-content">
      <mat-form-field appearance="outline" class="full-width">
        <mat-label>Nome</mat-label>
        <input matInput [(ngModel)]="form.name" required>
      </mat-form-field>

      <label class="section-label">Cor</label>
      <div class="color-grid">
        <div *ngFor="let c of colorPalette; let i = index" class="color-dot"
          [style.background]="c" [class.selected]="selectedBaseIndex === i"
          (click)="selectColor(i)"></div>
      </div>
      <div class="intensity-row" *ngIf="selectedBaseIndex >= 0">
        <label>Intensidade</label>
        <input type="range" min="0" max="4" step="1" [(ngModel)]="intensityIndex" (input)="onIntensityChange()">
      </div>
      <div class="selected-color-row" *ngIf="form.color">
        <div class="color-preview-lg" [style.background]="form.color"></div>
        <span class="color-hex">{{ form.color }}</span>
      </div>

      <label class="section-label">Ícone</label>
      <div class="icon-grid">
        <div *ngFor="let ic of iconList" class="icon-item"
          [class.selected]="form.icon === ic"
          (click)="form.icon = ic">
          <mat-icon>{{ ic }}</mat-icon>
        </div>
      </div>
    </mat-dialog-content>
    <mat-dialog-actions align="end">
      <button mat-button mat-dialog-close>Cancelar</button>
      <button mat-flat-button color="primary" (click)="save()" [disabled]="!form.name || !form.color || !form.icon">Salvar</button>
    </mat-dialog-actions>
  `,
  styles: [`
    .dialog-content { display: flex; flex-direction: column; min-width: 400px; gap: 4px; }
    .full-width { width: 100%; }
    .section-label { font-size: 13px; font-weight: 500; color: #555; margin: 8px 0 6px; }
    .color-grid {
      display: grid; grid-template-columns: repeat(8, 1fr); gap: 8px;
    }
    .color-dot {
      width: 32px; height: 32px; border-radius: 50%; cursor: pointer;
      border: 2px solid transparent; transition: transform 0.15s;
    }
    .color-dot:hover { transform: scale(1.15); }
    .color-dot.selected { border-color: #333; box-shadow: 0 0 0 2px white, 0 0 0 4px #333; }
    .intensity-row {
      display: flex; align-items: center; gap: 12px; margin: 8px 0;
    }
    .intensity-row label { font-size: 12px; color: #777; white-space: nowrap; }
    .intensity-row input[type=range] { flex: 1; }
    .selected-color-row {
      display: flex; align-items: center; gap: 10px; margin-bottom: 4px;
    }
    .color-preview-lg { width: 36px; height: 36px; border-radius: 8px; border: 1px solid #ddd; }
    .color-hex { font-size: 14px; font-weight: 600; color: #333; font-family: monospace; }
    .icon-grid {
      display: grid; grid-template-columns: repeat(6, 1fr); gap: 6px;
      max-height: 200px; overflow-y: auto; overflow-x: hidden; padding: 4px 0;
    }
    .icon-item {
      width: 100%; aspect-ratio: 1; display: flex; align-items: center; justify-content: center;
      border-radius: 8px; cursor: pointer; border: 2px solid transparent;
      transition: background 0.15s; box-sizing: border-box;
    }
    .icon-item:hover { background: #f0f0f0; }
    .icon-item.selected { border-color: #1976d2; background: #e3f2fd; }
    .icon-item mat-icon { font-size: 22px; }
  `]
})
export class CategoryDialogComponent {
  form = { name: '', color: '', icon: '' };
  intensityIndex = 2;
  selectedBaseIndex = -1;

  colorBases = [
    ['#FFCDD2','#EF9A9A','#EF5350','#D32F2F','#B71C1C'],
    ['#F8BBD0','#F48FB1','#EC407A','#C2185B','#880E4F'],
    ['#CE93D8','#AB47BC','#8E24AA','#6A1B9A','#4A148C'],
    ['#B39DDB','#7E57C2','#5E35B1','#4527A0','#311B92'],
    ['#9FA8DA','#5C6BC0','#3949AB','#283593','#1A237E'],
    ['#90CAF9','#42A5F5','#1E88E5','#1565C0','#0D47A1'],
    ['#80DEEA','#26C6DA','#00ACC1','#00838F','#006064'],
    ['#80CBC4','#26A69A','#00897B','#00695C','#004D40'],
    ['#A5D6A7','#66BB6A','#43A047','#2E7D32','#1B5E20'],
    ['#C5E1A5','#9CCC65','#7CB342','#558B2F','#33691E'],
    ['#FFF59D','#FFEE58','#FDD835','#F9A825','#F57F17'],
    ['#FFCC80','#FFA726','#FB8C00','#EF6C00','#E65100'],
    ['#BCAAA4','#8D6E63','#6D4C41','#4E342E','#3E2723'],
    ['#B0BEC5','#78909C','#546E7A','#37474F','#263238'],
    ['#F44336','#E91E63','#9C27B0','#673AB7','#3F51B5'],
    ['#2196F3','#03A9F4','#00BCD4','#009688','#4CAF50'],
  ];

  colorPalette: string[] = [];

  iconList = [
    'restaurant','directions_car','home','local_hospital','school',
    'sports_esports','payments','trending_up','shopping_cart','flight',
    'pets','fitness_center','local_cafe','local_bar','beach_access',
    'child_care','build','brush','camera_alt','headphones',
    'music_note','movie','book','laptop','phone_android',
    'wifi','cloud','star','favorite','bolt',
    'local_grocery_store','local_gas_station','local_parking','train','directions_bus',
    'work','business','apartment','store','inventory',
    'savings','account_balance','credit_card','attach_money','receipt',
    'card_giftcard','redeem','volunteer_activism','eco','water_drop',
  ];

  constructor(
    private dialogRef: MatDialogRef<CategoryDialogComponent>,
    @Inject(MAT_DIALOG_DATA) public data: Category | null
  ) {
    if (data) {
      this.form = { name: data.name, color: data.color, icon: data.icon };
    }
    this.buildPalette();
  }

  private buildPalette(): void {
    // Paleta fixa sempre no tom médio (index 2)
    this.colorPalette = this.colorBases.map(shades => shades[2]);
  }

  selectColor(index: number): void {
    this.selectedBaseIndex = index;
    this.form.color = this.colorBases[index][this.intensityIndex];
  }

  onIntensityChange(): void {
    if (this.selectedBaseIndex >= 0) {
      this.form.color = this.colorBases[this.selectedBaseIndex][this.intensityIndex];
    }
  }

  save(): void {
    this.dialogRef.close(this.form);
  }
}

@Component({
  selector: 'app-categories',
  standalone: true,
  imports: [CommonModule, MatTableModule, MatButtonModule, MatIconModule, MatDialogModule, MatSnackBarModule, MatTooltipModule],
  template: `
    <div class="page-header">
      <h2>Categorias</h2>
      <button mat-flat-button color="primary" (click)="openDialog()">
        <mat-icon>add</mat-icon> Nova Categoria
      </button>
    </div>

    <div class="table-container">
      <table mat-table [dataSource]="categories" class="mat-elevation-z2 full-width">
        <ng-container matColumnDef="name">
          <th mat-header-cell *matHeaderCellDef>Nome</th>
          <td mat-cell *matCellDef="let cat">{{ cat.name }}</td>
        </ng-container>

        <ng-container matColumnDef="color">
          <th mat-header-cell *matHeaderCellDef>Cor</th>
          <td mat-cell *matCellDef="let cat">
            <span class="color-swatch" [style.background]="cat.color" [matTooltip]="cat.color"></span>
          </td>
        </ng-container>

        <ng-container matColumnDef="icon">
          <th mat-header-cell *matHeaderCellDef>Icone</th>
          <td mat-cell *matCellDef="let cat">
            <mat-icon [style.color]="cat.color">{{ cat.icon }}</mat-icon>
            <span class="icon-name">{{ cat.icon }}</span>
          </td>
        </ng-container>

        <ng-container matColumnDef="actions">
          <th mat-header-cell *matHeaderCellDef>Acoes</th>
          <td mat-cell *matCellDef="let cat">
            <button mat-icon-button color="primary" (click)="openDialog(cat)" matTooltip="Editar">
              <mat-icon>edit</mat-icon>
            </button>
            <button mat-icon-button color="warn" (click)="confirmDelete(cat)" matTooltip="Excluir">
              <mat-icon>delete</mat-icon>
            </button>
          </td>
        </ng-container>

        <tr mat-header-row *matHeaderRowDef="displayedColumns"></tr>
        <tr mat-row *matRowDef="let row; columns: displayedColumns;"></tr>
      </table>
    </div>
  `,
  styles: [`
    .page-header { display: flex; justify-content: space-between; align-items: center; margin-bottom: 24px; }
    .page-header h2 { margin: 0; font-size: 24px; color: #1B4F9E; }
    .table-container { background: white; border-radius: 12px; overflow: hidden; }
    .full-width { width: 100%; }
    .color-swatch { display: inline-block; width: 28px; height: 28px; border-radius: 50%; border: 2px solid #e0e0e0; }
    .icon-name { margin-left: 8px; font-size: 13px; color: #666; }
    td.mat-mdc-cell { padding: 12px 16px; }
    th.mat-mdc-header-cell { padding: 12px 16px; font-weight: 600; }
  `]
})
export class CategoriesComponent implements OnInit {
  categories: Category[] = [];
  displayedColumns = ['name', 'color', 'icon', 'actions'];

  constructor(
    private categoryService: CategoryService,
    private dialog: MatDialog,
    private snackBar: MatSnackBar
  ) {}

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.categoryService.getAll().subscribe(data => this.categories = data);
  }

  openDialog(category?: Category): void {
    const ref = this.dialog.open(CategoryDialogComponent, {
      width: '450px',
      data: category || null
    });

    ref.afterClosed().subscribe(result => {
      if (!result) return;

      if (category) {
        this.categoryService.update(category.id, result).subscribe({
          next: () => { this.snackBar.open('Categoria atualizada', 'Fechar', { duration: 2000 }); this.load(); },
          error: () => this.snackBar.open('Erro ao atualizar categoria', 'Fechar', { duration: 3000 })
        });
      } else {
        this.categoryService.create(result).subscribe({
          next: () => { this.snackBar.open('Categoria criada', 'Fechar', { duration: 2000 }); this.load(); },
          error: () => this.snackBar.open('Erro ao criar categoria', 'Fechar', { duration: 3000 })
        });
      }
    });
  }

  confirmDelete(category: Category): void {
    const ref = this.dialog.open(ConfirmDialogComponent, {
      data: {
        title: 'Excluir Categoria',
        message: `Deseja realmente excluir a categoria "${category.name}"?`,
        confirmText: 'Excluir',
        isDestructive: true
      }
    });

    ref.afterClosed().subscribe(confirmed => {
      if (confirmed) {
        this.categoryService.delete(category.id).subscribe({
          next: () => { this.snackBar.open('Categoria excluida', 'Fechar', { duration: 2000 }); this.load(); },
          error: () => this.snackBar.open('Erro ao excluir categoria', 'Fechar', { duration: 3000 })
        });
      }
    });
  }
}
