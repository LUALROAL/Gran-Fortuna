// src/app/components/menu-list/menu-list.component.ts
import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { MenuService } from '../../../services/menu-services/menu.service';
import { Menu } from '../../../models/menu-models/menu.model';


@Component({
  selector: 'app-menu-list',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './menu-list.component.html',
  styleUrl: './menu-list.component.css'
})
export class MenuListComponent implements OnInit {
  menus: Menu[] = [];
  isLoading: boolean = false;
  errorMessage: string = '';

  constructor(
    private menuService: MenuService,
    private router: Router
  ) { }

  ngOnInit(): void {
    this.cargarMenus();
  }

  cargarMenus(): void {
    this.isLoading = true;
    this.errorMessage = '';

    this.menuService.obtenerMenus().subscribe({
      next: (response) => {
        this.isLoading = false;
        if (response.success) {
          this.menus = response.data;
        } else {
          this.errorMessage = response.message;
        }
      },
      error: (error) => {
        this.isLoading = false;
        this.errorMessage = 'Error al cargar los menús';
        console.error('Error:', error);
      }
    });
  }

  crearMenu(): void {
    this.router.navigate(['/admin/menus/nuevo']);
  }

  editarMenu(menuId: number): void {
    this.router.navigate(['/admin/menus/editar', menuId]);
  }

  eliminarMenu(menu: Menu): void {
    if (confirm(`¿Estás seguro de eliminar el menú "${menu.nombre}"?`)) {
      this.menuService.eliminarMenu(menu.menuId).subscribe({
        next: (response) => {
          if (response.success) {
            this.cargarMenus(); // Recargar la lista
            alert('Menú eliminado correctamente');
          } else {
            alert('Error al eliminar el menú: ' + response.message);
          }
        },
        error: (error) => {
          alert('Error al eliminar el menú');
          console.error('Error:', error);
        }
      });
    }
  }

  cambiarDisponibilidad(menu: Menu): void {
    const nuevaDisponibilidad = !menu.disponible;
    const accion = nuevaDisponibilidad ? 'habilitar' : 'deshabilitar';

    if (confirm(`¿Estás seguro de ${accion} el menú "${menu.nombre}"?`)) {
      this.menuService.cambiarDisponibilidad(menu.menuId, nuevaDisponibilidad).subscribe({
        next: (response) => {
          if (response.success) {
            menu.disponible = nuevaDisponibilidad; // Actualizar localmente
            alert(`Menú ${accion}do correctamente`);
          } else {
            alert('Error al cambiar disponibilidad: ' + response.message);
          }
        },
        error: (error) => {
          alert('Error al cambiar disponibilidad');
          console.error('Error:', error);
        }
      });
    }
  }

  volverAlDashboard(): void {
    this.router.navigate(['/admin-dashboard']);
  }
}
