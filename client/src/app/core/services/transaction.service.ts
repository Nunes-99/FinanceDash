import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { Transaction, TransactionFilters, CreateTransactionRequest } from '../models/transaction.model';
import { PagedResult } from '../models/paged-result.model';

@Injectable({ providedIn: 'root' })
export class TransactionService {
  private apiUrl = `${environment.apiUrl}/transactions`;

  constructor(private http: HttpClient) {}

  private buildParams(filters: Record<string, any>): HttpParams {
    return Object.entries(filters)
      .filter(([, v]) => v !== null && v !== undefined && v !== '')
      .reduce((p, [k, v]) => p.set(k, String(v)), new HttpParams());
  }

  getAll(filters: TransactionFilters): Observable<PagedResult<Transaction>> {
    return this.http.get<PagedResult<Transaction>>(this.apiUrl, {
      params: this.buildParams(filters)
    });
  }

  create(req: CreateTransactionRequest): Observable<number> {
    return this.http.post<number>(this.apiUrl, req);
  }

  update(id: number, req: CreateTransactionRequest): Observable<void> {
    return this.http.put<void>(`${this.apiUrl}/${id}`, req);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }
}
