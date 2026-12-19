import { ComponentFixture, TestBed } from '@angular/core/testing';
import { WaybillModalComponent } from './waybill-modal.component';

describe('WaybillModalComponent', () => {
  let fixture: ComponentFixture<WaybillModalComponent>;
  let component: WaybillModalComponent;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [WaybillModalComponent],
    }).compileComponents();

    fixture = TestBed.createComponent(WaybillModalComponent);
    component = fixture.componentInstance;
    fixture.componentRef.setInput('waybill', {
      waybillNumber: 1000001,
      createdAt: '2026-12-19T15:00:00Z',
      sender: {
        documentType: 'CC',
        documentNumber: '10203040',
        fullName: 'Carlos Gómez',
        cityCode: 'BOG',
        cityName: 'Bogotá D.C.',
        department: 'Bogotá D.C.',
        address: 'Calle 100',
        phone: '3101234567',
      },
      recipient: {
        documentType: 'CC',
        documentNumber: '50607080',
        fullName: 'María López',
        cityCode: 'MDE',
        cityName: 'Medellín',
        department: 'Antioquia',
        address: 'Cra 43A',
        phone: '3209876543',
      },
      weightKg: 4,
      lengthM: 0.4,
      widthM: 0.3,
      heightM: 0.2,
      volumeM3: 0.024,
      declaredValue: 80000,
    });
    fixture.detectChanges();
  });

  it('renderiza número de remesa y emite evento closed al cerrar', () => {
    const text = (fixture.nativeElement as HTMLElement).textContent ?? '';
    expect(text).toContain('1000001');
    expect(text).toContain('Carlos Gómez');
    expect(text).toContain('María López');

    let closed = false;
    component.closed.subscribe(() => {
      closed = true;
    });
    component.close();
    expect(closed).toBe(true);
  });
});
