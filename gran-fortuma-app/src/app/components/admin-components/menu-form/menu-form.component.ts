// src/app/components/menu-form/menu-form.component.ts
import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { MenuCreate } from '../../../models/menu-models/MenuCreate.model';
import { CategoriaMenu } from '../../../models/menu-models/categoria-menu.model';
import { MenuService } from '../../../services/menu-services/menu.service';
import { MenuUpdate } from '../../../models/menu-models/menuUpdate.model';


@Component({
  selector: 'app-menu-form',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './menu-form.component.html',
  styleUrl: './menu-form.component.css'
})
export class MenuFormComponent implements OnInit {
  menu: MenuCreate = {
    nombre: '',
    descripcion: '',
    precio: 0,
    categoriaId: 0,
    imagenUrl: '',
    disponible: true
  };

  categorias: CategoriaMenu[] = [];
  isEdit: boolean = false;
  menuId: number = 0;
  isLoading: boolean = false;
  isSubmitting: boolean = false;
  errorMessage: string = '';

  constructor(
    private menuService: MenuService,
    private route: ActivatedRoute,
    private router: Router
  ) { }

  ngOnInit(): void {
    this.cargarCategorias();

    this.route.params.subscribe(params => {
      if (params['id']) {
        this.isEdit = true;
        this.menuId = +params['id'];
        this.cargarMenu();
      }
    });
  }

  cargarCategorias(): void {
    this.menuService.obtenerCategorias().subscribe({
      next: (response) => {
        if (response.success) {
          this.categorias = response.data;
        }
      },
      error: (error) => {
        console.error('Error al cargar categorías:', error);
      }
    });
  }

  cargarMenu(): void {
    this.isLoading = true;
    this.menuService.obtenerMenuPorId(this.menuId).subscribe({
      next: (response) => {
        this.isLoading = false;
        if (response.success) {
          const menuData = response.data;
          this.menu = {
            nombre: menuData.nombre,
            descripcion: menuData.descripcion,
            precio: menuData.precio,
            categoriaId: menuData.categoriaId,
            imagenUrl: menuData.imagenUrl,
            disponible: menuData.disponible
          };
        } else {
          this.errorMessage = 'Error al cargar el menú';
        }
      },
      error: (error) => {
        this.isLoading = false;
        this.errorMessage = 'Error al cargar el menú';
        console.error('Error:', error);
      }
    });
  }

  onSubmit(): void {
    if (!this.validarFormulario()) return;

    this.isSubmitting = true;
    this.errorMessage = '';

    if (this.isEdit) {
      this.actualizarMenu();
    } else {
      this.crearMenu();
    }
  }

  crearMenu(): void {
    this.menuService.crearMenu(this.menu).subscribe({
      next: (response) => {
        this.isSubmitting = false;
        if (response.success) {
          alert('Menú creado exitosamente');
          this.router.navigate(['/admin/menus']);
        } else {
          this.errorMessage = response.message;
        }
      },
      error: (error) => {
        this.isSubmitting = false;
        this.errorMessage = 'Error al crear el menú';
        console.error('Error:', error);
      }
    });
  }

  actualizarMenu(): void {
    this.menuService.actualizarMenu(this.menuId, this.menu as MenuUpdate).subscribe({
      next: (response) => {
        this.isSubmitting = false;
        if (response.success) {
          alert('Menú actualizado exitosamente');
          this.router.navigate(['/admin/menus']);
        } else {
          this.errorMessage = response.message;
        }
      },
      error: (error) => {
        this.isSubmitting = false;
        this.errorMessage = 'Error al actualizar el menú';
        console.error('Error:', error);
      }
    });
  }

  validarFormulario(): boolean {
    if (!this.menu.nombre.trim()) {
      this.errorMessage = 'El nombre es requerido';
      return false;
    }
    if (this.menu.precio <= 0) {
      this.errorMessage = 'El precio debe ser mayor a 0';
      return false;
    }
    if (!this.menu.categoriaId) {
      this.errorMessage = 'Debe seleccionar una categoría';
      return false;
    }
    return true;
  }

  cancelar(): void {
    this.router.navigate(['/admin/menus']);
  }
}
