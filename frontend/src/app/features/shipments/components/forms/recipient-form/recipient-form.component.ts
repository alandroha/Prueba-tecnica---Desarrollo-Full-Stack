import { Component, computed, effect, inject, input } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import {
  StrictInputDirective,
  StrictInputMode,
} from '../../../../../shared/validators/strict-input.directive';
import {
  CityItem,
  DocumentTypeOption,
  ParticipantPayload,
} from '../../../models/shipment.models';

@Component({
  selector: 'app-recipient-form',
  standalone: true,
  imports: [ReactiveFormsModule, StrictInputDirective],
  templateUrl: './recipient-form.component.html',
  styleUrl: './recipient-form.component.scss',
})
export class RecipientFormComponent {
  private readonly fb = inject(FormBuilder);

  readonly cities = input.required<CityItem[]>();
  readonly documentTypes = input.required<readonly DocumentTypeOption[]>();

  readonly form = this.fb.nonNullable.group({
    documentType: ['CC' as DocumentTypeOption, [Validators.required]],
    documentNumber: ['', [Validators.required]],
    firstName: ['', [Validators.required, Validators.pattern(/^[A-Za-zÁÉÍÓÚÜÑáéíóúüñ\s]+$/)]],
    middleName: ['', [Validators.pattern(/^[A-Za-zÁÉÍÓÚÜÑáéíóúüñ\s]+$/)]],
    lastName: ['', [Validators.required, Validators.pattern(/^[A-Za-zÁÉÍÓÚÜÑáéíóúüñ\s]+$/)]],
    secondLastName: ['', [Validators.pattern(/^[A-Za-zÁÉÍÓÚÜÑáéíóúüñ\s]+$/)]],
    cityCode: ['', [Validators.required]],
    address: ['', [Validators.required]],
    phone: ['', [Validators.required, Validators.pattern(/^\d+$/)]],
  });

  private readonly docType = toSignal(this.form.controls.documentType.valueChanges, {
    initialValue: this.form.controls.documentType.value,
  });

  readonly docInputMode = computed<StrictInputMode>(() =>
    this.docType() === 'CC' || this.docType() === 'NIT' ? 'digits' : 'alphanumeric'
  );

  // 🔹 [Oscar Herrera] Limpia el número de documento del destinatario cuando cambia a tipo numérico.
  constructor() {
    effect(() => {
      const mode = this.docInputMode();
      const ctrl = this.form.controls.documentNumber;
      if (mode === 'digits' && /\D/.test(ctrl.value)) {
        ctrl.setValue(ctrl.value.replace(/\D/g, ''), { emitEvent: false });
      }
    });
  }

  // 🔹 [Oscar Herrera] Verifica si el formulario del destinatario es válido y marca sus campos si hay errores.
  validate(): boolean {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return false;
    }
    return true;
  }

  // 🔹 [Oscar Herrera] Normaliza y retorna el payload del destinatario listo para enviar a la API.
  getPayload(): ParticipantPayload {
    const raw = this.form.getRawValue();
    return {
      documentType: raw.documentType,
      documentNumber: raw.documentNumber.trim(),
      firstName: raw.firstName.trim(),
      middleName: raw.middleName.trim() || null,
      lastName: raw.lastName.trim(),
      secondLastName: raw.secondLastName.trim() || null,
      cityCode: raw.cityCode,
      address: raw.address.trim(),
      phone: raw.phone.trim(),
    };
  }

  // 🔹 [Oscar Herrera] Reinicia los campos del destinatario a sus valores iniciales.
  reset(): void {
    this.form.reset({ documentType: 'CC' });
  }

  // 🔹 [Oscar Herrera] Verifica si un campo del destinatario fue tocado y contiene errores de validación.
  isInvalid(controlName: string): boolean {
    const control = this.form.get(controlName);
    return Boolean(control && control.touched && control.invalid);
  }
}
