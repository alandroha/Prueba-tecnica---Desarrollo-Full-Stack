import { CurrencyPipe, DecimalPipe } from '@angular/common';
import { Component, computed, effect, inject, input, signal } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { StrictInputDirective } from '../../../../../shared/validators/strict-input.directive';
import {
  LiquidationParametersConfig,
  PackagePayload,
} from '../../../models/shipment.models';

export interface LiquidationPreview {
  grossValue: number;
  surchargePercentage: number;
  declaredValueCharge: number;
  subtotal: number;
  vatPercentage: number;
  vatAmount: number;
  totalAmount: number;
}

@Component({
  selector: 'app-package-form',
  standalone: true,
  imports: [ReactiveFormsModule, StrictInputDirective, DecimalPipe, CurrencyPipe],
  templateUrl: './package-form.component.html',
  styleUrl: './package-form.component.scss',
})
export class PackageFormComponent {
  private readonly fb = inject(FormBuilder);

  // Acceso a los parametros
  readonly parameters = input<LiquidationParametersConfig | null>(null);

  readonly maxVolumeM3 = computed(() => this.parameters()?.maxVolumeM3 ?? 1.2);
  readonly maxDeclaredValue = computed(() => this.parameters()?.maxDeclaredValue ?? 1500000);
  readonly liquidationNote = signal<string>('Ingresa peso, dimensiones y valor declarado para pre-liquidar.');

  readonly form = this.fb.nonNullable.group({
    lengthM: ['', [Validators.required, Validators.min(0.0001)]],
    widthM: ['', [Validators.required, Validators.min(0.0001)]],
    heightM: ['', [Validators.required, Validators.min(0.0001)]],
    weightKg: ['', [Validators.required, Validators.min(0.01)]],
    declaredValue: ['', [Validators.required, Validators.min(1)]],
  });

  private readonly packageValues = toSignal(this.form.valueChanges, {
    initialValue: this.form.getRawValue(),
  });

  readonly volumeM3 = computed(() => {
    const pkg = this.packageValues();
    const l = Number(pkg.lengthM) || 0;
    const w = Number(pkg.widthM) || 0;
    const h = Number(pkg.heightM) || 0;
    return Math.round(l * w * h * 10000) / 10000;
  });

  readonly exceedsVolumeLimit = computed(() => this.volumeM3() > this.maxVolumeM3());
  readonly exceedsDeclaredValueLimit = computed(
    () => (Number(this.packageValues().declaredValue) || 0) > this.maxDeclaredValue()
  );

  // 🔹 [Oscar Herrera] Calcula reactivamente el valor bruto, recargo, subtotal, IVA y total usando los parámetros vivos de BD.
  readonly liquidationPreview = computed<LiquidationPreview | null>(() => {
    const params = this.parameters();
    if (!params) return null;

    const pkg = this.packageValues();
    const weightKg = Number(pkg.weightKg) || 0;
    const declaredValue = Number(pkg.declaredValue) || 0;

    if (
      weightKg <= 0 ||
      declaredValue <= 0 ||
      this.exceedsVolumeLimit() ||
      this.exceedsDeclaredValueLimit()
    ) {
      return null;
    }

    const grossValue =
      weightKg <= params.baseWeightKg
        ? params.baseRate
        : params.baseRate + (weightKg - params.baseWeightKg) * params.additionalKgRate;

    const range = params.declaredValueRanges.find(
      (r) => declaredValue >= r.minValue && declaredValue <= r.maxValue
    );
    if (!range) return null;

    const declaredValueCharge =
      Math.round(grossValue * (range.surchargePercentage / 100) * 100) / 100;
    const subtotal = grossValue + declaredValueCharge;
    const vatAmount = Math.round(subtotal * (params.vatPercentage / 100) * 100) / 100;
    const totalAmount = Math.round((subtotal + vatAmount) * 100) / 100;

    return {
      grossValue: Math.round(grossValue * 100) / 100,
      surchargePercentage: range.surchargePercentage,
      declaredValueCharge,
      subtotal: Math.round(subtotal * 100) / 100,
      vatPercentage: params.vatPercentage,
      vatAmount,
      totalAmount,
    };
  });

  // 🔹 [Oscar Herrera] Actualiza el mensaje de estado reactivo mediante effect() cuando cambian límites o el cálculo de liquidación.
  constructor() {
    effect(() => {
      if (this.exceedsVolumeLimit()) {
        this.liquidationNote.set(
          `Venta bloqueada: el volumen supera el límite parametrizado de ${this.maxVolumeM3()} m³.`
        );
        return;
      }

      if (this.exceedsDeclaredValueLimit()) {
        this.liquidationNote.set(
          `Venta bloqueada: el valor declarado supera el tope de $${this.maxDeclaredValue().toLocaleString('es-CO')} COP.`
        );
        return;
      }

      const preview = this.liquidationPreview();
      if (preview) {
        this.liquidationNote.set(
          `Tarifa calculada en vivo con parámetros vigentes de BD (IVA ${preview.vatPercentage}%).`
        );
      } else {
        this.liquidationNote.set('Ingresa peso, dimensiones y valor declarado para pre-liquidar.');
      }
    });
  }

  // 🔹 [Oscar Herrera] Verifica si el formulario del paquete es válido y marca sus campos si hay errores.
  validate(): boolean {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return false;
    }
    return true;
  }

  // 🔹 [Oscar Herrera] Retorna el payload numérico del paquete listo para enviar a la API.
  getPayload(): PackagePayload {
    const raw = this.form.getRawValue();
    return {
      lengthM: Number(raw.lengthM),
      widthM: Number(raw.widthM),
      heightM: Number(raw.heightM),
      weightKg: Number(raw.weightKg),
      declaredValue: Number(raw.declaredValue),
    };
  }

  // 🔹 [Oscar Herrera] Reinicia los campos del paquete a sus valores iniciales.
  reset(): void {
    this.form.reset();
  }

  // 🔹 [Oscar Herrera] Verifica si un campo del paquete fue tocado y contiene errores de validación.
  isInvalid(controlName: string): boolean {
    const control = this.form.get(controlName);
    return Boolean(control && control.touched && control.invalid);
  }
}
