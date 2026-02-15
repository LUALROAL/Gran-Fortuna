// src/app/services/menu.service.ts
import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { ApiResponse } from '../../models/api-response.model';
import { Menu } from '../../models/menu-models/menu.model';
import { MenuCreate } from '../../models/menu-models/MenuCreate.model';
import { MenuUpdate } from '../../models/menu-models/menuUpdate.model';
import { CategoriaMenu } from '../../models/menu-models/categoria-menu.model';


@Injectable({
  providedIn: 'root'
})
export class MenuService {
  private apiUrl = 'http://localhost:5245/api';

  constructor(private http: HttpClient) { }

  // Menús
  obtenerMenus(): Observable<ApiResponse<Menu[]>> {
    return this.http.get<ApiResponse<Menu[]>>(`${this.apiUrl}/menus`);
  }

  obtenerMenuPorId(id: number): Observable<ApiResponse<Menu>> {
    return this.http.get<ApiResponse<Menu>>(`${this.apiUrl}/menus/${id}`);
  }

  obtenerMenusPorCategoria(categoriaId: number): Observable<ApiResponse<Menu[]>> {
    return this.http.get<ApiResponse<Menu[]>>(`${this.apiUrl}/menus/categoria/${categoriaId}`);
  }

  obtenerMenusDisponibles(): Observable<ApiResponse<Menu[]>> {
    return this.http.get<ApiResponse<Menu[]>>(`${this.apiUrl}/menus/disponibles`);
  }

  crearMenu(menu: MenuCreate): Observable<ApiResponse<Menu>> {
    return this.http.post<ApiResponse<Menu>>(`${this.apiUrl}/menus`, menu);
  }

  actualizarMenu(id: number, menu: MenuUpdate): Observable<ApiResponse<Menu>> {
    return this.http.put<ApiResponse<Menu>>(`${this.apiUrl}/menus/${id}`, menu);
  }

  eliminarMenu(id: number): Observable<ApiResponse<boolean>> {
    return this.http.delete<ApiResponse<boolean>>(`${this.apiUrl}/menus/${id}`);
  }

  cambiarDisponibilidad(id: number, disponible: boolean): Observable<ApiResponse<boolean>> {
    return this.http.patch<ApiResponse<boolean>>(`${this.apiUrl}/menus/${id}/disponibilidad`, disponible);
  }

  // Categorías (necesarias para los selects)
  obtenerCategorias(): Observable<ApiResponse<CategoriaMenu[]>> {
  return this.http.get<ApiResponse<CategoriaMenu[]>>(`${this.apiUrl}/categorias`);
}
}
