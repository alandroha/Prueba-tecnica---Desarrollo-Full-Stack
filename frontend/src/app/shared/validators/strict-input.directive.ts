import { Directive, ElementRef, HostListener, inject, input } from '@angular/core';
import { NgControl } from '@angular/forms';

export type StrictInputMode = 'letters' | 'digits' | 'alphanumeric' | 'decimal' | 'address';

@Directive({
  selector: 'input[appStrictInput]',
  standalone: true,
})
export class StrictInputDirective {
  readonly appStrictInput = input.required<StrictInputMode>();

  private readonly el = inject<ElementRef<HTMLInputElement>>(ElementRef);
  private readonly ngControl = inject(NgControl, { optional: true });

  // 🔹 [Oscar Herrera] Filtra en tiempo real los caracteres no permitidos según el tipo de campo y sincroniza el FormControl.
  @HostListener('input')
  onInput(): void {
    const inputEl = this.el.nativeElement;
    const mode = this.appStrictInput();
    const sanitized = this.sanitize(inputEl.value, mode);

    if (inputEl.value !== sanitized) {
      inputEl.value = sanitized;
      this.ngControl?.control?.setValue(sanitized, { emitEvent: true });
    }
  }

  // 🔹 [Oscar Herrera] Aplica la expresión regular de limpieza correspondiente al modo del campo.
  private sanitize(value: string, mode: StrictInputMode): string {
    switch (mode) {
      case 'letters':
        return value.replace(/[^A-Za-zÁÉÍÓÚÜÑáéíóúüñ\s]/g, '');
      case 'digits':
        return value.replace(/\D/g, '');
      case 'alphanumeric':
        return value.replace(/[^A-Za-z0-9]/g, '');
      case 'address':
        return value.replace(/[^A-Za-zÁÉÍÓÚÜÑáéíóúüñ0-9\s#\-.,]/g, '');
      case 'decimal': {
        const cleaned = value.replace(/[^0-9.]/g, '');
        const firstDot = cleaned.indexOf('.');
        if (firstDot === -1) return cleaned;
        return cleaned.slice(0, firstDot + 1) + cleaned.slice(firstDot + 1).replace(/\./g, '');
      }
    }
  }
}
