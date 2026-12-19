import { TestBed } from '@angular/core/testing';
import { provideRouter, Router } from '@angular/router';
import { of, throwError } from 'rxjs';
import { HttpErrorResponse } from '@angular/common/http';
import { AuthApiService } from './auth-api.service';
import { AuthStore } from './auth.store';

describe('AuthStore', () => {
  let store: AuthStore;
  let router: Router;
  let loginSpy: ReturnType<typeof vi.fn>;

  beforeEach(() => {
    sessionStorage.clear();
    loginSpy = vi.fn().mockReturnValue(
      of({
        accessToken: 'jwt-123',
        tokenType: 'Bearer',
        expiresAtUtc: new Date(Date.now() + 3600_000).toISOString(),
        username: 'operador.logistica',
        nombreCompleto: 'Operador Logístico Prueba',
        rol: 'CoordinadorLogistico',
      })
    );

    TestBed.configureTestingModule({
      providers: [
        provideRouter([]),
        { provide: AuthApiService, useValue: { login: loginSpy } },
      ],
    });

    router = TestBed.inject(Router);
    vi.spyOn(router, 'navigate').mockResolvedValue(true);
    store = TestBed.inject(AuthStore);
  });

  afterEach(() => {
    sessionStorage.clear();
  });

  it('autentica, guarda el token y redirige al dashboard', () => {
    store.login({ username: 'operador.logistica', password: 'Logistica2026!' });

    expect(store.isAuthenticated()).toBe(true);
    expect(store.token()).toBe('jwt-123');
    expect(store.user()?.username).toBe('operador.logistica');
    expect(router.navigate).toHaveBeenCalledWith(['/dashboard']);
  });

  it('guarda mensaje de error cuando falla el login', () => {
    loginSpy.mockReturnValue(
      throwError(() => new HttpErrorResponse({ status: 401, error: { detail: 'Credenciales inválidas' } }))
    );

    store.login({ username: 'operador.logistica', password: 'wrong' });

    expect(store.isAuthenticated()).toBe(false);
    expect(store.errorMessage()).toBe('Credenciales inválidas');
    store.clearError();
    expect(store.errorMessage()).toBeNull();
  });

  it('limpia sesión y redirige a /login en logout()', () => {
    store.login({ username: 'operador.logistica', password: 'Logistica2026!' });
    store.logout();

    expect(store.token()).toBeNull();
    expect(store.user()).toBeNull();
    expect(store.isAuthenticated()).toBe(false);
    expect(router.navigate).toHaveBeenCalledWith(['/login']);
  });
});
