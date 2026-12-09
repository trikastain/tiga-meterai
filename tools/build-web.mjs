import { build } from 'esbuild';
import { mkdir, copyFile, readFile, rm, writeFile } from 'node:fs/promises';
import path from 'node:path';

const root = process.cwd();
const web = path.join(root, 'web');
const out = path.join(root, 'Builds', 'Web');
const meta = JSON.parse(await readFile(path.join(root, 'package.json'), 'utf8'));
const commit = await import('node:child_process').then(({ execFileSync }) => {
  try { return execFileSync('git', ['rev-parse', '--short', 'HEAD'], { encoding: 'utf8' }).trim(); }
  catch { return 'local'; }
});

await rm(out, { recursive: true, force: true });
await mkdir(out, { recursive: true });
await build({
  entryPoints: [path.join(web, 'app.js')],
  bundle: true,
  minify: true,
  format: 'esm',
  target: ['es2022'],
  outfile: path.join(out, 'app.js'),
  sourcemap: false,
});
for (const name of ['index.html', 'style.css']) await copyFile(path.join(web, name), path.join(out, name));
await mkdir(path.join(out, 'data'), { recursive: true });
await copyFile(path.join(web, 'data', 'canon.json'), path.join(out, 'data', 'canon.json'));
await writeFile(path.join(out, 'version.json'), JSON.stringify({ version: meta.version || '0.1.0', commit, builtAt: new Date().toISOString() }, null, 2));
console.log(`Browser build written to ${out}`);
