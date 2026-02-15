// src/app/components/admin-dashboard/admin-dashboard.component.ts
import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { AuthService } from '../../../services/auth-services/auth.service';


@Component({
  selector: 'app-admin-dashboard',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './admin-dashboard.component.html',
  styleUrl: './admin-dashboard.component.css'
})
export class AdminDashboardComponent implements OnInit {
  user: any = null;
  stats = {
    totalMenus: 0,
    totalCategorias: 0,
    totalUsuarios: 0,
    ventasHoy: 0
  };

  modules = [
    {
      title: '🍽️ Gestión de Menús',
      description: 'Administra los platos del restaurante',
      route: '/admin/menus',
      icon: 'restaurant',
      color: '#28a745'
    },
    {
      title: '📁 Categorías',
      description: 'Gestiona categorías de menús',
      route: '/admin/categorias',
      icon: 'category',
      color: '#007bff'
    },
    {
      title: '👥 Usuarios',
      description: 'Administra usuarios del sistema',
      route: '/admin/usuarios',
      icon: 'people',
      color: '#6f42c1'
    },
    {
      title: '📊 Reportes',
      description: 'Genera reportes de ventas',
      route: '/admin/reportes',
      icon: 'analytics',
      color: '#fd7e14'
    },
    {
      title: '🛒 Órdenes',
      description: 'Gestiona pedidos del día',
      route: '/admin/ordenes',
      icon: 'receipt',
      color: '#e83e8c'
    },
    {
      title: '🏢 Mesas',
      description: 'Administra mesas del restaurante',
      route: '/admin/mesas',
      icon: 'table_restaurant',
      color: '#20c997'
    }
  ];

  constructor(
    private authService: AuthService,
    private router: Router
  ) { }

  ngOnInit(): void {
    this.user = this.authService.getUser();
    if (!this.user) {
      this.router.navigate(['/admin-login']);
      return;
    }

    this.cargarEstadisticas();
  }

  cargarEstadisticas(): void {
    // Por ahora son datos de ejemplo, luego conectaremos con servicios reales
    this.stats = {
      totalMenus: 15,
      totalCategorias: 4,
      totalUsuarios: 3,
      ventasHoy: 1250000
    };
  }

  navegarAModulo(route: string): void {
    this.router.navigate([route]);
  }

  logout(): void {
    this.authService.logout();
    this.router.navigate(['/admin-login']);
  }

  formatCurrency(amount: number): string {
    return new Intl.NumberFormat('es-CO', {
      style: 'currency',
      currency: 'COP'
    }).format(amount);
  }
}
