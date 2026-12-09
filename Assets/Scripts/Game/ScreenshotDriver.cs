// Optional command-line capture, used to verify screens without a human at the keyboard:
//   TigaMeterai -shot shots/karakter.png -page 1 -quit
// Arguments are ignored when absent, so normal play is untouched.
using System;
using System.Collections;
using UnityEngine;

namespace TigaMeterai.Game
{
    public class ScreenshotDriver : MonoBehaviour
    {
        public static bool Requested
        {
            get
            {
                string[] args = Environment.GetCommandLineArgs();
                for (int i = 0; i < args.Length; i++) if (args[i] == "-shot") return true;
                return false;
            }
        }

        IEnumerator Start()
        {
            string path = null;
            int page = 0;
            string[] args = Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length; i++)
            {
                if (args[i] == "-shot" && i + 1 < args.Length) path = args[i + 1];
                if (args[i] == "-page" && i + 1 < args.Length) int.TryParse(args[i + 1], out page);
            }
            if (string.IsNullOrEmpty(path)) yield break;

            var game = GetComponent<TigaMeteraiGame>();
            if (game != null)
            {
                game.SetPage(page);
                game.Paused = true;                 // freeze the frame so the shot is reproducible
            }

            for (int i = 0; i < 12; i++) yield return null;   // let fonts and textures settle
            yield return new WaitForEndOfFrame();
            ScreenCapture.CaptureScreenshot(path);
            yield return null;                                // give the encoder a frame to flush
            yield return new WaitForSeconds(0.5f);
            Debug.Log("ScreenshotDriver: wrote " + path);
            Application.Quit();
        }
    }
}
