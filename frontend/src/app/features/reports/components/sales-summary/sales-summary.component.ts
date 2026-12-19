import { CurrencyPipe } from '@angular/common';
import { Component, computed, input } from '@angular/core';

@Component({
  selector: 'app-sales-summary',
  standalone: true,
  imports: [CurrencyPipe],
  templateUrl: './sales-summary.component.html',
  styleUrl: './sales-summary.component.scss',
})
export class SalesSummaryComponent {
  readonly totalCount = input.required<number>();
  readonly filteredCount = input.required<number>();
  readonly totalDeclared = input.required<number>();
  readonly searchTerm = input<string>('');
  readonly dateFrom = input<string>('');
  readonly dateTo = input<string>('');

  readonly hasDateFilter = computed(() => Boolean(this.dateFrom() || this.dateTo()));
}
