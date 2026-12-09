// Plain-C# acceptance tests for the game rules.
// Run with tools/test.sh -- compiles Assets/Scripts/Core plus this file using mcs
// and executes it against the real canon manuscript.
using System;
using System.IO;
using TigaMeterai;

static class Smoke
{
    static int passed;
    static int failed;

    static void Check(bool ok, string name)
    {
        if (ok) { passed++; Console.WriteLine("PASS  " + name); }
        else { failed++; Console.WriteLine("FAIL  " + name); }
    }

    static void Contains(string haystack, string needle, string name)
    {
        Check(haystack != null && haystack.IndexOf(needle, StringComparison.OrdinalIgnoreCase) >= 0, name);
    }

    static int Main(string[] args)
    {
        string canonPath = args.Length > 0 ? args[0] : "canon.md";

        // ---- 1. canon numbers -------------------------------------------------
        Check(Journey.Cost(1) == 100 && Journey.Cost(7) == 504000 && Journey.Cost(10) == 362880000,
              "biaya 100 x n! sesuai bab 27.1");
        Check(Canon.TotalCost(7) == 591300, "total XP-T sampai T7 = 591.300");
        Check(Canon.Realms[7].Nodes == 2112 && Canon.Realms[7].Dantian == 6000 && Canon.Realms[7].Total == 591300,
              "tabel T7: 2.112 simpul, 6.000 dan-qi");
        Check(Canon.Bodies[10].Kati == 175 && Canon.Bodies[7].Name == "Raga Pendekar",
              "tabel F10: 175 kati, nama raga kanon");
        Check(Canon.Books.Length == 25 && Canon.Books[0].Stages.Length == 10 && Canon.Books[24].Name == "Telapak Mengembalikan Cawan",
              "25 kitab, masing-masing sepuluh tahap");
        Check(Canon.Kingdoms.Length == 15 && Canon.Sects.Length == 24 && Canon.Ruins.Length == 12,
              "15 kerajaan, 24 sekte, 12 reruntuhan");

        // ---- 2. a new cultivator ----------------------------------------------
        var g = new Journey(new Progress());
        Check(g.State.Rank == 0 && g.State.Xp == 0, "mulai dari awam");
        Check(!g.Advance(), "tidak bisa terobosan tanpa XP dan fondasi");

        // ---- 3. G1 access, meditation, then the G6 gate ------------------------
        g.State.Wen = 500;
        Check(g.Learn(0), "kitab pertama dibeli sebelum latihan dimulai (G1 Akses)");
        g.Activity = Activity.Meditasi;
        g.Tick(4);
        Check(g.State.Xp >= 100, "meditasi menabung XP-T");
        Check(!g.Advance(), "XP saja tidak cukup: fondasi nadi masih rendah");
        g.Activity = Activity.Istirahat;
        g.Tick(10);
        Check(g.State.Foundation >= 60, "istirahat menstabilkan fondasi");
        Check(g.Advance() && g.State.Rank == 1, "T1 Mendengar Nadi terbuka setelah fondasi cukup");
        Check(g.State.Foundation < 60, "terobosan memakai fondasi");

        // ---- 4. body gate (G6) for T2 ------------------------------------------
        g.State.Xp = 500; g.State.Foundation = 90;
        Check(!g.Advance(), "G6: T2 menuntut raga F1");
        g.Activity = Activity.Tempa; g.Tick(30);
        Check(g.RaiseBody() && g.State.Body == 1, "tempa raga menaikkan F1");
        Check(g.Advance() && g.State.Rank == 2, "T2 Menghimpun Napas setelah raga cukup");

        // ---- 5. expeditions -----------------------------------------------------
        Check(g.TakeJob(0) && !g.TakeJob(1), "hanya satu ekspedisi sekaligus");
        long wenBefore = g.State.Wen;
        g.Tick(20);
        Check(g.State.ActiveJob < 0 && g.State.Jobs == 1, "ekspedisi selesai sekali saja");
        Check(g.State.Wen > wenBefore, "ekspedisi membayar wen");

        int jobs = g.State.Jobs;
        g.Offline(999999);
        Check(g.State.Jobs == jobs, "idle tidak mengulang ekspedisi");

        // ---- 6. tea, books, sects ------------------------------------------------
        g.State.Herbs = 2; g.State.Injury = 40;
        Check(g.Recover() && g.State.Herbs == 1 && g.State.Injury < 40, "teh memulihkan luka dan fondasi");
        g.State.Wen = 2000;
        Check(g.Learn(3) && g.State.Book == 3 && g.State.Wen == 1350, "kitab dibeli dengan wen");
        Check(!g.Learn(3), "kitab yang sama tidak dibeli dua kali");
        Check(g.SelectBook(0) && g.State.Book == 0, "kitab yang dilatih dapat diganti");
        Check(g.JoinSect(0) && g.State.Sect == 0 && g.State.Wen == 850, "masuk sekte memakai iuran 500 wen");
        Check(!g.JoinSect(1), "tidak bisa masuk dua sekte");

        // ---- 7. skill stage -------------------------------------------------------
        g.State.Book = 0; g.State.Stages[0] = 0; g.State.XpS = 100;
        Check(g.RaiseStage() && g.State.BookStage == 1, "tahap kitab naik dengan XP-S");
        Contains(g.LastMessage, "Kuda-kuda Awan", "nama tahap diambil dari kanon BS01");

        // ---- 8. archive from the real manuscript -----------------------------------
        Archive archive = null;
        if (File.Exists(canonPath))
        {
            archive = Archive.Parse(File.ReadAllText(canonPath));
            Check(archive.Count == 100, "seratus bab terbaca dari markdown kanon");
            Check(archive[1].Id == 1 && archive[100].Id == 100, "nomor bab berurutan");
            Check(archive[3].Title == "Qi, ilmu silat, dan batas kekuatan", "judul bab 3 sesuai kanon");
            Check(archive[17].Title == "Sekte-sekte", "judul bab 17 sesuai kanon");
            Check(archive[54].Excerpt.Length > 80 && archive[54].Sections.Count > 2, "bab 54 punya ringkasan dan subbagian");
            Contains(archive[54].Excerpt + string.Join(" ", archive[54].Sections.ToArray()), "Nadi", "isi bab 54 tentang nadi");
            var json = archive.ToJson();
            Check(json.Length > 1000, "arsip dapat diekspor ke json");
            Check(Archive.FromJson(json).Count == 100, "arsip dapat dibaca kembali dari json");
        }
        else
        {
            Console.WriteLine("SKIP  markdown kanon tidak ditemukan: " + canonPath);
        }

        // ---- 9. archive gating and insight -----------------------------------------
        if (archive != null)
        {
            var reader = new Journey(new Progress());
            Check(!reader.ReadChapter(99, archive), "bab jauh terkunci di T0");
            int read = 0;
            for (int id = 1; id <= 10; id++) if (reader.ReadChapter(id, archive)) read++;
            Check(read == 10 && reader.State.Insight == 1, "sepuluh bab memberi satu wawasan");
        }

        // ---- 10. save round trip ------------------------------------------------------
        g.State.Seals = 1;
        string jsonSave = g.State.ToJson();
        var loaded = Progress.FromJson(jsonSave);
        Check(loaded.Rank == g.State.Rank && loaded.Book == g.State.Book && loaded.Seals == 1 && loaded.Wen == g.State.Wen,
              "progres bertahan saat disimpan dan dibuka");
        Check(Progress.FromJson("{broken").Rank == 0, "save rusak jatuh ke default, tidak melempar");

        // ---- 11. offline cap -------------------------------------------------------------
        var idle = new Journey(new Progress());
        idle.Activity = Activity.Meditasi;
        double credited = idle.Offline(999999);
        Check(credited == Journey.OfflineCapSeconds && idle.State.Days >= 28000 && idle.State.Xp > 100000,
              "idle dibatasi delapan jam dan tetap menabung XP");

        var awayJob = new Journey(new Progress { Rank = 3, Body = 2 });
        awayJob.TakeJob(0);
        awayJob.Activity = Activity.Meditasi;
        awayJob.Offline(3600);
        Check(awayJob.State.Jobs == 1 && awayJob.State.ActiveJob == -1 && awayJob.JobDaysLeft == 0,
              "ekspedisi yang sedang berjalan diselesaikan saat game dibuka lagi");

        // ---- 12. the three seals ---------------------------------------------------------
        var fin = new Journey(new Progress());
        fin.State.Rank = 7; fin.State.Body = 7; fin.State.Jobs = 9; fin.State.Insight = 2;
        fin.State.Book = 0; fin.State.Stages[0] = 4; fin.State.Wen = 5000;
        Check(fin.ClaimSeal() && fin.ClaimSeal() && fin.ClaimSeal(), "tiga meterai dapat disaksikan");
        Check(fin.Completed, "prototipe selesai setelah tiga meterai");
        Check(!fin.ClaimSeal(), "tidak ada meterai keempat");

        // ---- 13. UI-facing data invariants (the pages index these arrays directly) ---------
        Check(Canon.Bodies.Length == 11 && Canon.Realms.Length == 8,
              "tabel raga dan nadi punya indeks 0..10 dan 0..7");
        bool booksOk = true, sectsOk = true, ruinsOk = true;
        foreach (var b in Canon.Books) if (b.Stages == null || b.Stages.Length != 10 || string.IsNullOrEmpty(b.Name)) booksOk = false;
        foreach (var s in Canon.Sects) if (string.IsNullOrEmpty(s.Name) || string.IsNullOrEmpty(s.Seat) || string.IsNullOrEmpty(s.Teaching)) sectsOk = false;
        foreach (var r in Canon.Ruins) if (r.MinRealm < 0 || r.MinRealm > Canon.MaxRealm || r.Days <= 0 || string.IsNullOrEmpty(r.Find)) ruinsOk = false;
        Check(booksOk && sectsOk && ruinsOk, "setiap kitab/sekte/reruntuhan punya data yang digambar UI");

        // ---- 14. practice choice survives a save, so offline credit still trains -------------
        g.State.Activity = (int)Activity.Kitab;
        var reloaded = Progress.FromJson(g.State.ToJson());
        Check(reloaded.Activity == (int)Activity.Kitab, "pilihan latihan bertahan di save");
        var resumed = new Journey(reloaded);
        resumed.Activity = (Activity)reloaded.Activity;
        long xpBefore = resumed.State.XpS;
        resumed.Offline(3600);
        Check(resumed.State.XpS > xpBefore, "meninggalkan game tetap menabung XP-S sesuai latihan terakhir");

        var frames = new Journey(new Progress());
        frames.Activity = Activity.Berburu;
        for (int i = 0; i < 120; i++) frames.Tick(1.0 / 60);
        Check(frames.State.Wen >= 57 && frames.State.XpF >= 23,
              "berburu pada 60 FPS menambah wen dan XP-F, bukan membulatkan tiap frame ke nol");
        frames.Activity = Activity.Meditasi;
        for (int i = 0; i < 120; i++) frames.Tick(1.0 / 60);
        Check(frames.State.Xp >= 45, "meditasi pada 60 FPS menambah XP-T");

        Console.WriteLine();
        Console.WriteLine(string.Format("{0} lulus, {1} gagal", passed, failed));
        return failed == 0 ? 0 : 1;
    }
}
