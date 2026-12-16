import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';

export interface KpiSummary { totalRevenue: number; totalOrders: number; averageTicket: number; monthChangePercent: number; }
export interface RegionKpi { region: string; revenue: number; orders: number; }
export interface MonthlyKpi { month: string; revenue: number; orders: number; }

@Injectable({ providedIn: 'root' })
export class KpiService {
  private http = inject(HttpClient);
  private base = environment.apiUrl;

  summary(): Observable<KpiSummary> { return this.http.get<KpiSummary>(`${this.base}/kpi/summary`); }
  byRegion(): Observable<RegionKpi[]> { return this.http.get<RegionKpi[]>(`${this.base}/kpi/by-region`); }
  monthly(): Observable<MonthlyKpi[]> { return this.http.get<MonthlyKpi[]>(`${this.base}/kpi/monthly`); }
}
