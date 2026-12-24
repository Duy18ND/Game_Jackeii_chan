using System.Collections.Generic;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace HacHo.Editor
{
    /// <summary>
    /// Art review without Play mode: opens each art scene, walks the camera along it, runs the parallax and
    /// cross-fade components by hand (as if the camera had walked there) and writes contact sheets to
    /// Temp/art_review/ for a visual check of seams, cut-offs and layering. The scene is reopened afterwards
    /// without saving, so nothing in it changes. Menu: HacHo/Art/Chụp kiểm tra toàn màn.
    /// </summary>
    public static class ArtReviewCapture
    {
        private const string OutDir = "Temp/art_review";
        private const int ShotsPerSheet = 6;

        private static readonly MethodInfo ParallaxStart = typeof(ParallaxLayer).GetMethod("Start", BindingFlags.Instance | BindingFlags.NonPublic);
        private static readonly MethodInfo ParallaxLate = typeof(ParallaxLayer).GetMethod("LateUpdate", BindingFlags.Instance | BindingFlags.NonPublic);
        private static readonly MethodInfo FadeStart = typeof(AreaCrossfade).GetMethod("Start", BindingFlags.Instance | BindingFlags.NonPublic);
        private static readonly MethodInfo FadeLate = typeof(AreaCrossfade).GetMethod("LateUpdate", BindingFlags.Instance | BindingFlags.NonPublic);

        [MenuItem("HacHo/Art/Chụp kiểm tra toàn màn (Temp/art_review)", priority = 120)]
        public static void CaptureAllMenu()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            string back = SceneManager.GetActiveScene().path;
            Directory.CreateDirectory(OutDir);
            try
            {
                CaptureScene(ArtMan1Builder.ScenePath, "art_man1", Range(12f, ArtMan1Builder.LevelLength - 12f, 22f));
                CaptureScene(ArtAreaBuilder.ScenePath, "art_soi_vat", Range(0f, 48f, 12f));
                CaptureScene("Assets/_Project/Scenes/Man1_HaDe.unity", "man1_ha_de", Range(2f, 98f, 16f));
            }
            finally
            {
                if (!string.IsNullOrEmpty(back)) EditorSceneManager.OpenScene(back, OpenSceneMode.Single);
            }

            Debug.Log($"[HacHo Art] Ảnh kiểm tra trong {Path.GetFullPath(OutDir)}");
            EditorUtility.RevealInFinder(OutDir);
        }

        private static float[] Range(float from, float to, float step)
        {
            var xs = new List<float>();
            for (float x = from; x <= to + 0.01f; x += step) xs.Add(x);
            return xs.ToArray();
        }

        private static void CaptureScene(string path, string name, float[] cameraXs)
        {
            if (!File.Exists(path))
            {
                Debug.LogWarning($"[HacHo Art] Không có {path}, bỏ qua.");
                return;
            }

            EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
            Camera cam = Camera.main;
            if (cam == null)
            {
                Debug.LogWarning($"[HacHo Art] {path} không có Main Camera.");
                return;
            }

            // Behaviours that would move the camera in Play mode are not running here; only our layers are driven.
            ParallaxLayer[] layers = Object.FindObjectsByType<ParallaxLayer>(FindObjectsInactive.Exclude);
            AreaCrossfade[] fades = Object.FindObjectsByType<AreaCrossfade>(FindObjectsInactive.Exclude);
            Vector3 start = cam.transform.position;
            cam.transform.position = new Vector3(cameraXs[0], start.y, start.z);
            foreach (ParallaxLayer l in layers) ParallaxStart?.Invoke(l, null);
            foreach (AreaCrossfade f in fades) FadeStart?.Invoke(f, null);

            for (int sheet = 0; sheet * ShotsPerSheet < cameraXs.Length; sheet++)
            {
                int count = Mathf.Min(ShotsPerSheet, cameraXs.Length - sheet * ShotsPerSheet);
                var xs = new float[count];
                System.Array.Copy(cameraXs, sheet * ShotsPerSheet, xs, 0, count);
                CaptureSheet(cam, xs, layers, fades, $"{OutDir}/{name}_{sheet + 1}.png");
            }
        }

        private static void CaptureSheet(Camera cam, float[] xs, ParallaxLayer[] layers, AreaCrossfade[] fades, string outPath)
        {
            int w = Mathf.RoundToInt(ArtAreaBuilder.ScreenWidth * ArtAreaBuilder.ArtPpu);
            int h = Mathf.RoundToInt(cam.orthographicSize * 2f * ArtAreaBuilder.ArtPpu);
            var rt = new RenderTexture(w, h, 24, RenderTextureFormat.ARGB32);
            var sheet = new Texture2D(w, h * xs.Length, TextureFormat.RGBA32, false);
            var shot = new Texture2D(w, h, TextureFormat.RGBA32, false);
            try
            {
                cam.targetTexture = rt;
                for (int i = 0; i < xs.Length; i++)
                {
                    cam.transform.position = new Vector3(xs[i], cam.transform.position.y, cam.transform.position.z);
                    foreach (ParallaxLayer l in layers) ParallaxLate?.Invoke(l, null);
                    foreach (AreaCrossfade f in fades) FadeLate?.Invoke(f, null);
                    cam.Render();
                    RenderTexture.active = rt;
                    shot.ReadPixels(new Rect(0, 0, w, h), 0, 0);
                    shot.Apply();
                    sheet.SetPixels(0, h * (xs.Length - 1 - i), w, h, shot.GetPixels());
                }

                sheet.Apply();
                File.WriteAllBytes(outPath, sheet.EncodeToPNG());
            }
            finally
            {
                RenderTexture.active = null;
                cam.targetTexture = null;
                Object.DestroyImmediate(rt);
                Object.DestroyImmediate(sheet);
                Object.DestroyImmediate(shot);
            }
        }
    }
}
