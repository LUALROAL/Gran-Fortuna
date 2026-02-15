// src/app/models/categoria-menu.model.ts
export interface CategoriaMenu {
  categoriaId: number;
  nombre: string;
  descripcion: string;
  tipoCliente: string;
  activo: boolean;
}

export interface CategoriaCreate {
  nombre: string;
  descripcion: string;
  tipoCliente: string;
  activo: boolean;
}

export interface CategoriaUpdate {
  nombre?: string;
  descripcion?: string;
  tipoCliente?: string;
  activo?: boolean;
}
