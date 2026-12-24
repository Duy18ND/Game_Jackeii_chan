using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace HacHo.Editor
{
    /// <summary>
    /// Builds the HD art of màn 1 as prefabs and lays them out in Scenes/Art_Man1.unity for review:
    /// 5 areas of 66 units joined by 4 joints of 22 units (total 418), plus one backdrop prefab.
    ///
    /// Look (user 23/12/2026): every area and joint shows one whole painting (Far/man1_*_toan_canh.png, one
    /// screen each) as a slow parallax backdrop ("tranh toàn cảnh làm phông"). Crossing from one segment to the
    /// next cuts to black and back (AreaCutTransition, "cuối map khác sẽ đen"). In front there is only the
    /// gameplay ground strip, the grass fringe along its edge and, later, breakables and platforms. Flow drew
    /// no full scene for the sới vật, so Tools/pixel/compose_soi_vat.py composes one from its pieces.
    ///
    /// Prefab contract (PROGRESS H2): Prefabs/Art/Man1/man1_&lt;khu&gt;.prefab, root at the area's left edge,
    /// walk line at y = 0, child "_rong_&lt;n&gt;dv" names the width. Joints are man1_noi_&lt;i&gt;_&lt;j&gt;.prefab.
    /// Parallax layers leave the camera unset (ParallaxLayer falls back to Camera.main) and are anchored to
    /// their own position, so every prefab works wherever it is placed.
    ///
    /// Idempotent: every run rebuilds the prefabs and the scene from the HD sprites. Auto-runs once per
    /// <see cref="AutoBuildVersion"/>, additively, without touching the scenes the user has open.
    /// </summary>
    [InitializeOnLoad]
    public static class ArtMan1Builder
    {
        private const string AutoBuildPrefKey = "HacHo_Art_Man1_AutoBuild";
        private const string AutoBuildVersion = "man1_hd4"; // hd4: sới vật painting, cut to black between areas

        public const string ScenePath = "Assets/_Project/Scenes/Art_Man1.unity";
        public const string PrefabDir = "Assets/_Project/Prefabs/Art/Man1";

        internal const int AreaWidth = 66;   // 3 ground repeats of 22
        internal const int JointWidth = 22;  // 1 ground repeat
        internal const int AreaStride = AreaWidth + JointWidth;
        // The camera can be this far past a split before the cut to black has swapped the backdrop.
        internal const float CutReach = 6f;
        private const float GroundOverlap = 2f; // area ground runs under the feathered joint ends

        // Backdrops: a painting is one screen (24 units) at scale 1; a little larger leaves room for it to drift
        // slowly against the camera without showing an edge. 1.15 keeps it at about 1:1 pixels on a 1080p screen.
        internal const float BackdropScale = 1.15f;
        private const float PaintingPx = 1344f, PaintingHeightPx = 756f;

        /// <summary>Area ids in walking order (file prefix man1_&lt;id&gt;_...).</summary>
        internal static readonly string[] AreaIds = { "soi_vat", "ruong_bun", "duong_lang", "duong_de", "dau_de" };

        /// <summary>Row (from the top, source pixels) of each painting where its foreground ground begins: it is
        /// put on the walk line, so the painted ground below it sits behind the gameplay ground strip.
        /// Measured by eye on the 1344 x 756 originals. Key = segment id (area id or joint id).</summary>
        private static readonly Dictionary<string, int> PaintingWalkRow = new Dictionary<string, int>
        {
            { "soi_vat", 630 }, // Tools/pixel/compose_soi_vat.py WALK_ROW
            { "noi_1_2", 630 }, { "ruong_bun", 625 }, { "noi_2_3", 640 }, { "duong_lang", 640 },
            { "noi_3_4", 640 }, { "duong_de", 640 }, { "noi_4_5", 592 }, { "dau_de", 600 },
        };

        internal static float AreaStartX(int area) => area * AreaStride;
        internal static float JointStartX(int joint) => joint * AreaStride + AreaWidth;
        internal static float LevelLength => AreaIds.Length * AreaWidth + (AreaIds.Length - 1) * JointWidth;
        internal static string JointId(int joint) => $"noi_{joint + 1}_{joint + 2}";
        internal static string PrefabPath(string name) => $"{PrefabDir}/{name}.prefab";

        /// <summary>One stretch of the level with its own backdrop: areas and joints alternate.</summary>
        private struct Segment
        {
            public string id;
            public float startX, width;
        }

        private static Segment[] Segments()
        {
            var list = new List<Segment>();
            for (int i = 0; i < AreaIds.Length; i++)
            {
                list.Add(new Segment { id = AreaIds[i], startX = AreaStartX(i), width = AreaWidth });
                if (i < AreaIds.Length - 1) list.Add(new Segment { id = JointId(i), startX = JointStartX(i), width = JointWidth });
            }

            return list.ToArray();
        }

        // ------------------------------------------------------------ build

        static ArtMan1Builder()
        {
            if (Application.isBatchMode) return;
            EditorApplication.delayCall += AutoBuildOnce;
        }

        private static void AutoBuildOnce()
        {
            if (EditorPrefs.GetString(AutoBuildPrefKey, "") == AutoBuildVersion) return;
            if (EditorApplication.isCompiling || EditorApplication.isUpdating || BuildPipeline.isBuildingPlayer)
            {
                EditorApplication.delayCall += AutoBuildOnce;
                return;
            }

            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            for (int i = 0; i < SceneManager.sceneCount; i++)
            {
                Scene open = SceneManager.GetSceneAt(i);
                if (string.IsNullOrEmpty(open.path)) return; // Unity cannot add a second untitled scene
                if (open.path == ScenePath) return;          // cannot save over an open scene: wait until it is closed
            }

            if (Build(additive: true, out bool saved).IsValid() && saved) EditorPrefs.SetString(AutoBuildPrefKey, AutoBuildVersion);
        }

        [MenuItem("HacHo/Art/Dựng màn 1 (Art_Man1)", priority = 101)]
        public static void BuildMenu()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            Build(additive: false, out _);
            if (SceneView.lastActiveSceneView != null)
            {
                SceneView.lastActiveSceneView.in2DMode = true;
                SceneView.lastActiveSceneView.LookAt(new Vector3(AreaWidth * 0.5f, ArtAreaBuilder.CameraY, 0f), Quaternion.identity, 9f);
                SceneView.lastActiveSceneView.Repaint();
            }
        }

        public static Scene Build(bool additive, out bool saved)
        {
            int reimported = ArtImportPostprocessor.ReimportOutdated();
            if (reimported > 0) Debug.Log($"[HacHo Art] Nhập lại {reimported} ảnh map theo quy tắc mới.");
            ArtAreaBuilder.EnsureFolder(PrefabDir);
            var (_, windGrass, _) = ArtAreaBuilder.EnsureWindMaterials();

            Scene previous = SceneManager.GetActiveScene();
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, additive ? NewSceneMode.Additive : NewSceneMode.Single);
            if (additive) SceneManager.SetActiveScene(scene);

            float camMax = LevelLength - ArtAreaBuilder.ScreenWidth * 0.5f;
            Camera cam = ArtAreaBuilder.CreateCamera(ArtAreaBuilder.ScreenWidth * 0.5f, camMax);
            ArtAreaBuilder.CreateGlobalLight();

            var level = new GameObject("Man1_Art").transform;
            var wind = new GameObject("WindController");
            wind.transform.SetParent(level, false);
            wind.AddComponent<WindController>();

            SaveAndConnect(BuildSky(level), "man1_phong_xa");
            for (int i = 0; i < AreaIds.Length; i++)
            {
                SaveAndConnect(BuildArea(level, i, windGrass), "man1_" + AreaIds[i]);
                if (i < AreaIds.Length - 1) SaveAndConnect(BuildJoint(level, i, windGrass), "man1_" + JointId(i));
            }

            ArtAreaBuilder.CreateBirds(level);
            ArtAreaBuilder.CreatePetals(cam.transform);

            EditorSceneManager.MarkSceneDirty(scene);
            saved = EditorSceneManager.SaveScene(scene, ScenePath);
            if (!saved) Debug.LogError($"[HacHo Art] Không lưu được {ScenePath}.");
            if (additive)
            {
                if (previous.IsValid() && previous.isLoaded) SceneManager.SetActiveScene(previous);
                EditorSceneManager.CloseScene(scene, true);
            }

            Debug.Log($"[HacHo Art] Đã dựng {ScenePath} và {AreaIds.Length * 2} prefab trong {PrefabDir} (dài {LevelLength} đơn vị).");
            return scene;
        }

        private static void SaveAndConnect(GameObject go, string name)
        {
            PrefabUtility.SaveAsPrefabAssetAndConnect(go, PrefabPath(name), InteractionMode.AutomatedAction);
        }

        private static void WidthMarker(Transform root, int width)
        {
            var marker = new GameObject($"_rong_{width}dv").transform;
            marker.SetParent(root, false);
        }

        /// <summary>One painting per segment. The backdrop changes with a cut to black at each split: hard cuts in
        /// AreaCrossfade, timed by AreaCutTransition. Root at x 0 of the level; splits are relative to it.</summary>
        private static GameObject BuildSky(Transform parent)
        {
            var root = new GameObject("man1_phong_xa");
            root.transform.SetParent(parent, false);
            WidthMarker(root.transform, Mathf.RoundToInt(LevelLength));

            Segment[] segments = Segments();
            var layers = new AreaCrossfade.AreaLayers[segments.Length];
            for (int i = 0; i < segments.Length; i++)
            {
                SpriteRenderer sr = CreateBackdrop(root.transform, segments[i], ArtAreaBuilder.OrderFar + i);
                layers[i] = new AreaCrossfade.AreaLayers { id = segments[i].id, renderers = sr != null ? new[] { sr } : new SpriteRenderer[0] };
                if (sr != null && i > 0)
                {
                    Color c = sr.color; // hidden until the cut shows it (the scene starts in the sới vật)
                    c.a = 0f;
                    sr.color = c;
                    sr.enabled = false;
                }
            }

            int splits = segments.Length - 1;
            var at = new float[splits];
            for (int j = 0; j < splits; j++) at[j] = segments[j + 1].startX;

            root.AddComponent<AreaCrossfade>().Configure(null, layers, at, (float[])at.Clone(), 0);
            root.AddComponent<AreaCutTransition>();
            return root;
        }

        /// <summary>A whole painting centred on its segment. It moves with the camera at a factor just under 1 (it
        /// reads as far scenery) and is scaled so its edges stay off screen while the segment is in view.</summary>
        private static SpriteRenderer CreateBackdrop(Transform parent, Segment seg, int order)
        {
            Sprite sprite = ArtAreaBuilder.Load($"{ArtAreaBuilder.Man1}/Far/man1_{seg.id}_toan_canh.png");
            if (sprite == null) return null;

            int walkRow = PaintingWalkRow.TryGetValue(seg.id, out int row) ? row : 630;
            float unitsPerPx = BackdropScale / ArtAreaBuilder.ArtPpu;
            float bottomY = ArtAreaBuilder.GroundY - (PaintingHeightPx - walkRow) * unitsPerPx;

            // Shown while the camera is inside the segment (or just past a split, until the cut); the screen is ±12.
            float slack = (PaintingPx * unitsPerPx - ArtAreaBuilder.ScreenWidth) * 0.5f;
            // The first and last segments also cover what lies beyond the level ends (Man1_HaDe starts its camera
            // left of the sới vật area), so they get one more screen of reach.
            bool levelEnd = seg.startX <= 0f || seg.startX + seg.width >= LevelLength;
            float maxOffset = seg.width * 0.5f + CutReach + (levelEnd ? ArtAreaBuilder.ScreenWidth * 0.5f : 0f);
            float factor = Mathf.Clamp01(1f - slack / maxOffset);

            var layer = new GameObject("L1_Tranh_" + seg.id);
            layer.transform.SetParent(parent, false);
            layer.transform.localPosition = new Vector3(seg.startX + seg.width * 0.5f, bottomY, 0f);
            layer.transform.localScale = new Vector3(BackdropScale, BackdropScale, 1f);
            ArtAreaBuilder.AddParallax(layer, null, factor);
            layer.GetComponent<ParallaxLayer>().SetAnchor(0f); // exactly in place with the camera on the segment centre

            return ArtAreaBuilder.NewRenderer("Art", layer.transform, sprite, Vector2.zero, order);
        }

        private static GameObject BuildArea(Transform parent, int index, Material windGrass)
        {
            string id = AreaIds[index];
            var root = new GameObject("man1_" + id);
            root.transform.SetParent(parent, false);
            root.transform.localPosition = new Vector3(AreaStartX(index), 0f, 0f);
            WidthMarker(root.transform, AreaWidth);

            float from = index > 0 ? -GroundOverlap : 0f;
            float to = index < AreaIds.Length - 1 ? AreaWidth + GroundOverlap : AreaWidth;
            ArtAreaBuilder.CreateGround(root.transform, ArtAreaBuilder.Load($"{ArtAreaBuilder.Man1}/Ground/man1_{id}_dat.png"),
                from, to, true);
            // The painting holds the trees, houses and props.
            ArtAreaBuilder.CreateGroundFringe(root.transform, 0f, AreaWidth, windGrass, 100 + index);
            return root;
        }

        private static GameObject BuildJoint(Transform parent, int joint, Material windGrass)
        {
            var root = new GameObject("man1_" + JointId(joint));
            root.transform.SetParent(parent, false);
            root.transform.localPosition = new Vector3(JointStartX(joint), 0f, 0f);
            WidthMarker(root.transform, JointWidth);

            // Feathered strip drawn over the two area grounds that run under its ends.
            ArtAreaBuilder.CreateGround(root.transform, ArtAreaBuilder.Load($"{ArtAreaBuilder.Man1}/Ground/man1_{JointId(joint)}_dat.png"),
                0f, JointWidth, true, ArtAreaBuilder.OrderGround + 1, "L4_DatNoi");
            ArtAreaBuilder.CreateGroundFringe(root.transform, 0f, JointWidth, windGrass, 200 + joint);
            return root;
        }
    }
}
