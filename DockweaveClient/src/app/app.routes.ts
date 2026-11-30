import { Routes } from '@angular/router';
import { Permissions } from './core/constants/permissions';
import { authGuard, guestGuard } from './core/guards/auth.guard';
import { permissionGuard } from './core/guards/permission.guard';

export const routes: Routes = [
  { path: 'login', canActivate: [guestGuard], loadComponent: () => import('./features/auth/login/login.component').then((m) => m.LoginComponent) },
  { path: 'register', canActivate: [guestGuard], loadComponent: () => import('./features/auth/register/register.component').then((m) => m.RegisterComponent) },
  { path: 'confirm-email', loadComponent: () => import('./features/auth/confirm-email/confirm-email.component').then((m) => m.ConfirmEmailComponent) },
  {
    path: '',
    canActivate: [authGuard],
    loadComponent: () => import('./layout/shell/shell.component').then((m) => m.ShellComponent),
    children: [
      { path: '', pathMatch: 'full', redirectTo: 'dashboard' },
      { path: 'dashboard', loadComponent: () => import('./features/dashboard/dashboard.component').then((m) => m.DashboardComponent) },
      {
        path: 'profile',
        canActivate: [permissionGuard(Permissions.ProfileView)],
        loadComponent: () => import('./features/profile/profile.component').then((m) => m.ProfileComponent)
      },
      {
        path: 'maps',
        canActivate: [permissionGuard(Permissions.LocationView)],
        loadComponent: () => import('./features/maps/maps.component').then((m) => m.MapsComponent)
      },
      {
        path: 'admin',
        canActivate: [permissionGuard(Permissions.UsersView)],
        loadComponent: () => import('./features/admin/admin.component').then((m) => m.AdminComponent)
      }
    ]
  },
  { path: '403', loadComponent: () => import('./features/errors/error-page.component').then((m) => m.ErrorPageComponent), data: { code: '403' } },
  { path: '500', loadComponent: () => import('./features/errors/error-page.component').then((m) => m.ErrorPageComponent), data: { code: '500' } },
  { path: '**', loadComponent: () => import('./features/errors/error-page.component').then((m) => m.ErrorPageComponent), data: { code: '404' } }
];
