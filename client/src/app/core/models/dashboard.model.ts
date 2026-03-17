export interface DashboardSummary {
  totalIncome: number;
  totalExpenses: number;
  netProfit: number;
  transactionCount: number;
  compareLastMonthPercent: number | null;
  expensesByCategory: CategoryTotal[];
}

export interface CategoryTotal {
  categoryName: string;
  categoryColor: string;
  total: number;
}

export interface MonthlyChart {
  month: number;
  income: number;
  expenses: number;
  profit: number;
}
