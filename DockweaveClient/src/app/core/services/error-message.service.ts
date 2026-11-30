import { HttpErrorResponse } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { TranslateService } from '@ngx-translate/core';
import { ProblemDetails } from '../models/problem-details.model';

@Injectable({ providedIn: 'root' })
export class ErrorMessageService {
  private readonly translate = inject(TranslateService);

  problem(error: HttpErrorResponse): ProblemDetails | null {
    const body = error.error as ProblemDetails | null;
    return body && typeof body === 'object' ? body : null;
  }

  message(error: HttpErrorResponse): string {
    if (error.status === 0) {
      return this.translate.instant('errors.network');
    }
    const problem = this.problem(error);
    const code = problem?.code ?? this.fallbackCode(error.status);
    const key = `errors.${code}`;
    const params = { seconds: problem?.retryAfterSeconds ?? 0 };
    const text = this.translate.instant(key, params);
    return text === key ? this.translate.instant('errors.generic') : text;
  }

  field(code: string): string {
    const key = `validation.${code}`;
    const text = this.translate.instant(key);
    return text === key ? this.translate.instant('validation.invalid') : text;
  }

  private fallbackCode(status: number): string {
    switch (status) {
      case 401:
        return 'unauthorized';
      case 403:
        return 'forbidden';
      case 404:
        return 'not_found';
      case 429:
        return 'too_many_requests';
      default:
        return 'generic';
    }
  }
}
