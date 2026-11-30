import { Component } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { FormControl, ReactiveFormsModule } from '@angular/forms';
import { describe, expect, it } from 'vitest';
import { PhoneInputComponent, formatBrazilianPhone } from './phone-input.component';

@Component({
  imports: [ReactiveFormsModule, PhoneInputComponent],
  template: `<app-phone-input [formControl]="control" />`
})
class HostComponent {
  control = new FormControl<string | null>(null);
}

describe('PhoneInputComponent', () => {
  it('formats mobile and landline numbers', () => {
    expect(formatBrazilianPhone('11999998888')).toBe('(11) 99999-8888');
    expect(formatBrazilianPhone('1133334444')).toBe('(11) 3333-4444');
    expect(formatBrazilianPhone('1')).toBe('(1');
  });

  it('emits an E.164 value while typing', () => {
    const fixture = TestBed.createComponent(HostComponent);
    fixture.detectChanges();
    const input = fixture.nativeElement.querySelector('input') as HTMLInputElement;

    input.value = '11999998888';
    input.dispatchEvent(new Event('input'));

    expect(fixture.componentInstance.control.value).toBe('+5511999998888');
    expect(input.value).toBe('(11) 99999-8888');
  });

  it('emits null when cleared and displays a stored value', () => {
    const fixture = TestBed.createComponent(HostComponent);
    fixture.detectChanges();
    fixture.componentInstance.control.setValue('+5511988887777');
    fixture.detectChanges();
    const input = fixture.nativeElement.querySelector('input') as HTMLInputElement;
    expect(input.value).toBe('(11) 98888-7777');

    input.value = '';
    input.dispatchEvent(new Event('input'));
    expect(fixture.componentInstance.control.value).toBeNull();
  });
});
