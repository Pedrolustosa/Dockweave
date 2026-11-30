import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { beforeEach, describe, expect, it } from 'vitest';
import { testingProviders } from '../../../../testing/translate-testing';
import { RegisterComponent } from './register.component';

describe('RegisterComponent', () => {
  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [RegisterComponent],
      providers: [...testingProviders, provideRouter([]), provideHttpClient(), provideHttpClientTesting()]
    });
  });

  it('blocks submission until terms are accepted and the form is complete', () => {
    const fixture = TestBed.createComponent(RegisterComponent);
    fixture.detectChanges();
    const http = TestBed.inject(HttpTestingController);

    (fixture.nativeElement.querySelector('form') as HTMLFormElement).dispatchEvent(new Event('submit'));

    http.expectNone('/api/auth/register');
  });

  it('maps server validation errors onto the form controls', () => {
    const fixture = TestBed.createComponent(RegisterComponent);
    fixture.detectChanges();
    const http = TestBed.inject(HttpTestingController);
    const form = (fixture.componentInstance as unknown as { form: import('@angular/forms').FormGroup }).form;
    form.patchValue({ displayName: 'Ana', email: 'ana@example.com', password: 'weakpass1', dateOfBirth: '1990-05-20', phoneNumber: '+5511999998888', termsAccepted: true });

    (fixture.nativeElement.querySelector('form') as HTMLFormElement).dispatchEvent(new Event('submit'));
    const request = http.expectOne('/api/auth/register');
    expect(request.request.body.dateOfBirth).toBe('1990-05-20');
    request.flush({ code: 'validation_failed', errors: { password: ['password_requires_uppercase'] } }, { status: 400, statusText: 'Bad Request' });

    expect(form.get('password')?.errors).toEqual({ server: 'password_requires_uppercase' });
  });
});
