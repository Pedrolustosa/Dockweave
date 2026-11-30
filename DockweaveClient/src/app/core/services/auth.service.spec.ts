import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { beforeEach, describe, expect, it } from 'vitest';
import { AuthService } from './auth.service';

const loginResponse = {
  token: 'jwt-token',
  expiresAtUtc: '2030-01-01T00:00:00Z',
  user: { id: '1', email: 'a@b.com', displayName: 'Ana', dateOfBirth: null, roles: ['Admin'], permissions: ['Users.View'] }
};

describe('AuthService', () => {
  let service: AuthService;
  let http: HttpTestingController;

  beforeEach(() => {
    localStorage.clear();
    TestBed.configureTestingModule({ providers: [provideHttpClient(), provideHttpClientTesting(), provideRouter([])] });
    service = TestBed.inject(AuthService);
    http = TestBed.inject(HttpTestingController);
  });

  it('stores the session after login and exposes permissions', () => {
    service.login('a@b.com', 'secret').subscribe();
    http.expectOne('/api/auth/login').flush(loginResponse);

    expect(service.isAuthenticated()).toBe(true);
    expect(service.isAdmin()).toBe(true);
    expect(service.hasPermission('Users.View')).toBe(true);
    expect(service.hasPermission('Roles.Update')).toBe(false);
    expect(localStorage.getItem('dockweave.token')).toBe('jwt-token');
  });

  it('clears the session on logout', () => {
    service.login('a@b.com', 'secret').subscribe();
    http.expectOne('/api/auth/login').flush(loginResponse);

    service.logout(false);

    expect(service.isAuthenticated()).toBe(false);
    expect(localStorage.getItem('dockweave.token')).toBeNull();
  });

  it('updates the cached display name', () => {
    service.login('a@b.com', 'secret').subscribe();
    http.expectOne('/api/auth/login').flush(loginResponse);

    service.updateDisplayName('Ana Maria', '1990-01-01');

    expect(service.user()?.displayName).toBe('Ana Maria');
  });
});
