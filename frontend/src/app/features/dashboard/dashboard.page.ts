import { CurrencyPipe } from '@angular/common';
import { Component, computed, inject, OnInit, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { forkJoin } from 'rxjs';
import { SalesReportItem } from '../reports/models/reports.models';
import { ReportsApiService } from '../reports/services/reports-api.service';
import { ShipmentsApiService } from '../shipments/services/shipments-api.service';

@Component({
  selector: 'app-dashboard-page',
  standalone: true,
  imports: [CurrencyPipe, RouterLink],
  templateUrl: './dashboard.page.html',
  styleUrl: './dashboard.page.scss',
})
export class DashboardPage implements OnInit {
  private readonly reportsApi = inject(ReportsApiService);
  private readonly shipmentsApi = inject(ShipmentsApiService);

  readonly sales = signal<SalesReportItem[]>([]);
  readonly citiesCount = signal<number>(0);
  readonly isLoading = signal(false);

  readonly todaySales = computed(() => {
    const todayKey = new Date().toDateString();
    return this.sales().filter(
      (item) => new Date(item.createdAt).toDateString() === todayKey
    );
  });

  readonly todayShipmentsCount = computed(() => this.todaySales().length);

  readonly todayBillingTotal = computed(() =>
    this.todaySales().reduce((acc, item) => acc + item.totalAmount, 0)
  );

  ngOnInit(): void {
    this.loadOverview();
  }

  // 🔹 [Oscar Herrera] Carga las ventas registradas y ciudades activas para alimentar los indicadores del panel inicial.
  private loadOverview(): void {
    this.isLoading.set(true);

    forkJoin({
      sales: this.reportsApi.getSalesReport(),
      cities: this.shipmentsApi.listCities(),
    }).subscribe({
      next: ({ sales, cities }) => {
        this.sales.set(sales);
        this.citiesCount.set(cities.length);
        this.isLoading.set(false);
      },
      error: () => {
        this.isLoading.set(false);
      },
    });
  }
}
