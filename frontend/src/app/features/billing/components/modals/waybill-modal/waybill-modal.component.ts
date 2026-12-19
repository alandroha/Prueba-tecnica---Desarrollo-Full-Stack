import { CurrencyPipe, DatePipe, DecimalPipe } from '@angular/common';
import { Component, input, output } from '@angular/core';
import { WaybillDocument } from '../../../models/billing.models';

@Component({
  selector: 'app-waybill-modal',
  standalone: true,
  imports: [CurrencyPipe, DecimalPipe, DatePipe],
  templateUrl: './waybill-modal.component.html',
  styleUrl: './waybill-modal.component.scss',
})
export class WaybillModalComponent {
  readonly waybill = input<WaybillDocument | null>(null);
  readonly closed = output<void>();

  // 🔹 [Oscar Herrera] Dispara el diálogo nativo de impresión del navegador para imprimir o guardar en PDF la remesa.
  printDocument(): void {
    window.print();
  }

  // 🔹 [Oscar Herrera] Emite el evento de cierre del modal de remesa.
  close(): void {
    this.closed.emit();
  }
}
