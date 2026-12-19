export interface LoginRequest {
  username: string;
  password: string;
}

export interface LoginResponse {
  accessToken: string;
  tokenType: string;
  expiresAtUtc: string;
  username: string;
  nombreCompleto: string;
  rol: string;
}

export interface AuthUser {
  username: string;
  nombreCompleto: string;
  rol: string;
  expiresAtUtc: string;
}
