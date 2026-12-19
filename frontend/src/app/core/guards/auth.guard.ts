import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AuthStore } from '../auth/auth.store';

// 🔹 [Oscar Herrera] Guard funcional (CanActivateFn) que protege rutas privadas verificando si existe un JWT vigente.
export const authGuard: CanActivateFn = () => {
  const authStore = inject(AuthStore);
  const router = inject(Router);

  if (authStore.isAuthenticated()) {
    return true;
  }

  authStore.logout();
  return router.createUrlTree(['/login']);
};

// 🔹 [Oscar Herrera] Guard funcional que evita volver al Login cuando el usuario ya tiene una sesión activa.
export const guestGuard: CanActivateFn = () => {
  const authStore = inject(AuthStore);
  const router = inject(Router);

  if (!authStore.isAuthenticated()) {
    return true;
  }

  return router.createUrlTree(['/dashboard']);
};
