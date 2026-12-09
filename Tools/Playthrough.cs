// Headless pacing check: plays the real Journey rules with a greedy bot and prints when each
// realm, body grade, sect rank and seal is reached. Not part of the game.
//   tools/playthrough.sh [path/to/arsip.json]
using System;
using System.Collections.Generic;
using System.IO;
using TigaMeterai;

class Bot
{
    static bool ReadNext(Journey j, Archive archive)
    {
        int upto = Math.Min(archive.Count, j.MaxReadableChapter);
        for (int c = 1; c <= upto; c++)
            if (!j.State.HasRead(c) && j.ReadChapter(c, archive)) return true;
        return false;
    }

    static void Main(string[] args)
    {
        string arsipPath = args.Length > 0 ? args[0] : "Assets/StreamingAssets/arsip.json";
        Archive archive = File.Exists(arsipPath) ? Archive.FromJson(File.ReadAllText(arsipPath)) : null;
        if (archive == null) Console.WriteLine("(arsip tidak ditemukan - wawasan tidak bisa dibaca)");

        var j = new Journey(new Progress());
        var log = new List<string>();
        int rank = -1, body = -1, sect = -1, seals = -1;
        long day = 0;
        const long limit = 400000;

        while (day < limit && j.State.Seals < 3)
        {
            day++;

            bool acted =
                (j.State.Book < 0 && j.Learn(0)) ||
                (j.CanRaiseBody(out _) && j.RaiseBody()) ||
                (j.State.Book >= 0 && j.RaiseStage()) ||
                (j.CanAdvance(out _) && j.Advance()) ||
                (j.CanClaimSeal(out _) && j.ClaimSeal()) ||
                (j.State.Sect < 0 && j.State.Wen >= 560 && j.JoinSect(0)) ||
                (j.State.Sect >= 0 && j.State.SectRank < 1 && j.State.Wen >= j.ContributionNeeded && j.Contribute()) ||
                (archive != null && j.State.Insight < 2 && ReadNext(j, archive)) ||
                (j.State.ActiveJob < 0 && j.State.Jobs < 9 && j.State.Rank >= 3 && j.State.Wen >= 200 && j.TakeJob(j.State.Rank - 3));

            if (!acted)
            {
                if (j.State.Body < j.State.Rank) j.Activity = Activity.Tempa;
                else if (j.State.Wen < 600) j.Activity = Activity.Berburu;
                else j.Activity = j.State.Book >= 0 ? Activity.Kitab : Activity.Meditasi;
                j.Tick(1.0);
            }

            if (j.State.Rank != rank)
            {
                rank = j.State.Rank;
                log.Add(string.Format("hari {0,7:N0}  T{1} {2}", day, rank, Canon.Realms[rank].Name));
            }
            if (j.State.Body != body)
            {
                body = j.State.Body;
                log.Add(string.Format("hari {0,7:N0}  F{1} raga", day, body));
            }
            if (j.State.Sect >= 0 && j.State.SectRank != sect)
            {
                sect = j.State.SectRank;
                log.Add(string.Format("hari {0,7:N0}  sekte: {1}", day, Journey.SectRankName(sect)));
            }
            if (j.State.Seals != seals && j.State.Seals > 0)
            {
                seals = j.State.Seals;
                log.Add(string.Format("hari {0,7:N0}  meterai {1}/3 - {2}", day, seals, Canon.SealNames[seals - 1]));
            }
        }

        foreach (var line in log) Console.WriteLine(line);
        Console.WriteLine();
        Console.WriteLine(string.Format("selesai: {0}  hari {1:N0} ({2:0.0} tahun)  T{3} F{4}  wen {5:N0}  wawasan {6}  ekspedisi {7}",
            j.State.Seals >= 3 ? "ya" : "tidak", day, day / 360.0, j.State.Rank, j.State.Body, j.State.Wen, j.State.Insight, j.State.Jobs));
        Console.WriteLine(string.Format("XP  T {0:N0}  F {1:N0}  S {2:N0}", j.State.Xp, j.State.XpF, j.State.XpS));
        Console.WriteLine("catatan terakhir: " + j.LastMessage);
    }
}
