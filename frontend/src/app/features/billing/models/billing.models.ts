export interface BillingParticipant {
  documentType: string;
  documentNumber: string;
  fullName: string;
  cityCode: string;
  cityName: string;
  department: string;
  address: string;
  phone: string;
}

export interface WaybillDocument {
  waybillNumber: number;
  createdAt: string;
  sender: BillingParticipant;
  recipient: BillingParticipant;
  weightKg: number;
  lengthM: number;
  widthM: number;
  heightM: number;
  volumeM3: number;
  declaredValue: number;
}

export interface InvoiceDocument {
  invoiceNumber: string;
  waybillNumber: number;
  issuedAt: string;
  billedTo: BillingParticipant;
  originCityName: string;
  destinationCityName: string;
  grossValue: number;
  appliedSurchargePercentage: number;
  declaredValueCharge: number;
  subtotal: number;
  appliedVatPercentage: number;
  vatAmount: number;
  totalAmount: number;
}
