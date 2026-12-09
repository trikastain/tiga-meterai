// Look and feel: ink-wash background, rice-paper text, jade and cinnabar accents.
// Everything is generated at runtime, so the project needs no imported art.
using System;
using UnityEngine;

namespace TigaMeterai.Game
{
    public static class Palette
    {
        public static readonly Color Ink      = new Color(0.043f, 0.063f, 0.078f, 1f);   // #0B1014
        public static readonly Color InkDeep  = new Color(0.024f, 0.035f, 0.043f, 1f);
        public static readonly Color Panel    = new Color(0.078f, 0.110f, 0.125f, 0.94f);
        public static readonly Color PanelAlt = new Color(0.098f, 0.137f, 0.153f, 0.94f);
        public static readonly Color Edge     = new Color(0.196f, 0.263f, 0.286f, 1f);
        public static readonly Color Paper    = new Color(0.925f, 0.886f, 0.788f, 1f);   // #ECE2C9
        public static readonly Color PaperDim = new Color(0.647f, 0.667f, 0.639f, 1f);
        public static readonly Color Jade     = new Color(0.404f, 0.694f, 0.565f, 1f);   // #67B190
        public static readonly Color JadeDeep = new Color(0.192f, 0.361f, 0.310f, 1f);
        public static readonly Color Gold     = new Color(0.816f, 0.659f, 0.361f, 1f);   // #D0A85C
        public static readonly Color Cinnabar = new Color(0.702f, 0.271f, 0.204f, 1f);   // #B34534
        public static readonly Color Mist     = new Color(0.404f, 0.522f, 0.545f, 0.35f);
        public static readonly Color Shadow   = new Color(0f, 0f, 0f, 0.35f);
    }

    public class Theme
    {
        public Font Font;
        public GUIStyle H1, H2, H3, Body, Small, Numeral, Note, Nav, NavOn, BtnStyle, BtnOnStyle, BtnGhostStyle, Chip, Log;

        public Texture2D White;
        public Texture2D Backdrop;
        public Texture2D Ridge;
        public Texture2D Ring;
        public Texture2D SealStamp;

        bool built;

        public void Ensure()
        {
            if (built) return;
            built = true;

            Font = LoadFont();
            White = Solid(Color.white, 4, 4);
            Backdrop = MakeBackdrop(64, 256);
            Ridge = MakeRidge(512, 220);
            Ring = MakeRing(256);
            SealStamp = MakeSeal(96);

            H1 = Style(34, Palette.Paper, FontStyle.Bold, TextAnchor.UpperLeft);
            H2 = Style(22, Palette.Paper, FontStyle.Bold, TextAnchor.UpperLeft);
            H3 = Style(16, Palette.Gold, FontStyle.Bold, TextAnchor.UpperLeft);
            Body = Style(15, Palette.Paper, FontStyle.Normal, TextAnchor.UpperLeft);
            Body.wordWrap = true;
            Small = Style(12, Palette.PaperDim, FontStyle.Normal, TextAnchor.UpperLeft);
            Note = Style(13, Palette.PaperDim, FontStyle.Italic, TextAnchor.UpperLeft);
            Note.wordWrap = true;
            Numeral = Style(40, Palette.Gold, FontStyle.Bold, TextAnchor.MiddleCenter);
            Log = Style(13, Palette.PaperDim, FontStyle.Normal, TextAnchor.MiddleLeft);
            Log.clipping = TextClipping.Clip;

            Nav = ButtonStyle(15, Palette.PaperDim, Palette.Panel, TextAnchor.MiddleLeft, 18);
            NavOn = ButtonStyle(15, Palette.Ink, Palette.Jade, TextAnchor.MiddleLeft, 18);
            BtnStyle = ButtonStyle(14, Palette.Paper, Palette.PanelAlt, TextAnchor.MiddleCenter, 10);
            BtnStyle.onNormal.background = Tint(Palette.Edge, 0.9f);
            BtnOnStyle = ButtonStyle(14, Palette.Ink, Palette.Gold, TextAnchor.MiddleCenter, 10);
            BtnGhostStyle = ButtonStyle(13, Palette.Jade, new Color(0, 0, 0, 0), TextAnchor.MiddleLeft, 4);
            Chip = ButtonStyle(12, Palette.PaperDim, new Color(0, 0, 0, 0), TextAnchor.MiddleCenter, 6);
            Chip.normal.textColor = Palette.PaperDim;
            Chip.hover.textColor = Palette.Paper;
        }

        // ---- text ------------------------------------------------------------
        static GUIStyle Style(int size, Color color, FontStyle weight, TextAnchor anchor)
        {
            var s = new GUIStyle();
            s.fontSize = size;
            s.fontStyle = weight;
            s.alignment = anchor;
            s.normal.textColor = color;
            s.richText = false;
            s.padding = new RectOffset(0, 0, 0, 0);
            s.margin = new RectOffset(0, 0, 0, 0);
            return s;
        }

        static GUIStyle ButtonStyle(int size, Color text, Color fill, TextAnchor anchor, int pad)
        {
            var s = Style(size, text, FontStyle.Normal, anchor);
            s.padding = new RectOffset(pad, pad, 4, 4);
            s.normal.background = Solid(fill, 4, 4);
            s.hover.background = Solid(Lighten(fill, 0.06f), 4, 4);
            s.active.background = Solid(Lighten(fill, 0.12f), 4, 4);
            s.hover.textColor = Lighten(text, 0.15f);
            s.active.textColor = text;
            s.border = new RectOffset(1, 1, 1, 1);
            return s;
        }

        Font LoadFont()
        {
            string[] candidates = { "Noto Serif", "Source Han Serif SC", "Songti SC", "DejaVu Serif", "Liberation Serif", "Georgia", "Times New Roman" };
            foreach (string name in candidates)
            {
                try
                {
                    var f = Font.CreateDynamicFontFromOSFont(name, 18);
                    if (f != null) return f;
                }
                catch (Exception) { /* font not installed, try the next */ }
            }
            try { return Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); }
            catch (Exception) { }
            try { return Resources.GetBuiltinResource<Font>("Arial.ttf"); }
            catch (Exception) { }
            return null;
        }

        // ---- generated textures -------------------------------------------------
        public static Texture2D Solid(Color c, int w, int h)
        {
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false);
            t.wrapMode = TextureWrapMode.Clamp;
            var px = new Color[w * h];
            for (int i = 0; i < px.Length; i++) px[i] = c;
            t.SetPixels(px);
            t.Apply();
            return t;
        }

        public static Color Lighten(Color c, float amount)
        {
            return new Color(Mathf.Clamp01(c.r + amount), Mathf.Clamp01(c.g + amount), Mathf.Clamp01(c.b + amount), c.a);
        }

        public static Texture2D Tint(Color c, float alpha)
        {
            return Solid(new Color(c.r, c.g, c.b, alpha), 4, 4);
        }

        // vertical ink gradient with a faint dawn glow near the horizon
        static Texture2D MakeBackdrop(int w, int h)
        {
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false);
            t.wrapMode = TextureWrapMode.Clamp;
            var px = new Color[w * h];
            for (int y = 0; y < h; y++)
            {
                float v = y / (float)(h - 1);          // 0 bottom, 1 top
                Color top = new Color(0.043f, 0.078f, 0.098f);
                Color mid = new Color(0.055f, 0.094f, 0.106f);
                Color bot = new Color(0.098f, 0.086f, 0.071f);
                Color c = v > 0.55f ? Color.Lerp(mid, top, (v - 0.55f) / 0.45f) : Color.Lerp(bot, mid, v / 0.55f);
                float glow = Mathf.Exp(-Mathf.Pow((v - 0.30f) * 6.5f, 2f)) * 0.10f;
                c = new Color(c.r + glow, c.g + glow * 0.82f, c.b + glow * 0.55f, 1f);
                for (int x = 0; x < w; x++)
                {
                    float dither = ((x * 7 + y * 13) % 5) * 0.0016f;
                    px[y * w + x] = new Color(c.r + dither, c.g + dither, c.b + dither, 1f);
                }
            }
            t.SetPixels(px);
            t.Apply();
            return t;
        }

        // four layered ridges, drawn once, fading into mist at the bottom
        static Texture2D MakeRidge(int w, int h)
        {
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false);
            t.wrapMode = TextureWrapMode.Clamp;
            var px = new Color[w * h];
            Color clear = new Color(0, 0, 0, 0);
            for (int i = 0; i < px.Length; i++) px[i] = clear;

            float[] baseY = { 0.30f, 0.42f, 0.55f, 0.68f };
            float[] amp = { 0.10f, 0.13f, 0.16f, 0.20f };
            float[] freq = { 2.1f, 3.4f, 5.2f, 7.9f };
            Color[] tone =
            {
                new Color(0.043f, 0.078f, 0.086f, 0.92f),
                new Color(0.055f, 0.098f, 0.106f, 0.80f),
                new Color(0.071f, 0.122f, 0.129f, 0.66f),
                new Color(0.090f, 0.149f, 0.153f, 0.50f)
            };

            for (int layer = 0; layer < 4; layer++)
            {
                for (int x = 0; x < w; x++)
                {
                    float u = x / (float)(w - 1);
                    float y0 = baseY[layer]
                             + Mathf.Sin(u * freq[layer] * Mathf.PI + layer * 1.7f) * amp[layer]
                             + Mathf.Sin(u * freq[layer] * 2.7f + layer) * amp[layer] * 0.35f;
                    int height = Mathf.RoundToInt(y0 * h);
                    for (int y = 0; y < height; y++)
                    {
                        int idx = y * w + x;
                        Color c = tone[layer];
                        float fade = y < 18 ? y / 18f : 1f;   // soften the bottom edge into mist
                        c.a *= fade;
                        px[idx] = c;
                    }
                }
            }
            t.SetPixels(px);
            t.Apply();
            return t;
        }

        static Texture2D MakeRing(int size)
        {
            var t = new Texture2D(size, size, TextureFormat.RGBA32, false);
            t.wrapMode = TextureWrapMode.Clamp;
            var px = new Color[size * size];
            float c = (size - 1) / 2f;
            float outer = size * 0.48f;
            float inner = size * 0.40f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float d = Mathf.Sqrt((x - c) * (x - c) + (y - c) * (y - c));
                    float a = 0f;
                    if (d <= outer && d >= inner)
                    {
                        float edge = Mathf.Min((d - inner) / 3f, (outer - d) / 3f);
                        a = Mathf.Clamp01(edge) * 0.55f;
                    }
                    px[y * size + x] = new Color(0.816f, 0.659f, 0.361f, a);
                }
            }
            t.SetPixels(px);
            t.Apply();
            return t;
        }

        // a small cinnabar seal square, used as the game's mark in the header
        static Texture2D MakeSeal(int size)
        {
            var t = new Texture2D(size, size, TextureFormat.RGBA32, false);
            t.wrapMode = TextureWrapMode.Clamp;
            var px = new Color[size * size];
            Color ink = new Color(0.702f, 0.271f, 0.204f, 1f);
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    bool border = x < 4 || y < 4 || x > size - 5 || y > size - 5;
                    int cx = x - size / 2, cy = y - size / 2;
                    // three stacked strokes: the three seals
                    bool stroke = Mathf.Abs(cx) < size * 0.22f && (Mathf.Abs(cy) < 5 || Mathf.Abs(cy - size * 0.22f) < 5 || Mathf.Abs(cy + size * 0.22f) < 5);
                    px[y * size + x] = (border || stroke) ? ink : new Color(0, 0, 0, 0);
                }
            }
            t.SetPixels(px);
            t.Apply();
            return t;
        }

        // ---- primitives ------------------------------------------------------------
        public void Fill(Rect r, Color c)
        {
            var prev = GUI.color;
            GUI.color = c;
            GUI.DrawTexture(r, White);
            GUI.color = prev;
        }

        public void Frame(Rect r, Color edge, float thickness)
        {
            Fill(new Rect(r.x, r.y, r.width, thickness), edge);
            Fill(new Rect(r.x, r.yMax - thickness, r.width, thickness), edge);
            Fill(new Rect(r.x, r.y, thickness, r.height), edge);
            Fill(new Rect(r.xMax - thickness, r.y, thickness, r.height), edge);
        }

        public void Panel(Rect r, bool raised)
        {
            Fill(new Rect(r.x + 2, r.y + 3, r.width, r.height), Palette.Shadow);
            Fill(r, raised ? Palette.PanelAlt : Palette.Panel);
            Frame(r, Palette.Edge, 1f);
        }

        public void Label(Rect r, string text, GUIStyle style)
        {
            if (Font != null) style.font = Font;
            GUI.Label(r, text, style);
        }

        public bool Btn(Rect r, string label, bool highlight, bool enabled)
        {
            var style = highlight ? BtnOnStyle : BtnStyle;
            if (Font != null) style.font = Font;
            bool prev = GUI.enabled;
            GUI.enabled = enabled;
            bool clicked = GUI.Button(r, label, style);
            GUI.enabled = prev;
            return clicked;
        }

        public bool NavBtn(Rect r, string label, bool active)
        {
            var style = active ? NavOn : Nav;
            if (Font != null) style.font = Font;
            return GUI.Button(r, "   " + label, style);
        }

        public void Bar(Rect r, double pct, Color fill, Color track)
        {
            pct = pct < 0 ? 0 : (pct > 1 ? 1 : pct);
            Fill(r, track);
            Fill(new Rect(r.x, r.y, (float)(r.width * pct), r.height), fill);
            Frame(r, Palette.Edge, 1f);
        }

        public void HLine(Rect r, Color c)
        {
            Fill(new Rect(r.x, r.y, r.width, 1f), c);
        }

        /// <summary>Draw a horizontal arc of dots to suggest a circulating breath.</summary>
        public void Breath(Rect circle, double pct, Color c)
        {
            int dots = 60;
            float cx = circle.center.x, cy = circle.center.y;
            float radius = circle.width * 0.46f;
            int lit = Mathf.RoundToInt((float)pct * dots);
            for (int i = 0; i < dots; i++)
            {
                float ang = (i / (float)dots) * Mathf.PI * 2f - Mathf.PI / 2f;
                float x = cx + Mathf.Cos(ang) * radius;
                float y = cy + Mathf.Sin(ang) * radius;
                var col = i < lit ? c : new Color(c.r, c.g, c.b, 0.12f);
                Fill(new Rect(x - 2f, y - 2f, 4f, 4f), col);
            }
        }
    }
}
