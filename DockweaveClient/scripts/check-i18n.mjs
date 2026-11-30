import { readFileSync, readdirSync } from 'node:fs';
import { join } from 'node:path';

const dir = new URL('../public/i18n/', import.meta.url).pathname.replace(/^\/([A-Za-z]:)/, '$1');
const files = readdirSync(dir).filter((f) => f.endsWith('.json'));

const flatten = (value, prefix = '') =>
  Object.entries(value).flatMap(([key, child]) =>
    child !== null && typeof child === 'object' ? flatten(child, `${prefix}${key}.`) : [`${prefix}${key}`]
  );

const keys = Object.fromEntries(files.map((f) => [f, new Set(flatten(JSON.parse(readFileSync(join(dir, f), 'utf8'))))]));
const union = new Set(Object.values(keys).flatMap((s) => [...s]));
let failed = false;

for (const [file, set] of Object.entries(keys)) {
  const missing = [...union].filter((k) => !set.has(k));
  if (missing.length) {
    failed = true;
    console.error(`${file} is missing ${missing.length} key(s):\n  ${missing.join('\n  ')}`);
  }
}

if (failed) {
  process.exit(1);
}

console.log(`i18n parity OK: ${files.length} languages, ${union.size} keys each`);
