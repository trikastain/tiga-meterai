// Makes the game runnable from any scene: no prefab, no setup step.
using UnityEngine;

namespace TigaMeterai.Game
{
    public static class Bootstrap
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Launch()
        {
            if (Object.FindAnyObjectByType<TigaMeteraiGame>() != null) return;

            var go = new GameObject("Tiga Meterai");
            Object.DontDestroyOnLoad(go);
            go.AddComponent<TigaMeteraiGame>();
            if (Game.ScreenshotDriver.Requested) go.AddComponent<Game.ScreenshotDriver>();

            if (Camera.main == null)
            {
                var cam = new GameObject("Camera").AddComponent<Camera>();
                cam.clearFlags = CameraClearFlags.SolidColor;
                cam.backgroundColor = new Color(0.024f, 0.035f, 0.043f, 1f);
                cam.orthographic = true;
                cam.cullingMask = 0;          // IMGUI draws on top of nothing
                cam.tag = "MainCamera";
            }

#if UNITY_WEBGL && !UNITY_EDITOR
            Application.targetFrameRate = -1;   // browser drives frames via requestAnimationFrame
#else
            Application.targetFrameRate = 60;
#endif
        }
    }
}
