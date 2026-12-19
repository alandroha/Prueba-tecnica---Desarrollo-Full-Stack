import { ComponentFixture, TestBed } from '@angular/core/testing';
import { SalesTableComponent } from './sales-table.component';

describe('SalesTableComponent', () => {
  let fixture: ComponentFixture<SalesTableComponent>;
  let component: SalesTableComponent;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [SalesTableComponent],
    }).compileComponents();

    fixture = TestBed.createComponent(SalesTableComponent);
    component = fixture.componentInstance;
    fixture.componentRef.setInput('items', [
      {
        waybillNumber: 1000001,
        createdAt: '2026-12-19T15:00:00Z',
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
    ]);
    fixture.componentRef.setInput('totalCount', 1);
    fixture.detectChanges();
  });

  it('renderiza la fila con botones Imprimir Guía e Imprimir Factura y emite eventos', () => {
    const waybillEvents: number[] = [];
    const invoiceEvents: number[] = [];
    component.printWaybill.subscribe((n) => waybillEvents.push(n));
    component.printInvoice.subscribe((n) => invoiceEvents.push(n));

    const el = fixture.nativeElement as HTMLElement;
    expect(el.textContent).toContain('1000001');
    expect(el.textContent).toContain('Imprimir Guía');
    expect(el.textContent).toContain('Imprimir Factura');

    (el.querySelector('.btn-row-waybill') as HTMLButtonElement).click();
    (el.querySelector('.btn-row-invoice') as HTMLButtonElement).click();

    expect(waybillEvents).toEqual([1000001]);
    expect(invoiceEvents).toEqual([1000001]);
  });
});
