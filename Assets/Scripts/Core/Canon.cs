// Canon data for "Jianghu Tiga Meterai".
// Every number and name below is transcribed from the source canon
// https://github.com/trikastain/Three-Meterai -- chapter numbers noted per block.
// Do not "balance" these values by feel: they are the novel's own tables.
using System;

namespace TigaMeterai
{
    public struct Realm
    {
        public int Level;          // 1..7  (T1..T7)
        public string Name;
        public long Cost;          // XP-T to enter this level (100 * n!)
        public long Total;         // cumulative XP-T
        public int Nodes;          // total open meridian nodes
        public int Dantian;        // dan-qi capacity
        public string Body;        // what the body can do at this level (bab 54.4.2)
    }

    public struct BodyStage
    {
        public int Level;          // 1..10 (F1..F10)
        public string Name;
        public long Cost;          // XP-F to enter this stage
        public int Kati;           // repeated carry load, 1 kati ~ 0.6 kg
        public string Gate;        // the extra gate from bab 54.3.3
    }

    public struct SkillBook
    {
        public string Code;        // BS01..BS25
        public string Name;
        public string School;
        public string Note;
        public string[] Stages;    // exactly ten stage names, 1 -> 10 (bab 27.3)
    }

    public struct Kingdom
    {
        public string Name;
        public string Book;        // official book of that kingdom (bab 27.4)
        public string Craft;
        public string Qi;          // dominant qi tendency, used for hunting flavour
    }

    public struct Ruin
    {
        public string Id;          // D01..D12 (ids are ours; the places are canon, bab 29)
        public string Name;
        public string Region;      // kingdom name from Canon.Kingdoms
        public int MinRealm;       // minimum T level to attempt
        public int Days;           // in-world days the expedition takes
        public int Difficulty;
        public long Wen;
        public int Herbs;
        public long XpF;
        public string Find;
    }

    public struct Sect
    {
        public string Code;        // SK01..SK24 (bab 17.2)
        public string Name;
        public string Alignment;   // putih / abu-abu / hitam
        public string Seat;
        public string Teaching;
    }

    public struct Herb
    {
        public string Code;        // TQ01..TQ12 (bab 12.2)
        public string Name;
        public string Qi;
        public string Use;
    }

    public struct Beast
    {
        public string Code;        // M01..M12 (bab 14)
        public string Name;
        public int Grade;
        public string Habitat;
        public string Tell;
    }

    public static class Canon
    {
        public const int MaxRealm = 7;
        public const int MaxBody = 10;
        public const int MaxStage = 10;
        public const int ChapterCount = 100;

        /// <summary>Canon formula: cost to enter level n is 100 * n!  (bab 27.1, 54.2).</summary>
        public static long Cost(int n)
        {
            if (n < 1) return 0;
            if (n > 10) n = 10;
            long f = 1;
            for (int i = 2; i <= n; i++) f *= i;
            return 100 * f;
        }

        public static long TotalCost(int n)
        {
            long s = 0;
            for (int i = 1; i <= n; i++) s += Cost(i);
            return s;
        }

        // bab 54.4.2 -- seven qi levels. Nodes and dan-qi are body states, not currency.
        public static readonly Realm[] Realms =
        {
            new Realm { Level = 0, Name = "Awam", Cost = 0, Total = 0, Nodes = 0, Dantian = 0, Body = "Belum ada nadi yang terbuka." },
            new Realm { Level = 1, Name = "Mendengar Nadi", Cost = 100, Total = 100, Nodes = 2, Dantian = 1,
                        Body = "Denyut melambat, napas perut, tangan hangat setelah duduk satu jam." },
            new Realm { Level = 2, Name = "Menghimpun Napas", Cost = 200, Total = 300, Nodes = 6, Dantian = 8,
                        Body = "Bahu tidak naik saat menarik napas dalam; dapat menahan beban sambil menahan napas." },
            new Realm { Level = 3, Name = "Membuka Meridian", Cost = 600, Total = 900, Nodes = 12, Dantian = 30,
                        Body = "Telapak terasa panas atau dingin; pukulan dalam terasa dua hari kemudian." },
            new Realm { Level = 4, Name = "Menempa Dantian", Cost = 2400, Total = 3300, Nodes = 32, Dantian = 120,
                        Body = "Perut terasa berisi batu hangat; tahan bertarung satu jam." },
            new Realm { Level = 5, Name = "Menyatukan Niat", Cost = 12000, Total = 15300, Nodes = 112, Dantian = 400,
                        Body = "Dapat mengirim daya pendek beberapa langkah; membaca pola lawan." },
            new Realm { Level = 6, Name = "Membentang Ranah Batin", Cost = 72000, Total = 87300, Nodes = 512, Dantian = 1500,
                        Body = "Irama pertarungan terbaca dalam radius sepuluh langkah; napas tidak terdengar." },
            new Realm { Level = 7, Name = "Mahaguru Ambang", Cost = 504000, Total = 591300, Nodes = 2112, Dantian = 6000,
                        Body = "Aliran hampir tanpa jeda; tetap menua dan tetap dapat dibunuh." }
        };

        // bab 54.3.2 / 54.3.3 -- ten body stages with their carry load and their gate.
        public static readonly BodyStage[] Bodies =
        {
            new BodyStage { Level = 0, Name = "Raga Belum Terlatih", Cost = 0, Kati = 0, Gate = "-" },
            new BodyStage { Level = 1, Name = "Raga Anak", Cost = 100, Kati = 15, Gate = "Makan cukup sebulan; tidur teratur." },
            new BodyStage { Level = 2, Name = "Raga Kerja Ringan", Cost = 200, Kati = 25, Gate = "Kerja fisik rutin tiga bulan." },
            new BodyStage { Level = 3, Name = "Raga Kerja Kuat", Cost = 600, Kati = 40, Gate = "Kerja rutin dua belas bulan; berat badan stabil." },
            new BodyStage { Level = 4, Name = "Raga Prajurit", Cost = 2400, Kati = 55, Gate = "Latihan barisan dua tahun; pemeriksaan KL-K4." },
            new BodyStage { Level = 5, Name = "Raga Buruh Berat", Cost = 12000, Kati = 70, Gate = "Empat tahun kerja berat tanpa cedera." },
            new BodyStage { Level = 6, Name = "Raga Petarung Berpengalaman", Cost = 72000, Kati = 85, Gate = "Tujuh tahun dengan pelatih; tidur tujuh jam." },
            new BodyStage { Level = 7, Name = "Raga Pendekar", Cost = 504000, Kati = 100, Gate = "Dua belas tahun; tulang dan sendi diperiksa." },
            new BodyStage { Level = 8, Name = "Raga Tempa", Cost = 4032000, Kati = 120, Gate = "Dua puluh tahun; protein mahal setiap hari." },
            new BodyStage { Level = 9, Name = "Raga Baja", Cost = 36288000, Kati = 145, Gate = "Tiga puluh tahun tanpa patah tulang berat." },
            new BodyStage { Level = 10, Name = "Raga Sempurna dalam Batas Manusia", Cost = 362880000, Kati = 175, Gate = "Empat puluh tahun; praktis hanya dengan qi penyembuh T5+." }
        };

        public static readonly Kingdom[] Kingdoms =
        {
            new Kingdom { Name = "Yunzhou",  Book = "Kitab Jalan Teh",           Craft = "Pengawalan lereng dan logistik teh", Qi = "Kayu" },
            new Kingdom { Name = "Qinglan",  Book = "Pola Bambu dan Sutra",      Craft = "Pertahanan pekerja dan pemeriksaan kain", Qi = "Kayu" },
            new Kingdom { Name = "Chiyan",   Book = "Manual Tungku dan Perisai", Craft = "Palu, perisai, keselamatan tungku", Qi = "Api" },
            new Kingdom { Name = "Baishan",  Book = "Petunjuk Celah Putih",      Craft = "Bertahan dingin dan tombak celah", Qi = "Air" },
            new Kingdom { Name = "Jinheng",  Book = "Kitab Timbangan Terbuka",   Craft = "Audit, wesel, tongkat pengawal", Qi = "Logam" },
            new Kingdom { Name = "Lushui",   Book = "Kitab Tanggul Lian",        Craft = "Dayung, tanggul, penyelamatan", Qi = "Air" },
            new Kingdom { Name = "Shanyue",  Book = "Piagam Tujuh Akar",         Craft = "Jalan hutan, tali, mediasi hak panen", Qi = "Kayu" },
            new Kingdom { Name = "Heifeng",  Book = "Kitab Tiga Sumur",          Craft = "Navigasi gurun dan perlindungan air", Qi = "Tanah" },
            new Kingdom { Name = "Zhaolin",  Book = "Pedoman Kuas Saksi",        Craft = "Hukum bukti, arsip, bela diri dasar", Qi = "Logam" },
            new Kingdom { Name = "Beiyuan",  Book = "Kitab Tujuh Angin Kuda",    Craft = "Merawat kuda, panahan, padang", Qi = "Tanah" },
            new Kingdom { Name = "Hanmo",    Book = "Catatan Garam Oasis",       Craft = "Penentuan air, garam, jalan kafilah", Qi = "Tanah" },
            new Kingdom { Name = "Xuelang",  Book = "Petunjuk Es dan Panji",     Craft = "Bertahan dingin, patroli, membaca es", Qi = "Air" },
            new Kingdom { Name = "Tianlu",   Book = "Kitab Genta dan Hukum",     Craft = "Sinyal bencana dan tata pemerintahan", Qi = "Logam" },
            new Kingdom { Name = "Longyuan", Book = "Buku Seratus Saluran",      Craft = "Irigasi, pengukuran, perlindungan gudang", Qi = "Air" },
            new Kingdom { Name = "Donghai",  Book = "Pedoman Layar Pasang",      Craft = "Navigasi pesisir dan penyelamatan", Qi = "Air" }
        };

        // bab 29 -- twelve canon ruins. Minimum realm, duration and rewards are ours,
        // the place, the find and the risk note are the canon's.
        public static readonly Ruin[] Ruins =
        {
            new Ruin { Id = "D01", Name = "Terowongan Teh Tertimbun", Region = "Yunzhou",  MinRealm = 1, Days = 8,  Difficulty = 2,  Wen = 420,  Herbs = 2, XpF = 120, Find = "salinan BS02, teh tua tak layak minum" },
            new Ruin { Id = "D02", Name = "Gudang Pengungsi Lama",    Region = "Lushui",   MinRealm = 1, Days = 6,  Difficulty = 1,  Wen = 260,  Herbs = 1, XpF = 90,  Find = "daftar keluarga dan barang pribadi" },
            new Ruin { Id = "D03", Name = "Balai Benang Terbakar",    Region = "Qinglan",  MinRealm = 2, Days = 10, Difficulty = 3,  Wen = 640,  Herbs = 2, XpF = 180, Find = "pola sutra, kuitansi upah" },
            new Ruin { Id = "D04", Name = "Menara Rumput Tenggelam",  Region = "Beiyuan",  MinRealm = 2, Days = 12, Difficulty = 3,  Wen = 700,  Herbs = 2, XpF = 200, Find = "arsip padang, aksesoris panji" },
            new Ruin { Id = "D05", Name = "Tungku Ketujuh Terkubur",  Region = "Chiyan",   MinRealm = 3, Days = 14, Difficulty = 4,  Wen = 980,  Herbs = 1, XpF = 260, Find = "perkakas tempa, fragmen BS04" },
            new Ruin { Id = "D06", Name = "Arsip Cermin Runtuh",      Region = "Zhaolin",  MinRealm = 3, Days = 15, Difficulty = 4,  Wen = 1050, Herbs = 2, XpF = 240, Find = "dokumen pembanding, fragmen BS13" },
            new Ruin { Id = "D07", Name = "Kuil Akar Terbelah",       Region = "Shanyue",  MinRealm = 3, Days = 16, Difficulty = 4,  Wen = 900,  Herbs = 3, XpF = 300, Find = "damar, peta batas adat, ukiran" },
            new Ruin { Id = "D08", Name = "Istana Sumur Kaca",        Region = "Hanmo",    MinRealm = 4, Days = 18, Difficulty = 5,  Wen = 1400, Herbs = 2, XpF = 340, Find = "kompas nadi, cap hak air" },
            new Ruin { Id = "D09", Name = "Bendungan Tiga Retak",     Region = "Baishan",  MinRealm = 4, Days = 20, Difficulty = 6,  Wen = 1600, Herbs = 2, XpF = 380, Find = "peta pintu air, alat ukur" },
            new Ruin { Id = "D10", Name = "Pintu Seratus Saluran",    Region = "Longyuan", MinRealm = 5, Days = 22, Difficulty = 6,  Wen = 2100, Herbs = 2, XpF = 450, Find = "cetak biru irigasi, lempeng upah" },
            new Ruin { Id = "D11", Name = "Rumah Panji Terkubur",     Region = "Xuelang",  MinRealm = 5, Days = 24, Difficulty = 7,  Wen = 2400, Herbs = 3, XpF = 520, Find = "silsilah, persediaan lama, bilah" },
            new Ruin { Id = "D12", Name = "Kapal Batu Pasang",        Region = "Donghai",  MinRealm = 6, Days = 26, Difficulty = 8,  Wen = 3000, Herbs = 3, XpF = 640, Find = "gelang pasang, keramik, peti awak" }
        };

        public static readonly Sect[] Sects =
        {
            new Sect { Code = "SK01", Name = "Perguruan Pedang Awan",       Alignment = "putih",   Seat = "Teras Awan Berundak, Yunzhou / Lingyun / Yunmen", Teaching = "Jian Daun Awan; Sembilan Langkah Membuka Awan" },
            new Sect { Code = "SK02", Name = "Balai Bambu Giok",            Alignment = "putih",   Seat = "Hutan Genta Hijau, Qinglan / Biyu / Yuzhu",       Teaching = "Toya Genta Hijau; pertahanan berpasangan" },
            new Sect { Code = "SK03", Name = "Sekte Tungku Merah",          Alignment = "abu-abu", Seat = "Tujuh Pelataran Tungku, Chiyan / Honglu / Yantie", Teaching = "Napas Tungku Tertutup; senjata berat" },
            new Sect { Code = "SK04", Name = "Paviliun Salju Hening",       Alignment = "putih",   Seat = "Lembah Pinus Putih, Baishan / Yufeng / Songya",   Teaching = "Lembar Salju Hening; pengobatan dingin" },
            new Sect { Code = "SK05", Name = "Perguruan Sembilan Timbangan", Alignment = "abu-abu", Seat = "Menara Timbang, Jinheng / Jinlu / Qianpu",        Teaching = "Pedoman Sembilan Timbangan; pengawalan wesel" },
            new Sect { Code = "SK06", Name = "Perguruan Dayung Lian",       Alignment = "putih",   Seat = "Balai Tiga Arus, Lushui / Nanhe / Hedao",         Teaching = "Tombak Tiga Arus; pertolongan air" },
            new Sect { Code = "SK07", Name = "Lingkar Akar Hijau",          Alignment = "putih",   Seat = "Pelataran Akar Berjalin, Shanyue / Yuesen / Gumu", Teaching = "Tujuh Akar Menahan Lereng; penyelamatan hutan" },
            new Sect { Code = "SK08", Name = "Perguruan Sabre Angin Hitam", Alignment = "abu-abu", Seat = "Benteng Angin Kedua, Heifeng / Xiguan / Shouguan", Teaching = "Dao Angin Hitam; formasi kafilah" },
            new Sect { Code = "SK09", Name = "Akademi Pedang Tinta",        Alignment = "putih",   Seat = "Rumah Seribu Kuas, Zhaolin / Mingyuan / Shuyuan", Teaching = "Pedang dan Kuas Tinta; kritik sumber" },
            new Sect { Code = "SK10", Name = "Perkumpulan Tombak Langit",   Alignment = "abu-abu", Seat = "Lingkar Batu Kuda, Beiyuan / Tianma / Caohai",    Teaching = "Tombak Tujuh Panji; kuda dan ternak" },
            new Sect { Code = "SK11", Name = "Balai Cawan Oasis",           Alignment = "putih",   Seat = "Pelataran Sumur Terbuka, Hanmo / Yinquan / Quanbei", Teaching = "Cawan Mencari Air; pengukuran rembesan" },
            new Sect { Code = "SK12", Name = "Perguruan Taring Salju",      Alignment = "abu-abu", Seat = "Punggung Serigala Putih, Xuelang / Langshan / Yinlang", Teaching = "Taring di Salju; pelacakan dingin" },
            new Sect { Code = "SK13", Name = "Perguruan Cermin Kanal",      Alignment = "putih",   Seat = "Menara Pantul Air, Longyuan / Huilong / Longkou", Teaching = "Cermin Pusat Air; survei saluran" },
            new Sect { Code = "SK14", Name = "Menara Pedang Pasang",        Alignment = "abu-abu", Seat = "Tebing Layar Pertama, Donghai / Haidong / Chaogang", Teaching = "Sabre Geladak Pasang; tali dan pasang" },
            new Sect { Code = "SK15", Name = "Perguruan Genta Petir",       Alignment = "putih",   Seat = "Punggung Genta, Tianlu / Leiyuan / Leigu",        Teaching = "Gada Genta Bersama; isyarat bencana" },
            new Sect { Code = "SK16", Name = "Biara Mangkuk Kosong",        Alignment = "putih",   Seat = "Bukit Cawan Terbalik, Zhaolin / Anping / Taoli",  Teaching = "Telapak Mengembalikan Cawan; kendali diri" },
            new Sect { Code = "SK17", Name = "Rumah Jarum Senja",           Alignment = "putih",   Seat = "Kebun Sembilan Ranjang, Lushui / Lianze / Qingwan", Teaching = "Jarum untuk Kehidupan; diagnosis dan rawat" },
            new Sect { Code = "SK18", Name = "Paviliun Seruling Bulan",     Alignment = "abu-abu", Seat = "Taman Nada Basah, Qinglan / Biyu / Lanxi",        Teaching = "Irama Lengan Bulan; selendang dan keseimbangan" },
            new Sect { Code = "SK19", Name = "Balai Bara Hitam",            Alignment = "hitam",   Seat = "Tungku Bawah Tanah, Chiyan / Honglu / Huokou",    Teaching = "Sisa Bara; latihan paksaan berisiko" },
            new Sect { Code = "SK20", Name = "Sekte Benang Darah",          Alignment = "hitam",   Seat = "Rumah Tenun Terkunci, Qinglan / Cansang / Jinsi", Teaching = "Benang dan Hutang; jeratan dan pelepasan" },
            new Sect { Code = "SK21", Name = "Istana Cermin Retak",         Alignment = "hitam",   Seat = "Rumah Arsip Tersembunyi, Zhaolin / Mingyuan / Bimo", Teaching = "Cermin Berwajah Banyak; penyamaran dan dokumen" },
            new Sect { Code = "SK22", Name = "Perguruan Tulang Padang",     Alignment = "hitam",   Seat = "Benteng Tulang Unta, Hanmo / Yinquan / Liusha",   Teaching = "Pedang Pendek Padang; bertahan di perjalanan" },
            new Sect { Code = "SK23", Name = "Balai Pedang Tanpa Bayang",   Alignment = "hitam",   Seat = "Lorong Batu Malam, Heifeng / Wusha / Yefeng",     Teaching = "Langkah Batu Malam; pengintaian" },
            new Sect { Code = "SK24", Name = "Rumah Nadi Sunyi",            Alignment = "hitam",   Seat = "Balai Tambang Tertutup, Chiyan / Yaoshi / Shiyao", Teaching = "Catatan Nadi Sunyi; resonansi dan diagnosis" }
        };

        public static readonly Herb[] Herbs =
        {
            new Herb { Code = "TQ01", Name = "Ginseng Sembilan Embun", Qi = "Tanah-Air", Use = "Memulihkan stamina setelah cedera" },
            new Herb { Code = "TQ02", Name = "Teratai Napas Dingin",   Qi = "Air",       Use = "Menenangkan nadi yang panas" },
            new Herb { Code = "TQ03", Name = "Bambu Genta Giok",       Qi = "Kayu-Logam", Use = "Menjaga nada alat musik dan sendi" },
            new Herb { Code = "TQ04", Name = "Teh Tujuh Hening",       Qi = "Kayu",      Use = "Mempermudah fokus saat istirahat" },
            new Herb { Code = "TQ05", Name = "Lumut Penjahit Batu",    Qi = "Tanah",     Use = "Menutup luka ringan" },
            new Herb { Code = "TQ06", Name = "Anggrek Nadi Bulan",     Qi = "Air-Kayu",  Use = "Membantu tidur dan pemulihan" },
            new Herb { Code = "TQ07", Name = "Buah Bara Lembut",       Qi = "Api",       Use = "Penghangat sebelum latihan pagi" },
            new Herb { Code = "TQ08", Name = "Akar Besi Tidur",        Qi = "Logam-Tanah", Use = "Menguatkan tulang yang lemah" },
            new Herb { Code = "TQ09", Name = "Rumput Langkah Angin",   Qi = "Kayu",      Use = "Meringankan kaki setelah perjalanan" },
            new Herb { Code = "TQ10", Name = "Bunga Salju Merah",      Qi = "Api dalam dingin", Use = "Menahan dingin tanpa menggigil" },
            new Herb { Code = "TQ11", Name = "Duri Sumur Sunyi",       Qi = "Air-Tanah", Use = "Menjernihkan air keruh" },
            new Herb { Code = "TQ12", Name = "Kurma Pasir Perak",      Qi = "Tanah",     Use = "Bekal kafilah di jalur kering" }
        };

        public static readonly Beast[] Beasts =
        {
            new Beast { Code = "M01", Name = "Jiangshi Lumut",          Grade = 2, Habitat = "Rawa Lianze",          Tell = "Koloni jamur nadi pada bangkai; tidak punya ingatan orang mati." },
            new Beast { Code = "M02", Name = "Serigala Abu",            Grade = 2, Habitat = "Wusha",                Tell = "Sakit setelah memakan limbah tambang; menyerang karena nyeri." },
            new Beast { Code = "M03", Name = "Ular Kaca Merah",         Grade = 3, Habitat = "Gurun Kaca, Hanmo",    Tell = "Sisik memantulkan panas; bergerak di pasir mineral." },
            new Beast { Code = "M04", Name = "Laba-laba Benang Besi",   Grade = 2, Habitat = "Tambang Yaoshi",       Tell = "Jaring menyimpan tegangan qi dan merespons getaran." },
            new Beast { Code = "M05", Name = "Raksasa Akar Retak",      Grade = 3, Habitat = "Shanyue",              Tell = "Akar bergerak lokal saat tekanan nadi berubah." },
            new Beast { Code = "M06", Name = "Lintah Pemakan Napas",    Grade = 3, Habitat = "Air tenang Lushui",    Tell = "Menempel lalu mengganggu sirkulasi qi." },
            new Beast { Code = "M07", Name = "Ikan Mulut Perunggu",     Grade = 2, Habitat = "Kanal Longyuan",       Tell = "Rahang mengeras; berkumpul di getaran mesin air." },
            new Beast { Code = "M08", Name = "Burung Tangis Besi",      Grade = 2, Habitat = "Gua badai Leiyuan",    Tell = "Suara kelompok mengganggu keseimbangan." },
            new Beast { Code = "M09", Name = "Kupu-kupu Tidur Hitam",   Grade = 3, Habitat = "Kebun obat Wuyin",     Tell = "Serbuk menimbulkan kantuk dan kebingungan." },
            new Beast { Code = "M10", Name = "Kuda Tanpa Bayang",       Grade = 2, Habitat = "Beiyuan",              Tell = "Berlari panik karena Lapar Nadi." },
            new Beast { Code = "M11", Name = "Beruang Tulang Es",       Grade = 3, Habitat = "Bingyuan, Xuelang",    Tell = "Bahu keras dan sendi nyeri karena mineral qi." },
            new Beast { Code = "M12", Name = "Ubur-ubur Lentera Pucat", Grade = 3, Habitat = "Laut Donghai",         Tell = "Kawanan menimbulkan sensasi salah arah." }
        };

        /// <summary>Books of bab 27.3: twenty-five sect manuals, ten stages each.</summary>
        public static readonly SkillBook[] Books =
        {
            new SkillBook { Code = "BS01", Name = "Jian Daun Awan", School = "Perguruan Pedang Awan",
                Note = "Pedang pengawal; membaca serangan dan melindungi orang di belakang.",
                Stages = new[] { "Kuda-kuda Awan", "Tebas Daun", "Tangkis Ranting", "Langkah Lereng", "Payung Kafilah", "Awan Berganti", "Lindung Dua Sisi", "Awan Membelah Hujan", "Jalan Tanpa Celah", "Daun Menjaga Jalan" } },
            new SkillBook { Code = "BS02", Name = "Sembilan Langkah Membuka Awan", School = "Perguruan Pedang Awan",
                Note = "Qinggong dan pijakan gunung; tidak membuat terbang.",
                Stages = new[] { "Tapak Dasar", "Pindah Tumit", "Batu Kedua", "Napas Lereng", "Putar Tebing", "Jejak Berpasangan", "Lompatan Hemat", "Jalan Kabut", "Tapak Angin", "Awan Pulang" } },
            new SkillBook { Code = "BS03", Name = "Toya Genta Hijau", School = "Balai Bambu Giok",
                Note = "Toya lentur berpasangan; sempit dan api merugikan.",
                Stages = new[] { "Pegang Bambu", "Genta Pertama", "Pagar Dua", "Putar Rumpun", "Ikat Serangan", "Ganti Ujung", "Genta Bersahut", "Hutan Menahan", "Bambu Tak Patah", "Hening Setelah Genta" } },
            new SkillBook { Code = "BS04", Name = "Napas Tungku Tertutup", School = "Sekte Tungku Merah",
                Note = "Napas dan palu; daya singkat, panas dan dehidrasi membahayakan.",
                Stages = new[] { "Napas Dasar", "Angkat Palu", "Tahan Bara", "Pukul Landasan", "Balik Terak", "Jeda Tungku", "Palu Berirama", "Dinding Api", "Baja Tidak Retak", "Tungku Bernapas" } },
            new SkillBook { Code = "BS05", Name = "Lembar Salju Hening", School = "Paviliun Salju Hening",
                Note = "Pedang hemat gerak dan pengobatan dingin dasar; tidak kebal hipotermia.",
                Stages = new[] { "Tapak Pinus", "Tarik Bilah", "Jaga Suhu", "Salju Menepi", "Hemat Napas", "Jarum Es", "Sunyi Dua Langkah", "Pinus Dalam Badai", "Salju Tanpa Jejak", "Musim yang Bertahan" } },
            new SkillBook { Code = "BS06", Name = "Pedoman Sembilan Timbangan", School = "Perguruan Sembilan Timbangan",
                Note = "Tongkat, kipas, dan pengamatan transaksi; tidak membaca pikiran.",
                Stages = new[] { "Pegang Kipas", "Ukur Jarak", "Catat Kebiasaan", "Timbang Langkah", "Simpan Bukti", "Kunci Dokumen", "Baca Dua Saksi", "Timbangan Bergerak", "Utang Tersembunyi", "Sembilan Beban Setara" } },
            new SkillBook { Code = "BS07", Name = "Tombak Tiga Arus", School = "Perguruan Dayung Lian",
                Note = "Dayung, tombak, pertolongan air; arus deras tetap mematikan.",
                Stages = new[] { "Pegang Dayung", "Tapak Perahu", "Tarik Korban", "Tangkis Arus", "Putar Haluan", "Jangkau Tepian", "Arus Berpasangan", "Jaga Tanggul", "Tiga Arus Bersatu", "Dayung Pulang" } },
            new SkillBook { Code = "BS08", Name = "Tujuh Akar Menahan Lereng", School = "Lingkar Akar Hijau",
                Note = "Kapak hutan, tali dan penyelamatan; butuh perlengkapan dan tim.",
                Stages = new[] { "Kenali Akar", "Ikat Tali", "Tebas Aman", "Baca Lereng", "Tarik Bergantian", "Pagar Akar", "Jalur Tujuh", "Lereng Bergerak", "Hutan Bertahan", "Akar Menjaga Desa" } },
            new SkillBook { Code = "BS09", Name = "Jarum untuk Kehidupan", School = "Rumah Jarum Senja",
                Note = "Diagnosis, jarum dan pertahanan pasien; tidak menyambung anggota putus.",
                Stages = new[] { "Cuci Tangan", "Nadi Dasar", "Kenali Bahaya", "Hentikan Darah", "Rawat Demam", "Jarum Terarah", "Dampingi Pemulihan", "Rawat Banyak Korban", "Nadi yang Bertentangan", "Wariskan Perawatan" } },
            new SkillBook { Code = "BS10", Name = "Irama Lengan Bulan", School = "Paviliun Seruling Bulan",
                Note = "Selendang, keseimbangan dan koordinasi; nada bukan kendali pikiran.",
                Stages = new[] { "Langkah Irama", "Putar Kain", "Jaga Jarak", "Selendang Menepi", "Gerak Berdua", "Putus Irama", "Lingkar Penari", "Nada Bertukar", "Bulan di Air", "Panggung Tanpa Rantai" } },
            new SkillBook { Code = "BS11", Name = "Sisa Bara", School = "Balai Bara Hitam",
                Note = "Palu dan latihan ketahanan keras; metode paksaan berisiko merusak tubuh.",
                Stages = new[] { "Pegang Palu", "Angkat Terak", "Tahan Pukul", "Langkah Tungku", "Putar Bara", "Tebas Berat", "Runtuh Landasan", "Bara Terpendam", "Api Tanpa Udara", "Tungku Patah" } },
            new SkillBook { Code = "BS12", Name = "Benang dan Hutang", School = "Sekte Benang Darah",
                Note = "Benang kuat, jeratan dan pelepasan; butuh jarak dan titik tambat.",
                Stages = new[] { "Simpul Aman", "Rentang Benang", "Putar Pergelangan", "Dua Simpul", "Lepas Jerat", "Garis Palsu", "Jaring Sempit", "Benang Berganti", "Putus Ikatan", "Sepuluh Jari Bebas" } },
            new SkillBook { Code = "BS13", Name = "Cermin Berwajah Banyak", School = "Istana Cermin Retak",
                Note = "Penyamaran, pengamatan dokumen dan kipas; bisa digagalkan saksi.",
                Stages = new[] { "Amati Wajah", "Pegang Kuas", "Catat Cap", "Ubah Pakaian", "Tirukan Tata Krama", "Bandingkan Salinan", "Alih Perhatian", "Periksa Alibi", "Cermin Berlapis", "Nama yang Diuji" } },
            new SkillBook { Code = "BS14", Name = "Pedang Pendek Padang", School = "Perguruan Tulang Padang",
                Note = "Sabre pendek dan bertahan dalam perjalanan; air dan istirahat tetap perlu.",
                Stages = new[] { "Pegang Sabre", "Jaga Pelana", "Tebas Pendek", "Lindung Air", "Ganti Tangan", "Putar Pasir", "Kelompok Tiga", "Padang Tanpa Jejak", "Tulang Menahan", "Jalan Orang Bebas" } },
            new SkillBook { Code = "BS15", Name = "Langkah Batu Malam", School = "Balai Pedang Tanpa Bayang",
                Note = "Pengintaian dan senjata pendek; kegelapan tidak menjadikan tak terlihat.",
                Stages = new[] { "Napas Pelan", "Pijakan Senyap", "Tepi Dinding", "Baca Jaga", "Keluar Bayang", "Dua Jalan", "Hindari Kepungan", "Batu Berganti", "Malam Mendengar", "Jalan Tanpa Saksi" } },
            new SkillBook { Code = "BS16", Name = "Catatan Nadi Sunyi", School = "Rumah Nadi Sunyi",
                Note = "Kajian resonansi dan diagnosis; percobaan paksa tidak dapat dibenarkan.",
                Stages = new[] { "Catat Nadi", "Kenali Gejala", "Ukur Resonansi", "Bedakan Gangguan", "Periksa Risiko", "Bandingkan Kasus", "Atur Alat", "Baca Pola Campur", "Tolak Kesimpulan Palsu", "Catatan Terbuka" } },
            new SkillBook { Code = "BS17", Name = "Dao Angin Hitam", School = "Perguruan Sabre Angin Hitam",
                Note = "Dao dan formasi kecil; perlu koordinasi dan ruang.",
                Stages = new[] { "Pegang Dao", "Tapak Pasir", "Tangkis Pendek", "Baris Dua", "Lindung Kafilah", "Putar Angin", "Baris Berganti", "Celah Pasir", "Angin Tertahan", "Jalan Rombongan" } },
            new SkillBook { Code = "BS18", Name = "Pedang dan Kuas Tinta", School = "Akademi Pedang Tinta",
                Note = "Kuas baja, pedang pendek dan kritik sumber; bukti harus diperiksa.",
                Stages = new[] { "Pegang Kuas", "Garis Dasar", "Pedang Pendek", "Bandingkan Naskah", "Tangkis Aksara", "Dua Sumber", "Kuas Berganti", "Saksi Bertentangan", "Tinta Tak Menipu", "Catatan Terbuka" } },
            new SkillBook { Code = "BS19", Name = "Tombak Tujuh Panji", School = "Perkumpulan Tombak Langit",
                Note = "Tombak berkuda dan menyelamatkan ternak; kuda dapat lelah.",
                Stages = new[] { "Naik Pelana", "Pegang Tombak", "Jaga Kendali", "Lindung Anak Kuda", "Baris Panji", "Putar Kawanan", "Tiga Penunggang", "Panji Bertukar", "Padang Terjaga", "Pulang Bersama" } },
            new SkillBook { Code = "BS20", Name = "Cawan Mencari Air", School = "Balai Cawan Oasis",
                Note = "Tongkat pengelana dan pengukuran rembesan; tak menciptakan air.",
                Stages = new[] { "Pegang Tongkat", "Baca Tanah", "Ukur Rembesan", "Jaga Cawan", "Tuntun Kafilah", "Sumur Berbagi", "Jalan Kering", "Tiga Persediaan", "Air Terukur", "Cawan untuk Semua" } },
            new SkillBook { Code = "BS21", Name = "Taring di Salju", School = "Perguruan Taring Salju",
                Note = "Sabre pendek dan pelacakan dingin; jejak dapat hilang.",
                Stages = new[] { "Tapak Dingin", "Pegang Sabre", "Kenali Jejak", "Lindung Tangan", "Putar Salju", "Baca Angin", "Jejak Terputus", "Dua Pemburu", "Taring Tertahan", "Pulang Sebelum Badai" } },
            new SkillBook { Code = "BS22", Name = "Cermin Pusat Air", School = "Perguruan Cermin Kanal",
                Note = "Pedang lurus, keseimbangan dan survei saluran; alat ukur diperlukan.",
                Stages = new[] { "Berdiri Tegak", "Tarik Pedang", "Ukur Dasar", "Tangkis Air", "Pusat Berat", "Baca Saluran", "Cermin Bergerak", "Dua Pintu Air", "Arus Berimbang", "Kanal Terjaga" } },
            new SkillBook { Code = "BS23", Name = "Sabre Geladak Pasang", School = "Menara Pedang Pasang",
                Note = "Sabre kapal, tali dan pasang; tidak menjamin selamat di badai.",
                Stages = new[] { "Tapak Geladak", "Pegang Tali", "Tebas Pendek", "Ukur Pasang", "Lindung Awak", "Putar Layar", "Dua Geladak", "Karang Terlihat", "Layar Bertahan", "Awak Pulang" } },
            new SkillBook { Code = "BS24", Name = "Gada Genta Bersama", School = "Perguruan Genta Petir",
                Note = "Gada, isyarat dan kerja tim; sinyal dapat salah didengar.",
                Stages = new[] { "Pegang Gada", "Pukul Genta", "Isyarat Dasar", "Jaga Lereng", "Balas Sinyal", "Dua Regu", "Peringatan Bertingkat", "Genta Berantai", "Lembah Mendengar", "Semua Jalan Aman" } },
            new SkillBook { Code = "BS25", Name = "Telapak Mengembalikan Cawan", School = "Biara Mangkuk Kosong",
                Note = "Tongkat, telapak dan kendali diri; tidak kebal senjata.",
                Stages = new[] { "Pegang Cawan", "Kuda-kuda Dasar", "Tangkis Tongkat", "Jaga Dapur", "Telapak Terbuka", "Lindung Pengungsi", "Baris Mangkuk", "Jalan Tanpa Benturan", "Cawan Tak Tumpah", "Kembalikan Cawan" } }
        };

        // bab 16 -- the three seals the game is named after, plus the sheet they authenticate.
        public static readonly string[] SealNames = { "Meterai Padang", "Meterai Hilir", "Meterai Hulu" };
        public static readonly string[] SealHomes = { "Rumah Silsilah Kulit Beiting", "Arsip Fajar Taijing", "Kuil Tiga Meterai, Pulau Sumpah" };
        public static readonly string[] SealGates =
        {
            "T3, tiga ekspedisi selesai, 300 wen untuk salinan bersaksi",
            "T5, enam ekspedisi, satu kitab pada tahap 3",
            "T7, sembilan ekspedisi, dua wawasan yang diakui"
        };

        public static string StageName(int bookIndex, int stage)
        {
            if (bookIndex < 0 || bookIndex >= Books.Length) return "-";
            if (stage < 1) return "Belum dilatih";
            var s = Books[bookIndex].Stages;
            if (stage > s.Length) return s[s.Length - 1];
            return s[stage - 1];
        }

        public static string RealmName(int level)
        {
            if (level < 0) level = 0;
            if (level > MaxRealm) level = MaxRealm;
            return Realms[level].Name;
        }
    }
}
