// src/app/models/login-response.model.ts
export interface LoginResponse {
  usuarioId: number;
  nombre: string;
  email: string;
  rol: string;
  token: string;
  expiration: string;
}
