// The nine screens. Each one reads Journey and calls its rules; no state lives here.
using System;
using UnityEngine;

namespace TigaMeterai.Game
{
    public partial class TigaMeteraiGame
    {
        // =====================================================================
        // 1. Kultivasi
        // =====================================================================
        void DrawKultivasi(Rect r)
        {
            var s = journey.State;
            PageTitle(r, "Kultivasi", "Duduk, tarik qi, dan biarkan nadi menghitung sendiri. Satu detik nyata = satu hari kanon.");

            var left = new Rect(r.x, r.y + 64, 520, 400);
            theme.Panel(left, true);
            var circle = new Rect(left.x + 60, left.y + 30, 240, 240);
            GUI.DrawTexture(circle, theme.Ring, ScaleMode.ScaleToFit);
            double pct = s.NextTCost <= 0 ? 1 : (double)s.Xp / s.NextTCost;
            theme.Breath(circle, pct, Palette.Gold);
            theme.Label(new Rect(circle.x, circle.y + 84, circle.width, 30), "T" + s.Rank, theme.Numeral);
            var nameStyle = theme.H3;
            nameStyle.alignment = TextAnchor.MiddleCenter;
            theme.Label(new Rect(circle.x - 40, circle.y + 120, circle.width + 80, 24), s.RealmName, nameStyle);
            nameStyle.alignment = TextAnchor.UpperLeft;

            theme.Label(new Rect(left.x + 24, left.y + 286, 200, 18), "XP NADI", theme.Small);
            theme.Label(new Rect(left.x + 24, left.y + 302, 240, 30),
                string.Format("{0:N0} / {1:N0}", s.Xp, s.NextTCost), theme.H2);
            theme.Label(new Rect(left.x + 24, left.y + 336, 470, 18),
                string.Format("Simpul terbuka {0:N0} - dantian {1:N0} dan-qi", Canon.Realms[s.Rank].Nodes, Canon.Realms[s.Rank].Dantian), theme.Small);

            var btn = new Rect(left.xMax - 196, left.y + 292, 172, 40);
            string pending;
            bool can = journey.CanAdvance(out pending);
            if (theme.Btn(btn, "Terobosan", can, true))
            {
                journey.Advance();
                Toast(journey.LastMessage);
            }
            string reason;
            if (!journey.CanAdvance(out reason))
                theme.Label(new Rect(left.x + 24, left.y + 356, 470, 40), reason, theme.Note);

            // activities
            var right = new Rect(left.xMax + 20, r.y + 64, r.width - 540, 400);
            theme.Panel(right, true);
            theme.Label(new Rect(right.x + 22, right.y + 18, 300, 26), "Latihan", theme.H2);
            theme.Label(new Rect(right.x + 22, right.y + 46, right.width - 44, 18),
                "Kanon memberi 20-60 XP per hari latihan bermutu; gerbang menahan XP, bukan menghapusnya.", theme.Small);

            Activity[] acts = { Activity.Meditasi, Activity.Tempa, Activity.Kitab, Activity.Berburu, Activity.Istirahat };
            string[] names = { "Meditasi nadi", "Tempa raga", "Baca kitab", "Berburu", "Istirahat" };
            string[] detail =
            {
                string.Format("+{0:0} XP-T/hari, fondasi naik", journey.RateT),
                string.Format("+{0:0} XP-F/hari, fondasi naik, luka naik", journey.RateF),
                string.Format("+{0:0} XP-S/hari, sedikit XP-T", journey.RateS),
                string.Format("+{0:0} wen/hari, ramuan tiap 25 hari, luka naik", journey.RateWen),
                "fondasi +6/hari, luka -3/hari"
            };

            for (int i = 0; i < acts.Length; i++)
            {
                var row = new Rect(right.x + 22, right.y + 78 + i * 58, right.width - 44, 50);
                bool active = journey.Activity == acts[i];
                theme.Fill(row, active ? new Color(0.161f, 0.278f, 0.243f, 0.85f) : new Color(0, 0, 0, 0.22f));
                theme.Frame(row, active ? Palette.Jade : Palette.Edge, 1f);
                theme.Label(new Rect(row.x + 14, row.y + 7, 220, 22), names[i], theme.Body);
                theme.Label(new Rect(row.x + 14, row.y + 27, row.width - 28, 18), detail[i], theme.Small);
                if (GUI.Button(new Rect(row.xMax - 96, row.y + 12, 84, 26), active ? "aktif" : "mulai", theme.Chip))
                {
                    journey.Activity = active ? Activity.Diam : acts[i];
                }
            }

            // gates checklist
            var gates = new Rect(r.x, r.y + 480, r.width, 222);
            theme.Panel(gates, false);
            theme.Label(new Rect(gates.x + 22, gates.y + 16, 400, 24), "Enam gerbang kenaikan (bab 54.5.2)", theme.H2);
            int next = Math.Min(Canon.MaxRealm, s.Rank + 1);
            string[] lines =
            {
                "G1 Akses - " + (s.Book >= 0 || s.Sect >= 0 ? "terpenuhi" : "butuh kitab atau guru"),
                "G2 Demonstrasi - " + (next < 4 || s.SectRank >= 1 || s.Insight >= 1 ? "terpenuhi" : "butuh sekte atau wawasan"),
                "G3 Pengakuan - " + (next < 6 || s.Insight >= 2 ? "terpenuhi" : "butuh 2 wawasan"),
                "G4 Wawasan - " + (s.Insight >= 1 ? s.Insight + " wawasan" : "baca arsip sampai 10 bab"),
                "G5 Bukti - " + (s.Seals >= 3 ? "tiga meterai" : "belum"),
                string.Format("G6 Tubuh & Nadi - raga F{0} untuk T{1}: {2}", next - 1, next, s.Body >= next - 1 ? "terpenuhi" : "belum")
            };
            for (int i = 0; i < lines.Length; i++)
            {
                int col = i % 2;
                int row = i / 2;
                theme.Label(new Rect(gates.x + 24 + col * 620, gates.y + 52 + row * 52, 600, 20),
                    lines[i], lines[i].Contains("terpenuhi") ? theme.Body : theme.Note);
            }
        }

        // =====================================================================
        // 2. Karakter
        // =====================================================================
        void DrawKarakter(Rect r)
        {
            var s = journey.State;
            PageTitle(r, "Karakter", "Tiga lapis yang tidak boleh disatukan: keterampilan (S), tubuh (F), nadi (T).");

            float w = (r.width - 32) / 3f;
            LayerCard(new Rect(r.x, r.y + 64, w, 300), "NADI", "T" + s.Rank, s.RealmName,
                s.Xp, s.NextTCost, string.Format("Simpul {0:N0} - dantian {1:N0}", Canon.Realms[s.Rank].Nodes, Canon.Realms[s.Rank].Dantian),
                "Naikkan nadi", delegate { journey.Advance(); });

            LayerCard(new Rect(r.x + w + 16, r.y + 64, w, 300), "TUBUH", "F" + s.Body, s.BodyName,
                s.XpF, s.NextFCost, string.Format("Beban angkut {0} kati - {1}", Canon.Bodies[s.Body].Kati, Canon.Bodies[s.Body].Gate),
                "Naikkan raga", delegate { journey.RaiseBody(); });

            string bookName = s.Book >= 0 ? Canon.Books[s.Book].Name : "belum ada kitab";
            LayerCard(new Rect(r.x + (w + 16) * 2, r.y + 64, w, 300), "KETERAMPILAN", "S" + s.BookStage, bookName,
                s.XpS, Canon.Cost(s.BookStage + 1),
                s.Book >= 0 ? "Tahap berikut: " + Canon.StageName(s.Book, s.BookStage + 1) : "Beli kitab di halaman Kitab",
                "Naikkan tahap", delegate { journey.RaiseStage(); });

            // condition
            var cond = new Rect(r.x, r.y + 384, r.width * 0.52f, 318);
            theme.Panel(cond, true);
            theme.Label(new Rect(cond.x + 22, cond.y + 18, 300, 24), "Keadaan", theme.H2);

            theme.Label(new Rect(cond.x + 22, cond.y + 56, 220, 18), "FONDASI NADI", theme.Small);
            theme.Bar(new Rect(cond.x + 22, cond.y + 76, cond.width - 44, 10), s.Foundation / 100.0,
                s.Foundation >= Journey.FoundationForBreakthrough ? Palette.Jade : Palette.Cinnabar, new Color(0, 0, 0, 0.4f));
            theme.Label(new Rect(cond.x + 22, cond.y + 92, cond.width - 44, 18),
                string.Format("{0:0} / 100 - terobosan menuntut 60, lalu memakai 40", s.Foundation), theme.Small);

            theme.Label(new Rect(cond.x + 22, cond.y + 122, 220, 18), "LUKA", theme.Small);
            theme.Bar(new Rect(cond.x + 22, cond.y + 142, cond.width - 44, 10), s.Injury / 100.0, Palette.Cinnabar, new Color(0, 0, 0, 0.4f));
            theme.Label(new Rect(cond.x + 22, cond.y + 158, cond.width - 44, 18),
                s.Injury >= 60 ? "Luka berat: latihan hampir berhenti (bab 54.5.3)" : string.Format("{0:0} / 100", s.Injury), theme.Small);

            if (theme.Btn(new Rect(cond.x + 22, cond.y + 196, 180, 38), "Minum teh (1 ramuan)", false, s.Herbs > 0))
            {
                journey.Recover();
                Toast(journey.LastMessage);
            }
            if (theme.Btn(new Rect(cond.x + 214, cond.y + 196, 160, 38), "Istirahat", journey.Activity == Activity.Istirahat, true))
                journey.Activity = Activity.Istirahat;

            theme.Label(new Rect(cond.x + 22, cond.y + 246, cond.width - 44, 60),
                "Kanon menolak XP dari penderitaan: menahan sakit atau berlatih paksa tidak memberi kemajuan.", theme.Note);

            // multipliers
            var mult = new Rect(cond.xMax + 16, r.y + 384, r.width - cond.width - 16, 318);
            theme.Panel(mult, false);
            theme.Label(new Rect(mult.x + 20, mult.y + 18, 300, 24), "Pengali latihan", theme.H2);
            string[] rows =
            {
                string.Format("Fondasi {0:0} - x{1:0.00}", s.Foundation, 0.80 + 0.004 * s.Foundation),
                string.Format("Sekte tingkat {0} - x{1:0.00}", s.SectRank, 1 + 0.10 * s.SectRank),
                string.Format("Kitab tahap {0} - x{1:0.00}", s.BookStage, 1 + 0.06 * s.BookStage),
                string.Format("Ramuan tersedia {0} - x{1:0.00}", s.Herbs, s.Herbs > 0 ? 1.12 : 1.0),
                string.Format("Warisan {0} - x{1:0.00}", s.Rebirths, 1 + 0.25 * s.Rebirths),
                s.Book < 0 && s.Sect < 0 ? "G1 Akses belum: x0.50" : "G1 Akses terpenuhi"
            };
            for (int i = 0; i < rows.Length; i++)
                theme.Label(new Rect(mult.x + 20, mult.y + 56 + i * 30, mult.width - 40, 22), rows[i], theme.Body);
            theme.Label(new Rect(mult.x + 20, mult.y + 250, mult.width - 40, 40),
                "Laju nadi saat ini: " + journey.RateT.ToString("0") + " XP-T per hari kanon.", theme.Small);
        }

        void LayerCard(Rect r, string tag, string level, string name, long xp, long cost, string note, string action, Action onClick)
        {
            theme.Panel(r, true);
            theme.Label(new Rect(r.x + 20, r.y + 16, 200, 18), tag, theme.Small);
            var style = theme.H1;
            theme.Label(new Rect(r.x + 20, r.y + 34, 120, 44), level, style);
            theme.Label(new Rect(r.x + 20, r.y + 86, r.width - 40, 50), name, theme.H2);
            theme.Bar(new Rect(r.x + 20, r.y + 140, r.width - 40, 8), cost <= 0 ? 1 : (double)xp / cost, Palette.Jade, new Color(0, 0, 0, 0.4f));
            theme.Label(new Rect(r.x + 20, r.y + 152, r.width - 40, 18),
                string.Format("{0:N0} / {1:N0} XP", xp, cost), theme.Small);
            theme.Label(new Rect(r.x + 20, r.y + 178, r.width - 40, 64), note, theme.Note);
            if (theme.Btn(new Rect(r.x + 20, r.yMax - 56, r.width - 40, 38), action, false, true))
            {
                onClick();
                Toast(journey.LastMessage);
            }
        }

        // =====================================================================
        // 3. Kitab
        // =====================================================================
        void DrawKitab(Rect r)
        {
            var s = journey.State;
            PageTitle(r, "Kitab", "Dua puluh lima buku kanon. Satu dilatih pada satu waktu; XP-S tidak berpindah kitab.");

            var list = new Rect(r.x, r.y + 64, r.width * 0.56f, 638);
            theme.Panel(list, true);
            var view = new Rect(list.x + 12, list.y + 52, list.width - 24, list.height - 64);
            float rowH = 62f;
            var content = new Rect(0, 0, view.width - 18, Canon.Books.Length * rowH + 6);
            scrollKitab = GUI.BeginScrollView(view, scrollKitab, content);
            for (int i = 0; i < Canon.Books.Length; i++)
            {
                var b = Canon.Books[i];
                bool owned = s.Owned.Contains(i);
                var row = new Rect(0, i * rowH, content.width, rowH - 6);
                theme.Fill(row, i == s.Book ? new Color(0.161f, 0.278f, 0.243f, 0.75f) : new Color(0, 0, 0, 0.18f));
                theme.Label(new Rect(row.x + 10, row.y + 6, 60, 18), b.Code, theme.Small);
                theme.Label(new Rect(row.x + 62, row.y + 4, row.width - 200, 22), b.Name, theme.Body);
                theme.Label(new Rect(row.x + 62, row.y + 26, row.width - 200, 20), b.School, theme.Small);
                if (owned)
                {
                    theme.Label(new Rect(row.xMax - 118, row.y + 16, 108, 20),
                        "tahap " + s.Stages[i] + "/10", theme.Small);
                    if (theme.Btn(new Rect(row.xMax - 62, row.y + 12, 54, 26), i == s.Book ? "dilatih" : "pilih", i == s.Book, true))
                    {
                        journey.SelectBook(i);
                        Toast(journey.LastMessage);
                    }
                }
                else
                {
                    long price = Journey.BookPrice(i);
                    if (theme.Btn(new Rect(row.xMax - 118, row.y + 12, 110, 30), "beli " + price + " w", false, s.Wen >= price))
                    {
                        journey.Learn(i);
                        Toast(journey.LastMessage);
                    }
                }
            }
            GUI.EndScrollView();

            var detail = new Rect(list.xMax + 16, r.y + 64, r.width - list.width - 16, 638);
            theme.Panel(detail, false);
            int sel = s.Book >= 0 ? s.Book : 0;
            var book = Canon.Books[sel];
            theme.Label(new Rect(detail.x + 22, detail.y + 18, detail.width - 44, 18), book.Code + " - " + book.School, theme.Small);
            theme.Label(new Rect(detail.x + 22, detail.y + 38, detail.width - 44, 32), book.Name, theme.H2);
            theme.Label(new Rect(detail.x + 22, detail.y + 76, detail.width - 44, 48), book.Note, theme.Note);

            int stage = s.Stages[sel];
            for (int i = 0; i < 10; i++)
            {
                var row = new Rect(detail.x + 22, detail.y + 138 + i * 42, detail.width - 44, 34);
                bool done = i < stage;
                theme.Fill(row, done ? new Color(0.161f, 0.278f, 0.243f, 0.55f) : new Color(0, 0, 0, 0.2f));
                theme.Label(new Rect(row.x + 10, row.y + 8, 30, 20), (i + 1).ToString(), theme.Small);
                theme.Label(new Rect(row.x + 40, row.y + 8, row.width - 120, 20),
                    Canon.StageName(sel, i + 1), done ? theme.Body : theme.Small);
                theme.Label(new Rect(row.xMax - 84, row.y + 8, 74, 20),
                    Canon.Cost(i + 1).ToString("N0"), theme.Small);
            }
            if (sel == s.Book)
            {
                if (theme.Btn(new Rect(detail.x + 22, detail.yMax - 54, detail.width - 44, 38), "Latih tahap " + (stage + 1), false, stage < 10))
                {
                    journey.RaiseStage();
                    Toast(journey.LastMessage);
                }
            }
        }

        // =====================================================================
        // 4. Nadi
        // =====================================================================
        void DrawNadi(Rect r)
        {
            var s = journey.State;
            PageTitle(r, "Nadi dan Meridian", "Simpul yang terbuka adalah keadaan tubuh, bukan mata uang XP (bab 54.4.3).");

            var card = new Rect(r.x, r.y + 64, r.width * 0.62f, 638);
            theme.Panel(card, true);
            int total = Canon.Realms[Canon.MaxRealm].Nodes;
            int open = Canon.Realms[s.Rank].Nodes;
            int cols = 48;
            int rows = Mathf.CeilToInt(total / (float)cols);
            float cell = Mathf.Min((card.width - 60) / cols, (card.height - 150) / rows);
            float startX = card.x + 30;
            float startY = card.y + 76;
            for (int i = 0; i < total; i++)
            {
                int cx = i % cols, cy = i / cols;
                var dot = new Rect(startX + cx * cell, startY + cy * cell, cell - 1.5f, cell - 1.5f);
                if (i < open) theme.Fill(dot, Palette.Jade);
                else theme.Fill(dot, new Color(0.196f, 0.263f, 0.286f, 0.55f));
            }
            theme.Label(new Rect(card.x + 24, card.yMax - 52, card.width - 48, 20),
                string.Format("{0:N0} dari {1:N0} simpul terbuka", open, total), theme.Body);
            theme.Label(new Rect(card.x + 24, card.yMax - 30, card.width - 48, 20),
                "Simpul menyempit bila berhenti setahun, tetapi tidak hilang (bab 54.4.3).", theme.Small);

            var info = new Rect(card.xMax + 16, r.y + 64, r.width - card.width - 16, 638);
            theme.Panel(info, false);
            theme.Label(new Rect(info.x + 22, info.y + 20, 300, 24), "Tingkat nadi", theme.H2);
            for (int i = 1; i <= Canon.MaxRealm; i++)
            {
                var realm = Canon.Realms[i];
                var row = new Rect(info.x + 22, info.y + 56 + (i - 1) * 44, info.width - 44, 38);
                bool reached = s.Rank >= i;
                theme.Fill(row, reached ? new Color(0.161f, 0.278f, 0.243f, 0.45f) : new Color(0, 0, 0, 0.2f));
                theme.Label(new Rect(row.x + 8, row.y + 4, 34, 18), "T" + i, theme.Small);
                theme.Label(new Rect(row.x + 44, row.y + 2, row.width - 150, 20), realm.Name, theme.Body);
                theme.Label(new Rect(row.x + 8, row.y + 20, row.width - 150, 18),
                    string.Format("{0:N0} simpul - {1:N0} dan-qi", realm.Nodes, realm.Dantian), theme.Small);
                theme.Label(new Rect(row.xMax - 96, row.y + 10, 88, 20), realm.Cost.ToString("N0"), theme.Small);
            }
            theme.Label(new Rect(info.x + 22, info.yMax - 74, info.width - 44, 60),
                "Total 591.300 XP-T sampai T7. Ranah batin bukan dimensi: T6 hanya irama pertarungan sepuluh langkah.", theme.Note);
        }

        // =====================================================================
        // 5. Ekspedisi
        // =====================================================================
        void DrawEkspedisi(Rect r)
        {
            var s = journey.State;
            PageTitle(r, "Ekspedisi", "Reruntuhan kanon (bab 29). Satu regu, satu perjalanan: tidak ada ekspedisi ganda.");

            if (s.ActiveJob >= 0)
            {
                var active = new Rect(r.x, r.y + 64, r.width, 92);
                theme.Panel(active, true);
                var ruin = Canon.Ruins[s.ActiveJob];
                theme.Label(new Rect(active.x + 22, active.y + 16, 400, 24), ruin.Name + " - " + ruin.Region, theme.H2);
                theme.Label(new Rect(active.x + 22, active.y + 46, 700, 20),
                    string.Format("{0} hari lagi. Regu tidak dapat dipanggil pulang.", journey.JobDaysLeft), theme.Body);
                double total = ruin.Days;
                double done = total - Math.Max(0, s.JobEndsDay - s.Days);
                theme.Bar(new Rect(active.xMax - 420, active.y + 40, 396, 12), done / total, Palette.Gold, new Color(0, 0, 0, 0.4f));
            }
            else
            {
                var hint = new Rect(r.x, r.y + 64, r.width, 56);
                theme.Panel(hint, false);
                theme.Label(new Rect(hint.x + 20, hint.y + 16, r.width - 40, 24),
                    "Tidak ada regu di jalan. Pilih satu reruntuhan di bawah.", theme.Body);
            }

            var list = new Rect(r.x, r.y + 172, r.width, 530);
            theme.Panel(list, true);
            var view = new Rect(list.x + 12, list.y + 46, list.width - 24, list.height - 58);
            var content = new Rect(0, 0, view.width - 18, Canon.Ruins.Length * 62f + 4);
            scrollRuin = GUI.BeginScrollView(view, scrollRuin, content);
            for (int i = 0; i < Canon.Ruins.Length; i++)
            {
                var ruin = Canon.Ruins[i];
                bool allowed = s.Rank >= ruin.MinRealm && s.ActiveJob < 0;
                var row = new Rect(0, i * 62f, content.width, 56);
                theme.Fill(row, new Color(0, 0, 0, 0.2f));
                theme.Label(new Rect(row.x + 12, row.y + 6, 46, 18), ruin.Id, theme.Small);
                theme.Label(new Rect(row.x + 60, row.y + 4, 420, 22), ruin.Name, theme.Body);
                theme.Label(new Rect(row.x + 60, row.y + 26, 560, 20),
                    string.Format("{0} - T{1}+ - {2} hari - temuan: {3}", ruin.Region, ruin.MinRealm, ruin.Days, ruin.Find), theme.Small);
                theme.Label(new Rect(row.xMax - 250, row.y + 6, 120, 18), "hadiah", theme.Small);
                theme.Label(new Rect(row.xMax - 250, row.y + 24, 150, 20),
                    string.Format("{0:N0} wen, {1} ramuan", ruin.Wen, ruin.Herbs), theme.Small);
                if (theme.Btn(new Rect(row.xMax - 96, row.y + 12, 86, 32), "kirim", false, allowed))
                {
                    journey.TakeJob(i);
                    Toast(journey.LastMessage);
                }
            }
            GUI.EndScrollView();
        }

        // =====================================================================
        // 6. Peta
        // =====================================================================
        void DrawPeta(Rect r)
        {
            PageTitle(r, "Peta Tianlu", "Lima belas kerajaan, satu mata uang bersama sejak 1 TM (bab 27.4, 50).");

            var s = journey.State;
            float w = (r.width - 32) / 3f;
            float h = 138f;
            for (int i = 0; i < Canon.Kingdoms.Length; i++)
            {
                var k = Canon.Kingdoms[i];
                int col = i % 3, row = i / 3;
                var card = new Rect(r.x + col * (w + 16), r.y + 64 + row * (h + 12), w, h);
                bool near = i < 5;
                theme.Panel(card, near);
                theme.Label(new Rect(card.x + 16, card.y + 12, w - 32, 24), k.Name, theme.H2);
                theme.Label(new Rect(card.x + 16, card.y + 40, w - 32, 18), k.Book, theme.H3);
                theme.Label(new Rect(card.x + 16, card.y + 62, w - 32, 40), k.Craft, theme.Small);
                theme.Label(new Rect(card.x + 16, card.yMax - 26, w - 32, 18),
                    "kecenderungan qi: " + k.Qi, theme.Small);
            }
            theme.Label(new Rect(r.x, r.yMax - 26, r.width, 20),
                string.Format("Kepala regu: T{0}, raga F{1}. Jangkauan ekspedisi mengikuti halaman Ekspedisi, bukan peta ini.", s.Rank, s.Body), theme.Note);
        }

        // =====================================================================
        // 7. Sekte
        // =====================================================================
        void DrawSekte(Rect r)
        {
            var s = journey.State;
            PageTitle(r, "Sekte", "Dua puluh empat perguruan kanon (bab 17.2). Iuran masuk 500 wen.");

            if (s.Sect >= 0)
            {
                var mine = new Rect(r.x, r.y + 64, r.width, 96);
                theme.Panel(mine, true);
                var sect = Canon.Sects[s.Sect];
                theme.Label(new Rect(mine.x + 22, mine.y + 14, 500, 26), sect.Name, theme.H2);
                theme.Label(new Rect(mine.x + 22, mine.y + 44, 700, 20),
                    Journey.SectRankName(s.SectRank) + " - " + sect.Alignment + " - " + sect.Seat, theme.Body);
                theme.Label(new Rect(mine.x + 22, mine.y + 66, 700, 20), "Ajaran: " + sect.Teaching, theme.Small);
                if (s.SectRank < 3)
                {
                    if (theme.Btn(new Rect(mine.xMax - 250, mine.y + 30, 220, 36), "Naik tingkat (" + journey.ContributionNeeded + " wen)", false, s.Wen >= journey.ContributionNeeded))
                    {
                        journey.Contribute();
                        Toast(journey.LastMessage);
                    }
                }
                else theme.Label(new Rect(mine.xMax - 250, mine.y + 38, 220, 20), "Pangkat tertinggi prototipe", theme.Small);
            }

            var list = new Rect(r.x, r.y + (s.Sect >= 0 ? 176 : 64), r.width, s.Sect >= 0 ? 526 : 638);
            theme.Panel(list, true);
            var view = new Rect(list.x + 12, list.y + 46, list.width - 24, list.height - 58);
            var content = new Rect(0, 0, view.width - 18, Canon.Sects.Length * 58f + 4);
            scrollSect = GUI.BeginScrollView(view, scrollSect, content);
            for (int i = 0; i < Canon.Sects.Length; i++)
            {
                var sect = Canon.Sects[i];
                var row = new Rect(0, i * 58f, content.width, 52);
                theme.Fill(row, new Color(0, 0, 0, 0.2f));
                Color tone = sect.Alignment == "putih" ? Palette.Jade : (sect.Alignment == "abu-abu" ? Palette.Gold : Palette.Cinnabar);
                theme.Fill(new Rect(row.x, row.y, 3, row.height), tone);
                theme.Label(new Rect(row.x + 14, row.y + 4, 52, 18), sect.Code, theme.Small);
                theme.Label(new Rect(row.x + 70, row.y + 2, 380, 22), sect.Name, theme.Body);
                theme.Label(new Rect(row.x + 70, row.y + 24, 620, 20), sect.Seat, theme.Small);
                theme.Label(new Rect(row.xMax - 330, row.y + 14, 220, 20), sect.Teaching, theme.Small);
                if (s.Sect < 0 && theme.Btn(new Rect(row.xMax - 96, row.y + 10, 86, 30), "masuk", false, s.Wen >= 500))
                {
                    journey.JoinSect(i);
                    Toast(journey.LastMessage);
                }
            }
            GUI.EndScrollView();
        }

        // =====================================================================
        // 8. Arsip
        // =====================================================================
        void DrawArsip(Rect r)
        {
            var s = journey.State;
            PageTitle(r, "Arsip Tiga Meterai",
                string.Format("Seratus bab kanon. Terbaca {0}/100 - wawasan {1} - bab terbuka sampai {2}.",
                    s.ReadChapters.Count, s.Insight, Math.Min(100, journey.MaxReadableChapter)));

            var list = new Rect(r.x, r.y + 64, 420, 638);
            theme.Panel(list, true);
            var view = new Rect(list.x + 12, list.y + 46, list.width - 24, list.height - 58);
            var content = new Rect(0, 0, view.width - 18, Math.Max(1, archive.Count) * 32f + 4);
            scrollArsip = GUI.BeginScrollView(view, scrollArsip, content);
            for (int i = 1; i <= archive.Count; i++)
            {
                var row = new Rect(0, (i - 1) * 32f, content.width, 30);
                bool readable = i <= journey.MaxReadableChapter;
                bool read = s.HasRead(i);
                theme.Fill(row, i == selectedChapter ? new Color(0.161f, 0.278f, 0.243f, 0.7f) : new Color(0, 0, 0, 0.15f));
                theme.Label(new Rect(row.x + 8, row.y + 5, 30, 20), i.ToString(), theme.Small);
                var style = readable ? theme.Body : theme.Small;
                if (read) style.normal.textColor = Palette.Jade;
                theme.Label(new Rect(row.x + 42, row.y + 5, row.width - 50, 20), archive[i].Title, style);
                style.normal.textColor = Palette.Paper;
                if (GUI.Button(row, "", theme.Chip) && readable) selectedChapter = i;
            }
            GUI.EndScrollView();

            var pane = new Rect(list.xMax + 16, r.y + 64, r.width - list.width - 16, 638);
            theme.Panel(pane, false);
            var chapter = archive[selectedChapter];
            if (chapter == null)
            {
                theme.Label(new Rect(pane.x + 24, pane.y + 24, pane.width - 48, 40),
                    "arsip.json belum ada. Jalankan tools/export_arsip.sh sekali untuk membangunnya dari markdown kanon.", theme.Body);
                return;
            }
            theme.Label(new Rect(pane.x + 24, pane.y + 20, pane.width - 48, 18), "BAB " + chapter.Id, theme.Small);
            theme.Label(new Rect(pane.x + 24, pane.y + 40, pane.width - 48, 62), chapter.Title, theme.H2);

            float y = pane.y + 108;
            if (chapter.Sections.Count > 0)
            {
                theme.Label(new Rect(pane.x + 24, y, 300, 18), "SUBBAGIAN", theme.Small);
                y += 22;
                int shown = Math.Min(6, chapter.Sections.Count);
                for (int i = 0; i < shown; i++)
                {
                    theme.Label(new Rect(pane.x + 24, y, pane.width - 48, 18), "- " + chapter.Sections[i], theme.Small);
                    y += 20;
                }
                y += 8;
            }
            theme.Label(new Rect(pane.x + 24, y, pane.width - 48, 220), chapter.Excerpt, theme.Body);

            if (theme.Btn(new Rect(pane.x + 24, pane.yMax - 56, 220, 38), s.HasRead(chapter.Id) ? "sudah dibaca" : "Baca bab ini", false, !s.HasRead(chapter.Id)))
            {
                journey.ReadChapter(chapter.Id, archive);
                Toast(journey.LastMessage);
            }
            theme.Label(new Rect(pane.x + 260, pane.yMax - 52, pane.width - 284, 40),
                "Membaca memberi 5 XP-T dan 0,5 fondasi; tiap sepuluh bab memberi satu wawasan.", theme.Small);
        }

        // =====================================================================
        // 9. Warisan
        // =====================================================================
        void DrawWarisan(Rect r)
        {
            var s = journey.State;
            PageTitle(r, "Warisan dan Tiga Meterai", "Tiga cap yang mengesahkan air, jalur nadi bumi, dan hak berlindung (bab 16).");

            float w = (r.width - 32) / 3f;
            for (int i = 0; i < 3; i++)
            {
                var card = new Rect(r.x + i * (w + 16), r.y + 64, w, 250);
                bool done = s.Seals > i;
                theme.Panel(card, done);
                theme.Label(new Rect(card.x + 20, card.y + 16, w - 40, 18), "METERAI " + (i + 1), theme.Small);
                theme.Label(new Rect(card.x + 20, card.y + 36, w - 40, 30), Canon.SealNames[i], theme.H2);
                theme.Label(new Rect(card.x + 20, card.y + 70, w - 40, 40), Canon.SealHomes[i], theme.Small);
                theme.Label(new Rect(card.x + 20, card.y + 116, w - 40, 70), Canon.SealGates[i], theme.Note);
                if (done)
                    theme.Label(new Rect(card.x + 20, card.yMax - 40, w - 40, 24), "disaksikan", theme.H3);
                else if (i == s.Seals && theme.Btn(new Rect(card.x + 20, card.yMax - 48, w - 40, 36), "Saksikan", false, true))
                {
                    journey.ClaimSeal();
                    Toast(journey.LastMessage);
                }
            }

            var legacy = new Rect(r.x, r.y + 336, r.width * 0.5f, 366);
            theme.Panel(legacy, true);
            theme.Label(new Rect(legacy.x + 24, legacy.y + 20, 400, 26), "Warisan", theme.H2);
            theme.Label(new Rect(legacy.x + 24, legacy.y + 56, legacy.width - 48, 60),
                "Pada T5 kamu dapat menurunkan seluruh angka nadi ke generasi berikutnya: kitab dan arsip bertahan, XP-T dan XP-F kembali nol, dan setiap warisan menambah 25% laju latihan.", theme.Body);
            theme.Label(new Rect(legacy.x + 24, legacy.y + 132, legacy.width - 48, 24),
                string.Format("Warisan: {0} - bonus +{1}% - karma {2:N0}", s.Rebirths, s.Rebirths * 25, s.Karma), theme.H3);
            if (theme.Btn(new Rect(legacy.x + 24, legacy.y + 180, 260, 40), "Turunkan warisan", false, s.Rank >= 5))
            {
                journey.Reincarnate();
                Toast(journey.LastMessage);
            }
            theme.Label(new Rect(legacy.x + 24, legacy.y + 236, legacy.width - 48, 100),
                "Kanon tidak memberi XP dari warisan, korban, atau penderitaan: yang diwariskan hanyalah cara bekerja.", theme.Note);

            var status = new Rect(legacy.xMax + 16, r.y + 336, r.width - legacy.width - 16, 366);
            theme.Panel(status, false);
            theme.Label(new Rect(status.x + 24, status.y + 20, 400, 26), "Status kronik", theme.H2);
            string[] rows =
            {
                "Tingkat nadi: T" + s.Rank + " " + s.RealmName,
                "Raga: F" + s.Body + " " + s.BodyName,
                s.Book >= 0 ? "Kitab: " + Canon.Books[s.Book].Name + " tahap " + s.BookStage : "Kitab: belum ada",
                "Ekspedisi selesai: " + s.Jobs,
                "Meterai: " + s.Seals + "/3",
                "Hari kanon: " + ((int)s.Days).ToString("N0"),
                "Wen: " + s.Wen.ToString("N0") + " - ramuan: " + s.Herbs
            };
            for (int i = 0; i < rows.Length; i++)
                theme.Label(new Rect(status.x + 24, status.y + 60 + i * 28, status.width - 48, 22), rows[i], theme.Body);

            if (journey.Completed)
                theme.Label(new Rect(status.x + 24, status.yMax - 64, status.width - 48, 46),
                    "Tiga meterai lengkap. Kronik prototipe selesai - lanjutkan dengan warisan berikutnya.", theme.H3);
        }

        // ---- page chrome ---------------------------------------------------------
        void PageTitle(Rect r, string title, string subtitle)
        {
            theme.Label(new Rect(r.x, r.y, 700, 36), title, theme.H1);
            theme.Label(new Rect(r.x, r.y + 36, r.width, 22), subtitle, theme.Small);
        }
    }
}
