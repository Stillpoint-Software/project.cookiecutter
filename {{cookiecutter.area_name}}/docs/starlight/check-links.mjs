// Fails the build when a page links to a page, file or heading that does not exist in dist.
import { existsSync, globSync, readFileSync, statSync } from 'node:fs';
import { join } from 'node:path';

const base = (process.env.DOCS_BASE ?? '/').replace(/\/$/, '');
const pages = globSync('**/*.html', { cwd: 'dist' }).map((file) => file.replaceAll('\\', '/'));
const broken = [];

for (const page of pages) {
  const from = new URL(`${base}/${page}`, 'http://docs');
  const html = readFileSync(join('dist', page), 'utf8');

  for (const [, link] of html.matchAll(/\s(?:href|src)="([^"]+)"/g)) {
    const url = new URL(link.replaceAll('&amp;', '&'), from);
    if (url.origin !== from.origin) continue;

    if (!isValid(url)) broken.push(`${page} -> ${link}`);
  }
}

function isValid(url) {
  if (url.pathname !== base && !url.pathname.startsWith(`${base}/`)) return false;

  const path = decodeURIComponent(url.pathname.slice(base.length)).replace(/^\//, '');
  const file = [path, `${path}.html`, join(path, 'index.html')]
    .map((candidate) => join('dist', candidate))
    .find((candidate) => existsSync(candidate) && statSync(candidate).isFile());
  if (!file) return false;

  const id = decodeURIComponent(url.hash.slice(1));
  return !id || !file.endsWith('.html') || readFileSync(file, 'utf8').includes(`id="${id}"`);
}

if (broken.length) {
  console.error(`Broken links:\n${[...new Set(broken)].join('\n')}`);
  process.exit(1);
}
console.log(`No broken links in ${pages.length} pages.`);
