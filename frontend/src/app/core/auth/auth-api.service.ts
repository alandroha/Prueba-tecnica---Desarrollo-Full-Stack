import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { API_CONFIG } from '../services/api.config';
import { LoginRequest, LoginResponse } from './auth.models';

@Injectable({ providedIn: 'root' })
export class AuthApiService {
  private readonly http = inject(HttpClient);
  private readonly authUrl = `${API_CONFIG.baseUrl}/auth`;

  // 🔹 [Oscar Herrera] Envía las credenciales al endpoint de autenticación del backend para obtener el JWT.
  login(request: LoginRequest): Observable<LoginResponse> {
    return this.http.post<LoginResponse>(`${this.authUrl}/login`, request);
  }

  // 🔹 [Oscar Herrera] Consulta el endpoint protegido /me para validar la sesión y obtener los claims del usuario.
  getCurrentUser(): Observable<{ id: string; username: string; nombreCompleto: string; rol: string }> {
    return this.http.get<{ id: string; username: string; nombreCompleto: string; rol: string }>(`${this.authUrl}/me`);
  }
}
