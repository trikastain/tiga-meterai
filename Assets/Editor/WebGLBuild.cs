// Official Unity Web (WebGL) player build.
//
// Menu:  Tiga Meterai -> Bangun pemain WebGL (browser)   (standard build only)
// CLI:   Unity -batchmode -nographics -quit -projectPath <proyek> -buildTarget webgl \
//              -executeMethod TigaMeterai.EditorTools.WebGLBuild.BuildFromCommandLine \
//              [-buildOutput Builds/WebGL] -logFile -
// Exit code: 0 = build succeeded, 1 = failed (module missing, wrong target, build error,
// exception). Batch mode cannot switch build targets, hence -buildTarget webgl.
#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace TigaMeterai.EditorTools
{
    public static class WebGLBuild
    {
        public const string DefaultOutput = "Builds/WebGL";

        [MenuItem("Tiga Meterai/Bangun pemain WebGL (browser)")]
        public static void BuildFromMenu()
        {
            if (Application.isBatchMode)
            {
                Debug.LogError("Gunakan -executeMethod TigaMeterai.EditorTools.WebGLBuild.BuildFromCommandLine untuk build batch.");
                return;
            }

            if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.WebGL, BuildTarget.WebGL))
            {
                EditorUtility.DisplayDialog("Tiga Meterai", "Modul Web Build Support belum terpasang.\n\nPasang di Unity Hub -> Installs -> Add modules -> Web Build Support.", "OK");
                return;
            }

            // Switching changes compilation symbols only after the next editor update/domain reload.
            // Stop here so the build cannot accidentally use assemblies compiled for another target.
            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.WebGL)
            {
                if (!EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.WebGL, BuildTarget.WebGL))
                    EditorUtility.DisplayDialog("Tiga Meterai", "Tidak dapat mengganti target aktif ke WebGL.", "OK");
                else
                    EditorUtility.DisplayDialog("Tiga Meterai", "Target WebGL dipilih. Setelah Unity selesai mengompilasi ulang skrip, jalankan kembali menu:\n\nTiga Meterai -> Bangun pemain WebGL (browser)", "OK");
                return;
            }

            string error;
            string output = DefaultOutput;
            bool ok = Build(output, out error);
            if (ok)
                EditorUtility.DisplayDialog("Tiga Meterai", "Build WebGL selesai di:\n" + Path.GetFullPath(output) +
                    "\n\nSajikan folder itu lewat server HTTP (bukan file://).", "OK");
            else
                EditorUtility.DisplayDialog("Tiga Meterai", "Build WebGL gagal:\n" + error, "OK");
        }

        // Entry point for -executeMethod. Always terminates the editor with an explicit status.
        public static void BuildFromCommandLine()
        {
            int code = 1;
            try
            {
                string error;
                code = Build(ArgValue("-buildOutput") ?? DefaultOutput, out error) ? 0 : 1;
                if (code != 0) Debug.LogError("Tiga Meterai WebGL: " + error);
            }
            catch (Exception e)
            {
                Debug.LogException(e);
                code = 1;
            }
            EditorApplication.Exit(code);
        }

        public static bool Build(string output, out string error)
        {
            error = null;
            if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.WebGL, BuildTarget.WebGL))
            {
                error = "Modul 'Web Build Support' (WebGL) belum terpasang untuk Unity " + Application.unityVersion +
                        ". Pasang lewat Unity Hub -> Installs -> Add modules -> Web Build Support.";
                return false;
            }

            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.WebGL)
            {
                error = "Target aktif bukan WebGL. Jalankan Unity dengan argumen -buildTarget webgl " +
                        "(SwitchActiveBuildTarget tidak tersedia di batch mode).";
                return false;
            }

            ProjectSetup.EnsureScene();
            if (!File.Exists("Assets/StreamingAssets/arsip.json"))
                Debug.LogWarning("Tiga Meterai WebGL: Assets/StreamingAssets/arsip.json tidak ada; halaman Arsip akan kosong.");

            // Plain-HTTP-friendly output: works on any static host without Content-Encoding headers.
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
            PlayerSettings.WebGL.decompressionFallback = true;
            PlayerSettings.WebGL.dataCaching = true;
            PlayerSettings.runInBackground = true;   // idle game keeps ticking while the tab stays open

            Directory.CreateDirectory(output);
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { "Assets/Scenes/Main.unity" },
                locationPathName = output,
                target = BuildTarget.WebGL,
                targetGroup = BuildTargetGroup.WebGL,
                options = BuildOptions.None
            });

            if (report.summary.result != BuildResult.Succeeded)
            {
                error = "hasil " + report.summary.result + ", " + report.summary.totalErrors + " galat (lihat Editor.log)";
                return false;
            }
            Debug.Log("Tiga Meterai WebGL: selesai -> " + Path.GetFullPath(output) +
                      " (" + report.summary.totalSize / (1024 * 1024) + " MB)");
            return true;
        }

        static string ArgValue(string name)
        {
            string[] args = Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length - 1; i++)
                if (args[i] == name) return args[i + 1];
            return null;
        }
    }
}
#endif
