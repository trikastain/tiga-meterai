// Turns the canon markdown into browsable chapters.
// We ship titles, subsection lists and short excerpts (fair-use sized) instead of
// the whole 200k-word manuscript; the text itself stays in the source repository.
using System;
using System.Collections.Generic;
using System.Text;

namespace TigaMeterai
{
    public class Chapter
    {
        public int Id;
        public string Title = "";
        public string Excerpt = "";
        public List<string> Sections = new List<string>();

        public override string ToString()
        {
            return Id + ". " + Title;
        }
    }

    public class Archive
    {
        public readonly List<Chapter> Chapters = new List<Chapter>();

        public int Count { get { return Chapters.Count; } }

        public Chapter this[int oneBasedId]
        {
            get
            {
                if (oneBasedId < 1 || oneBasedId > Chapters.Count) return null;
                return Chapters[oneBasedId - 1];
            }
        }

        // ---- parsing the source manuscript -------------------------------------
        public static Archive Parse(string markdown)
        {
            var archive = new Archive();
            if (string.IsNullOrEmpty(markdown)) return archive;

            string[] lines = markdown.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');
            Chapter current = null;
            var body = new StringBuilder();

            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i];
                if (line.StartsWith("## "))
                {
                    string title = line.Substring(3).Trim();
                    int dot = title.IndexOf(". ");
                    int id = 0;
                    if (dot > 0 && int.TryParse(title.Substring(0, dot), out id) && id > 0)
                    {
                        if (current != null) Finish(current, body);
                        current = new Chapter();
                        current.Id = id;
                        current.Title = Clean(title.Substring(dot + 2).Trim());
                        archive.Chapters.Add(current);
                        body.Length = 0;
                    }
                    continue;
                }
                if (current == null) continue;

                if (line.StartsWith("### "))
                {
                    string sub = Clean(line.Substring(4).Trim());
                    if (sub.Length > 0 && current.Sections.Count < 24) current.Sections.Add(sub);
                    continue;
                }
                body.AppendLine(line);
            }
            if (current != null) Finish(current, body);
            return archive;
        }

        static void Finish(Chapter chapter, StringBuilder body)
        {
            chapter.Excerpt = MakeExcerpt(body.ToString(), 420);
        }

        static string MakeExcerpt(string raw, int maxChars)
        {
            var paragraphs = new List<string>();
            foreach (string line in raw.Split('\n'))
            {
                string t = line.Trim();
                if (t.Length == 0) continue;
                if (t.StartsWith("---")) continue;
                if (t.StartsWith("|")) continue;              // tables: keep prose instead
                if (t.StartsWith("<a ")) continue;
                if (t.StartsWith("#")) continue;
                paragraphs.Add(Clean(t));
                if (TotalLength(paragraphs) > maxChars) break;
            }
            if (paragraphs.Count == 0) return "";
            string joined = string.Join(" ", paragraphs.ToArray());
            if (joined.Length > maxChars) joined = joined.Substring(0, maxChars).TrimEnd() + "...";
            return joined;
        }

        static int TotalLength(List<string> parts)
        {
            int n = 0;
            for (int i = 0; i < parts.Count; i++) n += parts[i].Length;
            return n;
        }

        /// <summary>Strip the markdown that would look like noise inside the game UI.</summary>
        public static string Clean(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            var sb = new StringBuilder(s.Length);
            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];
                if (c == '*' || c == '`' || c == '_') continue;
                if (c == '[') continue;
                if (c == ']') continue;
                if (c == '(' && i > 0 && s[i - 1] == ']') { /* keep, links are stripped oddly */ }
                sb.Append(c);
            }
            string r = sb.ToString();
            r = r.Replace("  ", " ");
            return r.Trim();
        }

        // ---- json ---------------------------------------------------------------
        public string ToJson()
        {
            var sb = new StringBuilder("[");
            for (int i = 0; i < Chapters.Count; i++)
            {
                var c = Chapters[i];
                if (i > 0) sb.Append(',');
                sb.Append('{');
                sb.Append("\"id\":").Append(c.Id).Append(',');
                sb.Append("\"title\":").Append(Json.Esc(c.Title)).Append(',');
                sb.Append("\"excerpt\":").Append(Json.Esc(c.Excerpt)).Append(',');
                sb.Append("\"sections\":[");
                for (int k = 0; k < c.Sections.Count; k++)
                {
                    if (k > 0) sb.Append(',');
                    sb.Append(Json.Esc(c.Sections[k]));
                }
                sb.Append("]}");
            }
            return sb.Append(']').ToString();
        }

        public static Archive FromJson(string text)
        {
            var archive = new Archive();
            var arr = Json.AsArray(Json.Parse(text));
            if (arr == null) return archive;
            foreach (object node in arr)
            {
                var d = Json.AsObject(node);
                if (d == null) continue;
                var c = new Chapter();
                c.Id = Json.Int(d, "id", archive.Chapters.Count + 1);
                c.Title = Json.Str(d, "title", "");
                c.Excerpt = Json.Str(d, "excerpt", "");
                var sections = Json.AsArray(Json.Get(d, "sections"));
                if (sections != null)
                {
                    foreach (object s in sections)
                    {
                        string str = s as string;
                        if (!string.IsNullOrEmpty(str)) c.Sections.Add(str);
                    }
                }
                archive.Chapters.Add(c);
            }
            return archive;
        }
    }
}
