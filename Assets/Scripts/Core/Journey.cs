// The game rules. No UnityEngine references in this file on purpose:
// the same code runs in the Unity build and in the plain-C# test harness.
using System;
using System.Collections.Generic;

namespace TigaMeterai
{
    public enum Activity
    {
        Diam = 0,
        Meditasi = 1,
        Tempa = 2,
        Kitab = 3,
        Berburu = 4,
        Istirahat = 5
    }

    public class Journey
    {
        public const double DaysPerSecond = 1.0;   // one canon day per real second
        public const double OfflineCapSeconds = 8 * 3600;
        public const double FoundationForBreakthrough = 60;

        public Progress State;
        public Activity Activity = Activity.Diam;
        public readonly List<string> Log = new List<string>();
        public string LastMessage = "";
        double carryT, carryF, carryS, carryWen;

        static long Earn(double amount, ref double carry)
        {
            double total = amount + carry;
            long whole = (long)total;
            carry = total - whole;
            return whole;
        }

        // UI reads these to draw the "per hari" preview.
        public double RateT { get { return 55.0 * MultT(); } }
        public double RateF { get { return 25.0 * MultF(); } }
        public double RateS { get { return 40.0 * MultS() + 6.0 * MultT(); } }
        public double RateWen { get { return 9.0 * MultWen(); } }

        public bool Completed { get { return State.Seals >= 3; } }

        /// <summary>Canon cost table, exposed here so callers need one entry point.</summary>
        public static long Cost(int n) { return Canon.Cost(n); }

        public Journey(Progress state)
        {
            State = state ?? new Progress();
            if (State.Stages == null) State.Stages = new int[25];
            Say("Kamu membuka mata di bilik penyalin, tiga hari perjalanan dari Jiuyuejing.");
        }

        // ---- multipliers ---------------------------------------------------
        // Canon gives the XP sources (bab 54.5.1) and the gates that hold XP back.
        public double MultT()
        {
            double m = 1 + 0.10 * State.SectRank + 0.06 * State.BookStage + 0.25 * State.Rebirths;
            m *= 0.80 + 0.004 * State.Foundation;
            if (State.Herbs > 0) m *= 1.12;
            if (State.Book < 0 && State.Sect < 0) m *= 0.50;      // G1 Akses
            if (State.Injury >= 60) m *= 0.25;
            else if (State.Injury > 0) m *= 1.0 - State.Injury / 300.0;
            return m;
        }

        public double MultF()
        {
            double m = 1 + 0.05 * State.SectRank + 0.02 * State.Body;
            if (State.Wen < 20) m *= 0.45;                         // makan tidak cukup
            if (State.Injury >= 60) m *= 0.20;
            return m;
        }

        public double MultS()
        {
            double m = 1 + 0.10 * State.SectRank;
            if (State.Book < 0) return 0.25;
            if (State.Injury >= 80) m *= 0.30;
            return m;
        }

        public double MultWen()
        {
            return (1 + 0.05 * State.Rank) * (1 + 0.10 * State.SectRank);
        }

        // ---- the clock ------------------------------------------------------
        public void Tick(double seconds)
        {
            if (seconds <= 0) return;
            Simulate(seconds * DaysPerSecond);
        }

        /// <summary>Credit up to eight hours of real time. Returns credited seconds.</summary>
        public double Offline(double seconds)
        {
            if (seconds <= 0) return 0;
            double credited = Math.Min(seconds, OfflineCapSeconds);
            Simulate(credited * DaysPerSecond);
            if (credited >= 60)
                Say(string.Format("Delapan jam terakhir: {0:N0} hari latihan tercatat.", credited * DaysPerSecond));
            return credited;
        }

        void Simulate(double days)
        {
            if (days <= 0) return;

            switch (Activity)
            {
                case Activity.Meditasi:
                    State.Xp += Earn(55.0 * MultT() * days, ref carryT);
                    State.Foundation += 0.60 * days;
                    State.Injury -= 0.15 * days;
                    break;

                case Activity.Tempa:
                    State.XpF += Earn(25.0 * MultF() * days, ref carryF);
                    State.Foundation += 2.50 * days;
                    State.Injury += 0.35 * days;
                    break;

                case Activity.Kitab:
                    if (State.Book >= 0)
                    {
                        State.XpS += Earn(40.0 * MultS() * days, ref carryS);
                        State.Xp += Earn(6.0 * MultT() * days, ref carryT);
                    }
                    State.Foundation += 0.20 * days;
                    State.Injury -= 0.10 * days;
                    break;

                case Activity.Berburu:
                    State.Wen += Earn(9.0 * MultWen() * days, ref carryWen);
                    State.XpF += Earn(12.0 * MultF() * days, ref carryF);
                    if (State.Book >= 0) State.XpS += Earn(15.0 * MultS() * days, ref carryS);
                    State.Injury += 1.20 * days;
                    State.HuntClock += days;
                    while (State.HuntClock >= 25)
                    {
                        State.HuntClock -= 25;
                        State.Herbs++;
                        Say("Sekar ramuan liar: +1 ikat tumbuhan berqi.");
                    }
                    break;

                case Activity.Istirahat:
                    State.Foundation += 6.0 * days;
                    State.Injury -= 3.0 * days;
                    break;
            }

            State.Days += days;

            // ramuan penunjang habis perlahan; kanon menolak pil yang memberi XP
            if (State.Herbs > 0 && (Activity == Activity.Meditasi || Activity == Activity.Kitab))
            {
                State.HerbClock += days;
                while (State.HerbClock >= 150 && State.Herbs > 0)
                {
                    State.HerbClock -= 150;
                    State.Herbs--;
                }
            }

            State.Foundation = Progress.Clamp(State.Foundation, 0, 100);
            State.Injury = Progress.Clamp(State.Injury, 0, 100);

            if (State.ActiveJob >= 0 && State.Days >= State.JobEndsDay)
                ResolveJob();
        }

        // ---- breakthroughs ---------------------------------------------------
        public bool CanAdvance(out string reason)
        {
            reason = null;
            if (State.Rank >= Canon.MaxRealm) { reason = "Sudah di Mahaguru Ambang, puncak kanon."; return false; }
            int next = State.Rank + 1;
            if (State.Xp < Canon.Cost(next))
            {
                reason = string.Format("XP-T {0:N0} / {1:N0}.", State.Xp, Canon.Cost(next));
                return false;
            }
            if (State.Foundation < FoundationForBreakthrough)
            {
                reason = string.Format("Fondasi nadi {0:0} / {1:0} - duduk, tempa, atau minum teh.", State.Foundation, FoundationForBreakthrough);
                return false;
            }
            if (State.Body < next - 1)
            {
                reason = string.Format("Gerbang G6: raga F{0} diperlukan untuk T{1}.", next - 1, next);
                return false;
            }
            if (State.Book < 0 && State.Sect < 0)
            {
                reason = "Gerbang G1 Akses: butuh kitab atau guru.";
                return false;
            }
            if (next >= 4 && State.SectRank < 1 && State.Insight < 1)
            {
                reason = "Gerbang G2 Demonstrasi: diuji di bawah pengawasan (sekta atau wawasan).";
                return false;
            }
            if (next >= 6 && State.Insight < 2)
            {
                reason = "Gerbang G3 Pengakuan: butuh dua wawasan yang dapat diperiksa.";
                return false;
            }
            return true;
        }

        public bool Advance()
        {
            string reason;
            if (!CanAdvance(out reason))
            {
                Say(reason);
                return false;
            }

            int next = State.Rank + 1;
            State.Xp -= Canon.Cost(next);
            State.Rank = next;
            State.Foundation = Math.Max(0, State.Foundation - 40);
            Say(string.Format("Terobosan nadi: T{0} {1}. {2}", next, Canon.Realms[next].Name, Canon.Realms[next].Body));
            if (next == 3) Say("Peta Tianlu terbuka: kafilah dan ekspedisi jauh kini masuk akal.");
            if (next == 5) Say("Meterai Padang dapat disaksikan (halaman Warisan).");
            return true;
        }

        public bool CanRaiseBody(out string reason)
        {
            reason = null;
            if (State.Body >= Canon.MaxBody) { reason = "Raga sudah di batas manusia menurut kanon."; return false; }
            int next = State.Body + 1;
            if (State.XpF < Canon.Cost(next))
            {
                reason = string.Format("XP-F {0:N0} / {1:N0}.", State.XpF, Canon.Cost(next));
                return false;
            }
            if (State.Foundation < 40) { reason = "Fondasi nadi di bawah 40; tubuh menolak tempaan."; return false; }
            if (next >= 4 && State.Wen < 120) { reason = "Gerbang F4: makan berprotein butuh 120 wen."; return false; }
            if (next >= 6 && State.Rank < 5) { reason = "Gerbang F6: butuh qi penyembuh T5+ atau tabib keluarga."; return false; }
            return true;
        }

        public bool RaiseBody()
        {
            string reason;
            if (!CanRaiseBody(out reason)) { Say(reason); return false; }
            int next = State.Body + 1;
            long cost = Canon.Cost(next);
            State.XpF -= cost;
            if (next >= 4) State.Wen -= 120;
            State.Body = next;
            State.Foundation = Math.Max(0, State.Foundation - 30);
            State.Injury = Math.Max(0, State.Injury - 10);
            Say(string.Format("Raga naik ke F{0} {1} - beban angkut {2} kati.", next, Canon.Bodies[next].Name, Canon.Bodies[next].Kati));
            return true;
        }

        public bool RaiseStage()
        {
            if (State.Book < 0) { Say("Belum ada kitab yang dilatih."); return false; }
            int stage = State.BookStage;
            if (stage >= Canon.MaxStage) { Say("Kitab ini sudah di tahap 10."); return false; }
            long cost = Canon.Cost(stage + 1);
            if (State.XpS < cost) { Say(string.Format("XP-S {0:N0} / {1:N0} untuk tahap {2}.", State.XpS, cost, stage + 1)); return false; }
            State.XpS -= cost;
            State.Stages[State.Book] = stage + 1;
            Say(string.Format("{0} - tahap {1}: {2}", Canon.Books[State.Book].Name, stage + 1, Canon.StageName(State.Book, stage + 1)));
            return true;
        }

        // ---- economy ---------------------------------------------------------
        public static long BookPrice(int index)
        {
            return 200 + 150L * index;
        }

        public bool Learn(int index)
        {
            if (index < 0 || index >= Canon.Books.Length) return false;
            if (State.Owned.Contains(index))
            {
                Say("Kitab itu sudah ada di peti; salinan tambahan tidak menambah apa pun.");
                return false;
            }
            long price = BookPrice(index);
            if (State.Wen < price)
            {
                Say(string.Format("Harga {0} wen; belum cukup.", price));
                return false;
            }
            State.Wen -= price;
            State.Owned.Add(index);
            State.Book = index;
            State.XpS = 0;
            Say(string.Format("Kitab {0} ({1}) dibeli seharga {2} wen.", Canon.Books[index].Name, Canon.Books[index].Code, price));
            return true;
        }

        public bool SelectBook(int index)
        {
            if (!State.Owned.Contains(index)) return false;
            State.Book = index;
            Say("Kitab dilatih: " + Canon.Books[index].Name);
            return true;
        }

        /// <summary>Minum teh: memulihkan fondasi dan luka, bukan memberi XP.</summary>
        public bool Recover()
        {
            if (State.Herbs <= 0) { Say("Tidak ada ramuan tersisa."); return false; }
            State.Herbs--;
            State.Foundation = Progress.Clamp(State.Foundation + 20, 0, 100);
            State.Injury = Progress.Clamp(State.Injury - 30, 0, 100);
            Say("Teh Tujuh Hening: fondasi +20, luka -30. (Kanon: ramuan tidak memberi XP.)");
            return true;
        }

        public bool JoinSect(int index)
        {
            if (index < 0 || index >= Canon.Sects.Length) return false;
            if (State.Sect == index) { Say("Sudah menjadi murid luar di sana."); return false; }
            if (State.Sect >= 0) { Say("Keluar dari sekte lama belum diizinkan pada prototipe ini."); return false; }
            if (State.Wen < 500) { Say("Iuran masuk 500 wen belum cukup."); return false; }
            State.Wen -= 500;
            State.Sect = index;
            State.SectRank = 0;
            State.Contribution = 0;
            Say("Diterima sebagai murid luar " + Canon.Sects[index].Name + ". Guru membuka Gerbang G3 nanti.");
            return true;
        }

        public long ContributionNeeded { get { return 500L * (State.SectRank + 1); } }

        public bool Contribute()
        {
            if (State.Sect < 0) { Say("Belum ada sekte."); return false; }
            if (State.SectRank >= 3) { Say("Sudah murid inti."); return false; }
            long need = ContributionNeeded;
            if (State.Wen < need) { Say(string.Format("Butuh {0} wen untuk naik tingkat sekte.", need)); return false; }
            State.Wen -= need;
            State.Contribution += need;
            State.SectRank++;
            Say("Tingkat sekte naik: " + SectRankName(State.SectRank));
            return true;
        }

        public static string SectRankName(int rank)
        {
            switch (rank)
            {
                case 0: return "Murid luar";
                case 1: return "Murid dalam";
                case 2: return "Murid inti";
                default: return "Pengurus";
            }
        }

        // ---- expeditions -------------------------------------------------------
        public bool TakeJob(int index)
        {
            if (index < 0 || index >= Canon.Ruins.Length) return false;
            if (State.ActiveJob >= 0)
            {
                Say("Hanya satu ekspedisi sekaligus - regu tidak bisa dibelah.");
                return false;
            }
            var ruin = Canon.Ruins[index];
            if (State.Rank < ruin.MinRealm)
            {
                Say(string.Format("{0} menuntut T{1}.", ruin.Name, ruin.MinRealm));
                return false;
            }
            State.ActiveJob = index;
            State.JobEndsDay = State.Days + ruin.Days;
            Say(string.Format("Regu berangkat ke {0} ({1}); kembali dalam {2} hari.", ruin.Name, ruin.Region, ruin.Days));
            return true;
        }

        public int JobDaysLeft
        {
            get
            {
                if (State.ActiveJob < 0) return 0;
                return Math.Max(0, (int)Math.Ceiling(State.JobEndsDay - State.Days));
            }
        }

        void ResolveJob()
        {
            int index = State.ActiveJob;
            State.ActiveJob = -1;
            if (index < 0 || index >= Canon.Ruins.Length) return;

            var ruin = Canon.Ruins[index];
            int power = State.Rank * 3 + State.Body * 2 + State.BookStage + (State.Sect >= 0 ? 2 : 0);
            if (State.Injury > 50) power -= 3;
            int diff = ruin.Difficulty * 3;

            State.Jobs++;
            if (power >= diff)
            {
                State.Wen += ruin.Wen;
                State.Herbs += ruin.Herbs;
                State.XpF += ruin.XpF;
                if (State.Book >= 0) State.XpS += 30;
                Say(string.Format("{0} selesai. +{1} wen, +{2} ikat ramuan. Temuan: {3}.", ruin.Name, ruin.Wen, ruin.Herbs, ruin.Find));
            }
            else
            {
                State.Wen += ruin.Wen / 3;
                State.XpF += ruin.XpF / 2;
                State.Injury = Progress.Clamp(State.Injury + 45, 0, 100);
                Say(string.Format("{0} gagal; regu pulang terluka. +{1} wen saja.", ruin.Name, ruin.Wen / 3));
            }
        }

        // ---- the three seals (bab 16) ---------------------------------------------
        public int NextSeal { get { return Math.Min(3, State.Seals); } }

        public bool CanClaimSeal(out string reason)
        {
            reason = null;
            int seal = State.Seals;
            if (seal >= 3) { reason = "Ketiga meterai sudah disaksikan."; return false; }
            if (seal == 0)
            {
                if (State.Rank < 3) { reason = "Meterai Padang: butuh T3."; return false; }
                if (State.Jobs < 3) { reason = string.Format("Ekspedisi {0}/3.", State.Jobs); return false; }
                if (State.Wen < 300) { reason = "Butuh 300 wen untuk salinan bersaksi."; return false; }
            }
            else if (seal == 1)
            {
                if (State.Rank < 5) { reason = "Meterai Hilir: butuh T5."; return false; }
                if (State.Jobs < 6) { reason = string.Format("Ekspedisi {0}/6.", State.Jobs); return false; }
                if (State.BookStage < 3) { reason = "Satu kitab harus di tahap 3."; return false; }
            }
            else
            {
                if (State.Rank < 7) { reason = "Meterai Hulu: butuh T7."; return false; }
                if (State.Jobs < 9) { reason = string.Format("Ekspedisi {0}/9.", State.Jobs); return false; }
                if (State.Insight < 2) { reason = string.Format("Wawasan {0}/2 - baca arsip sampai penuh.", State.Insight); return false; }
            }
            return true;
        }

        public bool ClaimSeal()
        {
            string reason;
            if (!CanClaimSeal(out reason)) { Say(reason); return false; }
            if (State.Seals == 0) State.Wen -= 300;
            string name = Canon.SealNames[State.Seals];
            string home = Canon.SealHomes[State.Seals];
            State.Seals++;
            Say(string.Format("{0} disaksikan di {1}. Meterai {2} dari 3.", name, home, State.Seals));
            if (State.Seals >= 3)
                Say("Tiga meterai lengkap: air, jalur nadi bumi, dan hak berlindung. Prototipe selesai.");
            return true;
        }

        // ---- the archive ------------------------------------------------------------
        public int MaxReadableChapter { get { return 20 + 15 * State.Rank; } }

        public bool ReadChapter(int chapterId, Archive archive)
        {
            if (archive == null || chapterId < 1 || chapterId > archive.Count) return false;
            if (State.HasRead(chapterId)) return false;
            if (chapterId > MaxReadableChapter)
            {
                Say(string.Format("Bab {0} masih terkunci; butuh T{1}.", chapterId, Math.Max(1, (chapterId - 20 + 14) / 15)));
                return false;
            }
            State.ReadChapters.Add(chapterId);
            State.Xp += 5;
            State.Foundation += 0.5;
            if (State.ReadChapters.Count % 10 == 0)
            {
                State.Insight++;
                Say("Wawasan +1: catatan itu dapat diperiksa orang lain. (Gerbang G3/G4)");
            }
            return true;
        }

        // ---- reincarnation ------------------------------------------------------------
        public bool Reincarnate()
        {
            if (State.Rank < 5) { Say("Warisan hanya terbuka mulai T5."); return false; }
            State.Rebirths++;
            State.Karma += State.Xp + Canon.Realms[State.Rank].Total;
            State.Rank = 0;
            State.Xp = 0;
            State.Body = 0;
            State.XpF = 0;
            State.XpS = 0;
            State.Foundation = 10;
            State.Injury = 0;
            State.Stages = new int[25];
            State.Book = State.Owned.Count > 0 ? State.Owned[0] : -1;
            State.Wen /= 2;
            Say(string.Format("Warisan ke-{0}: kitab dan arsip bertahan, angka nadi kembali. XP tetap +{1}%.", State.Rebirths, State.Rebirths * 25));
            return true;
        }

        // ---- log --------------------------------------------------------------------
        public void Say(string message)
        {
            if (string.IsNullOrEmpty(message)) return;
            LastMessage = message;
            Log.Add(message);
            if (Log.Count > 60) Log.RemoveAt(0);
        }
    }
}
