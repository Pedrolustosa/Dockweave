import { readFileSync, writeFileSync, mkdirSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';

const root = join(dirname(fileURLToPath(import.meta.url)), '..');
const source = join(root, 'node_modules', 'heroicons', '24', 'outline');
const target = join(root, 'src', 'app', 'shared', 'icons', 'icon-paths.ts');

const names = [
  'squares-2x2', 'map', 'user-circle', 'shield-check', 'arrow-right-on-rectangle', 'bell', 'sun', 'moon',
  'language', 'truck', 'magnifying-glass', 'map-pin', 'check-circle', 'x-mark', 'users', 'key', 'calendar-days',
  'phone', 'chevron-down', 'arrow-path', 'play', 'stop', 'envelope', 'lock-closed', 'identification',
  'clock', 'flag', 'exclamation-triangle', 'bars-3', 'paper-airplane', 'building-office-2', 'adjustments-horizontal'
];

const entries = names.map((name) => {
  const svg = readFileSync(join(source, `${name}.svg`), 'utf8');
  const paths = [...svg.matchAll(/\sd="([^"]+)"/g)].map((m) => m[1]);
  if (!paths.length) {
    throw new Error(`No path found for ${name}`);
  }
  return `  '${name}': ${JSON.stringify(paths)}`;
});

mkdirSync(dirname(target), { recursive: true });
writeFileSync(
  target,
  `export const IconPaths: Record<string, string[]> = {\n${entries.join(',\n')}\n};\n\nexport type IconName = ${names.map((n) => `'${n}'`).join(' | ')};\n`
);
console.log(`Generated ${names.length} icons`);
