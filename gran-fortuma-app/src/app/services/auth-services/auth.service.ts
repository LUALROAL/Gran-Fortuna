// src/app/services/auth.service.ts
import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, tap } from 'rxjs';
import { ApiResponse } from '../../models/api-response.model';
import { LoginRequest } from '../../models/login-models/login-request.model';
import { LoginResponse } from '../../models/login-models/login-response.model';

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private apiUrl = 'http://localhost:5245/api'; // Ajusta el puerto según tu backend

  constructor(private http: HttpClient) { }

  login(loginRequest: LoginRequest): Observable<ApiResponse<LoginResponse>> {
    return this.http.post<ApiResponse<LoginResponse>>(
      `${this.apiUrl}/auth/login`,
      loginRequest
    ).pipe(
      tap(response => {
        if (response.success && response.data.token) {
          this.saveToken(response.data);
        }
      })
    );
  }

  private saveToken(loginData: LoginResponse): void {
    localStorage.setItem('token', loginData.token);
    localStorage.setItem('user', JSON.stringify({
      usuarioId: loginData.usuarioId,
      nombre: loginData.nombre,
      email: loginData.email,
      rol: loginData.rol
    }));
  }

  getToken(): string | null {
    return localStorage.getItem('token');
  }

  getUser(): any {
    const user = localStorage.getItem('user');
    return user ? JSON.parse(user) : null;
  }

  isLoggedIn(): boolean {
    return !!this.getToken();
  }

  logout(): void {
    localStorage.removeItem('token');
    localStorage.removeItem('user');
  }
}
