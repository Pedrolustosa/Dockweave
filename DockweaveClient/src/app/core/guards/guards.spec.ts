import { TestBed } from '@angular/core/testing';
import { Router, UrlTree, provideRouter } from '@angular/router';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { beforeEach, describe, expect, it } from 'vitest';
import { AuthService } from '../services/auth.service';
import { authGuard, guestGuard } from './auth.guard';
import { permissionGuard } from './permission.guard';

function run(guard: () => unknown): unknown {
  return TestBed.runInInjectionContext(() => (guard as () => unknown)());
}

describe('route guards', () => {
  beforeEach(() => {
    localStorage.clear();
    TestBed.configureTestingModule({ providers: [provideRouter([]), provideHttpClient(), provideHttpClientTesting()] });
  });

  it('redirects anonymous visitors to the login page', () => {
    const result = run(() => authGuard({} as never, {} as never));
    expect(result).toBeInstanceOf(UrlTree);
    expect(TestBed.inject(Router).serializeUrl(result as UrlTree)).toBe('/login');
  });

  it('redirects authenticated users away from guest pages and enforces permissions', () => {
    localStorage.setItem('dockweave.token', 't');
    localStorage.setItem('dockweave.user', JSON.stringify({ id: '1', email: 'a', displayName: 'A', dateOfBirth: null, roles: [], permissions: ['Maps.None'] }));
    TestBed.resetTestingModule();
    TestBed.configureTestingModule({ providers: [provideRouter([]), provideHttpClient(), provideHttpClientTesting()] });

    expect(TestBed.inject(AuthService).isAuthenticated()).toBe(true);
    const guest = run(() => guestGuard({} as never, {} as never));
    expect(TestBed.inject(Router).serializeUrl(guest as UrlTree)).toBe('/dashboard');
    expect(run(() => permissionGuard('Maps.None')({} as never, {} as never))).toBe(true);
    expect(run(() => permissionGuard('Users.View')({} as never, {} as never))).toBeInstanceOf(UrlTree);
  });
});
