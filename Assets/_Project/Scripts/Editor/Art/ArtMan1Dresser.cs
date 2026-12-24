using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace HacHo.Editor
{
    /// <summary>
    /// Dresses the playable level (Scenes/Man1_HaDe.unity, built by M0SceneBuilder) with the HD art of the
    /// sới vật area, without deleting anything M0SceneBuilder made:
    ///   - adds one root "Art_Man1" (scenery from ArtAreaBuilder.BuildSceneryInto, ring props on the locked arena);
    ///   - hides the grey-box visuals: the "Parallax" root, the grey ground sprite, its top edge, the red high-attack
    ///     reference line and the festival
    ///     flag markers. Colliders, platforms, Trường, enemies, the arena and the HUD stay as they are;
    ///   - removes the Pixel Perfect Camera from the main camera (HD art, user decision 23/12/2026): a disabled
    ///     one is not enough, StageCameraController would still round the camera to the 1/16 grid. The camera
    ///     keeps its 13.5 unit height, so the framing does not change.
    /// Idempotent: "Art_Man1" is rebuilt from scratch each run. Runs by itself (menu not needed) after a compile,
    /// after Play mode ends and when Man1_HaDe is opened or saved, whenever the scene is not dressed at the
    /// current version (for example after M0SceneBuilder rebuilt it). Skips a scene with unsaved changes.
    /// </summary>
    [InitializeOnLoad]
    public static class ArtMan1Dresser
    {
        public const string ScenePath = "Assets/_Project/Scenes/Man1_HaDe.unity";
        private const string RootName = "Art_Man1";
        private const string VersionTag = "_v7"; // bump to re-dress every copy of the scene (v3: HD art, v4: props sunk, v5: grass fringe + platform ledges, v6: Art_Man1 prefabs with full-scene backdrops, v7: sới vật painting + cut to black)
        private const string DressedName = RootName + VersionTag;

        // Man1_HaDe gameplay (M0SceneBuilder): camera bounds 2..98, ground collider -10..110, locked arena centred on 46.
        private const float CameraStartX = 2f;
        private const int GroundFromX = -16;
        private const float ArenaCentreX = 46f;
        // man1_soi_vat placed so the ring in the middle of its painting sits on the locked arena; the first joint
        // and ruộng bùn follow up to the stage end.
        private const float SoiVatAreaX = ArenaCentreX - ArtMan1Builder.AreaWidth * 0.5f;

        private static readonly string[] HiddenRoots = { "Parallax" };
        private static readonly string[] HiddenEnvironmentChildren = { "Ground_TopEdge", "HighAttackRef_Line" };
        private const string GreyGroundName = "Ground_Main_120u";
        private const string FlagMarkerPrefix = "FestivalFlag_";
        private const string PlatformPrefix = "Platform_";
        private const string LedgeChildName = "Art_BacNhay";
        // Temporary ledge art (Tools/pixel/make_ledge.py) until Flow draws the platforms: walk line 6 px under the top.
        private const string LedgeDir = ArtAreaBuilder.Man1 + "/Props/man1_bac_nhay/man1_bac_nhay_";
        private static readonly int[] LedgeWidthsTenths = { 45, 50, 60 };
        private const float LedgeImageHeight = 80f / ArtAreaBuilder.ArtPpu;
        private const float LedgeWalkFromTop = 6f / ArtAreaBuilder.ArtPpu;

        private const string ClosedScenePrefKey = "HacHo_Art_Man1_DressedClosed";

        private static bool _checkQueued;
        private static bool _busy; // our own open/save/close must not queue another check

        static ArtMan1Dresser()
        {
            if (Application.isBatchMode) return;
            EditorSceneManager.sceneOpened += (scene, mode) => QueueCheck();
            EditorSceneManager.sceneSaved += scene => QueueCheck();
            EditorApplication.playModeStateChanged += state =>
            {
                if (state == PlayModeStateChange.EnteredEditMode) QueueCheck();
            };
            QueueCheck();
        }

        [MenuItem("HacHo/Art/Gắn hình sới vật vào Man1_HaDe", priority = 101)]
        public static void DressMenu()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogWarning("[HacHo Art] Dừng Play rồi chạy lại menu này.");
                return;
            }

            Scene scene = SceneManager.GetSceneByPath(ScenePath);
            if (scene.IsValid() && scene.isLoaded && scene.isDirty &&
                !EditorSceneManager.SaveModifiedScenesIfUserWantsTo(new[] { scene }))
            {
                return;
            }

            DressAndSave(force: true);
        }

        private static void QueueCheck()
        {
            if (_busy || _checkQueued) return;
            _checkQueued = true;
            EditorApplication.delayCall += AutoCheck;
        }

        private static void AutoCheck()
        {
            _checkQueued = false;
            if (EditorApplication.isCompiling || EditorApplication.isUpdating || BuildPipeline.isBuildingPlayer)
            {
                QueueCheck();
                return;
            }

            if (EditorApplication.isPlayingOrWillChangePlaymode) return; // re-checked when Play mode ends
            if (!System.IO.File.Exists(ScenePath)) return;

            Scene open = SceneManager.GetSceneByPath(ScenePath);
            if (open.IsValid() && open.isLoaded)
            {
                if (!NeedsDress(open)) return;
                if (open.isDirty)
                {
                    Debug.Log("[HacHo Art] Man1_HaDe có thay đổi chưa lưu nên chưa gắn hình. Lưu scene (Ctrl+S) là tự gắn, " +
                              "hoặc bấm HacHo > Art > Gắn hình sới vật vào Man1_HaDe.");
                    return;
                }

                DressAndSave(force: false);
                return;
            }

            // Closed scene: peek once per version (a rebuild by M0SceneBuilder opens it, which is caught above).
            if (EditorPrefs.GetString(ClosedScenePrefKey, "") == DressedName) return;
            for (int i = 0; i < SceneManager.sceneCount; i++)
            {
                // Unity cannot open a scene additively next to an untitled one.
                if (string.IsNullOrEmpty(SceneManager.GetSceneAt(i).path)) return;
            }

            DressAndSave(force: false);
            EditorPrefs.SetString(ClosedScenePrefKey, DressedName);
        }

        private static void DressAndSave(bool force)
        {
            _busy = true;
            Scene scene = SceneManager.GetSceneByPath(ScenePath);
            bool openedHere = false;
            Scene previous = SceneManager.GetActiveScene();
            try
            {
                if (!scene.IsValid() || !scene.isLoaded)
                {
                    scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Additive);
                    openedHere = true;
                }

                if (force || NeedsDress(scene))
                {
                    Dress(scene);
                    EditorSceneManager.SaveScene(scene);
                }
            }
            finally
            {
                if (openedHere && scene.IsValid())
                {
                    if (previous.IsValid() && previous.isLoaded) SceneManager.SetActiveScene(previous);
                    EditorSceneManager.CloseScene(scene, true);
                }

                _busy = false;
            }
        }

        /// <summary>True when the art root is missing or old, or M0SceneBuilder brought grey-box visuals back.</summary>
        private static bool NeedsDress(Scene scene)
        {
            if (FindRoot(scene, DressedName) == null) return true;
            Camera cam = FindCamera(scene);
            if (cam != null && cam.GetComponent<PixelPerfectCamera>() != null) return true;

            foreach (string name in HiddenRoots)
            {
                GameObject go = FindRoot(scene, name);
                if (go != null && go.activeSelf) return true;
            }

            GameObject envGo = FindRoot(scene, "Environment");
            Transform env = envGo != null ? envGo.transform : null;
            if (env == null) return false;
            Transform ground = env.Find(GreyGroundName);
            if (ground != null && ground.TryGetComponent(out SpriteRenderer sr) && sr.enabled) return true;
            foreach (Transform child in env)
            {
                if (child.name.StartsWith(PlatformPrefix) && child.Find(LedgeChildName) == null) return true;
                bool shouldHide = child.name.StartsWith(FlagMarkerPrefix) || System.Array.IndexOf(HiddenEnvironmentChildren, child.name) >= 0;
                if (shouldHide && child.gameObject.activeSelf) return true;
            }

            return false;
        }

        private static void Dress(Scene scene)
        {
            Scene previousActive = SceneManager.GetActiveScene();
            SceneManager.SetActiveScene(scene); // new GameObjects go into Man1_HaDe
            try
            {
                foreach (GameObject old in scene.GetRootGameObjects())
                {
                    if (old.name.StartsWith(RootName)) Object.DestroyImmediate(old);
                }

                Camera cam = FindCamera(scene);
                if (cam == null)
                {
                    Debug.LogError("[HacHo Art] Man1_HaDe không có camera. Chạy HacHo > M1 > Dựng lại Scene Man1_HaDe trước.");
                    return;
                }

                var root = new GameObject(DressedName).transform;

                // Petals follow the camera through a fully camera-locked layer, so the camera object stays untouched.
                var follow = new GameObject("CameraFollow_HoaGao");
                follow.transform.SetParent(root, false);
                follow.transform.position = new Vector3(CameraStartX, cam.transform.position.y, 0f);
                ArtAreaBuilder.AddParallax(follow, cam.transform, 1f);

                if (!PlaceArtMan1(root))
                {
                    Object.DestroyImmediate(root.gameObject);
                    return; // prefabs not built yet: NeedsDress stays true, the next check tries again
                }

                ArtAreaBuilder.CreateBirds(root);
                ArtAreaBuilder.CreatePetals(follow.transform);

                HideGreybox(scene);
                PixelPerfectCamera pixelPerfect = cam.GetComponent<PixelPerfectCamera>();
                if (pixelPerfect != null) Object.DestroyImmediate(pixelPerfect);
                EditorSceneManager.MarkSceneDirty(scene);
                Debug.Log("[HacHo Art] Đã gắn hình sới vật HD vào Man1_HaDe (ẩn khối xám, bỏ Pixel Perfect Camera, giữ va chạm, Trường, địch, đoạn khóa).");
            }
            finally
            {
                if (previousActive.IsValid() && previousActive.isLoaded) SceneManager.SetActiveScene(previousActive);
            }
        }

        /// <summary>The Art_Man1 prefabs along Man1_HaDe: sky + backdrops, the sới vật on the arena, then the first
        /// joint and ruộng bùn up to the stage end; sới vật ground and fringe fill in left of the area. The prefabs'
        /// ground colliders are switched off (Ground_Main_120u is the walk collider of this scene).</summary>
        private static bool PlaceArtMan1(Transform root)
        {
            var wind = new GameObject("WindController");
            wind.transform.SetParent(root, false);
            wind.AddComponent<WindController>();

            float x = SoiVatAreaX;
            if (!Place(root, "man1_phong_xa", x)) return false;
            if (!Place(root, "man1_soi_vat", x)) return false;
            if (!Place(root, "man1_" + ArtMan1Builder.JointId(0), x + ArtMan1Builder.JointStartX(0))) return false;
            if (!Place(root, "man1_" + ArtMan1Builder.AreaIds[1], x + ArtMan1Builder.AreaStartX(1))) return false;

            var (_, windGrass, _) = ArtAreaBuilder.EnsureWindMaterials();
            var left = new GameObject("DatTrai").transform;
            left.SetParent(root, false);
            ArtAreaBuilder.CreateGround(left, ArtAreaBuilder.Load(ArtAreaBuilder.Man1 + "/Ground/man1_soi_vat_dat.png"), GroundFromX, x + 2f, false);
            ArtAreaBuilder.CreateGroundFringe(left, GroundFromX, x, windGrass, 7);
            return true;
        }

        private static bool Place(Transform root, string prefabName, float x)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(ArtMan1Builder.PrefabPath(prefabName));
            if (prefab == null)
            {
                Debug.LogWarning($"[HacHo Art] Chưa có prefab {prefabName}: chạy HacHo > Art > Dựng màn 1 (Art_Man1) rồi mở lại Man1_HaDe.");
                return false;
            }

            var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, root.gameObject.scene);
            go.transform.SetParent(root, false);
            go.transform.localPosition = new Vector3(x, 0f, 0f);
            foreach (BoxCollider2D box in go.GetComponentsInChildren<BoxCollider2D>(true)) box.enabled = false;
            return true;
        }

        private static void HideGreybox(Scene scene)
        {
            foreach (string name in HiddenRoots)
            {
                GameObject go = FindRoot(scene, name);
                if (go != null) go.SetActive(false);
            }

            GameObject envGo = FindRoot(scene, "Environment");
            Transform env = envGo != null ? envGo.transform : null;
            if (env == null) return;

            Transform ground = env.Find(GreyGroundName);
            if (ground != null && ground.TryGetComponent(out SpriteRenderer sr)) sr.enabled = false; // collider stays

            foreach (Transform child in env)
            {
                if (child.name.StartsWith(FlagMarkerPrefix) || System.Array.IndexOf(HiddenEnvironmentChildren, child.name) >= 0)
                {
                    child.gameObject.SetActive(false);
                }
                else if (child.name.StartsWith(PlatformPrefix))
                {
                    SkinPlatform(child);
                }
            }
        }

        /// <summary>Hides the grey-box fill and edge of a platform and hangs the ledge art under its collider top.
        /// The collider is untouched. Re-running replaces the old ledge.</summary>
        private static void SkinPlatform(Transform platform)
        {
            if (!platform.TryGetComponent(out BoxCollider2D box)) return;
            Transform old = platform.Find(LedgeChildName);
            if (old != null) Object.DestroyImmediate(old.gameObject);

            int tenths = Mathf.RoundToInt(box.size.x * 10f);
            int best = LedgeWidthsTenths[0];
            foreach (int w in LedgeWidthsTenths)
            {
                if (Mathf.Abs(w - tenths) < Mathf.Abs(best - tenths)) best = w;
            }

            Sprite ledge = ArtAreaBuilder.Load($"{LedgeDir}{best}.png");
            if (ledge == null) return;
            foreach (Transform part in platform)
            {
                if (part.TryGetComponent(out SpriteRenderer grey)) grey.enabled = false;
            }

            float top = box.offset.y + box.size.y * 0.5f;
            var go = new GameObject(LedgeChildName);
            go.transform.SetParent(platform, false);
            go.transform.localPosition = new Vector3(box.offset.x, top - (LedgeImageHeight - LedgeWalkFromTop), 0f);
            go.transform.localScale = new Vector3(box.size.x / (best / 10f), 1f, 1f); // exact width (4.5 / 5 / 6 match 1:1)
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = ledge;
            sr.sortingOrder = ArtAreaBuilder.OrderGround + 1;
        }

        private static GameObject FindRoot(Scene scene, string name)
        {
            foreach (GameObject root in scene.GetRootGameObjects())
            {
                if (root.name == name) return root;
            }

            return null;
        }

        private static Camera FindCamera(Scene scene)
        {
            foreach (GameObject root in scene.GetRootGameObjects())
            {
                if (root.CompareTag("MainCamera") && root.TryGetComponent(out Camera cam)) return cam;
            }

            foreach (GameObject root in scene.GetRootGameObjects())
            {
                Camera cam = root.GetComponentInChildren<Camera>(true);
                if (cam != null) return cam;
            }

            return null;
        }
    }
}
