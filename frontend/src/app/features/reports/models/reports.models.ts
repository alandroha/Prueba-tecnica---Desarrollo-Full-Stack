export interface SalesReportItem {
  waybillNumber: number;
  createdAt: string;
  senderCityCode: string;
  senderCityName: string;
  senderDepartment: string;
  senderAddress: string;
  recipientCityCode: string;
  recipientCityName: string;
  recipientDepartment: string;
  recipientAddress: string;
  weightKg: number;
  declaredValue: number;
  totalAmount: number;
}
