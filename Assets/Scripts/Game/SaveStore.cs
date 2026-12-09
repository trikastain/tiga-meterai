// Where the save lives. Desktop: a file in persistentDataPath with a .bak copy.
// WebGL: PlayerPrefs, which Unity persists to the browser's IndexedDB and flushes on
// PlayerPrefs.Save(); plain file writes under /idbfs are not guaranteed to be synced
// before the tab closes, and OnApplicationQuit never fires in a browser.
using System.IO;
using UnityEngine;

namespace TigaMeterai.Game
{
    public static class SaveStore
    {
        public const string PrefsKey = "tiga-meterai.save";

        public static string Read(string path)
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            if (PlayerPrefs.HasKey(PrefsKey)) return PlayerPrefs.GetString(PrefsKey);
            if (PlayerPrefs.HasKey(PrefsKey + ".bak")) return PlayerPrefs.GetString(PrefsKey + ".bak");
            return null;
#else
            if (File.Exists(path)) return File.ReadAllText(path);
            if (File.Exists(path + ".bak")) return File.ReadAllText(path + ".bak");
            return null;
#endif
        }

        public static void Write(string path, string json)
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            if (PlayerPrefs.HasKey(PrefsKey)) PlayerPrefs.SetString(PrefsKey + ".bak", PlayerPrefs.GetString(PrefsKey));
            PlayerPrefs.SetString(PrefsKey, json);
            PlayerPrefs.Save();
#else
            string tmp = path + ".tmp";
            File.WriteAllText(tmp, json);
            if (File.Exists(path)) File.Copy(path, path + ".bak", true);
            File.Copy(tmp, path, true);
            File.Delete(tmp);
#endif
        }
    }
}
