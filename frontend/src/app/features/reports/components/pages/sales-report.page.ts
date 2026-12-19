import { HttpErrorResponse } from '@angular/common/http';
import { Component, computed, inject, OnInit, signal } from '@angular/core';
import { InvoiceModalComponent } from '../../../billing/components/modals/invoice-modal/invoice-modal.component';
import { WaybillModalComponent } from '../../../billing/components/modals/waybill-modal/waybill-modal.component';
import { InvoiceDocument, WaybillDocument } from '../../../billing/models/billing.models';
import { BillingApiService } from '../../../billing/services/billing-api.service';
import { SalesReportItem } from '../../models/reports.models';
import { ReportsApiService } from '../../services/reports-api.service';
import { SalesSummaryComponent } from '../sales-summary/sales-summary.component';
import { SalesTableComponent } from '../sales-table/sales-table.component';

@Component({
  selector: 'app-sales-report-page',
  standalone: true,
  imports: [
    SalesSummaryComponent,
    SalesTableComponent,
    WaybillModalComponent,
    InvoiceModalComponent,
  ],
  templateUrl: './sales-report.page.html',
  styleUrl: './sales-report.page.scss',
})
export class SalesReportPage implements OnInit {
  private readonly reportsApi = inject(ReportsApiService);
  private readonly billingApi = inject(BillingApiService);

  readonly sales = signal<SalesReportItem[]>([]);
  readonly searchTerm = signal('');
  readonly dateFrom = signal('');
  readonly dateTo = signal('');
  readonly isLoading = signal(false);
  readonly isLoadingDocument = signal(false);
  readonly errorMessage = signal<string | null>(null);

  readonly activeWaybill = signal<WaybillDocument | null>(null);
  readonly activeInvoice = signal<InvoiceDocument | null>(null);

  readonly filteredSales = computed(() => {
    const query = this.searchTerm().trim().toLowerCase();
    const from = this.dateFrom();
    const to = this.dateTo();

    return this.sales().filter((item) => {
      if (from || to) {
        const itemDate = this.toLocalDateKey(item.createdAt);
        if (from && itemDate < from) return false;
        if (to && itemDate > to) return false;
      }

      if (!query) return true;

      return (
        item.waybillNumber.toString().includes(query) ||
        item.senderCityName.toLowerCase().includes(query) ||
        item.senderDepartment.toLowerCase().includes(query) ||
        item.senderAddress.toLowerCase().includes(query) ||
        item.recipientCityName.toLowerCase().includes(query) ||
        item.recipientDepartment.toLowerCase().includes(query) ||
        item.recipientAddress.toLowerCase().includes(query)
      );
    });
  });

  readonly totalDeclaredInView = computed(() =>
    this.filteredSales().reduce((acc, item) => acc + item.declaredValue, 0)
  );

  ngOnInit(): void {
    this.loadSales();
  }

  // 🔹 [Oscar Herrera] Carga todas las ventas registradas desde el backend para poblar el reporte.
  loadSales(): void {
    this.isLoading.set(true);
    this.errorMessage.set(null);

    this.reportsApi.getSalesReport().subscribe({
      next: (items) => {
        this.sales.set(items);
        this.isLoading.set(false);
      },
      error: (err: HttpErrorResponse) => {
        this.isLoading.set(false);
        this.errorMessage.set(this.extractErrorMessage(err));
      },
    });
  }

  // 🔹 [Oscar Herrera] Limpia el rango de fechas activo.
  clearDateRange(): void {
    this.dateFrom.set('');
    this.dateTo.set('');
  }

  // 🔹 [Oscar Herrera] Exporta a CSV las filas actualmente filtradas para auditoría externa.
  exportCsv(): void {
    const rows = this.filteredSales();
    if (rows.length === 0) return;

    const headers = [
      'NumeroGuia',
      'FechaRegistro',
      'CiudadOrigen',
      'DireccionOrigen',
      'CiudadDestino',
      'DireccionDestino',
      'PesoKg',
      'ValorDeclaradoCOP',
      'TotalPagarCOP',
    ];

    const escape = (val: string | number) => `"${String(val).replace(/"/g, '""')}"`;
    const lines = [
      headers.join(','),
      ...rows.map((r) =>
        [
          r.waybillNumber,
          r.createdAt,
          `${r.senderCityName}${r.senderDepartment ? ` (${r.senderDepartment})` : ''}`,
          r.senderAddress,
          `${r.recipientCityName}${r.recipientDepartment ? ` (${r.recipientDepartment})` : ''}`,
          r.recipientAddress,
          r.weightKg,
          r.declaredValue,
          r.totalAmount,
        ]
          .map(escape)
          .join(',')
      ),
    ];

    const blob = new Blob(['\uFEFF' + lines.join('\n')], { type: 'text/csv;charset=utf-8;' });
    const url = URL.createObjectURL(blob);
    const link = document.createElement('a');
    link.href = url;
    link.download = `reporte-ventas-${new Date().toISOString().slice(0, 10)}.csv`;
    link.click();
    URL.revokeObjectURL(url);
  }

  // 🔹 [Oscar Herrera] Consulta y abre el modal de Remesa (Guía) para la transacción seleccionada.
  openWaybill(waybillNumber: number): void {
    if (this.isLoadingDocument()) return;

    this.isLoadingDocument.set(true);
    this.errorMessage.set(null);

    this.billingApi.loadWaybill(waybillNumber).subscribe({
      next: (doc) => {
        this.isLoadingDocument.set(false);
        this.activeInvoice.set(null);
        this.activeWaybill.set(doc);
      },
      error: (err: HttpErrorResponse) => {
        this.isLoadingDocument.set(false);
        this.errorMessage.set(this.extractErrorMessage(err));
      },
    });
  }

  // 🔹 [Oscar Herrera] Consulta y abre el modal de Factura de Venta para la transacción seleccionada.
  openInvoice(waybillNumber: number): void {
    if (this.isLoadingDocument()) return;

    this.isLoadingDocument.set(true);
    this.errorMessage.set(null);

    this.billingApi.loadInvoice(waybillNumber).subscribe({
      next: (doc) => {
        this.isLoadingDocument.set(false);
        this.activeWaybill.set(null);
        this.activeInvoice.set(doc);
      },
      error: (err: HttpErrorResponse) => {
        this.isLoadingDocument.set(false);
        this.errorMessage.set(this.extractErrorMessage(err));
      },
    });
  }

  // 🔹 [Oscar Herrera] Cierra cualquier modal de impresión activo.
  closeDocumentModal(): void {
    this.activeWaybill.set(null);
    this.activeInvoice.set(null);
  }

  // 🔹 [Oscar Herrera] Convierte una fecha ISO a clave local YYYY-MM-DD para comparar rangos sin desfase horario.
  private toLocalDateKey(isoDate: string): string {
    const date = new Date(isoDate);
    const year = date.getFullYear();
    const month = String(date.getMonth() + 1).padStart(2, '0');
    const day = String(date.getDate()).padStart(2, '0');
    return `${year}-${month}-${day}`;
  }

  private extractErrorMessage(err: HttpErrorResponse): string {
    const problem = err.error;
    if (problem?.detail) return problem.detail;
    if (problem?.title) return problem.title;
    return 'No fue posible consultar el reporte o el soporte solicitado.';
  }
}
