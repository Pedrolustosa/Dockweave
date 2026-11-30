import { HttpErrorResponse } from '@angular/common/http';
import { ChangeDetectionStrategy, Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { TranslatePipe, TranslateService } from '@ngx-translate/core';
import { ToastrService } from 'ngx-toastr';
import { applyServerErrors } from '../../../core/forms/server-errors';
import { AuthService } from '../../../core/services/auth.service';
import { ErrorMessageService } from '../../../core/services/error-message.service';
import { DatePickerComponent } from '../../../shared/components/date-picker/date-picker.component';
import { FieldErrorComponent } from '../../../shared/components/field-error/field-error.component';
import { PhoneInputComponent } from '../../../shared/components/phone-input/phone-input.component';
import { SpinnerComponent } from '../../../shared/components/spinner/spinner.component';
import { AuthLayoutComponent } from '../auth-layout.component';

@Component({
  selector: 'app-register',
  imports: [ReactiveFormsModule, RouterLink, TranslatePipe, AuthLayoutComponent, FieldErrorComponent, DatePickerComponent, PhoneInputComponent, SpinnerComponent],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './register.component.html',
  styleUrl: './register.component.scss'
})
export class RegisterComponent {
  private readonly fb = inject(FormBuilder);
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);
  private readonly toastr = inject(ToastrService);
  private readonly translate = inject(TranslateService);
  private readonly messages = inject(ErrorMessageService);

  protected readonly loading = signal(false);
  protected readonly today = new Date().toISOString().slice(0, 10);

  protected readonly form = this.fb.group({
    displayName: this.fb.nonNullable.control('', [Validators.required]),
    email: this.fb.nonNullable.control('', [Validators.required, Validators.email]),
    password: this.fb.nonNullable.control('', [Validators.required, Validators.minLength(8)]),
    dateOfBirth: this.fb.control<string | null>(null, [Validators.required]),
    phoneNumber: this.fb.control<string | null>(null),
    termsAccepted: this.fb.nonNullable.control(false, [Validators.requiredTrue])
  });

  protected submit(): void {
    this.form.markAllAsTouched();
    if (this.form.invalid || this.loading()) {
      return;
    }
    const value = this.form.getRawValue();
    this.loading.set(true);
    this.auth
      .register({
        email: value.email.trim(),
        password: value.password,
        displayName: value.displayName.trim(),
        dateOfBirth: value.dateOfBirth ?? '',
        phoneNumber: value.phoneNumber,
        termsAccepted: value.termsAccepted
      })
      .subscribe({
        next: () => {
          this.loading.set(false);
          this.toastr.success(this.translate.instant('auth.register.success'));
          void this.router.navigate(['/login']);
        },
        error: (error: HttpErrorResponse) => {
          this.loading.set(false);
          applyServerErrors(this.form, this.messages.problem(error));
        }
      });
  }
}
