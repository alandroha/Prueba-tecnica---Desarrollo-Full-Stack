import { HttpErrorResponse } from '@angular/common/http';
import { computed, effect, inject, Injectable, signal } from '@angular/core';
import { Router } from '@angular/router';
import { catchError, finalize, tap, throwError } from 'rxjs';
import { AuthApiService } from './auth-api.service';
import { AuthUser, LoginRequest, LoginResponse } from './auth.models';

const TOKEN_STORAGE_KEY = 'logistics_jwt_token';
const USER_STORAGE_KEY = 'logistics_auth_user';

@Injectable({ providedIn: 'root' })
export class AuthStore {
  private readonly authApi = inject(AuthApiService);
  private readonly router = inject(Router);

  private readonly _token = signal<string | null>(this.readStoredToken());
  private readonly _user = signal<AuthUser | null>(this.readStoredUser());
  private readonly _isLoading = signal(false);
  private readonly _errorMessage = signal<string | null>(null);

  readonly token = this._token.asReadonly();
  readonly user = this._user.asReadonly();
  readonly isLoading = this._isLoading.asReadonly();
  readonly errorMessage = this._errorMessage.asReadonly();
  readonly isAuthenticated = computed(() => {
    const token = this._token();
    const user = this._user();
    if (!token || !user) return false;
    return new Date(user.expiresAtUtc).getTime() > Date.now();
  });

  // 🔹 [Oscar Herrera] Sincroniza reactivamente el token y el usuario autenticado con sessionStorage mediante effect().
  constructor() {
    effect(() => {
      const currentToken = this._token();
      const currentUser = this._user();

      if (currentToken && currentUser) {
        sessionStorage.setItem(TOKEN_STORAGE_KEY, currentToken);
        sessionStorage.setItem(USER_STORAGE_KEY, JSON.stringify(currentUser));
      } else {
        sessionStorage.removeItem(TOKEN_STORAGE_KEY);
        sessionStorage.removeItem(USER_STORAGE_KEY);
      }
    });
  }

  // 🔹 [Oscar Herrera] Ejecuta el inicio de sesión, almacena el JWT en Signals y redirige al dashboard.
  login(request: LoginRequest): void {
    this._isLoading.set(true);
    this._errorMessage.set(null);

    this.authApi
      .login(request)
      .pipe(
        tap((response: LoginResponse) => {
          this._token.set(response.accessToken);
          this._user.set({
            username: response.username,
            nombreCompleto: response.nombreCompleto,
            rol: response.rol,
            expiresAtUtc: response.expiresAtUtc,
          });
          void this.router.navigate(['/dashboard']);
        }),
        catchError((error: HttpErrorResponse) => {
          const detail =
            error.error?.detail ||
            error.error?.title ||
            'No fue posible autenticar. Verifica tus credenciales o la conexión con la API.';
          this._errorMessage.set(detail);
          return throwError(() => error);
        }),
        finalize(() => this._isLoading.set(false))
      )
      .subscribe({ error: () => undefined });
  }

  // 🔹 [Oscar Herrera] Limpia el estado de autenticación y redirige a la pantalla de inicio de sesión.
  logout(): void {
    this._token.set(null);
    this._user.set(null);
    this._errorMessage.set(null);
    void this.router.navigate(['/login']);
  }

  // 🔹 [Oscar Herrera] Limpia mensajes de error previos al editar los campos del formulario.
  clearError(): void {
    this._errorMessage.set(null);
  }

  // 🔹 [Oscar Herrera] Recupera el token almacenado en sessionStorage al inicializar la aplicación.
  private readStoredToken(): string | null {
    return sessionStorage.getItem(TOKEN_STORAGE_KEY);
  }

  // 🔹 [Oscar Herrera] Recupera y deserializa los datos del usuario desde sessionStorage de forma segura.
  private readStoredUser(): AuthUser | null {
    const raw = sessionStorage.getItem(USER_STORAGE_KEY);
    if (!raw) return null;
    try {
      return JSON.parse(raw) as AuthUser;
    } catch {
      return null;
    }
  }
}
