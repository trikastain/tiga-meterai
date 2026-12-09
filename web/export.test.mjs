import test from 'node:test';
import assert from 'node:assert/strict';
import { execFileSync } from 'node:child_process';
import { mkdtempSync, readFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { join } from 'node:path';

const root = new URL('..', import.meta.url).pathname;
const run = (out) => execFileSync('bash', ['tools/export_web_canon.sh', 'Assets/StreamingAssets/arsip.json', out], {
  cwd: root,
  encoding: 'utf8'
});

test('canon exporter is deterministic and preserves the shipped archive bytes', () => {
  const dir = mkdtempSync(join(tmpdir(), 'tm-canon-'));
  const first = join(dir, 'first.json');
  const second = join(dir, 'second.json');
  run(first);
  run(second);
  const a = readFileSync(first, 'utf8');
  const b = readFileSync(second, 'utf8');
  assert.equal(a, b);

  const canon = JSON.parse(a);
  const shipped = JSON.parse(readFileSync(join(root, 'Assets/StreamingAssets/arsip.json'), 'utf8'));
  assert.deepEqual(canon.archive, shipped);
  assert.equal(canon.realms[7].name, 'Mahaguru Ambang');
  assert.equal(canon.bodies[10].kati, 175);
  assert.equal(canon.books[24].stages[9], 'Kembalikan Cawan');
  assert.equal(canon.ruins[0].xpF, 120);
  assert.equal(canon.sects[23].code, 'SK24');
  assert.equal(canon.kingdoms[0].book, 'Kitab Jalan Teh');
  assert.equal(canon.herbs[11].code, 'TQ12');
  assert.equal(canon.beasts[11].grade, 3);
  assert.deepEqual(canon.sealGates, [
    'T3, tiga ekspedisi selesai, 300 wen untuk salinan bersaksi',
    'T5, enam ekspedisi, satu kitab pada tahap 3',
    'T7, sembilan ekspedisi, dua wawasan yang diakui'
  ]);
});
