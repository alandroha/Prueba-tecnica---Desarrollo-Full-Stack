import { CurrencyPipe, DatePipe } from '@angular/common';
import { Component, input, output } from '@angular/core';
import { InvoiceDocument } from '../../../models/billing.models';

@Component({
  selector: 'app-invoice-modal',
  standalone: true,
  imports: [CurrencyPipe, DatePipe],
  templateUrl: './invoice-modal.component.html',
  styleUrl: './invoice-modal.component.scss',
})
export class InvoiceModalComponent {
  readonly invoice = input<InvoiceDocument | null>(null);
  readonly closed = output<void>();

  // 🔹 [Oscar Herrera] Dispara el diálogo nativo de impresión del navegador para imprimir o guardar en PDF la factura.
  printDocument(): void {
    window.print();
  }

  // 🔹 [Oscar Herrera] Emite el evento de cierre del modal de factura.
  close(): void {
    this.closed.emit();
  }
}
