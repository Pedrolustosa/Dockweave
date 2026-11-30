import { ChangeDetectionStrategy, Component, forwardRef, input, signal } from '@angular/core';
import { ControlValueAccessor, NG_VALUE_ACCESSOR } from '@angular/forms';
import { onlyDigits } from '../../utils/text';

export function formatBrazilianPhone(digits: string): string {
  const d = digits.slice(0, 11);
  if (d.length <= 2) {
    return d.length ? `(${d}` : '';
  }
  const area = d.slice(0, 2);
  const rest = d.slice(2);
  const split = rest.length > 8 ? 5 : 4;
  const head = rest.slice(0, split);
  const tail = rest.slice(split);
  return tail ? `(${area}) ${head}-${tail}` : `(${area}) ${head}`;
}

@Component({
  selector: 'app-phone-input',
  changeDetection: ChangeDetectionStrategy.OnPush,
  providers: [{ provide: NG_VALUE_ACCESSOR, useExisting: forwardRef(() => PhoneInputComponent), multi: true }],
  templateUrl: './phone-input.component.html',
  styleUrl: './phone-input.component.scss'
})
export class PhoneInputComponent implements ControlValueAccessor {
  readonly invalid = input(false);
  protected readonly display = signal('');
  protected readonly disabled = signal(false);
  private onChange: (value: string | null) => void = () => undefined;
  private onTouched: () => void = () => undefined;

  writeValue(value: string | null): void {
    const digits = onlyDigits(value);
    const national = digits.startsWith('55') && digits.length > 11 ? digits.slice(2) : digits;
    this.display.set(formatBrazilianPhone(national));
  }

  registerOnChange(fn: (value: string | null) => void): void {
    this.onChange = fn;
  }

  registerOnTouched(fn: () => void): void {
    this.onTouched = fn;
  }

  setDisabledState(isDisabled: boolean): void {
    this.disabled.set(isDisabled);
  }

  protected change(event: Event): void {
    const input = event.target as HTMLInputElement;
    const digits = onlyDigits(input.value).slice(0, 11);
    const formatted = formatBrazilianPhone(digits);
    input.value = formatted;
    this.display.set(formatted);
    this.onChange(digits ? `+55${digits}` : null);
  }

  protected touched(): void {
    this.onTouched();
  }
}
