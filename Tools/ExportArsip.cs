// CLI: parse the canon markdown into Assets/StreamingAssets/arsip.json.
// Same parser the game uses at runtime, so the export cannot drift from the game.
using System;
using System.IO;
using System.Text;
using TigaMeterai;

static class ExportArsip
{
    static int Main(string[] args)
    {
        if (args.Length < 2)
        {
            Console.Error.WriteLine("usage: export-arsip <canon.md> <out/arsip.json>");
            return 2;
        }
        string source = args[0];
        string target = args[1];
        if (!File.Exists(source))
        {
            Console.Error.WriteLine("canon not found: " + source);
            return 1;
        }

        var archive = Archive.Parse(File.ReadAllText(source));
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(target)));
        File.WriteAllText(target, archive.ToJson(), new UTF8Encoding(false));

        int chars = 0;
        foreach (var c in archive.Chapters) chars += c.Title.Length + c.Excerpt.Length;
        Console.WriteLine(string.Format("chapters={0} excerptChars={1} bytes={2}", archive.Count, chars, new FileInfo(target).Length));
        return archive.Count == 100 ? 0 : 1;
    }
}
