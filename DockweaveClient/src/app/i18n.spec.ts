import { readFileSync, readdirSync } from 'node:fs';
import { join } from 'node:path';
import { describe, expect, it } from 'vitest';

const dir = join(process.cwd(), 'public', 'i18n');

const flatten = (value: Record<string, unknown>, prefix = ''): string[] =>
  Object.entries(value).flatMap(([key, child]) =>
    child !== null && typeof child === 'object' ? flatten(child as Record<string, unknown>, `${prefix}${key}.`) : [`${prefix}${key}`]
  );

describe('i18n catalogs', () => {
  const files = readdirSync(dir).filter((f) => f.endsWith('.json'));
  const catalogs = Object.fromEntries(files.map((f) => [f, new Set(flatten(JSON.parse(readFileSync(join(dir, f), 'utf8'))))]));

  it('ships pt-BR, en-US and es-ES', () => {
    expect(files.sort()).toEqual(['en-US.json', 'es-ES.json', 'pt-BR.json']);
  });

  it('has the same keys in every language', () => {
    const reference = catalogs['pt-BR.json'];
    for (const [file, keys] of Object.entries(catalogs)) {
      expect([...reference].filter((k) => !keys.has(k)), `${file} missing keys`).toEqual([]);
      expect([...keys].filter((k) => !reference.has(k)), `${file} extra keys`).toEqual([]);
    }
  });

  it('has an error message for every backend error code used by the client', () => {
    const codes = ['invalid_credentials', 'account_locked', 'email_not_confirmed', 'too_many_requests', 'route_not_found', 'role_locked', 'cannot_deactivate_self'];
    for (const keys of Object.values(catalogs)) {
      for (const code of codes) {
        expect(keys.has(`errors.${code}`)).toBe(true);
      }
    }
  });
});
