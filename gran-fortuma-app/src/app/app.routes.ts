import { Routes } from '@angular/router';
import { MenuListComponent } from './components/admin-components/menu-list/menu-list.component';
import { MenuFormComponent } from './components/admin-components/menu-form/menu-form.component';
import { AdminDashboardComponent } from './components/admin-components/admin-dashboard/admin-dashboard.component';

export const routes: Routes = [
  { path: '', loadComponent: () => import('./components/home/home.component').then(c => c.HomeComponent) },
  { path: 'admin-login', loadComponent: () => import('./components/admin-login/admin-login.component').then(c => c.AdminLoginComponent) },
  { path: 'kids-zone', loadComponent: () => import('./components/kids-zone/kids-zone.component').then(c => c.KidsZoneComponent) },
  { path: 'normal-client', loadComponent: () => import('./components/normal-client/normal-client.component').then(c => c.NormalClientComponent) },

  { path: 'admin/menus', component: MenuListComponent },
  { path: 'admin/menus/nuevo', component: MenuFormComponent },
  { path: 'admin/menus/editar/:id', component: MenuFormComponent },
  { path: 'admin/categorias', loadComponent: () => import('./components/admin-components/categoria-list/categoria-list.component').then(c => c.CategoriaListComponent) },
  { path: 'admin/categorias/nuevo', loadComponent: () => import('./components/admin-components/categoria-form/categoria-form.component').then(c => c.CategoriaFormComponent) },
  { path: 'admin/categorias/editar/:id', loadComponent: () => import('./components/admin-components/categoria-form/categoria-form.component').then(c => c.CategoriaFormComponent) },
  { path: 'admin-dashboard', component: AdminDashboardComponent }, // Ruta para el panel de administración
  { path: '**', redirectTo: '' }
];
