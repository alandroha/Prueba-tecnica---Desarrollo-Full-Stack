import { Component, computed, inject, signal } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { AuthStore } from '../../core/auth/auth.store';

@Component({
  selector: 'app-login-page',
  standalone: true,
  imports: [ReactiveFormsModule],
  templateUrl: './login.page.html',
  styleUrl: './login.page.scss',
})
export class LoginPage {
  private readonly fb = inject(FormBuilder);
  readonly authStore = inject(AuthStore);

  readonly showPassword = signal(false);

  readonly loginForm = this.fb.nonNullable.group({
    username: ['', [Validators.required, Validators.minLength(3)]],
    password: ['', [Validators.required]],
  });

  private readonly formStatus = toSignal(this.loginForm.statusChanges, {
    initialValue: this.loginForm.status,
  });

  readonly canSubmit = computed(
    () => this.formStatus() === 'VALID' && !this.authStore.isLoading()
  );

  // 🔹 [Oscar Herrera] Limpia mensajes de error previos cuando el usuario modifica o autocompleta los campos.
  onFieldInput(): void {
    if (this.authStore.errorMessage()) {
      this.authStore.clearError();
    }
  }

  // 🔹 [Oscar Herrera] Alterna la visibilidad de la contraseña en el campo de entrada.
  togglePasswordVisibility(): void {
    this.showPassword.update((current) => !current);
  }

  // 🔹 [Oscar Herrera] Valida el formulario de inicio de sesión y delega la autenticación al AuthStore.
  submit(): void {
    if (this.loginForm.invalid) {
      this.loginForm.markAllAsTouched();
      return;
    }

    const { username, password } = this.loginForm.getRawValue();
    this.authStore.login({ username: username.trim(), password });
  }
}
