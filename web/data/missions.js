export const missions = [
  {
    id: 'mission_01',
    title: 'Mulai Latihan',
    description: 'Latihan Meditasi selama 10 menit (10 hari in-game)',
    reward: { xp: 100, wen: 10 },
    required: { activity: 'meditasi', time: 10 },
    unlocked: true
  },
  {
    id: 'mission_02',
    title: 'Tempa Raga Pertama',
    description: 'Lakukan aktivitas Tempa Raga 5 kali',
    reward: { xp: 200, wen: 20, herbs: 1 },
    required: { activity: 'tempa', count: 5 },
    unlocked: false
  },
  {
    id: 'mission_03',
    title: 'Perburuan Pertama',
    description: 'Kirim ekspedisi ke Terowongan Teh Tertimbun',
    reward: { xp: 300, wen: 50 },
    required: { expedition: 'D01' },
    unlocked: false
  },
  {
    id: 'mission_04',
    title: 'Terobosan Nadi',
    description: 'Lakukan terobosan nadi pertama kali',
    reward: { xp: 500, wen: 100, herbs: 2 },
    required: { action: 'advance' },
    unlocked: false
  },
  {
    id: 'mission_05',
    title: 'Gabung Sekte',
    description: 'Gabung ke Perguruan Pedang Awan',
    reward: { xp: 200, wen: 50 },
    required: { sect: 0 },
    unlocked: false
  }
];