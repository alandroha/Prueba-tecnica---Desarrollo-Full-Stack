export type DocumentTypeOption = 'CC' | 'CE' | 'NIT' | 'Pasaporte';

export interface CityItem {
  code: string;
  name: string;
  department: string;
}

export interface DeclaredValueRangeItem {
  code: string;
  minValue: number;
  maxValue: number;
  surchargePercentage: number;
}

export interface LiquidationParametersConfig {
  baseRate: number;
  baseWeightKg: number;
  additionalKgRate: number;
  maxDeclaredValue: number;
  maxVolumeM3: number;
  vatPercentage: number;
  declaredValueRanges: DeclaredValueRangeItem[];
}

export interface ParticipantPayload {
  documentType: DocumentTypeOption;
  documentNumber: string;
  firstName: string;
  middleName: string | null;
  lastName: string;
  secondLastName: string | null;
  cityCode: string;
  address: string;
  phone: string;
}

export interface PackagePayload {
  lengthM: number;
  widthM: number;
  heightM: number;
  weightKg: number;
  declaredValue: number;
}

export interface CreateShipmentPayload {
  sender: ParticipantPayload;
  recipient: ParticipantPayload;
  package: PackagePayload;
}

export interface CreateShipmentResult {
  id: string;
  waybillNumber: number;
  createdAt: string;
  sender: ParticipantPayload;
  recipient: ParticipantPayload;
  lengthM: number;
  widthM: number;
  heightM: number;
  volumeM3: number;
  weightKg: number;
  declaredValue: number;
  grossValue: number;
  appliedSurchargePercentage: number;
  declaredValueCharge: number;
  subtotal: number;
  appliedVatPercentage: number;
  vatAmount: number;
  totalAmount: number;
}
