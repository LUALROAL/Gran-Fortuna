import { CategoriaService } from './../../../services/menu-services/categoria.service';
// src/app/components/categoria-list/categoria-list.component.ts
import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { CategoriaMenu } from '../../../models/menu-models/categoria-menu.model';

@Component({
  selector: 'app-categoria-list',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './categoria-list.component.html',
  styleUrl: './categoria-list.component.css'
})
export class CategoriaListComponent implements OnInit {
  categorias: CategoriaMenu[] = [];
  isLoading: boolean = false;
  errorMessage: string = '';

  constructor(
    private categoriaService: CategoriaService,
    private router: Router
  ) { }

  ngOnInit(): void {
    this.cargarCategorias();
  }

  cargarCategorias(): void {
    this.isLoading = true;
    this.errorMessage = '';

    this.categoriaService.obtenerCategorias().subscribe({
      next: (response) => {
        this.isLoading = false;
        if (response.success) {
          this.categorias = response.data;
        } else {
          this.errorMessage = response.message;
        }
      },
      error: (error) => {
        this.isLoading = false;
        this.errorMessage = 'Error al cargar las categorías';
        console.error('Error:', error);
      }
    });
  }

  crearCategoria(): void {
    this.router.navigate(['/admin/categorias/nuevo']);
  }

  editarCategoria(categoriaId: number): void {
    this.router.navigate(['/admin/categorias/editar', categoriaId]);
  }

  eliminarCategoria(categoria: CategoriaMenu): void {
    if (confirm(`¿Estás seguro de eliminar la categoría "${categoria.nombre}"?`)) {
      this.categoriaService.eliminarCategoria(categoria.categoriaId).subscribe({
        next: (response) => {
          if (response.success) {
            this.cargarCategorias(); // Recargar la lista
            alert('Categoría eliminada correctamente');
          } else {
            alert('Error al eliminar la categoría: ' + response.message);
          }
        },
        error: (error) => {
          alert('Error al eliminar la categoría');
          console.error('Error:', error);
        }
      });
    }
  }

  cambiarEstado(categoria: CategoriaMenu): void {
    const nuevoEstado = !categoria.activo;
    const accion = nuevoEstado ? 'activar' : 'desactivar';

    if (confirm(`¿Estás seguro de ${accion} la categoría "${categoria.nombre}"?`)) {
      this.categoriaService.cambiarEstado(categoria.categoriaId, nuevoEstado).subscribe({
        next: (response) => {
          if (response.success) {
            categoria.activo = nuevoEstado; // Actualizar localmente
            alert(`Categoría ${accion}da correctamente`);
          } else {
            alert('Error al cambiar estado: ' + response.message);
          }
        },
        error: (error) => {
          alert('Error al cambiar estado');
          console.error('Error:', error);
        }
      });
    }
  }

  volverAlDashboard(): void {
    this.router.navigate(['/admin-dashboard']);
  }

  getTipoClienteColor(tipoCliente: string): string {
    switch (tipoCliente) {
      case 'Adulto': return '#e74c3c';
      case 'Niño': return '#3498db';
      case 'General': return '#2ecc71';
      default: return '#95a5a6';
    }
  }
}
