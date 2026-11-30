import { ChangeDetectionStrategy, Component, inject, input } from '@angular/core';
import { AbstractControl } from '@angular/forms';
import { TranslateService } from '@ngx-translate/core';
import { ErrorMessageService } from '../../../core/services/error-message.service';

@Component({
  selector: 'app-field-error',
  changeDetection: ChangeDetectionStrategy.Default,
  templateUrl: './field-error.component.html',
  styleUrl: './field-error.component.scss'
})
export class FieldErrorComponent {
  private readonly messages = inject(ErrorMessageService);
  private readonly translate = inject(TranslateService);
  readonly control = input<AbstractControl | null>(null);

  protected message(): string | null {
    const control = this.control();
    if (!control || !control.invalid || !(control.touched || control.dirty)) {
      return null;
    }
    const errors = control.errors ?? {};
    if (typeof errors['server'] === 'string') {
      return this.messages.field(errors['server']);
    }
    if (errors['required']) {
      return this.translate.instant('validation.required');
    }
    if (errors['email']) {
      return this.translate.instant('validation.email');
    }
    if (errors['minlength']) {
      return this.translate.instant('validation.minlength', { requiredLength: errors['minlength'].requiredLength });
    }
    if (errors['phone']) {
      return this.translate.instant('validation.phone');
    }
    return this.translate.instant('validation.invalid');
  }
}
