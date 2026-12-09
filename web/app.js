// Presentasi browser: satu layar, sembilan halaman, digambar ulang dari state game.
// Semua aturan ada di game.js; berkas ini hanya membaca status dan memanggil act().
import * as G from './game.js';
import { missions } from './data/missions.js';

const SAVE_KEY = 'tiga-meterai-web-v1';
const TICK_MS = 250;

const PAGES = [
  ['kultivasi', 'Kultivasi'], ['karakter', 'Karakter'], ['kitab', 'Kitab'],
  ['nadi', 'Nadi'], ['ekspedisi', 'Ekspedisi'], ['peta', 'Peta'],
  ['sekte', 'Sekte'], ['arsip', 'Arsip'], ['warisan', 'Warisan'],
];

const ACTIVITIES = [
  ['meditasi', 'Meditasi', 'XP-T, fondasi naik pelan'],
  ['tempa', 'Tempa raga', 'XP-F, fondasi cepat, luka naik'],
  ['kitab', 'Latih kitab', 'XP-S bila kitab dipilih'],
  ['berburu', 'Berburu', 'Wen, ramuan, XP-F'],
  ['istirahat', 'Istirahat', 'Fondasi besar, luka turun'],
  ['diam', 'Diam', 'Tidak berlatih; tanpa kredit offline'],
];

const $ = (id) => document.getElementById(id);
const el = (tag, attrs = {}, ...kids) => {
  const node = document.createElement(tag);
  for (const [k, v] of Object.entries(attrs)) {
    if (k === 'class') node.className = v;
    else if (k === 'html') node.innerHTML = v;
    else if (k.startsWith('on')) node.addEventListener(k.slice(2), v);
    else if (v !== false && v != null) node.setAttribute(k, v === true ? '' : v);
  }
  for (const kid of kids.flat()) if (kid != null) node.append(kid.nodeType ? kid : document.createTextNode(String(kid)));
  return node;
};

const fmt = (n) => Math.floor(Number(n) || 0).toLocaleString('id-ID');
const pct = (a, b) => (b > 0 ? Math.max(0, Math.min(100, (a / b) * 100)) : 0);
const days = (n) => Math.floor(n || 0);

let data, game, page = 'kultivasi', paused = false, openChapters = new Set(), lastSave = 0;
let missionProgress = {}; // { missionId: {count: number, done: boolean} }
let activeMission = null;
let soundEnabled = false;

function save() {
  try {
    localStorage.setItem(SAVE_KEY, JSON.stringify({ save: G.encodeSave(game), at: Date.now() }));
    lastSave = Date.now();
    $('save-label').textContent = 'Tersimpan ' + new Date(lastSave).toLocaleTimeString('id-ID', { hour: '2-digit', minute: '2-digit' });
  } catch (err) {
    $('save-label').textContent = 'Penyimpanan browser penuh';
  }
}

function load() {
  try {
    const raw = localStorage.getItem(SAVE_KEY);
    if (!raw) return null;
    const parsed = JSON.parse(raw);
    const restored = G.decodeSave(parsed.save);
    return restored ? { state: restored.state || restored, at: parsed.at } : null;
  } catch { return null; }
}

function dateLine(state) {
  const year = 742 + Math.floor(state.days / 360);
  const month = 1 + Math.floor((state.days % 360) / 30);
  const dom = 1 + Math.floor(state.days % 30);
  return `Hari ke-${fmt(days(state.days) + 1)} · ${String(dom).padStart(2, '0')}/${String(month).padStart(2, '0')}/${year} TM`;
}

function bar(value, max, cls = '') {
  return el('div', { class: 'bar ' + cls }, el('i', { style: `width:${pct(value, max)}%` }));
}

function reasonLine(text) {
  return el('div', { class: 'reason' }, text || '');
}

function doAct(action, value, rerender = true) {
  let ok = false;
  try { ok = G.act(game, action, value); }
  catch (err) { pushMessage('Tindakan gagal: ' + err.message); }
  if (action === 'activity') {
    // Track activity usage for missions
    const counterKey = 'activity_' + value;
    if (!missionProgress[counterKey]) missionProgress[counterKey] = { count: 0, done: false };
    missionProgress[counterKey].count += 1;
  }
  if (action === 'job') {
    if (!missionProgress['job']) missionProgress['job'] = { count: 0, done: false };
    missionProgress['job'].count += 1;
  }
  if (action === 'advance') {
    if (!missionProgress['advance']) missionProgress['advance'] = { count: 0, done: false };
    missionProgress['advance'].count += 1;
  }
  if (action === 'start_mission') {
    activeMission = value;
    pushMessage(`Misi ${missions.find(m => m.id === value)?.title || 'Misi'}: dimulai`);
  }
  if (action === 'sound_toggle') {
    soundEnabled = !soundEnabled;
    pushMessage('Suara ' + (soundEnabled ? 'ON' : 'OFF'));
  }
  if (rerender) render();
  if (ok) save();
  return ok;
}

function pushMessage(text) {
  if (!text) return;
  $('live-message').textContent = text;
}

// ---------------------------------------------------------------- pages

function stamp(on) {
  return el('div', { class: 'stamp' + (on ? ' on' : ''), 'aria-hidden': 'true' }, el('span', { class: 'stamp-bars' }, el('i'), el('i'), el('i')));
}

function renderKultivasi() {
  const s = game.state;
  const realm = data.realms[s.rank];
  const next = data.realms[s.rank + 1];
  const body = data.bodies[s.body];
  const bodyNext = data.bodies[s.body + 1];
  const st = G.status(game);

  const header = el('div', { class: 'grid split' },
    el('section', { class: 'panel' },
      el('div', { class: 'eyebrow' }, 'RANAH NADI'),
      el('div', { class: 'big' }, realm ? realm.name : '—'),
      el('p', { class: 'muted' }, realm ? `T${realm.level} · ${fmt(realm.nodes)} simpul nadi · dan-qi ${fmt(realm.dantian)}` : ''),
      el('div', { class: 'stat-row' }, el('span', {}, 'XP-T'), el('b', {}, next ? (s.xp >= next.cost ? `${fmt(s.xp)} / ${fmt(next.cost)} · siap` : `${fmt(s.xp)} / ${fmt(next.cost)}`) : `${fmt(s.xp)} · puncak`)),
      bar(s.xp, next ? next.cost : 1, 'gold'),
      el('div', { class: 'stat-row' }, el('span', {}, 'Fondasi nadi'), el('b', {}, `${Math.round(s.foundation)} / 100 · ambang 60`)),
      bar(s.foundation, 100, 'thresh'),
      el('div', { class: 'stat-row' }, el('span', {}, 'Luka'), el('b', {}, `${Math.round(s.injury)} / 100`)),
      bar(s.injury, 100, 'red'),
      el('div', { style: 'margin-top:14px;display:flex;gap:8px;flex-wrap:wrap' },
        el('button', { class: 'button primary', disabled: st.advance !== null, onclick: () => doAct('advance') }, 'Terobosan nadi'),
        el('button', { class: 'button', disabled: s.herbs <= 0, onclick: () => doAct('recover') }, `Minum teh (${s.herbs})`)),
      reasonLine(st.advance || 'Gerbang terpenuhi; terobosan mengurangi fondasi 40.')),

    el('section', { class: 'panel' },
      el('div', { class: 'eyebrow' }, 'RAGA'),
      el('h2', {}, body ? body.name : '—'),
      el('p', { class: 'muted' }, body ? `F${body.level} · beban ${body.kati} kati · ${body.gate}` : ''),
      el('div', { class: 'stat-row' }, el('span', {}, 'XP-F'), el('b', {}, bodyNext ? `${fmt(s.xpf)} / ${fmt(bodyNext.cost)}` : `${fmt(s.xpf)}`)),
      bar(s.xpf, bodyNext ? bodyNext.cost : 1, 'gold'),
      el('div', { class: 'stat-row' }, el('span', {}, 'Wen'), el('b', {}, fmt(s.wen))),
      el('div', { class: 'stat-row' }, el('span', {}, 'Ramuan'), el('b', {}, fmt(s.herbs))),
      el('div', { style: 'margin-top:14px' }, el('button', { class: 'button', disabled: st.body !== null, onclick: () => doAct('body') }, 'Tempa naik raga')),
      reasonLine(st.body),
      el('p', { class: 'note', style: 'margin-top:auto;padding-top:14px' }, bodyNext ? `Berikutnya F${bodyNext.level}: ${bodyNext.kati} kati, ${bodyNext.gate}` : 'Raga sudah di puncak kanon.')));

  const activities = el('section', { class: 'panel' },
    el('h2', {}, 'Latihan'),
    el('div', { class: 'activities' }, ACTIVITIES.map(([id, name, hint]) =>
      el('button', { class: 'activity', 'aria-pressed': s.activity === id, onclick: () => doAct('activity', id) },
        el('b', {}, name), el('small', {}, hint)))));

  const log = el('section', { class: 'panel' },
    el('h2', {}, 'Catatan perjalanan'),
    game.log.length
      ? el('ul', { class: 'log' }, [...game.log].reverse().slice(0, 14).map((line) => el('li', {}, line)))
      : el('p', { class: 'note' }, 'Belum ada catatan. Latihan, terobosan, dan ekspedisi akan tercatat di sini.'));

  return [header, el('div', { class: 'grid split', style: 'margin-top:16px' }, activities, log)];
}

function renderKarakter() {
  const s = game.state;
  const realm = data.realms[s.rank];
  const body = data.bodies[s.body];
  const sect = s.sect >= 0 ? data.sects[s.sect] : null;
  const book = s.book >= 0 ? data.books[s.book] : null;
  return [el('div', { class: 'grid g2' },
    el('section', { class: 'panel' },
      el('div', { class: 'eyebrow' }, 'LEMBAR PERJALANAN'),
      el('h2', {}, s.name || 'Penyalin Tanpa Nama'),
      el('p', { class: 'note' }, `${realm ? realm.name : '—'} · ${body ? body.name : '—'}${sect ? ' · ' + sect.name : ' · tanpa sekte'}`),
      el('div', { class: 'stat-row' }, el('span', {}, 'Hari kanon'), el('b', {}, fmt(days(s.days)))),
      el('div', { class: 'stat-row' }, el('span', {}, 'Ekspedisi selesai'), el('b', {}, fmt(s.jobs))),
      el('div', { class: 'stat-row' }, el('span', {}, 'Wawasan'), el('b', {}, fmt(s.insight))),
      el('div', { class: 'stat-row' }, el('span', {}, 'Kitab dilatih'), el('b', {}, book ? book.name : 'belum ada')),
      el('div', { class: 'stat-row' }, el('span', {}, 'Kelahiran kembali'), el('b', {}, fmt(s.rebirths))),
      el('div', { style: 'margin-top:14px' }, el('button', { class: 'button secondary', onclick: openRename }, 'Ubah nama'))),
    el('section', { class: 'panel' },
      el('h2', {}, 'Gerbang yang menahan'),
      ...[
        ['Terobosan', G.status(game).advance],
        ['Raga', G.status(game).body],
        ['Kitab', G.status(game).stage],
        ['Meterai', G.status(game).seal],
      ].map(([name, why]) => el('div', { style: 'margin-bottom:10px' },
        el('div', { class: 'eyebrow' }, name.toUpperCase()),
        el('p', { class: why ? 'note' : 'muted' }, why || 'Terbuka — tindakan tersedia di halamannya.')))))];
}

function renderKitab() {
  const s = game.state;
  const owned = data.books.map((b, i) => [b, i]).filter(([, i]) => (s.owned || []).includes(i));
  const forSale = data.books.map((b, i) => [b, i]).filter(([, i]) => !(s.owned || []).includes(i));

  const current = s.book >= 0 ? data.books[s.book] : null;
  const stage = current ? (s.stages[s.book] || 0) : 0;
  const st = G.status(game);

  return [
    el('section', { class: 'panel' },
      el('div', { class: 'eyebrow' }, 'KITAB YANG DILATIH'),
      el('h2', {}, current ? current.name : 'Belum memilih kitab'),
      current ? el('p', { class: 'muted' }, `${current.code} · ${current.school} — ${current.note}`) : el('p', { class: 'note' }, 'Kitab pertama menentukan laju XP-S dan syarat meterai kedua.'),
      current ? el('div', { class: 'stages' }, Array.from({ length: 10 }, (_, i) => el('i', { class: stage > i ? 'on' : '' }))) : null,
      current ? el('p', { class: 'muted' }, `Tahap ${stage} / 10 · ${current.stages[Math.max(0, stage - 1)] || current.stages[0]}`) : null,
      el('div', { class: 'stat-row', style: 'margin-top:10px' }, el('span', {}, 'XP-S'), el('b', {}, stage < 10 ? `${fmt(s.xps)} / ${fmt(cost(stage + 1))}` : fmt(s.xps))),
      bar(s.xps, stage < 10 ? cost(stage + 1) : 1, 'gold'),
      el('div', { style: 'margin-top:12px' }, el('button', { class: 'button primary', disabled: st.stage !== null, onclick: () => doAct('stage') }, 'Naikkan tahap')),
      reasonLine(st.stage)),

    el('h2', { style: 'margin-top:22px' }, 'Peti kitab'),
    el('div', { class: 'grid g3' }, owned.map(([b, i]) =>
      el('article', { class: 'panel tight card ' + (s.book === i ? 'done' : '') },
        el('span', { class: 'tag' }, b.code),
        el('b', {}, b.name),
        el('small', { class: 'muted' }, `${b.school} · tahap ${s.stages[i] || 0}/10`),
        el('div', { class: 'actions' }, el('button', { class: 'button', disabled: s.book === i, onclick: () => doAct('select', i) }, s.book === i ? 'Sedang dilatih' : 'Latih kitab ini'))))),

    el('h2', { style: 'margin-top:22px' }, 'Pasar kitab'),
    el('div', { class: 'grid g3' }, forSale.map(([b, i]) =>
      el('article', { class: 'panel tight card' },
        el('span', { class: 'tag' }, b.code),
        el('b', {}, b.name),
        el('small', { class: 'muted' }, b.school),
        el('div', { class: 'actions' }, el('button', { class: 'button', disabled: s.wen < price(i), onclick: () => doAct('learn', i) }, `Beli · ${fmt(price(i))} wen`)))))
  ];
}

function renderNadi() {
  const s = game.state;
  return [
    el('div', { class: 'grid g2' },
      el('section', { class: 'panel' },
        el('h2', {}, 'Tujuh ranah nadi'),
        data.realms.map((r) => el('div', { class: 'card', style: 'padding:10px 0;border-bottom:1px solid #1e2a2d;' + (r.level - 1 === s.rank ? 'color:var(--gold)' : '') },
          el('div', { class: 'stat-row' }, el('b', {}, `T${r.level} ${r.name}`), el('span', { class: 'muted' }, `${fmt(r.cost)} XP`)),
          el('small', { class: 'note' }, `${fmt(r.nodes)} simpul · dan-qi ${fmt(r.dantian)} — ${r.body}`)))),
      el('section', { class: 'panel' },
        el('h2', {}, 'Sepuluh tingkat raga'),
        data.bodies.map((b) => el('div', { class: 'card', style: 'padding:10px 0;border-bottom:1px solid #1e2a2d;' + (b.level - 1 === s.body ? 'color:var(--gold)' : '') },
          el('div', { class: 'stat-row' }, el('b', {}, `F${b.level} ${b.name}`), el('span', { class: 'muted' }, `${fmt(b.cost)} XP-F`)),
          el('small', { class: 'note' }, `${b.kati} kati · ${b.gate}`))))),
    el('section', { class: 'panel', style: 'margin-top:16px' },
      el('h2', {}, 'Bahan dan hewan'),
      el('div', { class: 'grid g2' },
        el('div', {}, el('h3', {}, 'Tanaman berqi'), data.herbs.map((h) => el('p', { class: 'note' }, `${h.code} · ${h.name} (${h.qi}) — ${h.use}`))),
        el('div', {}, el('h3', {}, 'Makhluk'), data.beasts.map((b) => el('p', { class: 'note' }, `${b.code} · ${b.name}, tingkat ${b.grade} — ${b.habitat}. ${b.tell}`)))))
  ];
}

function renderEkspedisi() {
  const s = game.state;
  const active = s.activeJob >= 0 ? data.ruins[s.activeJob] : null;
  const left = s.activeJob >= 0 ? Math.max(0, Math.ceil(s.jobEnds - s.days)) : 0;
  return [
    el('div', { class: 'grid g2' },
      el('section', { class: 'panel' },
        el('h2', {}, 'Regu di jalan'),
        active
          ? el('div', {}, el('div', { class: 'big', style: 'font-size:26px' }, active.name), el('p', { class: 'muted' }, `${active.region} · kembali dalam ${fmt(left)} hari`), bar(active.days - left, active.days, 'gold'))
          : el('p', { class: 'note' }, 'Tidak ada ekspedisi berjalan. Regu hanya bisa mengerjakan satu tempat sekaligus.'),
        el('div', { class: 'stat-row' }, el('span', {}, 'Ekspedisi selesai'), el('b', {}, fmt(s.jobs)))),
      el('section', { class: 'panel' },
        el('h2', {}, 'Meterai'),
        data.sealNames.map((name, i) => el('div', { class: 'seal', style: 'margin-bottom:14px' },
          stamp(s.seals > i),
          el('div', {}, el('b', {}, name), el('div', { class: 'muted' }, data.sealHomes[i]), el('div', { class: 'note' }, data.sealGates[i])))))),
    el('h2', { style: 'margin-top:22px' }, 'Reruntuhan dan jalur'),
    el('div', { class: 'grid g3' }, data.ruins.map((r, i) => {
      const locked = s.rank < r.minRealm;
      return el('article', { class: 'panel tight card' + (locked ? ' locked' : '') },
        el('span', { class: 'tag' }, r.id),
        el('b', {}, r.name),
        el('small', { class: 'muted' }, `${r.region} · T${r.minRealm} · ${r.days} hari · kesulitan ${r.difficulty}`),
        el('small', { class: 'note' }, `Hadiah: ${fmt(r.wen)} wen, ${r.herbs} ramuan, ${fmt(r.xpF)} XP-F. ${r.find}`),
        el('div', { class: 'actions' }, el('button', { class: 'button', disabled: locked || s.activeJob >= 0, onclick: () => doAct('job', i) }, locked ? `Butuh T${r.minRealm}` : 'Kirim regu')));
    }))
  ];
}

function renderPeta() {
  return [
    el('p', { class: 'note' }, 'Peta ini hanya nama dan sifat; tidak ada perjalanan bebas. Ekspedisi ada di halamannya sendiri.'),
    el('div', { class: 'grid g3' }, data.kingdoms.map((k) =>
      el('article', { class: 'panel tight card' },
        el('b', {}, k.name),
        el('span', { class: 'tag' }, k.qi),
        el('small', { class: 'muted' }, `Kitab resmi: ${k.book}`),
        el('small', { class: 'note' }, k.craft))))
  ];
}

function renderSekte() {
  const s = game.state;
  const sect = s.sect >= 0 ? data.sects[s.sect] : null;
  const need = s.sect >= 0 ? 500 * (s.sectRank + 1) : 0;
  return [
    el('section', { class: 'panel' },
      el('div', { class: 'eyebrow' }, 'IKATAN'),
      el('h2', {}, sect ? sect.name : 'Belum bersekte'),
      sect ? el('p', { class: 'muted' }, `${sect.alignment} · ${sect.seat} — ${sect.teaching}`) : el('p', { class: 'note' }, 'Sekte membuka Gerbang G1 dan menaikkan laju latihan lewat pangkat.'),
      sect ? el('div', { class: 'stat-row' }, el('span', {}, 'Pangkat'), el('b', {}, rankName(s.sectRank))) : null,
      sect ? el('div', { class: 'stat-row' }, el('span', {}, 'Kontribusi'), el('b', {}, fmt(s.contribution))) : null,
      sect && s.sectRank < 3 ? el('button', { class: 'button primary', style: 'margin-top:12px', disabled: s.wen < need, onclick: () => doAct('contribute') }, `Naik pangkat · ${fmt(need)} wen`) : null),
    el('h2', { style: 'margin-top:22px' }, 'Dua puluh empat sekte'),
    el('div', { class: 'grid g3' }, data.sects.map((x, i) =>
      el('article', { class: 'panel tight card' + (s.sect === i ? ' done' : '') },
        el('span', { class: 'tag' }, `${x.code} · ${x.alignment}`),
        el('b', {}, x.name),
        el('small', { class: 'muted' }, x.seat),
        el('small', { class: 'note' }, x.teaching),
        el('div', { class: 'actions' }, s.sect === i
          ? el('span', { class: 'muted' }, 'Tempatmu')
          : el('button', { class: 'button', disabled: s.sect >= 0 || s.wen < 500, onclick: () => doAct('join', i) }, s.sect >= 0 ? 'Sudah bersekte' : 'Masuk · 500 wen')))))
  ];
}

function renderArsip() {
  const s = game.state;
  const limit = 20 + 15 * s.rank;
  const canRead = (id) => id <= limit && !(s.read || []).includes(id);
  return [
    el('section', { class: 'panel' },
      el('h2', {}, 'Arsip Tiga Meterai'),
      el('p', { class: 'note' }, `Baca sampai bab ${limit} (T${s.rank}). Tiap bab memberi +5 XP-T dan +0,5 fondasi; tiap sepuluh bab memberi satu wawasan. Teks lengkap tidak disalin — hanya judul, subbagian, dan kutipan.`),
      el('div', { class: 'stat-row' }, el('span', {}, 'Terbaca'), el('b', {}, `${(s.read || []).length} / 100`)),
      bar((s.read || []).length, 100)),
    el('div', { class: 'grid g2', style: 'margin-top:16px' }, data.archive.map((ch) =>
      el('details', { class: 'panel tight chapter', open: openChapters.has(ch.id), ontoggle: (e) => { if (e.target.open) openChapters.add(ch.id); else openChapters.delete(ch.id); } },
        el('summary', {}, el('b', {}, `Bab ${ch.id} · ${ch.title}`), el('span', { class: (s.read || []).includes(ch.id) ? 'tag' : 'muted' }, (s.read || []).includes(ch.id) ? 'terbaca' : '')),
        el('p', { class: 'note' }, ch.excerpt),
        el('p', { class: 'muted' }, ch.sections.join(' · ')),
        el('button', { class: 'button', disabled: !canRead(ch.id), onclick: (e) => { e.preventDefault(); doAct('read', ch.id); } },
          (s.read || []).includes(ch.id) ? 'Sudah dibaca' : ch.id > limit ? `Terkunci sampai T${Math.ceil((ch.id - 20) / 15)}` : 'Baca bab'))))
  ];
}

function renderWarisan() {
  const s = game.state;
  const st = G.status(game);
  return [
    el('div', { class: 'grid g2' },
      el('section', { class: 'panel' },
        el('h2', {}, 'Tiga meterai'),
        data.sealNames.map((name, i) => el('div', { class: 'seal', style: 'margin-bottom:14px' },
          stamp(s.seals > i),
          el('div', {}, el('b', {}, `${i + 1}. ${name}`), el('div', { class: 'muted' }, data.sealHomes[i]), el('div', { class: 'note' }, data.sealGates[i])))),
        el('button', { class: 'button primary', disabled: st.seal !== null, onclick: () => doAct('claim') }, 'Saksikan meterai berikutnya'),
        reasonLine(st.seal)),
      el('section', { class: 'panel' },
        el('h2', {}, 'Kelahiran kembali'),
        el('p', { class: 'note' }, 'Pada T5 ke atas, perjalanan dapat dimulai lagi: pangkat, raga, dan kitab kembali, tetapi karma dan laju latihan dasar meningkat.'),
        el('div', { class: 'stat-row' }, el('span', {}, 'Karma'), el('b', {}, fmt(s.karma))),
        el('div', { class: 'stat-row' }, el('span', {}, 'Kelahiran'), el('b', {}, fmt(s.rebirths))),
        el('div', { style: 'margin-top:12px' }, el('button', { class: 'button', disabled: s.rank < 5, onclick: () => { if (confirm('Mulai kembali dari T0? Kitab tetap dimiliki, wen dibagi dua.')) doAct('rebirth'); } }, 'Mulai kembali'))))
  ];
}

const RENDERERS = { kultivasi: renderKultivasi, karakter: renderKarakter, kitab: renderKitab, nadi: renderNadi, ekspedisi: renderEkspedisi, peta: renderPeta, sekte: renderSekte, arsip: renderArsip, warisan: renderWarisan };

function render() {
  if (!game) return;
  const s = game.state;
  $('top-wen').textContent = fmt(s.wen);
  $('date-line').textContent = dateLine(s);
  $('page-title').textContent = (PAGES.find(([id]) => id === page) || [, 'Kultivasi'])[1];
  for (const btn of document.querySelectorAll('#navigation button')) btn.setAttribute('aria-current', btn.dataset.page === page ? 'page' : 'false');
  const container = $('page-content');
  const focusables = [...container.querySelectorAll('button, summary, a[href], input, [tabindex]')];
  const focused = focusables.indexOf(document.activeElement);
  container.replaceChildren(...[].concat(RENDERERS[page]()));
  if (focused >= 0) {
    const again = [...container.querySelectorAll('button, summary, a[href], input, [tabindex]')];
    if (again[focused]) again[focused].focus({ preventScroll: true });
  }
  renderMissions();
}

function renderMissions() {
  const panel = $('mission-panel');
  if (!panel) return;
  panel.innerHTML = '';
  for (const m of missions) {
    const prog = missionProgress[m.id];
    const done = prog ? prog.done : false;
    const count = prog ? prog.count : 0;
    let status = 'locked';
    let btnText = 'Terkunci';
    let disabled = true;
    if (m.unlocked) {
      status = done ? 'done' : 'available';
      btnText = done ? 'Selesai' : count > 0 ? `Proses (${count})` : 'Mulai';
      disabled = done;
    }
    const card = el('article', { class: 'panel tight card ' + status },
      el('h3', {}, m.title),
      el('p', { class: 'note' }, m.description),
      el('div', { style: 'margin-top:10px' },
        el('button', { class: 'button', disabled: disabled, onclick: () => doAct('start_mission', m.id) }, btnText),
        el('div', { class: 'reason', style: 'margin-top:6px;font-size:12px' },
          el('span', { class: 'muted' }, `Hadiah: ${fmt(m.reward.xp)} XP, ${fmt(m.reward.wen)} Wen` + (m.reward.herbs ? `, ${fmt(m.reward.herbs)} ramuan` : ''))
        )
      )
    );
    panel.append(card);
  }
}

// ---------------------------------------------------------------- chrome

function buildNav() {
  const nav = $('navigation');
  nav.replaceChildren(...PAGES.map(([id, label]) =>
    el('button', { 'data-page': id, onclick: () => { page = id; location.hash = id; render(); } }, label,
      id === 'arsip' ? el('small', {}, `${(game.state.read || []).length}/100`) : null)));
}

function openRename() {
  $('name-input').value = game.state.name || '';
  $('rename-dialog').showModal();
  $('name-input').focus();
}

function cost(n) { return 100 * factorial(Math.min(10, Math.max(1, n))); }
function factorial(n) { let f = 1; for (let i = 2; i <= n; i++) f *= i; return f; }
function price(i) { return 200 + 150 * i; }
function rankName(r) { return ['Murid luar', 'Murid dalam', 'Murid inti', 'Pengurus'][r] || '—'; }

function start() {
  for (const [id] of PAGES) if (location.hash.slice(1) === id) page = id;
  const loaded = load();
  if (loaded) {
    game = G.createGame(data, loaded.state);
    const away = Math.max(0, Math.floor((Date.now() - (loaded.at || Date.now())) / 1000));
    if (away > 60) {
      const credited = G.offline(game, away);
      if (credited > 0) pushMessage(`Selama ${Math.floor(credited / 3600)} jam ${Math.floor((credited % 3600) / 60)} menit meninggalkan game, latihan terakhir berjalan: ${game.log[game.log.length - 1] || ''}`);
    }
  } else {
    game = G.createGame(data);
    pushMessage('Perjalanan baru dimulai: pilih latihan, lalu terobosan nadi saat gerbangnya terbuka.');
  }

  buildNav();
  render();
  $('pause-button').addEventListener('click', togglePause);
  $('export-save').addEventListener('click', exportSave);
  $('import-save').addEventListener('change', importSave);
  $('sound-toggle').addEventListener('click', () => doAct('sound_toggle'));
  $('rename-form').addEventListener('submit', (e) => {
    if (e.submitter && e.submitter.value === 'cancel') return;
    e.preventDefault();
    const name = $('name-input').value.trim().slice(0, 32);
    if (name) doAct('rename', name);
    $('rename-dialog').close();
  });
  addEventListener('hashchange', () => {
    const id = location.hash.slice(1);
    if (PAGES.some(([p]) => p === id)) { page = id; render(); }
  });
  addEventListener('keydown', (e) => {
    if (e.code === 'Space' && !/INPUT|TEXTAREA|SELECT/.test(document.activeElement.tagName)) { e.preventDefault(); togglePause(); }
  });
  document.addEventListener('visibilitychange', () => {
    if (document.hidden) { save(); last = Date.now(); return; }
    const away = (Date.now() - last) / 1000;
    last = Date.now();
    if (away > 60 && !paused) {
      const credited = G.offline(game, away);
      if (credited > 0) pushMessage(`Selama ${Math.round(credited / 60)} menit di tab lain, latihan terakhir tetap berjalan.`);
    }
    render();
  });
  setInterval(() => { if (!paused) save(); }, 15000);
  setInterval(step, TICK_MS);
  render();
}

function togglePause() {
  paused = !paused;
  const btn = $('pause-button');
  btn.classList.toggle('paused', paused);
  btn.textContent = paused ? '▶' : '⏸';
  btn.title = paused ? 'Lanjut (Spasi)' : 'Jeda (Spasi)';
}

function exportSave() {
  const blob = new Blob([JSON.stringify({ save: G.encodeSave(game), at: Date.now() }, null, 2)], { type: 'application/json' });
  const a = el('a', { href: URL.createObjectURL(blob), download: 'tiga-meterai-save.json' });
  a.click();
  setTimeout(() => URL.revokeObjectURL(a.href), 1000);
}

async function importSave(e) {
  const file = e.target.files && e.target.files[0];
  if (!file) return;
  try {
    const parsed = JSON.parse(await file.text());
    const restored = G.decodeSave(parsed.save || '');
    if (!restored) throw new Error('berkas tidak dikenali');
    game = G.createGame(data, restored.state || restored);
    save();
    render();
    pushMessage('Penyimpanan dipulihkan dari berkas.');
  } catch (err) {
    pushMessage('Impor gagal: ' + err.message);
  } finally {
    e.target.value = '';
  }
}

let last = Date.now();
function step() {
  const now = Date.now();
  const dt = Math.min(2, (now - last) / 1000);
  last = now;
  if (!paused && game) {
    try { G.tick(game, dt); }
    catch (err) { paused = true; pushMessage('Simulasi berhenti: ' + err.message); }
  }
  render();
}

(async () => {
  try {
    const response = await fetch('./data/canon.json');
    data = await response.json();
    start();
  } catch (err) {
    $('page-content').replaceChildren(el('section', { class: 'panel' },
      el('h2', {}, 'Data kanon tidak termuat'),
      el('p', { class: 'note' }, String(err.message || err)),
      el('p', { class: 'note' }, 'Jalankan layanan lokal dari folder web/ (bukan membuka index.html lewat file://), lalu muat ulang.')));
  }
})();
