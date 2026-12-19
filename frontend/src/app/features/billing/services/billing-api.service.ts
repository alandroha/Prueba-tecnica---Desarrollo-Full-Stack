import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { API_CONFIG } from '../../../core/services/api.config';
import { InvoiceDocument, WaybillDocument } from '../models/billing.models';

@Injectable({ providedIn: 'root' })
export class BillingApiService {
  private readonly http = inject(HttpClient);
  private readonly billingUrl = `${API_CONFIG.baseUrl}/billing`;

  // 🔹 [Oscar Herrera] Consulta el soporte completo de Remesa (Guía) desde GET /api/billing/{waybillNumber}/waybill.
  loadWaybill(waybillNumber: number): Observable<WaybillDocument> {
    return this.http.get<WaybillDocument>(`${this.billingUrl}/${waybillNumber}/waybill`);
  }

  // 🔹 [Oscar Herrera] Consulta la Factura de Venta (siempre a nombre del remitente) desde GET /api/billing/{waybillNumber}/invoice.
  loadInvoice(waybillNumber: number): Observable<InvoiceDocument> {
    return this.http.get<InvoiceDocument>(`${this.billingUrl}/${waybillNumber}/invoice`);
  }
}
