import { describe, expect, it } from 'vitest';
import { normalizeText, onlyDigits } from './text';

describe('text utils', () => {
  it('removes accents and casing', () => {
    expect(normalizeText('  São Paulo ')).toBe('sao paulo');
  });

  it('keeps only digits', () => {
    expect(onlyDigits('01310-100')).toBe('01310100');
    expect(onlyDigits(null)).toBe('');
  });
});
