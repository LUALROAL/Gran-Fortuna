export interface Menu {
  menuId: number;
  nombre: string;
  descripcion: string;
  precio: number;
  categoriaId: number;
  categoriaNombre: string;
  imagenUrl: string;
  disponible: boolean;
  fechaCreacion: string;
}
