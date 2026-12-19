import { CurrencyPipe, DecimalPipe } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { Component, DestroyRef, HostListener, inject, OnInit, signal, viewChild } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormsModule } from '@angular/forms';
import { finalize, interval } from 'rxjs';
import { PackageFormComponent } from '../forms/package-form/package-form.component';
import { RecipientFormComponent } from '../forms/recipient-form/recipient-form.component';
import { SenderFormComponent } from '../forms/sender-form/sender-form.component';
import {
  CityItem,
  CreateShipmentPayload,
  CreateShipmentResult,
  DocumentTypeOption,
  LiquidationParametersConfig,
} from '../../models/shipment.models';
import { ShipmentsApiService } from '../../services/shipments-api.service';

@Component({
  selector: 'app-shipment-create-page',
  standalone: true,
  imports: [
    CurrencyPipe,
    DecimalPipe,
    FormsModule,
    SenderFormComponent,
    RecipientFormComponent,
    PackageFormComponent,
  ],
  templateUrl: './shipment-create.page.html',
  styleUrl: './shipment-create.page.scss',
})
export class ShipmentCreatePage implements OnInit {
  private readonly shipmentsApi = inject(ShipmentsApiService);
  private readonly destroyRef = inject(DestroyRef);

  private readonly senderForm = viewChild.required(SenderFormComponent);
  private readonly recipientForm = viewChild.required(RecipientFormComponent);
  private readonly packageForm = viewChild.required(PackageFormComponent);

  readonly documentTypes: readonly DocumentTypeOption[] = ['CC', 'CE', 'NIT', 'Pasaporte'];

  readonly cities = signal<CityItem[]>([]);
  readonly parameters = signal<LiquidationParametersConfig | null>(null);
  readonly isSubmitting = signal(false);
  readonly apiError = signal<string | null>(null);
  readonly createdShipment = signal<CreateShipmentResult | null>(null);

  // 🔹 [Oscar Herrera] Carga el catálogo de ciudades capitales, los límites vigentes e inicia el polling periódico de parámetros.
  ngOnInit(): void {
    this.loadCities();
    this.loadParameters();
    this.startParametersPolling();
  }

  // 🔹 [Oscar Herrera] Recarga automáticamente los parámetros de BD cuando el operador regresa a la pestaña del navegador.
  @HostListener('window:focus')
  onWindowFocus(): void {
    this.loadParameters();
  }

  // 🔹 [Oscar Herrera] Valida cada subformulario, arma el payload desde sus componentes y registra el envío en la API.
  submit(): void {
    this.apiError.set(null);
    this.createdShipment.set(null);

    const senderValid = this.senderForm().validate();
    const recipientValid = this.recipientForm().validate();
    const packageValid = this.packageForm().validate();

    if (!senderValid || !recipientValid || !packageValid) {
      this.apiError.set('Por favor completa correctamente todos los campos obligatorios.');
      window.scrollTo({ top: 0, behavior: 'smooth' });
      return;
    }

    const payload: CreateShipmentPayload = {
      sender: this.senderForm().getPayload(),
      recipient: this.recipientForm().getPayload(),
      package: this.packageForm().getPayload(),
    };

    this.isSubmitting.set(true);
    this.shipmentsApi
      .createShipment(payload)
      .pipe(finalize(() => this.isSubmitting.set(false)))
      .subscribe({
        next: (result) => this.createdShipment.set(result),
        error: (error: HttpErrorResponse) => {
          const detail =
            error.error?.detail ||
            error.error?.title ||
            'No fue posible registrar el envío. Verifica los datos ingresados.';
          this.apiError.set(detail);
        },
      });
  }

  // 🔹 [Oscar Herrera] Reinicia los tres formularios hijos para registrar una nueva remesa.
  resetForm(): void {
    this.createdShipment.set(null);
    this.apiError.set(null);
    this.senderForm().reset();
    this.recipientForm().reset();
    this.packageForm().reset();
  }

  // 🔹 [Oscar Herrera] Consulta el listado de ciudades capitales desde GET /api/cities.
  private loadCities(): void {
    this.shipmentsApi.listCities().subscribe({
      next: (data) => this.cities.set(data),
      error: () => this.apiError.set('No se pudo cargar el catálogo de ciudades.'),
    });
  }

  // 🔹 [Oscar Herrera] Consulta los límites de volumen y valor declarado desde GET /api/parameters.
  private loadParameters(): void {
    this.shipmentsApi.listParameters().subscribe({
      next: (data) => this.parameters.set(data),
      error: () => this.apiError.set('No se pudieron cargar los límites y parámetros de envío.'),
    });
  }

  // 🔹 [Oscar Herrera] Ejecuta un polling ligero cada 10 segundos (con limpieza automática) para reflejar cambios en BD sin recargar.
  private startParametersPolling(): void {
    interval(10_000)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe(() => this.loadParameters());
  }
}
