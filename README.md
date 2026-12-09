# Jianghu Tiga Meterai — game idle-kultivasi

Game desktop Unity dan versi browser lokal bergaya *idle cultivation* (rujukan rasa: ascendantdao.com) yang isinya memakai kanon **Jianghu Tiga Meterai** (100 bab, repo `trikastain/Three-Meterai`). Antarmuka berbahasa Indonesia.

## Main di browser (tanpa Unity)

Perlu Node.js 20+ dan koneksi internet saat pertama memasang dependensi.

```sh
npm install
npm run build
npm run serve
```

Buka **http://localhost:4173**. Build mandiri tersimpan di `Builds/Web/`; bisa disajikan oleh server statis apa pun. Jangan buka `index.html` melalui `file://`, karena browser membatasi pemuatan data kanon.

Penyimpanan otomatis ada di browser/perangkat lokal. Gunakan **Ekspor penyimpanan** dan **Impor penyimpanan** untuk memindahkan atau mencadangkan save. Waktu tetap berjalan selama game aktif; jeda dengan Spasi atau tombol jeda. Progres offline dibatasi delapan jam.

## Menjalankan versi Unity desktop

1. Buka Unity Hub → **Add project from disk** → pilih folder ini. Versi Editor: **Unity 6000.3.30f1** (`ProjectSettings/ProjectVersion.txt`).
2. Saat pertama kali diimpor, skrip editor otomatis membuat `Assets/Scenes/Main.unity`, menaruh kamera + objek game, dan memasukkannya ke Build Settings (menu manual: **Tiga Meterai → Siapkan adegan utama**).
3. Tekan **Play**. Tidak ada aset, prefab, atau scene yang perlu diimpor manual: seluruh antarmuka digambar lewat IMGUI dan tekstur dibuat saat runtime.
4. Build desktop: **Tiga Meterai → Bangun pemain desktop** → hasil di `Builds/<platform>/`.

Kontrol: `Spasi` = jeda/lanjut, `F5` = simpan. Progres Unity tersimpan otomatis tiap 15 detik di `Application.persistentDataPath/tiga-meterai.save` (dengan cadangan `.bak`).

## Uji dan build

```sh
npm test                 # aturan game browser + ekspor kanon
npm run build             # bundel web lokal
./tools/test.sh           # mesin aturan C# (mcs + mono)
./tools/verify_unity_compile.sh # pemeriksaan kompilasi Unity bila Editor tersedia
```

Build Unity WebGL memerlukan Unity Editor berlisensi dan modul **WebGL Build Support**. Bila keduanya tersedia, jalankan `./tools/build_webgl.sh` atau gunakan menu editor **Tiga Meterai → Bangun pemain WebGL (browser)**.

## Ekspor arsip kanon

Arsip browser berasal dari JSON yang sama dengan game; data game diekspor deterministik dari tabel `Canon.cs`.

```sh
./tools/export_web_canon.sh Assets/StreamingAssets/arsip.json web/data/canon.json
```

Arsip Unity dibangun ulang dari markdown kanon sumber:

```sh
./tools/export_arsip.sh /path/ke/Jianghu_Tiga_Meterai_Lengkap\ \(1\).md
# → Assets/StreamingAssets/arsip.json  (100 bab, ringkasan dan subbagian)
```

Di Unity: **Tiga Meterai → Impor arsip kanon (markdown)...**. Di repo kanon sumber, jangan menyunting hasil build (`fandom/`, `preview/`, `site/`) manual; ubah markdown atau `tools/build_fandom.py` lalu bangun ulang.

## Struktur

```
web/                      versi browser statis: UI, mesin game, data kanon, tes
Assets/Scripts/Core/      mesin aturan tanpa UnityEngine
  Canon.cs                tabel T1–T7, F1–F10, kitab, sekte, kerajaan, reruntuhan
  Progress.cs             keadaan simpanan v1 + serialisasi JSON
  Journey.cs              laju latihan, gerbang, ekspedisi, offline, meterai
  Archive.cs              parser markdown 100 bab → judul, subbagian, kutipan
  Json.cs                 parser/penulis JSON tanpa dependensi
Assets/Scripts/Game/      lapisan Unity (IMGUI)
Assets/Editor/            pembuat scene, build, impor arsip
Assets/StreamingAssets/   arsip kanon 100 bab
Tools/                    exporter data kanon untuk browser
Tests/Smoke.cs            tes mesin aturan C#
tools/                    skrip tes, ekspor arsip, build dan server browser
```

## Kesetiaan pada kanon

Angka tidak diseimbangkan menurut selera; sumber dan bab kanon dicatat dalam kode:

| Hal | Nilai | Sumber |
|---|---|---|
| Biaya masuk T*n* | 100 × *n*! (T1 100 … T7 504.000; total 591.300) | bab 54.2 |
| Simpul nadi / dan-qi | 2/1, 6/8, 12/30, 32/120, 112/400, 512/1.500, 2.112/6.000 | bab 54.4.2 |
| Raga F1–F10 | 15 kati/30 li … 175 kati/140 li; tahan 168 jam | bab 54.3.2 |
| Gerbang G1–G6 | Akses, Demonstrasi, Pengakuan, Wawasan, Bukti, dan `F ≥ T − 1` | bab 54.5.2 |
| Ekonomi | 100 wen = 1 chuan = 1 qian perak; 1.000 wen = 1 liang | bab 50.3 |
| Sekte/kerajaan/reruntuhan | 24 / 15 / 12 | bab 17.2, 27.4, 29 |

Teks kanon tidak disalin utuh: Arsip hanya memuat judul, subbagian dan kutipan pendek (~420 karakter per bab). Naskah penuh tetap di repo sumber.

## Pacing terukur

`tools/playthrough.sh` memainkan aturan C# yang sama tanpa Unity (bot rakus: beli kitab, tempa, terobosan, sekte, ekspedisi, baca arsip). Hasil pada data kanon ini:

```
hari      872  T1 Mendengar Nadi
hari    1.274  T3 Membuka Meridian
hari    1.302  meterai 1/3 - Meterai Padang
hari    2.090  T5 Menyatukan Niat
hari   68.809  T7 Mahaguru Ambang
hari   68.810  meterai 3/3 - Meterai Hulu
```

Karena satu hari kanon = satu detik nyata, tembus T7 ≈19 jam bermain, dengan dinding terbesar di T6→T7 (72.000 → 504.000 XP-T). Kredit offline browser dibatasi 8 jam.
## Batasan prototipe (disengaja, bukan klaim)

- Kredit waktu-meninggalkan game dibatasi **8 jam** (Ascendant Dao memakai 24 jam).
- Ekspedisi yang masih berjalan saat game ditutup diselesaikan sekali saat dibuka lagi, bukan diulang berkali-kali.
- Satu kitab dilatih pada satu waktu, satu regu ekspedisi, tiga tingkat pangkat sekte.
- Tidak ada pertarungan taktis: "Combat" diwakili hasil ekspedisi dan gerbang demonstrasi.
- Belum ada audio atau lokalisasi lain. Versi browser belum dipublikasikan ke host publik.
