import { ComponentFixture, TestBed } from '@angular/core/testing';
import { InvoiceModalComponent } from './invoice-modal.component';

describe('InvoiceModalComponent', () => {
  let fixture: ComponentFixture<InvoiceModalComponent>;
  let component: InvoiceModalComponent;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [InvoiceModalComponent],
    }).compileComponents();

    fixture = TestBed.createComponent(InvoiceModalComponent);
    component = fixture.componentInstance;
    fixture.componentRef.setInput('invoice', {
      invoiceNumber: 'FAC-1000001',
      waybillNumber: 1000001,
      issuedAt: '2026-12-19T15:00:00Z',
      billedTo: {
        documentType: 'CC',
        documentNumber: '10203040',
        fullName: 'Carlos Gómez',
        cityCode: 'BOG',
        cityName: 'Bogotá D.C.',
        department: 'Bogotá D.C.',
        address: 'Calle 100',
        phone: '3101234567',
      },
      originCityName: 'Bogotá D.C.',
      destinationCityName: 'Medellín',
      grossValue: 45000,
      appliedSurchargePercentage: 1,
      declaredValueCharge: 450,
      subtotal: 45450,
      appliedVatPercentage: 19,
      vatAmount: 8635.5,
      totalAmount: 54085.5,
    });
    fixture.detectChanges();
  });

  it('renderiza factura a nombre del remitente y emite evento closed al cerrar', () => {
    const text = (fixture.nativeElement as HTMLElement).textContent ?? '';
    expect(text).toContain('FAC-1000001');
    expect(text).toContain('Carlos Gómez');

    let closed = false;
    component.closed.subscribe(() => {
      closed = true;
    });
    component.close();
    expect(closed).toBe(true);
  });
});
