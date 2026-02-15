export interface MenuCreate {
  nombre: string;
  descripcion: string;
  precio: number;
  categoriaId: number;
  imagenUrl: string;
  disponible: boolean;
}
