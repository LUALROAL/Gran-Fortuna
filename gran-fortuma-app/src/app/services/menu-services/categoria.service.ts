import { CategoriaMenu, CategoriaCreate, CategoriaUpdate } from './../../models/menu-models/categoria-menu.model';
import { ApiResponse } from './../../models/api-response.model';
// src/app/services/categoria.service.ts
import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';



@Injectable({
  providedIn: 'root'
})
export class CategoriaService {
  private apiUrl = 'http://localhost:5245/api';

  constructor(private http: HttpClient) { }

  // Categorías
  obtenerCategorias(): Observable<ApiResponse<CategoriaMenu[]>> {
    return this.http.get<ApiResponse<CategoriaMenu[]>>(`${this.apiUrl}/categorias`);
  }

  obtenerCategoriaPorId(id: number): Observable<ApiResponse<CategoriaMenu>> {
    return this.http.get<ApiResponse<CategoriaMenu>>(`${this.apiUrl}/categorias/${id}`);
  }

  obtenerCategoriasPorTipo(tipoCliente: string): Observable<ApiResponse<CategoriaMenu[]>> {
    return this.http.get<ApiResponse<CategoriaMenu[]>>(`${this.apiUrl}/categorias/tipo/${tipoCliente}`);
  }

  obtenerCategoriasActivas(): Observable<ApiResponse<CategoriaMenu[]>> {
    return this.http.get<ApiResponse<CategoriaMenu[]>>(`${this.apiUrl}/categorias/activas`);
  }

  crearCategoria(categoria: CategoriaCreate): Observable<ApiResponse<CategoriaMenu>> {
    return this.http.post<ApiResponse<CategoriaMenu>>(`${this.apiUrl}/categorias`, categoria);
  }

  actualizarCategoria(id: number, categoria: CategoriaUpdate): Observable<ApiResponse<CategoriaMenu>> {
    return this.http.put<ApiResponse<CategoriaMenu>>(`${this.apiUrl}/categorias/${id}`, categoria);
  }

  eliminarCategoria(id: number): Observable<ApiResponse<boolean>> {
    return this.http.delete<ApiResponse<boolean>>(`${this.apiUrl}/categorias/${id}`);
  }

  cambiarEstado(id: number, activo: boolean): Observable<ApiResponse<boolean>> {
    return this.http.patch<ApiResponse<boolean>>(`${this.apiUrl}/categorias/${id}/estado`, activo);
  }
}
