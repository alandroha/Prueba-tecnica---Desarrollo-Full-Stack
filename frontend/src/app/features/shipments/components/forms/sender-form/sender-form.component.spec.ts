import { ComponentFixture, TestBed } from '@angular/core/testing';
import { SenderFormComponent } from './sender-form.component';

describe('SenderFormComponent', () => {
  let fixture: ComponentFixture<SenderFormComponent>;
  let component: SenderFormComponent;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [SenderFormComponent],
    }).compileComponents();

    fixture = TestBed.createComponent(SenderFormComponent);
    component = fixture.componentInstance;
    fixture.componentRef.setInput('cities', [
      { code: 'BOG', name: 'Bogotá D.C.', department: 'Bogotá D.C.' },
    ]);
    fixture.componentRef.setInput('documentTypes', ['CC', 'CE', 'NIT', 'Pasaporte']);
    fixture.detectChanges();
  });

  it('valida campos obligatorios y normaliza las 4 casillas de nombre en getPayload()', () => {
    expect(component.validate()).toBe(false);

    component.form.setValue({
      documentType: 'CC',
      documentNumber: ' 10203040 ',
      firstName: ' Carlos ',
      middleName: ' ',
      lastName: ' Gómez ',
      secondLastName: ' Pérez ',
      cityCode: 'BOG',
      address: ' Calle 100 # 15-20 ',
      phone: '3101234567',
    });

    expect(component.validate()).toBe(true);
    expect(component.getPayload()).toEqual({
      documentType: 'CC',
      documentNumber: '10203040',
      firstName: 'Carlos',
      middleName: null,
      lastName: 'Gómez',
      secondLastName: 'Pérez',
      cityCode: 'BOG',
      address: 'Calle 100 # 15-20',
      phone: '3101234567',
    });

    component.reset();
    expect(component.form.controls.firstName.value).toBe('');
  });
});
