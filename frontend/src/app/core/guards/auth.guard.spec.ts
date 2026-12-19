import { signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { ActivatedRouteSnapshot, Router, RouterStateSnapshot, UrlTree, provideRouter } from '@angular/router';
import { AuthStore } from '../auth/auth.store';
import { authGuard, guestGuard } from './auth.guard';

describe('authGuard & guestGuard', () => {
  let isAuthenticatedSignal: ReturnType<typeof signal<boolean>>;
  let router: Router;
  const dummyRoute = {} as ActivatedRouteSnapshot;
  const dummyState = {} as RouterStateSnapshot;

  beforeEach(() => {
    isAuthenticatedSignal = signal(false);

    TestBed.configureTestingModule({
      providers: [
        provideRouter([]),
        {
          provide: AuthStore,
          useValue: {
            isAuthenticated: isAuthenticatedSignal.asReadonly(),
            logout: () => {},
          },
        },
      ],
    });

    router = TestBed.inject(Router);
  });

  it('authGuard permite acceso cuando el usuario está autenticado', () => {
    isAuthenticatedSignal.set(true);
    const result = TestBed.runInInjectionContext(() => authGuard(dummyRoute, dummyState));
    expect(result).toBe(true);
  });

  it('authGuard redirige a /login cuando no hay sesión', () => {
    isAuthenticatedSignal.set(false);
    const result = TestBed.runInInjectionContext(() => authGuard(dummyRoute, dummyState));
    expect(result instanceof UrlTree).toBe(true);
    expect(router.serializeUrl(result as UrlTree)).toBe('/login');
  });

  it('guestGuard redirige a /dashboard cuando ya hay sesión', () => {
    isAuthenticatedSignal.set(true);
    const result = TestBed.runInInjectionContext(() => guestGuard(dummyRoute, dummyState));
    expect(result instanceof UrlTree).toBe(true);
    expect(router.serializeUrl(result as UrlTree)).toBe('/dashboard');
  });
});
