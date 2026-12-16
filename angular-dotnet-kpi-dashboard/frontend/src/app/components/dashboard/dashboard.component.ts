import { Component, OnInit, inject, signal } from '@angular/core';
import { CurrencyPipe, DatePipe, DecimalPipe } from '@angular/common';
import { KpiService, KpiSummary, MonthlyKpi, RegionKpi } from '../../services/kpi.service';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CurrencyPipe, DatePipe, DecimalPipe],
  template: `
    <h1>KPI Dashboard</h1>
    @if (error()) { <p>API non raggiungibile: avvia il backend .NET su localhost:5000.</p> }
    @if (summary(); as s) {
      <section class="cards">
        <div class="card"><h3>Vendite totali</h3><p>{{ s.totalRevenue | currency:'EUR' }}</p></div>
        <div class="card"><h3>Ordini</h3><p>{{ s.totalOrders }}</p></div>
        <div class="card"><h3>Ticket medio</h3><p>{{ s.averageTicket | currency:'EUR' }}</p></div>
        <div class="card"><h3>Variazione mese</h3><p>{{ s.monthChangePercent | number:'1.1-1' }}%</p></div>
      </section>
    }
    <h2>Vendite per regione</h2>
    <table><tr><th>Regione</th><th>Ordini</th><th>Vendite</th></tr>
      @for (r of regions(); track r.region) {
        <tr><td>{{ r.region }}</td><td>{{ r.orders }}</td><td>{{ r.revenue | currency:'EUR' }}</td></tr>
      }
    </table>
    <h2>Andamento mensile</h2>
    <table><tr><th>Mese</th><th>Ordini</th><th>Vendite</th></tr>
      @for (m of monthly(); track m.month) {
        <tr><td>{{ m.month | date:'MMMM yyyy' }}</td><td>{{ m.orders }}</td><td>{{ m.revenue | currency:'EUR' }}</td></tr>
      }
    </table>
  `
})
export class DashboardComponent implements OnInit {
  private kpi = inject(KpiService);
  summary = signal<KpiSummary | null>(null);
  regions = signal<RegionKpi[]>([]);
  monthly = signal<MonthlyKpi[]>([]);
  error = signal(false);

  ngOnInit(): void {
    this.kpi.summary().subscribe({ next: v => this.summary.set(v), error: () => this.error.set(true) });
    this.kpi.byRegion().subscribe(v => this.regions.set(v));
    this.kpi.monthly().subscribe(v => this.monthly.set(v));
  }
}
