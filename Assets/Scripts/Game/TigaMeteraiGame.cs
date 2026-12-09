// Entry point: builds the whole interface in code (IMGUI) so the project has no
// prefab, scene or imported-asset dependencies. One canvas, nine pages, ink-wash skin.
using System;
using System.IO;
using UnityEngine;
#if UNITY_WEBGL && !UNITY_EDITOR
using System.Collections;
using UnityEngine.Networking;
#endif

namespace TigaMeterai.Game
{
    public partial class TigaMeteraiGame : MonoBehaviour
    {
        public const float VW = 1600f;
        public const float VH = 900f;

        Journey journey;
        Archive archive;
        Theme theme;
        string savePath;
        string archivePath;

        int page;
        bool paused;
        float autosaveClock;
        string flash = "";
        float flashClock;
        string loadError = "";
        int selectedChapter = 1;

        Vector2 scrollKitab, scrollRuin, scrollSect, scrollArsip;

        static readonly string[] NavLabels =
        {
            "Kultivasi", "Karakter", "Kitab", "Nadi", "Ekspedisi", "Peta", "Sekte", "Arsip", "Warisan"
        };

        // ---- lifecycle ------------------------------------------------------
        public void SetPage(int index) { page = Mathf.Clamp(index, 0, NavLabels.Length - 1); }
        public bool Paused { get { return paused; } set { paused = value; } }

        void Awake()
        {
            theme = new Theme();
            savePath = Path.Combine(Application.persistentDataPath, "tiga-meterai.save");
            archivePath = Path.Combine(Application.streamingAssetsPath, "arsip.json");

            Progress progress = null;
            try
            {
                string saved = SaveStore.Read(savePath);
                if (saved != null) progress = Progress.FromJson(saved);
            }
            catch (Exception e)
            {
                loadError = "Save tidak terbaca, mulai baru: " + e.Message;
            }
            journey = new Journey(progress ?? new Progress());
            if (progress != null) journey.Activity = (Activity)progress.Activity;
#if UNITY_WEBGL && !UNITY_EDITOR
            archive = new Archive();            // filled by Start(): StreamingAssets is a URL on WebGL
#else
            archive = LoadArchive();
#endif

            // credit the time the game was closed (capped at eight hours inside Journey)
            if (progress != null && progress.SavedUnix > 0)
            {
                long now = (long)(DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalSeconds;
                long away = now - progress.SavedUnix;
                if (away > 60 && journey.Activity != Activity.Diam)
                {
                    journey.Offline(away);          // Journey logs how much was credited
                    flash = journey.LastMessage;
                    flashClock = 8f;
                }
            }
            if (journey.State.Owned.Count == 0)
                journey.Say("Peti kitab kosong. Beli kitab pertama di halaman Kitab, lalu mulai meditasi.");
        }

#if UNITY_WEBGL && !UNITY_EDITOR
        // On WebGL, Application.streamingAssetsPath is an http(s) URL; System.IO cannot read it.
        IEnumerator Start()
        {
            using (var req = UnityWebRequest.Get(archivePath))
            {
                yield return req.SendWebRequest();
                if (req.result == UnityWebRequest.Result.Success)
                {
                    try { archive = Archive.FromJson(req.downloadHandler.text); }
                    catch (Exception e) { loadError = "Arsip tidak terbaca: " + e.Message; }
                }
                else
                {
                    loadError = "Arsip gagal dimuat (" + req.error + ") dari " + archivePath;
                }
            }
        }
#endif

        void Update()
        {
            float dt = Time.unscaledDeltaTime;
            if (flashClock > 0) flashClock -= dt;

            try
            {
                if (Input.GetKeyDown(KeyCode.Space)) paused = !paused;
                if (Input.GetKeyDown(KeyCode.F5)) { Save(); flash = "Progres disimpan."; flashClock = 4f; }
            }
            catch (System.Exception) { /* project may be using the new input backend only */ }

            if (paused) return;

            journey.Tick(dt);
            autosaveClock += dt;
            if (autosaveClock > 15f)
            {
                autosaveClock = 0;
                Save();
            }
        }

        void OnApplicationQuit() { Save(); }
        void OnApplicationPause(bool pause) { if (pause) Save(); }
        // Browsers never call OnApplicationQuit; a hidden tab does report lost focus.
        void OnApplicationFocus(bool focus) { if (!focus) Save(); }

        public void Save()
        {
            try
            {
                journey.State.SavedUnix = (long)(DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalSeconds;
                journey.State.Activity = (int)journey.Activity;
                SaveStore.Write(savePath, journey.State.ToJson());
            }
            catch (Exception e)
            {
                journey.Say("Gagal menyimpan: " + e.Message);
            }
        }

        Archive LoadArchive()
        {
            try
            {
                if (File.Exists(archivePath)) return Archive.FromJson(File.ReadAllText(archivePath));
            }
            catch (Exception e)
            {
                loadError = "Arsip tidak terbaca: " + e.Message;
            }
            return new Archive();
        }

        // ---- drawing ---------------------------------------------------------
        void OnGUI()
        {
            theme.Ensure();
            theme.Fill(new Rect(0, 0, Screen.width, Screen.height), Palette.InkDeep);

            float scale = Mathf.Min(Screen.width / VW, Screen.height / VH);
            float offX = (Screen.width - VW * scale) * 0.5f;
            float offY = (Screen.height - VH * scale) * 0.5f;

            var prev = GUI.matrix;
            GUI.matrix = Matrix4x4.TRS(new Vector3(offX, offY, 0), Quaternion.identity, new Vector3(scale, scale, 1f));

            DrawBackdrop();
            DrawHeader();
            DrawNav();
            DrawFooter();

            var content = new Rect(292, 100, VW - 316, 716);
            try
            {
                switch (page)
                {
                    case 0: DrawKultivasi(content); break;
                    case 1: DrawKarakter(content); break;
                    case 2: DrawKitab(content); break;
                    case 3: DrawNadi(content); break;
                    case 4: DrawEkspedisi(content); break;
                    case 5: DrawPeta(content); break;
                    case 6: DrawSekte(content); break;
                    case 7: DrawArsip(content); break;
                    case 8: DrawWarisan(content); break;
                }
            }
            catch (Exception e)
            {
                theme.Label(content, "Halaman gagal digambar: " + e.Message, theme.Body);
                Debug.LogException(e);
            }

            GUI.matrix = prev;
        }

        void DrawBackdrop()
        {
            GUI.DrawTexture(new Rect(0, 0, VW, VH), theme.Backdrop, ScaleMode.StretchToFill);
            GUI.DrawTexture(new Rect(0, VH - 300, VW, 300), theme.Ridge, ScaleMode.StretchToFill);
            theme.Fill(new Rect(0, 0, VW, 84), new Color(0.02f, 0.03f, 0.035f, 0.72f));
            theme.Fill(new Rect(0, 84, VW, 1), Palette.Edge);
        }

        void DrawHeader()
        {
            GUI.DrawTexture(new Rect(24, 20, 44, 44), theme.SealStamp, ScaleMode.ScaleToFit);
            theme.Label(new Rect(80, 16, 560, 40), "Jianghu Tiga Meterai", theme.H1);
            theme.Label(new Rect(82, 54, 700, 22),
                "Kronik penyalin - tahun " + journey.State.Year + " TM - " + journey.State.DateLine,
                theme.Small);

            // right side: the three currencies of attention
            var s = journey.State;
            float x = VW - 520;
            HeaderStat(new Rect(x, 20, 150, 46), "WEN", s.Wen.ToString("N0"), Palette.Gold);
            HeaderStat(new Rect(x + 160, 20, 150, 46), "RAMUAN", s.Herbs.ToString(), Palette.Jade);
            HeaderStat(new Rect(x + 320, 20, 190, 46), "NADI / RAGA",
                "T" + s.Rank + " - F" + s.Body, Palette.Paper);

            string state = paused ? "JEDA (spasi)" : "berjalan";
            theme.Label(new Rect(VW - 520, 64, 510, 18), state + " - tersimpan otomatis tiap 15 detik", theme.Small);
        }

        void HeaderStat(Rect r, string label, string value, Color accent)
        {
            theme.Label(new Rect(r.x, r.y, r.width, 16), label, theme.Small);
            var style = theme.H2;
            style.normal.textColor = accent;
            theme.Label(new Rect(r.x, r.y + 14, r.width, 30), value, style);
            style.normal.textColor = Palette.Paper;
        }

        void DrawNav()
        {
            var panel = new Rect(24, 100, 244, 716);
            theme.Panel(panel, false);

            var s = journey.State;
            theme.Label(new Rect(panel.x + 18, panel.y + 16, 210, 18), "TINGKAT NADI", theme.Small);
            theme.Label(new Rect(panel.x + 18, panel.y + 34, 210, 30), "T" + s.Rank + " " + s.RealmName, theme.H2);
            theme.Bar(new Rect(panel.x + 18, panel.y + 72, 208, 8),
                s.NextTCost <= 0 ? 1 : (double)s.Xp / s.NextTCost, Palette.Jade, new Color(0, 0, 0, 0.4f));
            theme.Label(new Rect(panel.x + 18, panel.y + 84, 210, 18),
                string.Format("{0:N0} / {1:N0} XP-T", s.Xp, s.NextTCost), theme.Small);

            theme.Label(new Rect(panel.x + 18, panel.y + 108, 210, 18), "FONDASI", theme.Small);
            theme.Bar(new Rect(panel.x + 18, panel.y + 126, 208, 8), s.Foundation / 100.0,
                s.Foundation >= Journey.FoundationForBreakthrough ? Palette.Gold : Palette.Cinnabar, new Color(0, 0, 0, 0.4f));

            theme.HLine(new Rect(panel.x + 14, panel.y + 152, 216, 1), Palette.Edge);

            for (int i = 0; i < NavLabels.Length; i++)
            {
                var r = new Rect(panel.x + 10, panel.y + 166 + i * 46, 224, 38);
                bool locked = IsLocked(i);
                string label = NavLabels[i] + (locked ? "   (terkunci)" : "");
                var style = page == i ? theme.NavOn : theme.Nav;
                if (locked) style.normal.textColor = new Color(Palette.PaperDim.r, Palette.PaperDim.g, Palette.PaperDim.b, 0.45f);
                if (theme.NavBtn(r, label, page == i) && !locked) { page = i; flashClock = 0; }
                if (locked) style.normal.textColor = Palette.PaperDim;
            }

            theme.Label(new Rect(panel.x + 16, panel.yMax - 34, 212, 20),
                journey.Completed ? "Tiga meterai lengkap" : "Meterai: " + s.Seals + "/3", theme.Small);
        }

        bool IsLocked(int index)
        {
            switch (index)
            {
                case 3: return journey.State.Rank < 2;   // Nadi
                case 4: return journey.State.Rank < 1;   // Ekspedisi
                case 5: return journey.State.Rank < 3;   // Peta
                case 8: return journey.State.Rank < 5;   // Warisan
                default: return false;
            }
        }

        void DrawFooter()
        {
            var r = new Rect(24, 828, VW - 48, 56);
            theme.Panel(r, false);
            string line = flashClock > 0 ? flash : (journey.Log.Count > 0 ? journey.Log[journey.Log.Count - 1] : "");
            if (loadError.Length > 0) line = loadError;
            theme.Label(new Rect(r.x + 16, r.y + 8, r.width - 220, 40), line, theme.Log);
            theme.Label(new Rect(r.xMax - 200, r.y + 8, 184, 20), "Spasi: jeda - F5: simpan", theme.Small);

            if (GUI.Button(new Rect(r.xMax - 200, r.y + 26, 184, 20), "Simpan sekarang", theme.Chip))
            {
                Save();
                flash = "Progres disimpan ke " + savePath;
                flashClock = 6f;
            }
        }

        // ---- small helpers used by the pages --------------------------------------
        void Toast(string message)
        {
            flash = message;
            flashClock = 6f;
        }

        static string N0(long v) { return v.ToString("N0"); }

        static string Pct(double v) { return v.ToString("0"); }
    }
}
