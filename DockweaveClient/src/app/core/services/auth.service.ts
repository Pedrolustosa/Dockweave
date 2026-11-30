import { HttpClient } from '@angular/common/http';
import { Injectable, computed, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import { Observable, tap } from 'rxjs';
import { StorageKeys } from '../constants/storage-keys';
import { AuthResult } from '../models/auth-result.model';
import { AuthUser } from '../models/auth-user.model';
import { RegisterRequest } from '../models/register-request.model';
import { API_BASE } from './api-url';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private persistent = true;
  private readonly http = inject(HttpClient);
  private readonly router = inject(Router);
  private readonly tokenState = signal<string | null>(this.read(StorageKeys.token));
  private readonly userState = signal<AuthUser | null>(this.readUser());

  readonly token = this.tokenState.asReadonly();
  readonly user = this.userState.asReadonly();
  readonly isAuthenticated = computed(() => !!this.tokenState() && !!this.userState());
  readonly isAdmin = computed(() => this.userState()?.roles.includes('Admin') ?? false);

  login(email: string, password: string, remember = true): Observable<AuthResult> {
    return this.http.post<AuthResult>(`${API_BASE}/auth/login`, { email, password }).pipe(tap((result) => this.store(result, remember)));
  }

  register(request: RegisterRequest): Observable<{ email: string; emailConfirmationRequired: boolean }> {
    return this.http.post<{ email: string; emailConfirmationRequired: boolean }>(`${API_BASE}/auth/register`, request);
  }

  confirmEmail(userId: string, token: string): Observable<void> {
    return this.http.post<void>(`${API_BASE}/auth/confirm-email`, { userId, token });
  }

  resendConfirmation(email: string): Observable<void> {
    return this.http.post<void>(`${API_BASE}/auth/resend-confirmation`, { email });
  }

  hasPermission(permission: string): boolean {
    return this.userState()?.permissions.includes(permission) ?? false;
  }

  updateDisplayName(displayName: string, dateOfBirth: string | null): void {
    const user = this.userState();
    if (!user) {
      return;
    }
    const next = { ...user, displayName, dateOfBirth };
    this.userState.set(next);
    this.write(StorageKeys.user, JSON.stringify(next));
  }

  logout(redirect = true): void {
    this.tokenState.set(null);
    this.userState.set(null);
    for (const storage of [localStorage, sessionStorage]) {
      storage.removeItem(StorageKeys.token);
      storage.removeItem(StorageKeys.user);
    }
    if (redirect) {
      void this.router.navigate(['/login']);
    }
  }

  private store(result: AuthResult, remember: boolean): void {
    this.tokenState.set(result.token);
    this.userState.set(result.user);
    this.persistent = remember;
    this.write(StorageKeys.token, result.token);
    this.write(StorageKeys.user, JSON.stringify(result.user));
  }

  private read(key: string): string | null {
    try {
      const local = localStorage.getItem(key);
      if (local !== null) {
        this.persistent = true;
        return local;
      }
      return sessionStorage.getItem(key);
    } catch {
      return null;
    }
  }

  private write(key: string, value: string): void {
    try {
      const target = this.persistent ? localStorage : sessionStorage;
      const other = this.persistent ? sessionStorage : localStorage;
      other.removeItem(key);
      target.setItem(key, value);
    } catch {
      return;
    }
  }

  private readUser(): AuthUser | null {
    const raw = this.read(StorageKeys.user);
    if (!raw) {
      return null;
    }
    try {
      return JSON.parse(raw) as AuthUser;
    } catch {
      return null;
    }
  }
}
