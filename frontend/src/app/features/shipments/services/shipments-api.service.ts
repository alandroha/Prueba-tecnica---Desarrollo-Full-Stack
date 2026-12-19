import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { API_CONFIG } from '../../../core/services/api.config';
import {
  CityItem,
  CreateShipmentPayload,
  CreateShipmentResult,
  LiquidationParametersConfig,
} from '../models/shipment.models';

@Injectable({ providedIn: 'root' })
export class ShipmentsApiService {
  private readonly http = inject(HttpClient);

  // 🔹 [Oscar Herrera] Consulta el catálogo de ciudades capitales activas desde GET /api/cities.
  listCities(): Observable<CityItem[]> {
    return this.http.get<CityItem[]>(`${API_CONFIG.baseUrl}/cities`);
  }

  // 🔹 [Oscar Herrera] Consulta los límites (volumen, valor declarado) y parámetros tarifarios vigentes desde GET /api/parameters.
  listParameters(): Observable<LiquidationParametersConfig> {
    return this.http.get<LiquidationParametersConfig>(`${API_CONFIG.baseUrl}/parameters`);
  }

  // 🔹 [Oscar Herrera] Envía el registro del envío al backend (POST /api/shipments) y retorna la remesa liquidada.
  createShipment(payload: CreateShipmentPayload): Observable<CreateShipmentResult> {
    return this.http.post<CreateShipmentResult>(`${API_CONFIG.baseUrl}/shipments`, payload);
  }
}
