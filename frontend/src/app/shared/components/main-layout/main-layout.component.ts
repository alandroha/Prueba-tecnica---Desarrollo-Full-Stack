import { Component, inject, signal } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { AuthStore } from '../../../core/auth/auth.store';

@Component({
  selector: 'app-main-layout',
  standalone: true,
  imports: [RouterOutlet, RouterLink, RouterLinkActive],
  templateUrl: './main-layout.component.html',
  styleUrl: './main-layout.component.scss',
})
export class MainLayoutComponent {
  readonly authStore = inject(AuthStore);
  readonly isMobileMenuOpen = signal(false);

  // 🔹 [Oscar Herrera] Alterna la visibilidad de la barra lateral en dispositivos móviles.
  toggleMobileMenu(): void {
    this.isMobileMenuOpen.update((open) => !open);
  }

  // 🔹 [Oscar Herrera] Cierra la barra lateral móvil al seleccionar un ítem o tocar el fondo.
  closeMobileMenu(): void {
    this.isMobileMenuOpen.set(false);
  }

  // 🔹 [Oscar Herrera] Cierra la sesión actual del usuario y redirige al Login.
  logout(): void {
    this.authStore.logout();
  }
}
