import { Component, inject, signal } from '@angular/core';
import { AuthApiService } from '../../core/auth/auth-api.service';
import { AuthStore } from '../../core/auth/auth.store';

@Component({
  selector: 'app-dashboard-page',
  standalone: true,
  templateUrl: './dashboard.page.html',
  styleUrl: './dashboard.page.scss',
})
export class DashboardPage {
  readonly authStore = inject(AuthStore);
  private readonly authApi = inject(AuthApiService);

  readonly sessionVerifiedMessage = signal<string | null>(null);

  // 🔹 [Oscar Herrera] Prueba el Interceptor HTTP llamando al endpoint protegido /api/auth/me con el Bearer JWT.
  verifySessionWithBackend(): void {
    this.sessionVerifiedMessage.set(null);
    this.authApi.getCurrentUser().subscribe({
      next: (user) => {
        this.sessionVerifiedMessage.set(
          `Token válido en backend para ${user.nombreCompleto} (${user.rol}).`
        );
      },
    });
  }

  // 🔹 [Oscar Herrera] Cierra la sesión actual delegando al AuthStore.
  logout(): void {
    this.authStore.logout();
  }
}
