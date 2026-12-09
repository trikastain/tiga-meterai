# Jianghu Tiga Meterai — prototipe idle-kultivasi Unity

Game desktop bergaya *idle cultivation* (rujukan rasa: ascendantdao.com) yang seluruh isinya
diambil dari kanon **Jianghu Tiga Meterai** (100 bab, repo `trikastain/Three-Meterai`).
Bahasa antarmuka: Indonesia.

## Menjalankan

1. Buka Unity Hub → **Add project from disk** → pilih folder ini.
   Editor yang dipakai: **Unity 6000.3.30f1** (`ProjectSettings/ProjectVersion.txt`).
2. Saat pertama kali diimpor, skrip editor otomatis membuat `Assets/Scenes/Main.unity`,
   menaruh kamera + objek game, dan memasukkannya ke Build Settings
   (menu manual: **Tiga Meterai → Siapkan adegan utama**).
3. Tekan **Play**. Tidak ada aset, prefab, atau scene yang perlu diimpor manual:
   seluruh antarmuka digambar lewat IMGUI dan seluruh tekstur dibuat saat runtime.
4. Build desktop: **Tiga Meterai → Bangun pemain desktop** → hasil di `Builds/<platform>/`.

Kontrol: `Spasi` = jeda/ lanjut, `F5` = simpan. Progres tersimpan otomatis tiap 15 detik di
`Application.persistentDataPath/tiga-meterai.save` (dengan cadangan `.bak`).

## Uji

Mesin aturan terpisah dari Unity, jadi bisa diuji tanpa Editor:

```
./tools/test.sh          # mcs + mono, memakai markdown kanon asli sebagai argumen
```

Hasil terakhir: **45 lulus, 0 gagal** (kanon, gerbang, terobosan, ekspedisi, offline,
kitab/sekte, arsip 100 bab, simpan/buka).

Arsip kanon untuk halaman **Arsip** dibangun ulang dari markdown sumber:

```
./tools/export_arsip.sh /path/ke/Jianghu_Tiga_Meterai_Lengkap\ \(1\).md
# → Assets/StreamingAssets/arsip.json  (100 bab, ~68 KB)
```

Di dalam Unity: **Tiga Meterai → Impor arsip kanon (markdown)...** melakukan hal yang sama.

## Struktur

```
Assets/Scripts/Core/     mesin aturan, tanpa using UnityEngine
  Canon.cs               tabel kanon: T1–T7, F1–F10, 25 kitab, 24 sekte, 15 kerajaan,
                         12 reruntuhan, 24 tanaman berqi, 24 tanaman biasa, 24 monster
  Progress.cs            keadaan simpanan (v1) + serialisasi JSON
  Journey.cs             laju latihan, gerbang, terobosan, ekspedisi, offline, meterai
  Archive.cs             parser markdown 100 bab → judul, subbagian, kutipan
  Json.cs                parser/penulis JSON tanpa dependensi
Assets/Scripts/Game/     lapisan Unity (IMGUI)
  Theme.cs               palet tinta/kertas beras/batu giok + komponen gambar
  TigaMeteraiGame.cs     siklus hidup, simpan/buka, kerangka layar
  Pages.cs               sembilan halaman
  Bootstrap.cs           menjalankan game dari scene apa pun
Assets/Editor/           pembuat scene, build, impor arsip
Assets/StreamingAssets/arsip.json
Tests/Smoke.cs           45 asersi
tools/                   test.sh, export_arsip.sh, ExportArsip.cs
```

## Kesetiaan pada kanon

Angka tidak "diseimbangkan rasa"; semuanya disalin dari novel dan diberi nomor bab di kode:

| Hal | Nilai | Sumber |
|---|---|---|
| Biaya masuk T*n* | 100 × *n*! (T1 100 … T7 504.000; total 591.300) | bab 54.2 |
| Simpul nadi / dan-qi | 2/1, 6/8, 12/30, 32/120, 112/400, 512/1.500, 2.112/6.000 | bab 54.4.2 |
| Raga F1–F10 | 15 kati/30 li … 175 kati/140 li; tahan 168 jam | bab 54.3.2 |
| Gerbang G1–G6 | Akses, Demonstrasi, Pengakuan, Wawasan, Bukti, dan `F ≥ T − 1` | bab 54.5.2 |
| Ekonomi | 100 wen = 1 chuan = 1 qian perak; 1.000 wen = 1 liang | bab 50.3 |
| Sekte/kerajaan/reruntuhan | 24 / 15 / 12 | bab 17.2, 27.4, 29 |

Teks kanon tidak disalin: halaman **Arsip** hanya memuat judul bab, daftar subbagian, dan
kutipan pendek (~420 karakter per bab). Naskah penuh tetap berada di repo sumber.

## Pacing terukur

`tools/playthrough.sh` memainkan aturan yang sama tanpa Unity (bot rakus: beli kitab, tempa,
terobosan, sekte, ekspedisi, baca arsip) dan mencetak kapan tiap tahap tercapai.
Keluaran nyata pada data kanon ini:

```
hari      872  T1 Mendengar Nadi
hari    1.274  T3 Membuka Meridian
hari    1.302  meterai 1/3 - Meterai Padang
hari    2.090  T5 Menyatukan Niat
hari   68.809  T7 Mahaguru Ambang
hari   68.810  meterai 3/3 - Meterai Hulu
```

Karena satu hari kanon = satu detik nyata, tembus T7 ≈ 19 jam bermain, dengan dinding
terbesar di T6→T7 (biaya 72.000 → 504.000 XP-T). Itu wajar untuk idle game, tetapi
angka pertama yang akan disentuh bila ingin kurva lebih cepat.

## Batasan prototipe (disengaja, bukan klaim)

- Kredit waktu-meninggalkan game dibatasi **8 jam** (Ascendant Dao memakai 24 jam).
- Ekspedisi yang masih berjalan saat game ditutup diselesaikan sekali saat dibuka lagi,
  bukan diulang berkali-kali.
- Satu kitab dilatih pada satu waktu, satu regu ekspedisi, tiga tingkat pangkat sekte.
- Tidak ada pertarungan taktis: "Combat" diwakili hasil ekspedisi dan gerbang demonstrasi.
- Belum ada audio, lokalisasi lain, atau build platform tertentu.
