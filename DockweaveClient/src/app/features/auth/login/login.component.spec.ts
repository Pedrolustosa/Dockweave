import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { Router, provideRouter } from '@angular/router';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import { testingProviders } from '../../../../testing/translate-testing';
import { LoginComponent } from './login.component';

describe('LoginComponent', () => {
  beforeEach(() => {
    localStorage.clear();
    TestBed.configureTestingModule({
      imports: [LoginComponent],
      providers: [...testingProviders, provideRouter([]), provideHttpClient(), provideHttpClientTesting()]
    });
  });

  it('does not call the API when the form is invalid', () => {
    const fixture = TestBed.createComponent(LoginComponent);
    fixture.detectChanges();
    const http = TestBed.inject(HttpTestingController);

    (fixture.nativeElement.querySelector('form') as HTMLFormElement).dispatchEvent(new Event('submit'));

    fixture.detectChanges();

    http.expectNone('/api/auth/login');
    expect(fixture.nativeElement.querySelectorAll('[role="alert"]').length).toBeGreaterThan(0);
  });

  it('logs in and navigates to the dashboard', () => {
    const fixture = TestBed.createComponent(LoginComponent);
    fixture.detectChanges();
    const http = TestBed.inject(HttpTestingController);
    const navigate = vi.spyOn(TestBed.inject(Router), 'navigate').mockResolvedValue(true);

    const email = fixture.nativeElement.querySelector('#login-email') as HTMLInputElement;
    const password = fixture.nativeElement.querySelector('#login-password') as HTMLInputElement;
    email.value = 'user@dockweave.local';
    email.dispatchEvent(new Event('input'));
    password.value = 'User#12345a';
    password.dispatchEvent(new Event('input'));
    (fixture.nativeElement.querySelector('form') as HTMLFormElement).dispatchEvent(new Event('submit'));

    const request = http.expectOne('/api/auth/login');
    expect(request.request.body).toEqual({ email: 'user@dockweave.local', password: 'User#12345a' });
    request.flush({ token: 't', expiresAtUtc: '', user: { id: '1', email: 'user@dockweave.local', displayName: 'U', dateOfBirth: null, roles: ['User'], permissions: [] } });

    expect(navigate).toHaveBeenCalledWith(['/dashboard']);
  });

  it('offers to resend the confirmation e-mail when the account is unconfirmed', () => {
    const fixture = TestBed.createComponent(LoginComponent);
    fixture.detectChanges();
    const http = TestBed.inject(HttpTestingController);

    const email = fixture.nativeElement.querySelector('#login-email') as HTMLInputElement;
    const password = fixture.nativeElement.querySelector('#login-password') as HTMLInputElement;
    email.value = 'new@dockweave.local';
    email.dispatchEvent(new Event('input'));
    password.value = 'x';
    password.dispatchEvent(new Event('input'));
    (fixture.nativeElement.querySelector('form') as HTMLFormElement).dispatchEvent(new Event('submit'));
    http.expectOne('/api/auth/login').flush({ code: 'email_not_confirmed' }, { status: 403, statusText: 'Forbidden' });
    fixture.detectChanges();

    expect(fixture.nativeElement.querySelectorAll('button[type="button"]').length).toBe(1);
  });
});
