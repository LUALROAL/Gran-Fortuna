// src/app/components/categoria-form/categoria-form.component.ts
import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { CategoriaService } from '../../../services/menu-services/categoria.service';
import { CategoriaCreate, CategoriaUpdate } from '../../../models/menu-models/categoria-menu.model';

@Component({
  selector: 'app-categoria-form',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './categoria-form.component.html',
  styleUrl: './categoria-form.component.css'
})
export class CategoriaFormComponent implements OnInit {
  categoria: CategoriaCreate = {
    nombre: '',
    descripcion: '',
    tipoCliente: 'General',
    activo: true
  };

  tiposCliente = ['Adulto', 'Niño', 'General'];
  isEdit: boolean = false;
  categoriaId: number = 0;
  isLoading: boolean = false;
  isSubmitting: boolean = false;
  errorMessage: string = '';

  constructor(
    private categoriaService: CategoriaService,
    private route: ActivatedRoute,
    private router: Router
  ) { }

  ngOnInit(): void {
    this.route.params.subscribe(params => {
      if (params['id']) {
        this.isEdit = true;
        this.categoriaId = +params['id'];
        this.cargarCategoria();
      }
    });
  }

  cargarCategoria(): void {
    this.isLoading = true;
    this.categoriaService.obtenerCategoriaPorId(this.categoriaId).subscribe({
      next: (response) => {
        this.isLoading = false;
        if (response.success) {
          const categoriaData = response.data;
          this.categoria = {
            nombre: categoriaData.nombre,
            descripcion: categoriaData.descripcion,
            tipoCliente: categoriaData.tipoCliente,
            activo: categoriaData.activo
          };
        } else {
          this.errorMessage = 'Error al cargar la categoría';
        }
      },
      error: (error) => {
        this.isLoading = false;
        this.errorMessage = 'Error al cargar la categoría';
        console.error('Error:', error);
      }
    });
  }

  onSubmit(): void {
    if (!this.validarFormulario()) return;

    this.isSubmitting = true;
    this.errorMessage = '';

    if (this.isEdit) {
      this.actualizarCategoria();
    } else {
      this.crearCategoria();
    }
  }

  crearCategoria(): void {
    this.categoriaService.crearCategoria(this.categoria).subscribe({
      next: (response) => {
        this.isSubmitting = false;
        if (response.success) {
          alert('Categoría creada exitosamente');
          this.router.navigate(['/admin/categorias']);
        } else {
          this.errorMessage = response.message;
        }
      },
      error: (error) => {
        this.isSubmitting = false;
        this.errorMessage = 'Error al crear la categoría';
        console.error('Error:', error);
      }
    });
  }

  actualizarCategoria(): void {
    this.categoriaService.actualizarCategoria(this.categoriaId, this.categoria as CategoriaUpdate).subscribe({
      next: (response) => {
        this.isSubmitting = false;
        if (response.success) {
          alert('Categoría actualizada exitosamente');
          this.router.navigate(['/admin/categorias']);
        } else {
          this.errorMessage = response.message;
        }
      },
      error: (error) => {
        this.isSubmitting = false;
        this.errorMessage = 'Error al actualizar la categoría';
        console.error('Error:', error);
      }
    });
  }

  validarFormulario(): boolean {
    if (!this.categoria.nombre.trim()) {
      this.errorMessage = 'El nombre es requerido';
      return false;
    }
    if (!this.categoria.tipoCliente) {
      this.errorMessage = 'Debe seleccionar un tipo de cliente';
      return false;
    }
    return true;
  }

  cancelar(): void {
    this.router.navigate(['/admin/categorias']);
  }
}
