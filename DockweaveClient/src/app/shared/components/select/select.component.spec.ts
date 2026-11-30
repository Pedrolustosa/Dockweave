import { Component } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { FormControl, ReactiveFormsModule } from '@angular/forms';
import { describe, expect, it } from 'vitest';
import { SelectComponent } from './select.component';

@Component({
  imports: [ReactiveFormsModule, SelectComponent],
  template: `<app-select [formControl]="control" [options]="options" placeholder="Pick" />`
})
class HostComponent {
  control = new FormControl<string | null>('35');
  options = [
    { value: '35', label: 'SP' },
    { value: '33', label: 'RJ' }
  ];
}

describe('SelectComponent', () => {
  it('renders options and writes the selected value to the form', () => {
    const fixture = TestBed.createComponent(HostComponent);
    fixture.detectChanges();
    const select = fixture.nativeElement.querySelector('select') as HTMLSelectElement;
    expect(select.options.length).toBe(3);
    expect(select.value).toBe('35');

    select.value = '33';
    select.dispatchEvent(new Event('change'));
    expect(fixture.componentInstance.control.value).toBe('33');
  });
});
