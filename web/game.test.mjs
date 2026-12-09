import test from 'node:test';
import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import { createGame, act, tick, offline, encodeSave, decodeSave, status } from './game.js';
import data from './data/canon.json' with { type: 'json' };

const SAVE_KEYS = [
  'ver', 'name', 'rank', 'xp', 'body', 'xpf', 'book', 'xps', 'stages', 'owned',
  'foundation', 'injury', 'wen', 'herbs', 'days', 'sect', 'sectRank', 'contribution',
  'jobs', 'activeJob', 'jobEnds', 'seals', 'insight', 'read', 'rebirths', 'karma',
  'herbClock', 'huntClock', 'activity', 'savedUnix'
];

const ACTIVITIES = ['diam', 'meditasi', 'tempa', 'kitab', 'berburu', 'istirahat'];

test('starting state and meditation accumulate XP continuously', () => {
  const g = createGame(data);
  assert.equal(g.state.rank, 0);
  assert.equal(g.state.wen, 40);
  act(g, 'activity', 'meditasi');
  tick(g, 10);
  assert.equal(g.state.days, 10);
  assert.ok(g.state.xp > 0);
});

test('fractional per-frame income is conserved across small ticks', () => {
  const one = createGame(data), many = createGame(data);
  act(one, 'activity', 'berburu'); act(many, 'activity', 'berburu');
  tick(one, 2);
  for (let i = 0; i < 120; i++) tick(many, 1 / 60);
  assert.equal(many.state.wen, one.state.wen);
  assert.equal(many.state.xpf, one.state.xpf);
});

test('offline credit caps at eight hours and respects last activity', () => {
  const g = createGame(data);
  act(g, 'activity', 'meditasi');
  const credited = offline(g, 90000);
  assert.equal(credited, 28800);
  assert.equal(g.state.days, 28800);
  assert.ok(g.state.xp > 0);
});

test('save roundtrip restores activity and progression', () => {
  const g = createGame(data);
  act(g, 'activity', 'berburu'); tick(g, 60);
  const copy = decodeSave(encodeSave(g));
  assert.equal(copy.state.activity, 'berburu');
  assert.equal(copy.state.wen, g.state.wen);
  assert.equal(copy.state.days, 60);
});

test('the canonical archive has 100 chapters and known names', () => {
  assert.equal(data.archive.length, 100);
  assert.equal(data.realms[7].name, 'Mahaguru Ambang');
  assert.equal(data.books.length, 25);
  assert.equal(data.sects.length, 24);
});

test('canon export has every table, lower-camel rows and the exact shipped archive', () => {
  assert.deepEqual(Object.keys(data).sort(), [
    'archive', 'beasts', 'bodies', 'books', 'herbs', 'kingdoms',
    'realms', 'ruins', 'sealGates', 'sealHomes', 'sealNames', 'sects'
  ]);
  assert.equal(data.realms.length, 8);
  assert.equal(data.bodies.length, 11);
  assert.equal(data.kingdoms.length, 15);
  assert.equal(data.ruins.length, 12);
  assert.equal(data.herbs.length, 12);
  assert.equal(data.beasts.length, 12);
  assert.equal(data.books.length, 25);
  assert.equal(data.sects.length, 24);
  assert.equal(data.realms[7].xpF, undefined);
  assert.equal(data.ruins[0].xpF, 120);
  assert.equal(data.books[0].stages.length, 10);
  assert.deepEqual(data.sealNames, ['Meterai Padang', 'Meterai Hilir', 'Meterai Hulu']);

  const shipped = JSON.parse(readFileSync(new URL('../Assets/StreamingAssets/arsip.json', import.meta.url), 'utf8'));
  assert.deepEqual(data.archive, shipped);

  const upper = (value) => {
    if (Array.isArray(value)) return value.forEach(upper);
    if (value && typeof value === 'object') {
      for (const [key, child] of Object.entries(value)) {
        assert.ok(!/^[A-Z]/.test(key), `row key ${key} is not lower camel`);
        upper(child);
      }
    }
  };
  upper(data);
});

test('activity is validated and rejection is logged', () => {
  const g = createGame(data);
  assert.equal(act(g, 'activity', 'terbang'), false);
  assert.equal(g.state.activity, 'diam');
  assert.match(g.log.at(-1), /latihan/i);
  for (const activity of ACTIVITIES) {
    assert.equal(act(g, 'activity', activity), true);
    assert.equal(g.state.activity, activity);
  }
});

test('status reports reasons without logging and clears when available', () => {
  const g = createGame(data);
  const before = g.log.length;
  const blocked = status(g);
  assert.match(blocked.advance, /XP-T/);
  assert.match(blocked.body, /XP-F/);
  assert.match(blocked.stage, /kitab/i);
  assert.match(blocked.seal, /Meterai Padang/);
  assert.equal(g.log.length, before);

  g.state.rank = 7; g.state.xp = 1e9; g.state.body = 10; g.state.xpf = 1e9;
  g.state.book = 0; g.state.owned = [0]; g.state.stages[0] = 10; g.state.xps = 1e9;
  g.state.jobs = 9; g.state.insight = 2; g.state.seals = 3; g.state.wen = 1000;
  const open = status(g);
  assert.equal(open.advance, null);
  assert.equal(open.body, null);
  assert.equal(open.stage, null);
  assert.equal(open.seal, null);
});

test('actions cover books, sect, tea, archive, expedition, rebirth and rename', () => {
  const g = createGame(data);
  g.state.wen = 5000;

  assert.equal(act(g, 'learn', 0), true);
  assert.equal(g.state.book, 0);
  assert.deepEqual(g.state.owned, [0]);
  assert.equal(act(g, 'learn', 0), false);
  assert.equal(act(g, 'learn', 999), false);

  assert.equal(act(g, 'learn', 3), true);
  assert.equal(act(g, 'select', 0), true);
  assert.equal(g.state.book, 0);
  assert.equal(act(g, 'select', 9), false);

  g.state.xps = 100;
  assert.equal(act(g, 'stage'), true);
  assert.equal(g.state.stages[0], 1);
  assert.match(g.log.at(-1), /Kuda-kuda Awan/);

  assert.equal(act(g, 'join', 0), true);
  assert.equal(g.state.sect, 0);
  assert.equal(act(g, 'join', 1), false);
  assert.equal(act(g, 'contribute'), true);
  assert.equal(g.state.sectRank, 1);

  g.state.herbs = 1; g.state.injury = 40; g.state.foundation = 30;
  assert.equal(act(g, 'recover'), true);
  assert.equal(g.state.herbs, 0);
  assert.equal(g.state.injury, 10);
  assert.equal(act(g, 'recover'), false);

  assert.equal(act(g, 'read', 1), true);
  assert.equal(act(g, 'read', 1), false);
  for (let id = 2; id <= 10; id++) assert.equal(act(g, 'read', id), true);
  assert.equal(g.state.insight, 1);

  g.state.rank = 3; g.state.body = 2;
  assert.equal(act(g, 'job', 0), true);
  assert.equal(act(g, 'job', 1), false);
  tick(g, 8);
  assert.equal(g.state.jobs, 1);
  assert.equal(g.state.activeJob, -1);

  assert.equal(act(g, 'rename', '  Penyalin Uji  '), true);
  assert.equal(g.state.name, 'Penyalin Uji');
  assert.equal(act(g, 'rename', '   '), false);
  assert.equal(act(g, 'nonsense'), false);

  g.state.rank = 5; g.state.body = 5; g.state.xp = 1000;
  assert.equal(act(g, 'rebirth'), true);
  assert.equal(g.state.rank, 0);
  assert.equal(g.state.rebirths, 1);
  assert.ok(g.state.karma >= 1000);
});

test('save encoding is the C# schema with a lowercase activity and validates on decode', () => {
  const g = createGame(data);
  act(g, 'activity', 'kitab');
  tick(g, 3.25);
  const text = encodeSave(g);
  const raw = JSON.parse(text);
  assert.deepEqual(Object.keys(raw), SAVE_KEYS);
  assert.equal(raw.activity, 'kitab');
  assert.ok(ACTIVITIES.includes(raw.activity));
  assert.equal(typeof raw.days, 'number');
  assert.ok(Math.abs(raw.savedUnix - Date.now() / 1000) < 5);

  const restored = decodeSave(text);
  assert.ok(restored && restored.state);
  assert.equal(restored.state.activity, 'kitab');
  assert.deepEqual(restored.state.stages, g.state.stages);
  assert.deepEqual(restored.state.read, g.state.read);

  const viaCreate = createGame(data, restored.state);
  assert.equal(viaCreate.state.days, g.state.days);
  assert.equal(act(viaCreate, 'activity', 'tempa'), true);

  for (const bad of ['', '{broken', '[]', 'null', '42', JSON.stringify({ ...raw, activity: 'terbang' })]) {
    assert.equal(decodeSave(bad), null, `should reject: ${bad.slice(0, 30)}`);
  }
  assert.equal(decodeSave(JSON.stringify({ ...raw, rank: '1' })), null);
  assert.equal(decodeSave(JSON.stringify({ ...raw, stages: 'nope' })), null);
});

test('a greedy playthrough completes the three seals through the public API', () => {
  const g = createGame(data);
  const nextChapter = () => {
    const upto = Math.min(100, 20 + 15 * g.state.rank);
    for (let id = 1; id <= upto; id++) if (!g.state.read.includes(id)) return id;
    return 0;
  };

  for (let day = 0; day < 200000 && g.state.seals < 3; day++) {
    let acted = false;
    if (g.state.book < 0) acted = act(g, 'learn', 0);
    if (!acted && status(g).body === null) acted = act(g, 'body');
    if (!acted && g.state.book >= 0 && status(g).stage === null) acted = act(g, 'stage');
    if (!acted && status(g).advance === null) acted = act(g, 'advance');
    if (!acted && status(g).seal === null) acted = act(g, 'claim');
    if (!acted && g.state.sect < 0 && g.state.wen >= 560) acted = act(g, 'join', 0);
    if (!acted && g.state.sect >= 0 && g.state.sectRank < 1 && g.state.wen >= 500 * (g.state.sectRank + 1)) {
      acted = act(g, 'contribute');
    }
    if (!acted && g.state.insight < 2) {
      const id = nextChapter();
      if (id) acted = act(g, 'read', id);
    }
    if (!acted && g.state.activeJob < 0 && g.state.jobs < 9 && g.state.rank >= 3 && g.state.wen >= 200) {
      acted = act(g, 'job', g.state.rank - 3);
    }

    if (!acted) {
      let activity = 'meditasi';
      if (g.state.body < g.state.rank) activity = 'tempa';
      else if (g.state.wen < 600) activity = 'berburu';
      else if (g.state.book >= 0) activity = 'kitab';
      act(g, 'activity', activity);
      tick(g, 1);
    }
  }

  assert.equal(g.state.seals, 3);
  assert.equal(g.state.rank, 7);
  assert.equal(g.state.jobs >= 9, true);
  assert.equal(g.state.insight >= 2, true);
  assert.match(g.log.join('\n'), /Tiga meterai lengkap/);
});
