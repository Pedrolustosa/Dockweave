import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { beforeEach, describe, expect, it } from 'vitest';
import { testingProviders } from '../../../../testing/translate-testing';
import { ConfirmEmailComponent } from './confirm-email.component';

describe('ConfirmEmailComponent', () => {
  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [ConfirmEmailComponent],
      providers: [...testingProviders, provideRouter([]), provideHttpClient(), provideHttpClientTesting()]
    });
  });

  it('confirms with the id and token from the link', () => {
    const fixture = TestBed.createComponent(ConfirmEmailComponent);
    fixture.componentRef.setInput('userId', 'u-1');
    fixture.componentRef.setInput('token', 'tok');
    fixture.detectChanges();
    const http = TestBed.inject(HttpTestingController);

    const request = http.expectOne('/api/auth/confirm-email');
    expect(request.request.body).toEqual({ userId: 'u-1', token: 'tok' });
    request.flush(null);
    fixture.detectChanges();

    expect(fixture.nativeElement.querySelector('a[href="/login"]')).not.toBeNull();
  });

  it('fails without calling the API when the link is incomplete', () => {
    const fixture = TestBed.createComponent(ConfirmEmailComponent);
    fixture.detectChanges();

    TestBed.inject(HttpTestingController).expectNone('/api/auth/confirm-email');
    expect(fixture.nativeElement.querySelector('.text-red-400')).not.toBeNull();
  });
});
