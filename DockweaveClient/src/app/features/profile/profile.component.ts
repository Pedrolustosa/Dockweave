import { HttpErrorResponse } from '@angular/common/http';
import { DatePipe } from '@angular/common';
import { ChangeDetectionStrategy, Component, OnInit, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { TranslatePipe, TranslateService } from '@ngx-translate/core';
import { ToastrService } from 'ngx-toastr';
import { applyServerErrors } from '../../core/forms/server-errors';
import { Municipality } from '../../core/models/municipality.model';
import { State } from '../../core/models/state.model';
import { UpdateProfileRequest } from '../../core/models/update-profile-request.model';
import { UserProfile } from '../../core/models/user-profile.model';
import { AuthService } from '../../core/services/auth.service';
import { ErrorMessageService } from '../../core/services/error-message.service';
import { LocationService } from '../../core/services/location.service';
import { ProfileService } from '../../core/services/profile.service';
import { DatePickerComponent } from '../../shared/components/date-picker/date-picker.component';
import { FieldErrorComponent } from '../../shared/components/field-error/field-error.component';
import { PhoneInputComponent } from '../../shared/components/phone-input/phone-input.component';
import { SelectComponent, SelectOption } from '../../shared/components/select/select.component';
import { SpinnerComponent } from '../../shared/components/spinner/spinner.component';
import { normalizeText, onlyDigits } from '../../shared/utils/text';

type ProfileTab = 'personal' | 'address' | 'account';

@Component({
  selector: 'app-profile',
  imports: [ReactiveFormsModule, TranslatePipe, DatePipe, DatePickerComponent, PhoneInputComponent, SelectComponent, FieldErrorComponent, SpinnerComponent],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './profile.component.html',
  styleUrl: './profile.component.scss'
})
export class ProfileComponent implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly profiles = inject(ProfileService);
  private readonly locations = inject(LocationService);
  private readonly auth = inject(AuthService);
  private readonly toastr = inject(ToastrService);
  private readonly translate = inject(TranslateService);
  private readonly messages = inject(ErrorMessageService);

  protected readonly tabs: ProfileTab[] = ['personal', 'address', 'account'];
  protected readonly activeTab = signal<ProfileTab>('personal');
  protected readonly loading = signal(true);
  protected readonly saving = signal(false);
  protected readonly lookingUp = signal(false);
  protected readonly profile = signal<UserProfile | null>(null);
  protected readonly states = signal<State[]>([]);
  protected readonly municipalities = signal<Municipality[]>([]);
  protected readonly today = new Date().toISOString().slice(0, 10);

  protected readonly stateOptions = () => this.states().map((s): SelectOption => ({ value: s.code, label: `${s.abbreviation} - ${s.name}` }));
  protected readonly municipalityOptions = () => this.municipalities().map((m): SelectOption => ({ value: m.code, label: m.name }));

  protected readonly form = this.fb.group({
    displayName: this.fb.nonNullable.control('', [Validators.required]),
    dateOfBirth: this.fb.control<string | null>(null, [Validators.required]),
    phoneNumber: this.fb.control<string | null>(null),
    profilePictureUrl: this.fb.control<string | null>(null),
    address: this.fb.group({
      postalCode: this.fb.nonNullable.control(''),
      street: this.fb.nonNullable.control(''),
      number: this.fb.nonNullable.control(''),
      complement: this.fb.control<string | null>(null),
      neighborhood: this.fb.nonNullable.control(''),
      city: this.fb.nonNullable.control(''),
      state: this.fb.nonNullable.control(''),
      country: this.fb.nonNullable.control('BR'),
      ibgeStateCode: this.fb.control<string | null>(null),
      ibgeMunicipalityCode: this.fb.control<string | null>(null),
      latitude: this.fb.control<number | null>(null),
      longitude: this.fb.control<number | null>(null)
    })
  });

  ngOnInit(): void {
    this.locations.states().subscribe({ next: (states) => this.states.set(states) });
    this.profiles.get().subscribe({
      next: (profile) => {
        this.profile.set(profile);
        this.fill(profile);
        this.loading.set(false);
        const stateCode = profile.address?.ibgeStateCode;
        if (stateCode) {
          this.loadMunicipalities(stateCode);
        }
      },
      error: () => this.loading.set(false)
    });
  }

  protected lookupPostalCode(): void {
    const control = this.form.controls.address.controls.postalCode;
    const digits = onlyDigits(control.value);
    if (digits.length !== 8 || this.lookingUp()) {
      return;
    }
    this.lookingUp.set(true);
    this.locations.postalCode(digits).subscribe({
      next: (found) => {
        this.lookingUp.set(false);
        const address = this.form.controls.address;
        address.patchValue({
          postalCode: found.postalCode,
          street: found.street,
          neighborhood: found.neighborhood,
          city: found.city,
          state: found.state,
          latitude: found.latitude,
          longitude: found.longitude
        });
        const state = this.states().find((s) => s.abbreviation === found.state);
        if (state) {
          address.patchValue({ ibgeStateCode: state.code });
          this.loadMunicipalities(state.code, found.city);
        }
      },
      error: () => this.lookingUp.set(false)
    });
  }

  protected stateChanged(): void {
    const address = this.form.controls.address;
    const code = address.controls.ibgeStateCode.value;
    const state = this.states().find((s) => s.code === code);
    address.patchValue({ state: state?.abbreviation ?? '', ibgeMunicipalityCode: null, city: '' });
    this.municipalities.set([]);
    if (code) {
      this.loadMunicipalities(code);
    }
  }

  protected municipalityChanged(): void {
    const address = this.form.controls.address;
    const code = address.controls.ibgeMunicipalityCode.value;
    const municipality = this.municipalities().find((m) => m.code === code);
    address.patchValue({ city: municipality?.name ?? '' });
  }

  protected clearAddress(): void {
    this.form.controls.address.reset({ country: 'BR' });
    this.municipalities.set([]);
  }

  protected save(): void {
    this.form.markAllAsTouched();
    if (this.form.invalid || this.saving()) {
      return;
    }
    this.saving.set(true);
    this.profiles.update(this.buildRequest()).subscribe({
      next: (profile) => {
        this.saving.set(false);
        this.profile.set(profile);
        this.auth.updateDisplayName(profile.displayName, profile.dateOfBirth);
        this.toastr.success(this.translate.instant('profile.saved'));
      },
      error: (error: HttpErrorResponse) => {
        this.saving.set(false);
        applyServerErrors(this.form, this.messages.problem(error));
      }
    });
  }

  private loadMunicipalities(stateCode: string, cityToSelect?: string): void {
    this.locations.municipalities(stateCode).subscribe({
      next: (items) => {
        this.municipalities.set(items);
        if (cityToSelect) {
          const match = items.find((m) => normalizeText(m.name) === normalizeText(cityToSelect));
          if (match) {
            this.form.controls.address.patchValue({ ibgeMunicipalityCode: match.code, city: match.name });
          }
        }
      }
    });
  }

  private fill(profile: UserProfile): void {
    this.form.patchValue({
      displayName: profile.displayName,
      dateOfBirth: profile.dateOfBirth,
      phoneNumber: profile.phoneNumber,
      profilePictureUrl: profile.profilePictureUrl
    });
    if (profile.address) {
      this.form.controls.address.patchValue(profile.address);
    }
  }

  private buildRequest(): UpdateProfileRequest {
    const value = this.form.getRawValue();
    const address = value.address;
    const hasAddress = !!(address.postalCode.trim() || address.street.trim() || address.number.trim());
    return {
      displayName: value.displayName.trim(),
      dateOfBirth: value.dateOfBirth,
      phoneNumber: value.phoneNumber || null,
      profilePictureUrl: value.profilePictureUrl?.trim() || null,
      address: hasAddress
        ? {
            ...address,
            postalCode: onlyDigits(address.postalCode),
            complement: address.complement?.trim() || null,
            country: address.country || 'BR'
          }
        : null
    };
  }
}
