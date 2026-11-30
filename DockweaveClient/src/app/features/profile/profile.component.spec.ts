import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { FormGroup } from '@angular/forms';
import { provideRouter } from '@angular/router';
import { beforeEach, describe, expect, it } from 'vitest';
import { testingProviders } from '../../../testing/translate-testing';
import { ProfileComponent } from './profile.component';

const profile = {
  id: '1',
  email: 'a@b.com',
  displayName: 'Ana',
  dateOfBirth: '1990-05-20',
  phoneNumber: null,
  profilePictureUrl: null,
  status: 'Active',
  emailConfirmed: true,
  createdAtUtc: '2026-01-01T00:00:00Z',
  updatedAtUtc: '2026-01-01T00:00:00Z',
  roles: ['User'],
  permissions: ['Profile.View'],
  address: null
};

const states = [
  { code: '35', abbreviation: 'SP', name: 'São Paulo' },
  { code: '33', abbreviation: 'RJ', name: 'Rio de Janeiro' }
];

describe('ProfileComponent', () => {
  beforeEach(() => {
    localStorage.clear();
    TestBed.configureTestingModule({
      imports: [ProfileComponent],
      providers: [...testingProviders, provideRouter([]), provideHttpClient(), provideHttpClientTesting()]
    });
  });

  function create() {
    const fixture = TestBed.createComponent(ProfileComponent);
    fixture.detectChanges();
    const http = TestBed.inject(HttpTestingController);
    http.expectOne('/api/location/states').flush(states);
    http.expectOne('/api/auth/me').flush(profile);
    fixture.detectChanges();
    const form = (fixture.componentInstance as unknown as { form: FormGroup }).form;
    return { fixture, http, form };
  }

  it('loads the profile into the form', () => {
    const { form } = create();
    expect(form.get('displayName')?.value).toBe('Ana');
    expect(form.get('dateOfBirth')?.value).toBe('1990-05-20');
  });

  it('fills the address from the CEP lookup and selects state and municipality', () => {
    const { fixture, http, form } = create();
    (fixture.componentInstance as unknown as { activeTab: { set(v: string): void } }).activeTab.set('address');
    fixture.detectChanges();

    form.get('address.postalCode')?.setValue('01310-100');
    (fixture.componentInstance as unknown as { lookupPostalCode(): void }).lookupPostalCode();
    http.expectOne('/api/location/cep/01310100').flush({ postalCode: '01310100', street: 'Avenida Paulista', neighborhood: 'Bela Vista', city: 'São Paulo', state: 'SP', latitude: null, longitude: null });
    http.expectOne('/api/location/states/35/municipalities').flush([
      { code: '3550308', name: 'Sao Paulo' },
      { code: '3509502', name: 'Campinas' }
    ]);

    expect(form.get('address.street')?.value).toBe('Avenida Paulista');
    expect(form.get('address.ibgeStateCode')?.value).toBe('35');
    expect(form.get('address.ibgeMunicipalityCode')?.value).toBe('3550308');
    expect(form.get('address.city')?.value).toBe('Sao Paulo');
  });

  it('sends a null address when none was filled and a digits-only CEP otherwise', () => {
    const { fixture, http, form } = create();
    const component = fixture.componentInstance as unknown as { save(): void };

    component.save();
    const first = http.expectOne('/api/auth/me');
    expect(first.request.body.address).toBeNull();
    first.flush(profile);

    form.get('address')?.patchValue({ postalCode: '01310-100', street: 'Av. Paulista', number: '1000', neighborhood: 'Bela Vista', city: 'Sao Paulo', state: 'SP' });
    component.save();
    const body = http.expectOne('/api/auth/me').request.body;
    expect(body.address.postalCode).toBe('01310100');
    expect(body.address.country).toBe('BR');
  });
});
