// Mesin aturan Jianghu Tiga Meterai untuk browser.
// Ini port langsung dari Assets/Scripts/Core/{Progress,Journey,Canon}.cs:
// angka, gerbang, dan urutan efek harus tetap sama dengan versi Unity.
// Tanpa DOM, tanpa penyimpanan: semua efek samping lewat state dan log.

export const DayPerSecond = 1.0;
export const OfflineCapSeconds = 8 * 3600;
export const FoundationForBreakthrough = 60;
export const MaxRealm = 7;
export const MaxBody = 10;
export const MaxStage = 10;

const ACTIVITIES = ['diam', 'meditasi', 'tempa', 'kitab', 'berburu', 'istirahat'];
const SAVE_KEYS = [
  'ver', 'name', 'rank', 'xp', 'body', 'xpf', 'book', 'xps', 'stages', 'owned',
  'foundation', 'injury', 'wen', 'herbs', 'days', 'sect', 'sectRank', 'contribution',
  'jobs', 'activeJob', 'jobEnds', 'seals', 'insight', 'read', 'rebirths', 'karma',
  'herbClock', 'huntClock', 'activity', 'savedUnix',
];
const SECT_RANKS = ['Murid luar', 'Murid dalam', 'Murid inti', 'Pengurus'];

export function cost(n) {
  if (n < 1) return 0;
  if (n > 10) n = 10;
  let f = 1;
  for (let i = 2; i <= n; i++) f *= i;
  return 100 * f;
}

export function bookPrice(index) { return 200 + 150 * index; }

const clamp = (v, lo, hi) => Math.max(lo, Math.min(hi, v));
const num = (n) => Math.floor(Number(n) || 0).toLocaleString('en-US');

function blankState() {
  return {
    ver: 1,
    name: 'Penyalin Tanpa Nama',
    rank: 0, xp: 0,
    body: 0, xpf: 0,
    book: -1, xps: 0,
    stages: new Array(25).fill(0),
    owned: [],
    foundation: 10,
    injury: 0,
    wen: 40,
    herbs: 1,
    days: 0,
    sect: -1, sectRank: 0, contribution: 0,
    jobs: 0, activeJob: -1, jobEnds: 0,
    seals: 0, insight: 0,
    read: [],
    rebirths: 0, karma: 0,
    herbClock: 0, huntClock: 0,
    activity: 'diam',
    savedUnix: 0,
  };
}

export function createGame(data, restored) {
  const state = restored ? normalise(restored) : blankState();
  const game = { data, state, log: [], carry: { t: 0, f: 0, s: 0, wen: 0 } };
  say(game, 'Kamu membuka mata di bilik penyalin, tiga hari perjalanan dari Jiuyuejing.');
  return game;
}

function normalise(input) {
  const s = blankState();
  if (!input || typeof input !== 'object') return s;
  for (const key of SAVE_KEYS) if (input[key] !== undefined) s[key] = input[key];
  s.stages = Array.from({ length: 25 }, (_, i) => Math.max(0, Math.min(MaxStage, Number((input.stages || [])[i]) || 0)));
  s.owned = uniqueInts(input.owned, -1, 24);
  s.read = uniqueInts(input.read, 1, 100);
  s.rank = clamp(Math.trunc(Number(s.rank) || 0), 0, MaxRealm);
  s.body = clamp(Math.trunc(Number(s.body) || 0), 0, MaxBody);
  s.book = clamp(Math.trunc(Number(s.book ?? -1)), -1, 24);
  s.sect = Math.trunc(Number(s.sect ?? -1));
  s.sectRank = clamp(Math.trunc(Number(s.sectRank) || 0), 0, 3);
  s.activeJob = clamp(Math.trunc(Number(s.activeJob ?? -1)), -1, 11);
  s.seals = clamp(Math.trunc(Number(s.seals) || 0), 0, 3);
  s.foundation = clamp(Number(s.foundation) || 0, 0, 100);
  s.injury = clamp(Number(s.injury) || 0, 0, 100);
  s.days = Math.max(0, Number(s.days) || 0);
  s.wen = Math.max(0, Math.trunc(Number(s.wen) || 0));
  s.herbs = Math.max(0, Math.trunc(Number(s.herbs) || 0));
  s.activity = ACTIVITIES.includes(s.activity) ? s.activity : 'diam';
  return s;
}

function uniqueInts(list, lo, hi) {
  if (!Array.isArray(list)) return [];
  const out = [];
  for (const raw of list) {
    const value = Math.trunc(Number(raw));
    if (Number.isFinite(value) && value >= lo && value <= hi && !out.includes(value)) out.push(value);
  }
  return out;
}

function say(game, message) {
  if (!message) return;
  game.log.push(message);
  if (game.log.length > 60) game.log.shift();
}

const stageOf = (s) => (s.book >= 0 && s.stages[s.book] !== undefined ? s.stages[s.book] : 0);

// ---- multipliers (Journey.cs 58-88) ---------------------------------------

function multT(g) {
  const s = g.state;
  let m = 1 + 0.10 * s.sectRank + 0.06 * stageOf(s) + 0.25 * s.rebirths;
  m *= 0.80 + 0.004 * s.foundation;
  if (s.herbs > 0) m *= 1.12;
  if (s.book < 0 && s.sect < 0) m *= 0.50;
  if (s.injury >= 60) m *= 0.25;
  else if (s.injury > 0) m *= 1.0 - s.injury / 300.0;
  return m;
}

function multF(g) {
  const s = g.state;
  let m = 1 + 0.05 * s.sectRank + 0.02 * s.body;
  if (s.wen < 20) m *= 0.45;
  if (s.injury >= 60) m *= 0.20;
  return m;
}

function multS(g) {
  const s = g.state;
  const m = 1 + 0.10 * s.sectRank;
  if (s.book < 0) return 0.25;
  if (s.injury >= 80) return m * 0.30;
  return m;
}

function multWen(g) {
  const s = g.state;
  return (1 + 0.05 * s.rank) * (1 + 0.10 * s.sectRank);
}

export function rates(g) {
  return {
    xp: 55 * multT(g),
    xpf: 25 * multF(g),
    xps: 40 * multS(g) + 6 * multT(g),
    wen: 9 * multWen(g),
  };
}

function earn(amount, box, key) {
  const total = amount + box[key];
  const whole = Math.floor(Math.abs(total)) * Math.sign(total);
  box[key] = total - whole;
  return whole;
}

// ---- clock (Journey.cs 91-174) --------------------------------------------

export function tick(g, seconds) {
  if (!(seconds > 0)) return;
  simulate(g, seconds * DayPerSecond);
}

export function offline(g, seconds) {
  if (!(seconds > 0)) return 0;
  const credited = Math.min(seconds, OfflineCapSeconds);
  simulate(g, credited * DayPerSecond);
  if (credited >= 60) say(g, `Delapan jam terakhir: ${num(credited * DayPerSecond)} hari latihan tercatat.`);
  return credited;
}

function simulate(g, days) {
  if (!(days > 0)) return;
  const s = g.state;
  switch (s.activity) {
    case 'meditasi':
      s.xp += earn(55.0 * multT(g) * days, g.carry, 't');
      s.foundation += 0.60 * days;
      s.injury -= 0.15 * days;
      break;
    case 'tempa':
      s.xpf += earn(25.0 * multF(g) * days, g.carry, 'f');
      s.foundation += 2.50 * days;
      s.injury += 0.35 * days;
      break;
    case 'kitab':
      if (s.book >= 0) {
        s.xps += earn(40.0 * multS(g) * days, g.carry, 's');
        s.xp += earn(6.0 * multT(g) * days, g.carry, 't');
      }
      s.foundation += 0.20 * days;
      s.injury -= 0.10 * days;
      break;
    case 'berburu':
      s.wen += earn(9.0 * multWen(g) * days, g.carry, 'wen');
      s.xpf += earn(12.0 * multF(g) * days, g.carry, 'f');
      if (s.book >= 0) s.xps += earn(15.0 * multS(g) * days, g.carry, 's');
      s.injury += 1.20 * days;
      s.huntClock += days;
      while (s.huntClock >= 25) {
        s.huntClock -= 25;
        s.herbs++;
        say(g, 'Sekar ramuan liar: +1 ikat tumbuhan berqi.');
      }
      break;
    case 'istirahat':
      s.foundation += 6.0 * days;
      s.injury -= 3.0 * days;
      break;
  }

  s.days += days;

  if (s.herbs > 0 && (s.activity === 'meditasi' || s.activity === 'kitab')) {
    s.herbClock += days;
    while (s.herbClock >= 150 && s.herbs > 0) {
      s.herbClock -= 150;
      s.herbs--;
    }
  }

  s.foundation = clamp(s.foundation, 0, 100);
  s.injury = clamp(s.injury, 0, 100);

  if (s.activeJob >= 0 && s.days >= s.jobEnds) resolveJob(g);
}

// ---- gates (Journey.cs 177-276) ------------------------------------------

function advanceBlock(g) {
  const s = g.state;
  if (s.rank >= MaxRealm) return 'Sudah di Mahaguru Ambang, puncak kanon.';
  const next = s.rank + 1;
  if (s.xp < cost(next)) return `XP-T ${num(s.xp)} / ${num(cost(next))}.`;
  if (s.foundation < FoundationForBreakthrough) return `Fondasi nadi ${Math.round(s.foundation)} / ${FoundationForBreakthrough} - duduk, tempa, atau minum teh.`;
  if (s.body < next - 1) return `Gerbang G6: raga F${next - 1} diperlukan untuk T${next}.`;
  if (s.book < 0 && s.sect < 0) return 'Gerbang G1 Akses: butuh kitab atau guru.';
  if (next >= 4 && s.sectRank < 1 && s.insight < 1) return 'Gerbang G2 Demonstrasi: diuji di bawah pengawasan (sekta atau wawasan).';
  if (next >= 6 && s.insight < 2) return 'Gerbang G3 Pengakuan: butuh dua wawasan yang dapat diperiksa.';
  return null;
}

function bodyBlock(g) {
  const s = g.state;
  if (s.body >= MaxBody) return 'Raga sudah di batas manusia menurut kanon.';
  const next = s.body + 1;
  if (s.xpf < cost(next)) return `XP-F ${num(s.xpf)} / ${num(cost(next))}.`;
  if (s.foundation < 40) return 'Fondasi nadi di bawah 40; tubuh menolak tempaan.';
  if (next >= 4 && s.wen < 120) return 'Gerbang F4: makan berprotein butuh 120 wen.';
  if (next >= 6 && s.rank < 5) return 'Gerbang F6: butuh qi penyembuh T5+ atau tabib keluarga.';
  return null;
}

function stageBlock(g) {
  const s = g.state;
  if (s.book < 0) return 'Belum ada kitab yang dilatih.';
  const stage = stageOf(s);
  if (stage >= MaxStage) return 'Kitab ini sudah di tahap 10.';
  if (s.xps < cost(stage + 1)) return `XP-S ${num(s.xps)} / ${num(cost(stage + 1))} untuk tahap ${stage + 1}.`;
  return null;
}

function sealBlock(g) {
  const s = g.state;
  const seal = s.seals;
  if (seal >= 3) return 'Ketiga meterai sudah disaksikan.';
  if (seal === 0) {
    if (s.rank < 3) return 'Meterai Padang: butuh T3.';
    if (s.jobs < 3) return `Ekspedisi ${s.jobs}/3.`;
    if (s.wen < 300) return 'Butuh 300 wen untuk salinan bersaksi.';
  } else if (seal === 1) {
    if (s.rank < 5) return 'Meterai Hilir: butuh T5.';
    if (s.jobs < 6) return `Ekspedisi ${s.jobs}/6.`;
    if (stageOf(s) < 3) return 'Satu kitab harus di tahap 3.';
  } else {
    if (s.rank < 7) return 'Meterai Hulu: butuh T7.';
    if (s.jobs < 9) return `Ekspedisi ${s.jobs}/9.`;
    if (s.insight < 2) return `Wawasan ${s.insight}/2 - baca arsip sampai penuh.`;
  }
  return null;
}

const terminal = (block, ...finals) => (block == null || finals.some((f) => block.startsWith(f)) ? null : block);

export function status(g) {
  return {
    advance: terminal(advanceBlock(g), 'Sudah di Mahaguru'),
    body: terminal(bodyBlock(g), 'Raga sudah di batas'),
    stage: terminal(stageBlock(g), 'Kitab ini sudah di tahap'),
    seal: terminal(sealBlock(g), 'Ketiga meterai sudah'),
  };
}

// ---- actions (Journey.cs 215-508) ----------------------------------------

export function act(g, action, value) {
  switch (action) {
    case 'activity': return chooseActivity(g, value);
    case 'advance': return advance(g);
    case 'body': return raiseBody(g);
    case 'stage': return raiseStage(g);
    case 'learn': return learn(g, value);
    case 'select': return selectBook(g, value);
    case 'recover': return recover(g);
    case 'join': return joinSect(g, value);
    case 'contribute': return contribute(g);
    case 'job': return takeJob(g, value);
    case 'claim': return claimSeal(g);
    case 'read': return readChapter(g, value);
    case 'rebirth': return reincarnate(g);
    case 'rename': return rename(g, value);
    default:
      say(g, 'Tindakan itu tidak dikenal.');
      return false;
  }
}

function chooseActivity(g, value) {
  if (!ACTIVITIES.includes(value)) {
    say(g, 'Latihan itu tidak ada; pilih meditasi, tempa, kitab, berburu, istirahat, atau diam.');
    return false;
  }
  g.state.activity = value;
  return true;
}

function advance(g) {
  const why = advanceBlock(g);
  if (why) { say(g, why); return false; }
  const s = g.state;
  const next = s.rank + 1;
  s.xp -= cost(next);
  s.rank = next;
  s.foundation = Math.max(0, s.foundation - 40);
  const realm = g.data.realms[next];
  say(g, `Terobosan nadi: T${next} ${realm.name}. ${realm.body}`);
  if (next === 3) say(g, 'Peta Tianlu terbuka: kafilah dan ekspedisi jauh kini masuk akal.');
  if (next === 5) say(g, 'Meterai Padang dapat disaksikan (halaman Warisan).');
  return true;
}

function raiseBody(g) {
  const why = bodyBlock(g);
  if (why) { say(g, why); return false; }
  const s = g.state;
  const next = s.body + 1;
  s.xpf -= cost(next);
  if (next >= 4) s.wen -= 120;
  s.body = next;
  s.foundation = Math.max(0, s.foundation - 30);
  s.injury = Math.max(0, s.injury - 10);
  const body = g.data.bodies[next];
  say(g, `Raga naik ke F${next} ${body.name} - beban angkut ${body.kati} kati.`);
  return true;
}

function raiseStage(g) {
  const why = stageBlock(g);
  if (why) { say(g, why); return false; }
  const s = g.state;
  const stage = stageOf(s);
  s.xps -= cost(stage + 1);
  s.stages[s.book] = stage + 1;
  const book = g.data.books[s.book];
  say(g, `${book.name} - tahap ${stage + 1}: ${book.stages[stage]}`);
  return true;
}

function learn(g, index) {
  const s = g.state;
  if (!Number.isInteger(index) || index < 0 || index >= g.data.books.length) return false;
  if (s.owned.includes(index)) {
    say(g, 'Kitab itu sudah ada di peti; salinan tambahan tidak menambah apa pun.');
    return false;
  }
  const price = bookPrice(index);
  if (s.wen < price) {
    say(g, `Harga ${price} wen; belum cukup.`);
    return false;
  }
  s.wen -= price;
  s.owned.push(index);
  s.book = index;
  s.xps = 0;
  const book = g.data.books[index];
  say(g, `Kitab ${book.name} (${book.code}) dibeli seharga ${price} wen.`);
  return true;
}

function selectBook(g, index) {
  const s = g.state;
  if (!s.owned.includes(index)) return false;
  s.book = index;
  say(g, 'Kitab dilatih: ' + g.data.books[index].name);
  return true;
}

function recover(g) {
  const s = g.state;
  if (s.herbs <= 0) { say(g, 'Tidak ada ramuan tersisa.'); return false; }
  s.herbs--;
  s.foundation = clamp(s.foundation + 20, 0, 100);
  s.injury = clamp(s.injury - 30, 0, 100);
  say(g, 'Teh Tujuh Hening: fondasi +20, luka -30. (Kanon: ramuan tidak memberi XP.)');
  return true;
}

function joinSect(g, index) {
  const s = g.state;
  if (!Number.isInteger(index) || index < 0 || index >= g.data.sects.length) return false;
  if (s.sect === index) { say(g, 'Sudah menjadi murid luar di sana.'); return false; }
  if (s.sect >= 0) { say(g, 'Keluar dari sekte lama belum diizinkan pada prototipe ini.'); return false; }
  if (s.wen < 500) { say(g, 'Iuran masuk 500 wen belum cukup.'); return false; }
  s.wen -= 500;
  s.sect = index;
  s.sectRank = 0;
  s.contribution = 0;
  say(g, 'Diterima sebagai murid luar ' + g.data.sects[index].name + '. Guru membuka Gerbang G3 nanti.');
  return true;
}

function contribute(g) {
  const s = g.state;
  if (s.sect < 0) { say(g, 'Belum ada sekte.'); return false; }
  if (s.sectRank >= 3) { say(g, 'Sudah murid inti.'); return false; }
  const need = 500 * (s.sectRank + 1);
  if (s.wen < need) { say(g, `Butuh ${need} wen untuk naik tingkat sekte.`); return false; }
  s.wen -= need;
  s.contribution += need;
  s.sectRank++;
  say(g, 'Tingkat sekte naik: ' + SECT_RANKS[s.sectRank]);
  return true;
}

function takeJob(g, index) {
  const s = g.state;
  if (!Number.isInteger(index) || index < 0 || index >= g.data.ruins.length) return false;
  if (s.activeJob >= 0) { say(g, 'Hanya satu ekspedisi sekaligus - regu tidak bisa dibelah.'); return false; }
  const ruin = g.data.ruins[index];
  if (s.rank < ruin.minRealm) { say(g, `${ruin.name} menuntut T${ruin.minRealm}.`); return false; }
  s.activeJob = index;
  s.jobEnds = s.days + ruin.days;
  say(g, `Regu berangkat ke ${ruin.name} (${ruin.region}); kembali dalam ${ruin.days} hari.`);
  return true;
}

function resolveJob(g) {
  const s = g.state;
  const index = s.activeJob;
  s.activeJob = -1;
  if (index < 0 || index >= g.data.ruins.length) return;

  const ruin = g.data.ruins[index];
  let power = s.rank * 3 + s.body * 2 + stageOf(s) + (s.sect >= 0 ? 2 : 0);
  if (s.injury > 50) power -= 3;
  const diff = ruin.difficulty * 3;

  s.jobs++;
  if (power >= diff) {
    s.wen += ruin.wen;
    s.herbs += ruin.herbs;
    s.xpf += ruin.xpF;
    if (s.book >= 0) s.xps += 30;
    say(g, `${ruin.name} selesai. +${ruin.wen} wen, +${ruin.herbs} ikat ramuan. Temuan: ${ruin.find}.`);
  } else {
    s.wen += Math.floor(ruin.wen / 3);
    s.xpf += Math.floor(ruin.xpF / 2);
    s.injury = clamp(s.injury + 45, 0, 100);
    say(g, `${ruin.name} gagal; regu pulang terluka. +${Math.floor(ruin.wen / 3)} wen saja.`);
  }
}

function claimSeal(g) {
  const why = sealBlock(g);
  if (why) { say(g, why); return false; }
  const s = g.state;
  if (s.seals === 0) s.wen -= 300;
  const name = g.data.sealNames[s.seals];
  const home = g.data.sealHomes[s.seals];
  s.seals++;
  say(g, `${name} disaksikan di ${home}. Meterai ${s.seals} dari 3.`);
  if (s.seals >= 3) say(g, 'Tiga meterai lengkap: air, jalur nadi bumi, dan hak berlindung. Prototipe selesai.');
  return true;
}

function readChapter(g, chapterId) {
  const s = g.state;
  const archive = g.data.archive;
  if (!Array.isArray(archive) || !Number.isInteger(chapterId) || chapterId < 1 || chapterId > archive.length) return false;
  if (s.read.includes(chapterId)) return false;
  const limit = 20 + 15 * s.rank;
  if (chapterId > limit) {
    say(g, `Bab ${chapterId} masih terkunci; butuh T${Math.max(1, Math.ceil((chapterId - 20) / 15))}.`);
    return false;
  }
  s.read.push(chapterId);
  s.xp += 5;
  s.foundation += 0.5;
  if (s.read.length % 10 === 0) {
    s.insight++;
    say(g, 'Wawasan +1: catatan itu dapat diperiksa orang lain. (Gerbang G3/G4)');
  }
  return true;
}

function reincarnate(g) {
  const s = g.state;
  if (s.rank < 5) { say(g, 'Warisan hanya terbuka mulai T5.'); return false; }
  s.rebirths++;
  s.karma += s.xp + g.data.realms[s.rank].total;
  s.rank = 0;
  s.xp = 0;
  s.body = 0;
  s.xpf = 0;
  s.xps = 0;
  s.foundation = 10;
  s.injury = 0;
  s.stages = new Array(25).fill(0);
  s.book = s.owned.length > 0 ? s.owned[0] : -1;
  s.wen = Math.floor(s.wen / 2);
  say(g, `Warisan ke-${s.rebirths}: kitab dan arsip bertahan, angka nadi kembali. XP tetap +${s.rebirths * 25}%.`);
  return true;
}

function rename(g, value) {
  const name = String(value == null ? '' : value).trim().slice(0, 32);
  if (!name) { say(g, 'Nama tidak boleh kosong.'); return false; }
  g.state.name = name;
  say(g, 'Nama perjalanan dicatat: ' + name + '.');
  return true;
}

// ---- save (Progress.cs 94-199) -------------------------------------------

export function encodeSave(g) {
  const s = g.state;
  const row = {
    ver: 1,
    name: s.name,
    rank: s.rank,
    xp: Math.trunc(s.xp),
    body: s.body,
    xpf: Math.trunc(s.xpf),
    book: s.book,
    xps: Math.trunc(s.xps),
    stages: s.stages.slice(0, 25),
    owned: s.owned.slice(),
    foundation: round(s.foundation),
    injury: round(s.injury),
    wen: Math.trunc(s.wen),
    herbs: s.herbs,
    days: round(s.days),
    sect: s.sect,
    sectRank: s.sectRank,
    contribution: Math.trunc(s.contribution),
    jobs: s.jobs,
    activeJob: s.activeJob,
    jobEnds: round(s.jobEnds),
    seals: s.seals,
    insight: s.insight,
    read: s.read.slice(),
    rebirths: s.rebirths,
    karma: Math.trunc(s.karma),
    herbClock: round(s.herbClock),
    huntClock: round(s.huntClock),
    activity: s.activity,
    savedUnix: Math.floor(Date.now() / 1000),
  };
  const ordered = {};
  for (const key of SAVE_KEYS) ordered[key] = row[key];
  return JSON.stringify(ordered);
}

const round = (n) => Math.round((Number(n) || 0) * 1e6) / 1e6;

export function decodeSave(text) {
  let raw;
  try { raw = JSON.parse(text); } catch { return null; }
  if (!raw || typeof raw !== 'object' || Array.isArray(raw)) return null;
  if (typeof raw.name !== 'string') return null;
  if (!Number.isInteger(raw.rank) || raw.rank < 0 || raw.rank > MaxRealm) return null;
  if (!Number.isInteger(raw.body) || raw.body < 0 || raw.body > MaxBody) return null;
  if (!Number.isInteger(raw.book) || raw.book < -1 || raw.book > 24) return null;
  if (!Number.isInteger(raw.sect) || raw.sect < -1 || raw.sect > 23) return null;
  if (!Number.isInteger(raw.sectRank) || raw.sectRank < 0 || raw.sectRank > 3) return null;
  if (!Number.isInteger(raw.activeJob) || raw.activeJob < -1 || raw.activeJob > 11) return null;
  if (!Number.isInteger(raw.seals) || raw.seals < 0 || raw.seals > 3) return null;
  if (!ACTIVITIES.includes(raw.activity)) return null;
  for (const key of ['xp', 'xpf', 'xps', 'wen', 'herbs', 'days', 'contribution', 'jobs', 'insight', 'rebirths', 'karma', 'savedUnix', 'foundation', 'injury', 'jobEnds', 'herbClock', 'huntClock']) {
    if (typeof raw[key] !== 'number' || !Number.isFinite(raw[key])) return null;
  }
  if (!Array.isArray(raw.stages) || raw.stages.length !== 25 || raw.stages.some((v) => !Number.isFinite(v))) return null;
  if (!Array.isArray(raw.owned) || !Array.isArray(raw.read)) return null;
  return { state: normalise(raw) };
}
