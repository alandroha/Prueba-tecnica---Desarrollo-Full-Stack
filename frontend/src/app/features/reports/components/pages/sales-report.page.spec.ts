import { ComponentFixture, TestBed } from '@angular/core/testing';
import { of } from 'rxjs';
import { BillingApiService } from '../../../billing/services/billing-api.service';
import { SalesReportItem } from '../../models/reports.models';
import { ReportsApiService } from '../../services/reports-api.service';
import { SalesReportPage } from './sales-report.page';

const MOCK_SALES: SalesReportItem[] = [
  {
    waybillNumber: 1000002,
    createdAt: '2026-12-19T14:00:00Z',
    senderCityCode: 'BOG',
    senderCityName: 'Bogotá D.C.',
    senderDepartment: 'Bogotá D.C.',
    senderAddress: 'Calle 100 # 15-20',
    recipientCityCode: 'MDE',
    recipientCityName: 'Medellín',
    recipientDepartment: 'Antioquia',
    recipientAddress: 'Carrera 43A # 14-20',
    weightKg: 8,
    declaredValue: 600000,
    totalAmount: 62207.25,
  },
  {
    waybillNumber: 1000001,
    createdAt: '2026-12-10T10:00:00Z',
    senderCityCode: 'CLO',
    senderCityName: 'Cali',
    senderDepartment: 'Valle del Cauca',
    senderAddress: 'Av 6N # 25-10',
    recipientCityCode: 'CTG',
    recipientCityName: 'Cartagena',
    recipientDepartment: 'Bolívar',
    recipientAddress: 'Centro Calle 10',
    weightKg: 4,
    declaredValue: 80000,
    totalAmount: 54085.5,
  },
];

describe('SalesReportPage (HU-05)', () => {
  let fixture: ComponentFixture<SalesReportPage>;
  let component: SalesReportPage;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [SalesReportPage],
      providers: [
        {
          provide: ReportsApiService,
          useValue: { getSalesReport: () => of(MOCK_SALES) },
        },
        {
          provide: BillingApiService,
          useValue: { loadWaybill: () => of(), loadInvoice: () => of() },
        },
      ],
    }).compileComponents();

    fixture = TestBed.createComponent(SalesReportPage);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('carga las ventas y filtra por texto y rango de fechas', () => {
    expect(component.sales().length).toBe(2);
    expect(component.filteredSales().length).toBe(2);

    component.searchTerm.set('Medellín');
    expect(component.filteredSales().length).toBe(1);
    expect(component.filteredSales()[0].waybillNumber).toBe(1000002);

    component.searchTerm.set('');
    component.dateFrom.set('2026-12-09');
    component.dateTo.set('2026-12-11');
    expect(component.filteredSales().length).toBe(1);
    expect(component.filteredSales()[0].waybillNumber).toBe(1000001);
  });
});
