import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { DashboardSummary, MonthlyChart } from '../models/dashboard.model';

@Injectable({ providedIn: 'root' })
export class DashboardService {
  private apiUrl = `${environment.apiUrl}/dashboard`;

  constructor(private http: HttpClient) {}

  getSummary(month: number, year: number): Observable<DashboardSummary> {
    const params = new HttpParams().set('month', month).set('year', year);
    return this.http.get<DashboardSummary>(`${this.apiUrl}/summary`, { params });
  }

  getMonthlyChart(year: number): Observable<MonthlyChart[]> {
    const params = new HttpParams().set('year', year);
    return this.http.get<MonthlyChart[]>(`${this.apiUrl}/monthly-chart`, { params });
  }
}
