import { signal } from '@angular/core';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { AuthStore } from '../../core/auth/auth.store';
import { LoginPage } from './login.page';

describe('LoginPage', () => {
  let fixture: ComponentFixture<LoginPage>;
  let component: LoginPage;
  let loginSpy: ReturnType<typeof vi.fn>;
  let clearErrorSpy: ReturnType<typeof vi.fn>;

  beforeEach(async () => {
    loginSpy = vi.fn();
    clearErrorSpy = vi.fn();

    await TestBed.configureTestingModule({
      imports: [LoginPage],
      providers: [
        {
          provide: AuthStore,
          useValue: {
            isLoading: signal(false).asReadonly(),
            errorMessage: signal<string | null>('Error previo').asReadonly(),
            login: loginSpy,
            clearError: clearErrorSpy,
          },
        },
      ],
    }).compileComponents();

    fixture = TestBed.createComponent(LoginPage);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('alterna la visibilidad de contraseña y valida antes de enviar', () => {
    expect(component.showPassword()).toBe(false);
    component.togglePasswordVisibility();
    expect(component.showPassword()).toBe(true);

    component.onFieldInput();
    expect(clearErrorSpy).toHaveBeenCalledTimes(1);

    component.loginForm.setValue({ username: '', password: '' });
    component.submit();
    expect(loginSpy).not.toHaveBeenCalled();

    component.loginForm.setValue({ username: 'operador.logistica', password: 'Logistica2026!' });
    component.submit();
    expect(loginSpy).toHaveBeenCalledWith({
      username: 'operador.logistica',
      password: 'Logistica2026!',
    });
  });
});
