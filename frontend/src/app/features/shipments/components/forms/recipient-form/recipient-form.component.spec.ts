import { ComponentFixture, TestBed } from '@angular/core/testing';
import { RecipientFormComponent } from './recipient-form.component';

describe('RecipientFormComponent', () => {
  let fixture: ComponentFixture<RecipientFormComponent>;
  let component: RecipientFormComponent;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [RecipientFormComponent],
    }).compileComponents();

    fixture = TestBed.createComponent(RecipientFormComponent);
    component = fixture.componentInstance;
    fixture.componentRef.setInput('cities', [
      { code: 'MDE', name: 'Medellín', department: 'Antioquia' },
    ]);
    fixture.componentRef.setInput('documentTypes', ['CC', 'CE', 'NIT', 'Pasaporte']);
    fixture.detectChanges();
  });

  it('valida campos obligatorios y normaliza datos del destinatario', () => {
    expect(component.validate()).toBe(false);

    component.form.setValue({
      documentType: 'Pasaporte',
      documentNumber: ' AB123456 ',
      firstName: ' María ',
      middleName: ' Elena ',
      lastName: ' López ',
      secondLastName: '',
      cityCode: 'MDE',
      address: ' Carrera 43A # 14-20 ',
      phone: '3209876543',
    });

    expect(component.validate()).toBe(true);
    expect(component.getPayload()).toEqual({
      documentType: 'Pasaporte',
      documentNumber: 'AB123456',
      firstName: 'María',
      middleName: 'Elena',
      lastName: 'López',
      secondLastName: null,
      cityCode: 'MDE',
      address: 'Carrera 43A # 14-20',
      phone: '3209876543',
    });

    component.reset();
    expect(component.form.controls.cityCode.value).toBe('');
  });
});
