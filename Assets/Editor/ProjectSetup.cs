// Editor conveniences: create the play scene on first import, build a desktop player,
// and re-export the canon archive without leaving Unity.
#if UNITY_EDITOR
using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace TigaMeterai.EditorTools
{
    [InitializeOnLoad]
    public static class ProjectSetup
    {
        const string ScenePath = "Assets/Scenes/Main.unity";
        const string Menu = "Tiga Meterai/";

        static ProjectSetup()
        {
            EditorApplication.delayCall += EnsureScene;
        }

        [MenuItem(Menu + "Siapkan adegan utama")]
        public static void EnsureScene()
        {
            if (File.Exists(ScenePath)) return;
            Directory.CreateDirectory("Assets/Scenes");

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var camGo = new GameObject("Camera");
            var cam = camGo.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.024f, 0.035f, 0.043f, 1f);
            cam.orthographic = true;
            cam.cullingMask = 0;
            camGo.tag = "MainCamera";

            var gameGo = new GameObject("Tiga Meterai");
            gameGo.AddComponent<Game.TigaMeteraiGame>();

            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.Refresh();
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            Debug.Log("Tiga Meterai: adegan utama dibuat di " + ScenePath + " dan masuk Build Settings.");
        }

        [MenuItem(Menu + "Bangun pemain desktop")]
        public static void BuildDesktop()
        {
            EnsureScene();
            string target = "Builds/" + EditorUserBuildSettings.activeBuildTarget;
            Directory.CreateDirectory(target);
            string exe = Path.Combine(target, "TigaMeterai" + (EditorUserBuildSettings.activeBuildTarget == BuildTarget.StandaloneWindows64 ? ".exe" : ""));

            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = exe,
                target = EditorUserBuildSettings.activeBuildTarget,
                options = BuildOptions.None
            });

            if (report.summary.result == BuildResult.Succeeded)
                Debug.Log("Tiga Meterai: build selesai -> " + Path.GetFullPath(exe) + " (" + report.summary.totalSize / (1024 * 1024) + " MB)");
            else
                Debug.LogError("Tiga Meterai: build gagal - " + report.summary.result);
        }

        [MenuItem(Menu + "Impor arsip kanon (markdown)...")]
        public static void ImportArchive()
        {
            string path = EditorUtility.OpenFilePanel("Pilih Jianghu_Tiga_Meterai_Lengkap (1).md", "", "md");
            if (string.IsNullOrEmpty(path)) return;

            var archive = Archive.Parse(File.ReadAllText(path));
            string outPath = Path.Combine(Application.streamingAssetsPath, "arsip.json");
            Directory.CreateDirectory(Application.streamingAssetsPath);
            File.WriteAllText(outPath, archive.ToJson(), new UTF8Encoding(false));
            AssetDatabase.Refresh();
            Debug.Log("Tiga Meterai: " + archive.Count + " bab diekspor ke " + outPath);
        }
    }
}
#endif
