import { ComponentFixture, TestBed } from '@angular/core/testing';
import { By } from '@angular/platform-browser';
import { of } from 'rxjs';
import { BillingApiService } from '../../../billing/services/billing-api.service';
import { ShipmentsApiService } from '../../services/shipments-api.service';
import { PackageFormComponent } from '../forms/package-form/package-form.component';
import { RecipientFormComponent } from '../forms/recipient-form/recipient-form.component';
import { SenderFormComponent } from '../forms/sender-form/sender-form.component';
import { ShipmentCreatePage } from './shipment-create.page';

describe('ShipmentCreatePage', () => {
  let fixture: ComponentFixture<ShipmentCreatePage>;
  let component: ShipmentCreatePage;
  let createShipmentSpy: ReturnType<typeof vi.fn>;

  beforeEach(async () => {
    createShipmentSpy = vi.fn().mockReturnValue(
      of({
        id: '1',
        waybillNumber: 1000001,
        createdAt: new Date().toISOString(),
        volumeM3: 0.024,
        grossValue: 45000,
        appliedSurchargePercentage: 1,
        declaredValueCharge: 450,
        subtotal: 45450,
        appliedVatPercentage: 19,
        vatAmount: 8635.5,
        totalAmount: 54085.5,
      })
    );

    await TestBed.configureTestingModule({
      imports: [ShipmentCreatePage],
      providers: [
        {
          provide: ShipmentsApiService,
          useValue: {
            listCities: () =>
              of([
                { code: 'BOG', name: 'Bogotá D.C.', department: 'Bogotá D.C.' },
                { code: 'MDE', name: 'Medellín', department: 'Antioquia' },
              ]),
            listParameters: () =>
              of({
                baseRate: 45000,
                baseWeightKg: 5,
                additionalKgRate: 2000,
                maxDeclaredValue: 1500000,
                maxVolumeM3: 1.2,
                vatPercentage: 19,
                declaredValueRanges: [
                  { code: 'R1', minValue: 1, maxValue: 100000, surchargePercentage: 1 },
                ],
              }),
            createShipment: createShipmentSpy,
          },
        },
        {
          provide: BillingApiService,
          useValue: {
            loadWaybill: () => of(),
            loadInvoice: () => of(),
          },
        },
      ],
    }).compileComponents();

    fixture = TestBed.createComponent(ShipmentCreatePage);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('carga ciudades y parámetros y muestra error si los formularios están incompletos al enviar', () => {
    expect(component.cities().length).toBe(2);
    expect(component.parameters()?.baseRate).toBe(45000);

    component.submit();
    expect(createShipmentSpy).not.toHaveBeenCalled();
    expect(component.apiError()).toBeTruthy();
  });

  it('registra envío válido y asigna el número de remesa confirmado', () => {
    const sender = fixture.debugElement.query(By.directive(SenderFormComponent))
      .componentInstance as SenderFormComponent;
    const recipient = fixture.debugElement.query(By.directive(RecipientFormComponent))
      .componentInstance as RecipientFormComponent;
    const pkg = fixture.debugElement.query(By.directive(PackageFormComponent))
      .componentInstance as PackageFormComponent;

    sender.form.setValue({
      documentType: 'CC',
      documentNumber: '10203040',
      firstName: 'Carlos',
      middleName: '',
      lastName: 'Gómez',
      secondLastName: '',
      cityCode: 'BOG',
      address: 'Calle 100',
      phone: '3101234567',
    });
    recipient.form.setValue({
      documentType: 'CC',
      documentNumber: '50607080',
      firstName: 'María',
      middleName: '',
      lastName: 'López',
      secondLastName: '',
      cityCode: 'MDE',
      address: 'Cra 43A',
      phone: '3209876543',
    });
    pkg.form.setValue({
      lengthM: '0.4',
      widthM: '0.3',
      heightM: '0.2',
      weightKg: '4',
      declaredValue: '80000',
    });

    component.submit();

    expect(createShipmentSpy).toHaveBeenCalledTimes(1);
    expect(component.createdShipment()?.waybillNumber).toBe(1000001);
  });
});
