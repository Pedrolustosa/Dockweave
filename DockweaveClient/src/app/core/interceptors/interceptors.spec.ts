import { HttpClient, provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { ToastrService } from 'ngx-toastr';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import { testingProviders } from '../../../testing/translate-testing';
import { AuthService } from '../services/auth.service';
import { authInterceptor } from './auth.interceptor';
import { errorInterceptor } from './error.interceptor';

describe('http interceptors', () => {
  let http: HttpClient;
  let controller: HttpTestingController;
  let auth: AuthService;
  const error = vi.fn();

  beforeEach(() => {
    localStorage.clear();
    error.mockReset();
    TestBed.configureTestingModule({
      providers: [
        ...testingProviders,
        { provide: ToastrService, useValue: { error, success: vi.fn(), info: vi.fn(), warning: vi.fn() } },
        provideRouter([]),
        provideHttpClient(withInterceptors([authInterceptor, errorInterceptor])),
        provideHttpClientTesting()
      ]
    });
    TestBed.inject(TranslateService).setTranslation('pt-BR', { errors: { generic: 'Algo deu errado', invalid_credentials: 'Credenciais inválidas', too_many_requests: 'Aguarde {{seconds}}s' } });
    http = TestBed.inject(HttpClient);
    controller = TestBed.inject(HttpTestingController);
    auth = TestBed.inject(AuthService);
  });

  it('attaches the bearer token to API requests only', () => {
    auth.login('a@b.com', 'x').subscribe();
    controller.expectOne('/api/auth/login').flush({ token: 't1', expiresAtUtc: '', user: { id: '1', email: '', displayName: '', dateOfBirth: null, roles: [], permissions: [] } });

    http.get('/api/users').subscribe();
    http.get('https://other.example/data').subscribe();

    expect(controller.expectOne('/api/users').request.headers.get('Authorization')).toBe('Bearer t1');
    expect(controller.expectOne('https://other.example/data').request.headers.has('Authorization')).toBe(false);
  });

  it('shows a translated toast using the problem details code', () => {
    http.post('/api/auth/login', {}).subscribe({ error: () => undefined });
    controller.expectOne('/api/auth/login').flush({ code: 'invalid_credentials' }, { status: 401, statusText: 'Unauthorized' });

    expect(error).toHaveBeenCalledWith('Credenciais inválidas');
  });

  it('interpolates retry seconds for rate limit errors', () => {
    http.post('/api/auth/login', {}).subscribe({ error: () => undefined });
    controller.expectOne('/api/auth/login').flush({ code: 'too_many_requests', retryAfterSeconds: 42 }, { status: 429, statusText: 'Too Many Requests' });

    expect(error).toHaveBeenCalledWith('Aguarde 42s');
  });

  it('does not toast validation failures and falls back to the generic message otherwise', () => {
    http.put('/api/auth/me', {}).subscribe({ error: () => undefined });
    controller.expectOne('/api/auth/me').flush({ code: 'validation_failed', errors: { email: ['required'] } }, { status: 400, statusText: 'Bad Request' });
    expect(error).not.toHaveBeenCalled();

    http.get('/api/users').subscribe({ error: () => undefined });
    controller.expectOne('/api/users').flush({ code: 'something_new' }, { status: 500, statusText: 'Server Error' });
    expect(error).toHaveBeenCalledWith('Algo deu errado');
  });
});
