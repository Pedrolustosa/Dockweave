import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { beforeEach, describe, expect, it } from 'vitest';
import { testingProviders } from '../../../testing/translate-testing';
import { AdminComponent } from './admin.component';

describe('AdminComponent', () => {
  beforeEach(() => {
    localStorage.setItem('dockweave.token', 't');
    localStorage.setItem(
      'dockweave.user',
      JSON.stringify({ id: 'me', email: 'admin@x', displayName: 'Admin', dateOfBirth: null, roles: ['Admin'], permissions: ['Users.View', 'Users.Update', 'Roles.View', 'Roles.Update'] })
    );
    TestBed.configureTestingModule({
      imports: [AdminComponent],
      providers: [...testingProviders, provideRouter([]), provideHttpClient(), provideHttpClientTesting()]
    });
  });

  function flushInitial(http: HttpTestingController): void {
    http.expectOne('/api/users').flush([
      { id: 'me', email: 'admin@x', displayName: 'Admin', status: 'Active', emailConfirmed: true, createdAtUtc: '2026-01-01T00:00:00Z', roles: ['Admin'] },
      { id: 'u2', email: 'user@x', displayName: 'User', status: 'Active', emailConfirmed: true, createdAtUtc: '2026-01-02T00:00:00Z', roles: ['User'] }
    ]);
    http.expectOne('/api/roles').flush([
      { name: 'Admin', isLocked: true, permissions: ['Profile.View'] },
      { name: 'User', isLocked: false, permissions: ['Profile.View'] }
    ]);
  }

  it('does not offer to deactivate the current admin and deactivates others', () => {
    const fixture = TestBed.createComponent(AdminComponent);
    fixture.detectChanges();
    const http = TestBed.inject(HttpTestingController);
    flushInitial(http);
    fixture.detectChanges();

    const buttons = fixture.nativeElement.querySelectorAll('tbody button') as NodeListOf<HTMLButtonElement>;
    expect(buttons.length).toBe(1);

    buttons[0].click();
    const request = http.expectOne('/api/users/u2/status');
    expect(request.request.body).toEqual({ status: 'Inactive' });
    request.flush(null);
  });

  it('edits and saves a role while keeping the locked role read-only', () => {
    const fixture = TestBed.createComponent(AdminComponent);
    fixture.detectChanges();
    const http = TestBed.inject(HttpTestingController);
    flushInitial(http);
    (fixture.componentInstance as unknown as { tab: { set(v: string): void } }).tab.set('roles');
    fixture.detectChanges();

    const adminBox = fixture.nativeElement.querySelector('input[aria-label="Admin Profile.View"]') as HTMLInputElement;
    const userBox = fixture.nativeElement.querySelector('input[aria-label="User Location.Route"]') as HTMLInputElement;
    expect(adminBox.disabled).toBe(true);
    expect(userBox.disabled).toBe(false);

    userBox.click();
    fixture.detectChanges();
    const save = fixture.nativeElement.querySelector('button.btn-primary') as HTMLButtonElement;
    expect(save.disabled).toBe(false);
    save.click();

    const request = http.expectOne('/api/roles/User/permissions');
    expect(request.request.body).toEqual({ permissions: ['Profile.View', 'Location.Route'] });
  });
});
