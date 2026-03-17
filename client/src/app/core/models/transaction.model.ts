export interface Transaction {
  id: number;
  date: string;
  description: string;
  amount: number;
  type: 'Income' | 'Expense';
  categoryName: string;
  categoryColor: string;
  categoryIcon: string;
}

export interface TransactionFilters {
  page?: number;
  pageSize?: number;
  month?: number;
  year?: number;
  type?: string;
  categoryId?: number;
}

export interface CreateTransactionRequest {
  date: string;
  description: string;
  amount: number;
  type: number;
  categoryId: number;
}
