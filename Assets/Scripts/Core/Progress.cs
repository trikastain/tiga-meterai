// The save file. Plain fields only: it must survive being written to disk,
// re-read by a newer build, and be simulated by tests without Unity.
using System;
using System.Collections.Generic;
using System.Text;

namespace TigaMeterai
{
    public class Progress
    {
        public const int CurrentVersion = 1;

        public int Ver = CurrentVersion;
        public string Name = "Penyalin Tanpa Nama";

        // --- three layers of canon progression (bab 27, 54) ---------------
        public int Rank;        // T level 0..7
        public long Xp;         // XP-T inside the current T level
        public int Body;        // F stage 0..10
        public long XpF;        // XP-F inside the current F stage
        public int Book = -1;   // selected skill book index, -1 = none
        public long XpS;        // XP-S inside the current stage of that book
        public int[] Stages = new int[25];   // per-book stage, 0..10
        public List<int> Owned = new List<int>();

        // --- condition ----------------------------------------------------
        public double Foundation = 10;   // 0..100, kestabilan nadi
        public double Injury;            // 0..100, 0 = sehat

        // --- economy (bab 50: 100 Wen = 1 Qian perak) --------------------
        public long Wen = 40;
        public int Herbs = 1;

        // --- world --------------------------------------------------------
        public double Days;        // canon days elapsed since 742-03-17
        public int Sect = -1;
        public int SectRank;       // 0..3
        public long Contribution;

        // --- expeditions (bab 29) -----------------------------------------
        public int Jobs;           // completed expeditions
        public int ActiveJob = -1;
        public double JobEndsDay;

        // --- seals (bab 16) ------------------------------------------------
        public int Seals;
        public int Insight;
        public List<int> ReadChapters = new List<int>();

        // --- legacy --------------------------------------------------------
        public int Rebirths;
        public long Karma;

        public int Activity;       // last chosen practice, so idling while closed still trains

        // internal clocks, saved so offline math is stable
        public double HerbClock;
        public double HuntClock;
        public long SavedUnix;     // wall clock of the last save, for offline credit

        // ---- derived ------------------------------------------------------
        public int BookStage { get { return Book >= 0 && Book < Stages.Length ? Stages[Book] : 0; } }
        public int KnownBooks { get { return Owned.Count; } }
        public long NextTCost { get { return Canon.Cost(Rank + 1); } }
        public long NextFCost { get { return Canon.Cost(Body + 1); } }
        public string RealmName { get { return Canon.RealmName(Rank); } }
        public string BodyName { get { return Canon.Bodies[Body].Name; } }

        public int Year
        {
            get
            {
                // bab 100: 360 days a year, twelve months of thirty days.
                return 742 + (int)Math.Floor(Days / 360.0);
            }
        }

        public int Month { get { return 1 + (int)Math.Floor((Days % 360.0) / 30.0); } }
        public int DayOfMonth { get { return 1 + (int)Math.Floor(Days % 30.0); } }

        public string DateLine
        {
            get { return string.Format("Hari ke-{0} - {1:00}/{2:00}/{3} TM", (int)Days + 1, Month, DayOfMonth, Year); }
        }

        public bool HasBook(int index) { return index >= 0 && Owned.Contains(index); }

        public bool HasRead(int chapter)
        {
            return ReadChapters != null && ReadChapters.Contains(chapter);
        }

        // ---- serialisation -------------------------------------------------
        public string ToJson()
        {
            var sb = new StringBuilder();
            sb.Append('{');
            int n = 0;
            Action<string, string> put = (k, v) =>
            {
                if (n++ > 0) sb.Append(',');
                sb.Append(Json.Esc(k)).Append(':').Append(v);
            };

            put("ver", Ver.ToString());
            put("name", Json.Esc(Name));
            put("rank", Rank.ToString());
            put("xp", Xp.ToString());
            put("body", Body.ToString());
            put("xpf", XpF.ToString());
            put("book", Book.ToString());
            put("xps", XpS.ToString());
            put("stages", IntArray(Stages));
            put("owned", IntArray(Owned));
            put("foundation", Json.NumStr(Foundation));
            put("injury", Json.NumStr(Injury));
            put("wen", Wen.ToString());
            put("herbs", Herbs.ToString());
            put("days", Json.NumStr(Days));
            put("sect", Sect.ToString());
            put("sectRank", SectRank.ToString());
            put("contribution", Contribution.ToString());
            put("jobs", Jobs.ToString());
            put("activeJob", ActiveJob.ToString());
            put("jobEnds", Json.NumStr(JobEndsDay));
            put("seals", Seals.ToString());
            put("insight", Insight.ToString());
            put("read", IntArray(ReadChapters));
            put("rebirths", Rebirths.ToString());
            put("karma", Karma.ToString());
            put("herbClock", Json.NumStr(HerbClock));
            put("huntClock", Json.NumStr(HuntClock));
            put("activity", Activity.ToString());
            put("savedUnix", SavedUnix.ToString());
            sb.Append('}');
            return sb.ToString();
        }

        static string IntArray(IList<int> values)
        {
            var sb = new StringBuilder("[");
            if (values != null)
            {
                for (int i = 0; i < values.Count; i++)
                {
                    if (i > 0) sb.Append(',');
                    sb.Append(values[i]);
                }
            }
            return sb.Append(']').ToString();
        }

        public static Progress FromJson(string text)
        {
            var p = new Progress();
            if (string.IsNullOrEmpty(text)) return p;
            Dictionary<string, object> d;
            try
            {
                d = Json.AsObject(Json.Parse(text));
            }
            catch (Exception)
            {
                return p;   // a truncated save must never break the game
            }
            if (d == null) return p;

            p.Ver = Json.Int(d, "ver", 1);
            p.Name = Json.Str(d, "name", p.Name);
            p.Rank = Clamp(Json.Int(d, "rank", 0), 0, Canon.MaxRealm);
            p.Xp = Json.Long(d, "xp", 0);
            p.Body = Clamp(Json.Int(d, "body", 0), 0, Canon.MaxBody);
            p.XpF = Json.Long(d, "xpf", 0);
            p.Book = Clamp(Json.Int(d, "book", -1), -1, Canon.Books.Length - 1);
            p.XpS = Json.Long(d, "xps", 0);
            ReadInts(Json.Get(d, "stages"), p.Stages);
            p.Owned = ReadList(Json.Get(d, "owned"));
            p.Foundation = Clamp(Json.Num(d, "foundation", 10), 0, 100);
            p.Injury = Clamp(Json.Num(d, "injury", 0), 0, 100);
            p.Wen = Math.Max(0, Json.Long(d, "wen", 40));
            p.Herbs = Math.Max(0, Json.Int(d, "herbs", 1));
            p.Days = Math.Max(0, Json.Num(d, "days", 0));
            p.Sect = Json.Int(d, "sect", -1);
            p.SectRank = Clamp(Json.Int(d, "sectRank", 0), 0, 3);
            p.Contribution = Json.Long(d, "contribution", 0);
            p.Jobs = Math.Max(0, Json.Int(d, "jobs", 0));
            p.ActiveJob = Clamp(Json.Int(d, "activeJob", -1), -1, Canon.Ruins.Length - 1);
            p.JobEndsDay = Json.Num(d, "jobEnds", 0);
            p.Seals = Clamp(Json.Int(d, "seals", 0), 0, 3);
            p.Insight = Math.Max(0, Json.Int(d, "insight", 0));
            p.ReadChapters = ReadList(Json.Get(d, "read"));
            p.Rebirths = Math.Max(0, Json.Int(d, "rebirths", 0));
            p.Karma = Json.Long(d, "karma", 0);
            p.HerbClock = Json.Num(d, "herbClock", 0);
            p.HuntClock = Json.Num(d, "huntClock", 0);
            p.Activity = Clamp(Json.Int(d, "activity", 0), 0, 5);
            p.SavedUnix = Json.Long(d, "savedUnix", 0);
            return p;
        }

        static void ReadInts(object node, int[] target)
        {
            var arr = Json.AsArray(node);
            if (arr == null) return;
            for (int i = 0; i < target.Length && i < arr.Count; i++)
            {
                object v = arr[i];
                target[i] = v is long ? (int)(long)v : 0;
            }
        }

        static List<int> ReadList(object node)
        {
            var list = new List<int>();
            var arr = Json.AsArray(node);
            if (arr == null) return list;
            foreach (object v in arr)
            {
                if (v is long) list.Add((int)(long)v);
            }
            return list;
        }

        public static int Clamp(int v, int lo, int hi)
        {
            if (v < lo) return lo;
            if (v > hi) return hi;
            return v;
        }

        public static double Clamp(double v, double lo, double hi)
        {
            if (v < lo) return lo;
            if (v > hi) return hi;
            return v;
        }
    }
}
