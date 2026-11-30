import { AbstractControl, FormGroup } from '@angular/forms';
import { ProblemDetails } from '../models/problem-details.model';

const toCamel = (path: string): string =>
  path
    .split('.')
    .map((part) => part.charAt(0).toLowerCase() + part.slice(1))
    .join('.');

export function applyServerErrors(form: FormGroup, problem: ProblemDetails | null): void {
  if (!problem?.errors) {
    return;
  }
  for (const [field, codes] of Object.entries(problem.errors)) {
    const control: AbstractControl | null = form.get(toCamel(field));
    if (control) {
      control.setErrors({ server: codes[0] ?? 'invalid' });
      control.markAsTouched();
    }
  }
}
