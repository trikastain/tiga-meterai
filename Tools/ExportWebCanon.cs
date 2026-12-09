// Deterministic offline exporter for the browser runtime's canonical tables.
using System;
using System.IO;
using System.Reflection;
using System.Text;
using TigaMeterai;

static class ExportWebCanon
{
    static string Value(object value)
    {
        if (value == null) return "null";
        if (value is string) return Json.Esc((string)value);
        if (value is int) return ((int)value).ToString(System.Globalization.CultureInfo.InvariantCulture);
        if (value is long) return ((long)value).ToString(System.Globalization.CultureInfo.InvariantCulture);
        if (value is bool) return (bool)value ? "true" : "false";
        if (value is double) return Json.NumStr((double)value);
        if (value is float) return Json.NumStr((float)value);
        if (value is Array)
        {
            var array = (Array)value;
            var parts = new string[array.Length];
            for (int i = 0; i < array.Length; i++) parts[i] = Value(array.GetValue(i));
            return "[" + string.Join(",", parts) + "]";
        }

        Type type = value.GetType();
        FieldInfo[] fields = type.GetFields(BindingFlags.Instance | BindingFlags.Public);
        Array.Sort(fields, (a, b) => a.MetadataToken.CompareTo(b.MetadataToken));
        var properties = new string[fields.Length];
        for (int i = 0; i < fields.Length; i++)
        {
            string key = fields[i].Name;
            key = char.ToLowerInvariant(key[0]) + key.Substring(1);
            properties[i] = Json.Esc(key) + ":" + Value(fields[i].GetValue(value));
        }
        return "{" + string.Join(",", properties) + "}";
    }

    static int Main(string[] args)
    {
        if (args.Length != 2)
        {
            Console.Error.WriteLine("usage: export-web-canon <arsip.json> <canon.json>");
            return 2;
        }
        if (!File.Exists(args[0]))
        {
            Console.Error.WriteLine("archive not found: " + args[0]);
            return 1;
        }

        string archiveJson = File.ReadAllText(args[0]);
        Archive archive;
        try { archive = Archive.FromJson(archiveJson); }
        catch (Exception e) { Console.Error.WriteLine("invalid archive: " + e.Message); return 1; }
        if (archive.Count != Canon.ChapterCount)
        {
            Console.Error.WriteLine("expected 100 archive chapters, found " + archive.Count);
            return 1;
        }

        var sb = new StringBuilder("{");
        Action<string, object> add = (key, data) =>
        {
            if (sb.Length > 1) sb.Append(',');
            sb.Append(Json.Esc(key)).Append(':').Append(Value(data));
        };
        add("realms", Canon.Realms);
        add("bodies", Canon.Bodies);
        add("books", Canon.Books);
        add("kingdoms", Canon.Kingdoms);
        add("ruins", Canon.Ruins);
        add("sects", Canon.Sects);
        add("herbs", Canon.Herbs);
        add("beasts", Canon.Beasts);
        add("sealNames", Canon.SealNames);
        add("sealHomes", Canon.SealHomes);
        add("sealGates", Canon.SealGates);
        if (sb.Length > 1) sb.Append(',');
        // Embed the shipped archive verbatim (a plain 100-chapter array) so the browser shows
        // exactly what Unity ships.
        sb.Append("\"archive\":").Append(archiveJson.Trim()).Append('}');

        string full = Path.GetFullPath(args[1]);
        Directory.CreateDirectory(Path.GetDirectoryName(full));
        File.WriteAllText(full, sb.ToString(), new UTF8Encoding(false));
        Console.WriteLine("tables=8 archive=" + archive.Count + " bytes=" + new FileInfo(full).Length);
        return 0;
    }
}
