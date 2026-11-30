import { Component } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { FormControl, ReactiveFormsModule } from '@angular/forms';
import { describe, expect, it } from 'vitest';
import { DatePickerComponent } from './date-picker.component';

@Component({
  imports: [ReactiveFormsModule, DatePickerComponent],
  template: `<app-date-picker [formControl]="control" />`
})
class HostComponent {
  control = new FormControl<string | null>('1990-05-20');
}

describe('DatePickerComponent', () => {
  it('shows the initial value and propagates changes', () => {
    const fixture = TestBed.createComponent(HostComponent);
    fixture.detectChanges();
    const input = fixture.nativeElement.querySelector('input') as HTMLInputElement;
    expect(input.value).toBe('1990-05-20');

    input.value = '2001-02-03';
    input.dispatchEvent(new Event('input'));
    expect(fixture.componentInstance.control.value).toBe('2001-02-03');

    input.value = '';
    input.dispatchEvent(new Event('input'));
    expect(fixture.componentInstance.control.value).toBeNull();
  });
});
