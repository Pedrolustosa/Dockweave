import { TestBed } from '@angular/core/testing';
import { describe, expect, it } from 'vitest';
import { StatCardComponent } from './stat-card.component';

describe('StatCardComponent', () => {
  it('renders label and value', () => {
    const fixture = TestBed.createComponent(StatCardComponent);
    fixture.componentRef.setInput('label', 'Permissions');
    fixture.componentRef.setInput('value', 5);
    fixture.componentRef.setInput('icon', 'key');
    fixture.detectChanges();

    const text = (fixture.nativeElement as HTMLElement).textContent ?? '';
    expect(text).toContain('Permissions');
    expect(fixture.nativeElement.querySelector('[data-testid="stat-value"]').textContent).toContain('5');
    expect(fixture.nativeElement.querySelector('svg path')).not.toBeNull();
  });
});
