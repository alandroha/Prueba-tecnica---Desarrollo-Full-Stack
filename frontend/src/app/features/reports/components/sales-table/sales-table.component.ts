import { CurrencyPipe, DatePipe, DecimalPipe } from '@angular/common';
import { Component, computed, input, output, signal } from '@angular/core';
import { SalesReportItem } from '../../models/reports.models';

@Component({
  selector: 'app-sales-table',
  standalone: true,
  imports: [CurrencyPipe, DecimalPipe, DatePipe],
  templateUrl: './sales-table.component.html',
  styleUrl: './sales-table.component.scss',
})
export class SalesTableComponent {
  readonly items = input.required<SalesReportItem[]>();
  readonly totalCount = input.required<number>();
  readonly searchTerm = input<string>('');
  readonly dateFrom = input<string>('');
  readonly dateTo = input<string>('');
  readonly isLoading = input<boolean>(false);
  readonly isLoadingDocument = input<boolean>(false);

  readonly searchChange = output<string>();
  readonly dateFromChange = output<string>();
  readonly dateToChange = output<string>();
  readonly clearDates = output<void>();
  readonly refresh = output<void>();
  readonly exportCsv = output<void>();
  readonly printWaybill = output<number>();
  readonly printInvoice = output<number>();

  readonly pageSize = 8;
  readonly currentPage = signal(1);

  readonly hasDateFilter = computed(() => Boolean(this.dateFrom() || this.dateTo()));

  readonly totalPages = computed(() =>
    Math.max(1, Math.ceil(this.items().length / this.pageSize))
  );

  readonly safePage = computed(() => Math.min(this.currentPage(), this.totalPages()));

  readonly pageNumbers = computed(() =>
    Array.from({ length: this.totalPages() }, (_, index) => index + 1)
  );

  readonly paginatedItems = computed(() => {
    const start = (this.safePage() - 1) * this.pageSize;
    return this.items().slice(start, start + this.pageSize);
  });

  readonly pageStart = computed(() =>
    this.items().length === 0 ? 0 : (this.safePage() - 1) * this.pageSize + 1
  );

  readonly pageEnd = computed(() =>
    Math.min(this.safePage() * this.pageSize, this.items().length)
  );

  // 🔹 [Oscar Herrera] Emite el nuevo término de búsqueda y reinicia la paginación a la página 1.
  onSearchInput(event: Event): void {
    this.currentPage.set(1);
    this.searchChange.emit((event.target as HTMLInputElement).value);
  }

  // 🔹 [Oscar Herrera] Limpia el término de búsqueda y reinicia la paginación.
  onClearSearch(): void {
    this.currentPage.set(1);
    this.searchChange.emit('');
  }

  // 🔹 [Oscar Herrera] Emite el cambio de fecha inicial y reinicia la paginación.
  onDateFromInput(event: Event): void {
    this.currentPage.set(1);
    this.dateFromChange.emit((event.target as HTMLInputElement).value);
  }

  // 🔹 [Oscar Herrera] Emite el cambio de fecha final y reinicia la paginación.
  onDateToInput(event: Event): void {
    this.currentPage.set(1);
    this.dateToChange.emit((event.target as HTMLInputElement).value);
  }

  // 🔹 [Oscar Herrera] Solicita limpiar el rango de fechas y reinicia la paginación.
  onClearDates(): void {
    this.currentPage.set(1);
    this.clearDates.emit();
  }

  // 🔹 [Oscar Herrera] Navega a una página válida dentro del grid.
  goToPage(page: number): void {
    if (page < 1 || page > this.totalPages()) return;
    this.currentPage.set(page);
  }
}
