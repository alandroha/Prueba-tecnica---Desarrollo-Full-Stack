import { HttpClient, provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { authInterceptor } from './auth.interceptor';
import { AuthStore } from '../auth/auth.store';

describe('authInterceptor', () => {
  let http: HttpClient;
  let httpMock: HttpTestingController;
  let tokenSignal: ReturnType<typeof signal<string | null>>;
  let logoutCalls: number;

  beforeEach(() => {
    tokenSignal = signal<string | null>('jwt-test-token');
    logoutCalls = 0;

    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(withInterceptors([authInterceptor])),
        provideHttpClientTesting(),
        {
          provide: AuthStore,
          useValue: {
            token: tokenSignal.asReadonly(),
            logout: () => {
              logoutCalls += 1;
            },
          },
        },
      ],
    });

    http = TestBed.inject(HttpClient);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('adjunta Authorization Bearer <token> en peticiones protegidas', () => {
    http.get('http://localhost:5193/api/shipments').subscribe();

    const req = httpMock.expectOne('http://localhost:5193/api/shipments');
    expect(req.request.headers.get('Authorization')).toBe('Bearer jwt-test-token');
    req.flush([]);
  });

  it('no adjunta Authorization en /api/auth/login', () => {
    http.post('http://localhost:5193/api/auth/login', {}).subscribe();

    const req = httpMock.expectOne('http://localhost:5193/api/auth/login');
    expect(req.request.headers.has('Authorization')).toBe(false);
    req.flush({});
  });

  it('llama a logout() ante respuestas HTTP 401', () => {
    http.get('http://localhost:5193/api/reports/sales').subscribe({
      error: () => {
        expect(logoutCalls).toBe(1);
      },
    });

    const req = httpMock.expectOne('http://localhost:5193/api/reports/sales');
    req.flush({ title: 'Unauthorized' }, { status: 401, statusText: 'Unauthorized' });
  });
});
