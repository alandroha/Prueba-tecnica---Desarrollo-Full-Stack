import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { of } from 'rxjs';
import { ReportsApiService } from '../reports/services/reports-api.service';
import { ShipmentsApiService } from '../shipments/services/shipments-api.service';
import { DashboardPage } from './dashboard.page';

describe('DashboardPage', () => {
  let fixture: ComponentFixture<DashboardPage>;
  let component: DashboardPage;

  beforeEach(async () => {
    const nowIso = new Date().toISOString();

    await TestBed.configureTestingModule({
      imports: [DashboardPage],
      providers: [
        provideRouter([]),
        {
          provide: ReportsApiService,
          useValue: {
            getSalesReport: () =>
              of([
                {
                  waybillNumber: 1000001,
                  createdAt: nowIso,
                  senderCityCode: 'BOG',
                  senderCityName: 'Bogotá D.C.',
                  senderDepartment: 'Bogotá D.C.',
                  senderAddress: 'Calle 100',
                  recipientCityCode: 'MDE',
                  recipientCityName: 'Medellín',
                  recipientDepartment: 'Antioquia',
                  recipientAddress: 'Cra 43A',
                  weightKg: 4,
                  declaredValue: 80000,
                  totalAmount: 54085.5,
                },
              ]),
          },
        },
        {
          provide: ShipmentsApiService,
          useValue: {
            listCities: () =>
              of([
                { code: 'BOG', name: 'Bogotá D.C.', department: 'Bogotá D.C.' },
                { code: 'MDE', name: 'Medellín', department: 'Antioquia' },
              ]),
          },
        },
      ],
    }).compileComponents();

    fixture = TestBed.createComponent(DashboardPage);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('calcula envíos de hoy, facturación del día y cobertura activa', () => {
    expect(component.todayShipmentsCount()).toBe(1);
    expect(component.todayBillingTotal()).toBe(54085.5);
    expect(component.citiesCount()).toBe(2);
  });
});
