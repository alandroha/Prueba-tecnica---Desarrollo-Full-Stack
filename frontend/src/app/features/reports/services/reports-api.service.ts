import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { API_CONFIG } from '../../../core/services/api.config';
import { SalesReportItem } from '../models/reports.models';

@Injectable({ providedIn: 'root' })
export class ReportsApiService {
  private readonly http = inject(HttpClient);
  private readonly reportsUrl = `${API_CONFIG.baseUrl}/reports`;

  // 🔹 [Oscar Herrera] Consulta el listado tabular de ventas registradas desde GET /api/reports/sales.
  getSalesReport(): Observable<SalesReportItem[]> {
    return this.http.get<SalesReportItem[]>(`${this.reportsUrl}/sales`);
  }
}
