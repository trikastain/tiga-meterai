import { createServer } from 'node:http';
import { readFile, stat } from 'node:fs/promises';
import path from 'node:path';

const root = path.resolve(process.argv[2] || 'Builds/Web');
const port = Number(process.env.PORT || 4173);
const types = { '.html': 'text/html; charset=utf-8', '.js': 'text/javascript; charset=utf-8', '.css': 'text/css; charset=utf-8', '.json': 'application/json; charset=utf-8' };

createServer(async (req, res) => {
  try {
    const pathname = decodeURIComponent(new URL(req.url, 'http://localhost').pathname);
    const requested = path.resolve(root, '.' + pathname);
    if (!requested.startsWith(root + path.sep) && requested !== root) throw Object.assign(new Error('Not found'), { status: 404 });
    let file = requested;
    try { if ((await stat(file)).isDirectory()) file = path.join(file, 'index.html'); }
    catch { if (pathname === '/') file = path.join(root, 'index.html'); else throw Object.assign(new Error('Not found'), { status: 404 }); }
    const body = await readFile(file);
    res.writeHead(200, { 'Content-Type': types[path.extname(file)] || 'application/octet-stream', 'Cache-Control': 'no-cache', 'X-Content-Type-Options': 'nosniff' });
    res.end(body);
  } catch (err) {
    res.writeHead(err.status || 500, { 'Content-Type': 'text/plain; charset=utf-8' });
    res.end(err.status === 404 ? 'Not found' : 'Internal server error');
  }
}).listen(port, '0.0.0.0', () => console.log(`Serving ${root} at http://localhost:${port}`));
