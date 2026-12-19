import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { catchError, throwError } from 'rxjs';
import { AuthStore } from '../auth/auth.store';

// 🔹 [Oscar Herrera] Interceptor HTTP funcional que adjunta el header Authorization Bearer y redirige al Login ante respuestas 401.
export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const authStore = inject(AuthStore);
  const token = authStore.token();
  const isLoginRequest = req.url.includes('/auth/login');

  const authReq =
    token && !isLoginRequest
      ? req.clone({
        setHeaders: {
          Authorization: `Bearer ${token}`,
        },
      })
      : req;

  return next(authReq).pipe(
    catchError((error: HttpErrorResponse) => {
      if (error.status === 401 && !isLoginRequest) {
        authStore.logout();
      }
      return throwError(() => error);
    })
  );
}