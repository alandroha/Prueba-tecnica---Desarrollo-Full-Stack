import { Component } from '@angular/core';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { FormControl, ReactiveFormsModule } from '@angular/forms';
import { StrictInputDirective } from './strict-input.directive';

@Component({
  standalone: true,
  imports: [ReactiveFormsModule, StrictInputDirective],
  template: `
    <input id="letters" [appStrictInput]="'letters'" [formControl]="lettersCtrl" />
    <input id="digits" [appStrictInput]="'digits'" [formControl]="digitsCtrl" />
    <input id="alpha" [appStrictInput]="'alphanumeric'" [formControl]="alphaCtrl" />
    <input id="decimal" [appStrictInput]="'decimal'" [formControl]="decimalCtrl" />
  `,
})
class TestHostComponent {
  lettersCtrl = new FormControl('', { nonNullable: true });
  digitsCtrl = new FormControl('', { nonNullable: true });
  alphaCtrl = new FormControl('', { nonNullable: true });
  decimalCtrl = new FormControl('', { nonNullable: true });
}

describe('StrictInputDirective', () => {
  let fixture: ComponentFixture<TestHostComponent>;
  let host: TestHostComponent;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [TestHostComponent],
    }).compileComponents();

    fixture = TestBed.createComponent(TestHostComponent);
    host = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('filtra caracteres no permitidos en tiempo real según el modo', () => {
    const type = (selector: string, value: string) => {
      const input = fixture.nativeElement.querySelector(selector) as HTMLInputElement;
      input.value = value;
      input.dispatchEvent(new Event('input'));
      return input.value;
    };

    expect(type('#letters', 'José123@#')).toBe('José');
    expect(host.lettersCtrl.value).toBe('José');

    expect(type('#digits', '310abc123')).toBe('310123');
    expect(type('#alpha', 'AB-12#C')).toBe('AB12C');
    expect(type('#decimal', '12.34.5a')).toBe('12.345');
  });
});
