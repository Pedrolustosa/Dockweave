import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { Role } from '../models/role.model';
import { UserListItem } from '../models/user-list-item.model';
import { API_BASE } from './api-url';

@Injectable({ providedIn: 'root' })
export class AdminService {
  private readonly http = inject(HttpClient);

  users(): Observable<UserListItem[]> {
    return this.http.get<UserListItem[]>(`${API_BASE}/users`);
  }

  setStatus(id: string, status: 'Active' | 'Inactive'): Observable<void> {
    return this.http.put<void>(`${API_BASE}/users/${id}/status`, { status });
  }

  roles(): Observable<Role[]> {
    return this.http.get<Role[]>(`${API_BASE}/roles`);
  }

  updateRole(name: string, permissions: string[]): Observable<Role> {
    return this.http.put<Role>(`${API_BASE}/roles/${name}/permissions`, { permissions });
  }
}
