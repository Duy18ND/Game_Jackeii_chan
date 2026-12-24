using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace HacHo.Editor
{
    /// <summary>
    /// Builds the art-review scene of the sới vật area of level 1 (Scenes/Art_SoiVat.unity) from the
    /// HD map art in Art/MapHD/Man1 (full-size Flow originals, PPU 56, see Tools/pixel/hd.py; the user chose
    /// it over the 8-colour pixel set on 23/12/2026). World sizes are the pixel set's: 1 unit = 16 px of
    /// the old 384 x 216 frame. Idempotent: every run makes the scene from scratch,
    /// so hand edits inside it are lost; tune the numbers here instead.
    /// Layers, back to front (Default sorting layer, orders below; no ProjectSettings change):
    ///   sky (camera colour, paper) · mountains (parallax 0.9, loop) · clouds (0.95 + drift)
    ///   · far layer (0.7, loop) · mid trees (0.3, wind) · props (world) · ground strip (Tiled sprite)
    ///   · front grass (wind) · cotton-tree petals (particles, max 30).
    /// Moving scenery: 3 HacHo/WindSway materials (trees, grass, flags) driven by one WindController,
    /// lantern on PendulumSway, birds on SpriteFlipbook. Camera = same framing as Man1_HaDe, walked by
    /// ArtPreviewPan in Play mode, no Pixel Perfect Camera (smooth sub-pixel motion for the HD art).
    /// A 1 x 3 unit block (Trường, 48 px) stands in the arena for scale.
    /// No player, enemies or arena walls: gameplay stays in Man1_HaDe.
    /// </summary>
    [InitializeOnLoad]
    public static class ArtAreaBuilder
    {
        // Bump when the layout changes: the scene is rebuilt once, in the background, after the next compile.
        private const string AutoBuildPrefKey = "HacHo_Art_SoiVat_AutoBuild";
        private const string AutoBuildVersion = "soi_vat_hd3"; // hd3: grass fringe along the ground edge; // hd2: props sunk into the soil edge, Flow star removed

        public const string ScenePath = "Assets/_Project/Scenes/Art_SoiVat.unity";
        internal const string Man1 = "Assets/_Project/Art/MapHD/Man1";
        private const string PixelMan1 = "Assets/_Project/Art/Map/Man1"; // old pixel set, only for the tile menu
        internal const string MaterialsDir = "Assets/_Project/Art/Materials";
        private const string TilesDir = "Assets/_Project/Art/Tiles/Man1";
        private const string WhiteSpritePath = "Assets/_Project/Art/Sprites/pixel_white.png";
        internal const string SpriteUnlitMaterialPath =
            "Packages/com.unity.render-pipelines.universal/Runtime/Materials/Sprite-Unlit-Default.mat";

        internal const float Ppu = 16f;             // world grid of the layout (1 unit = 16 px of the 384 x 216 frame)
        internal const float ArtPpu = ArtImportPostprocessor.HdPixelsPerUnit; // pixels of the HD art per unit
        internal const float GroundTuftUnits = 1f;  // grass tufts above the walk line at the top of a ground strip
        // Trees, grass and props stand this far into the soil: each HD cut-out ends in its own drawn ground stroke,
        // which then sits inside the dark top edge of the ground strip (about +0.04 to -0.18) instead of floating
        // on it (user 23/12: "cây cỏ bị cắt đứt, không liền mạch").
        internal const float StandSink = 0.2f;
        internal const float StandY = GroundY - StandSink;
        internal const float GroundY = 0f;          // walk surface (as in Man1_HaDe)
        internal const float CameraY = 4.25f;       // same framing as M0SceneBuilder
        internal const float ScreenWidth = 24f;     // 384 px / 16
        private const float AreaMinX = 0f;         // camera X range of the review walk
        private const float AreaMaxX = 48f;
        private const int GroundFromX = -16;       // ground strip span (covers the walk + one screen)
        private const int GroundToX = 72;
        internal const int GroundDepth = 5;         // collider depth under the surface (camera sees 2.5 units)

        internal const int OrderMountain = -100;
        internal const int OrderCloud = -90;
        internal const int OrderFar = -80;
        internal const int OrderTrees = -60;
        internal const int OrderGrassBack = -30;
        internal const int OrderProps = -20;
        internal const int OrderLantern = -19;
        internal const int OrderGround = 0;
        internal const int OrderScaleRef = 5;
        internal const int OrderGrassFront = 10;
        internal const int OrderPetals = 20;

        [Serializable]
        private class HookInfo
        {
            public string parent;
            public float[] hook_px;
            public float ppu;
        }

        private struct WindLook
        {
            public float maxOffset, swayHeight, curve, speed, lean;
        }

        /// <summary>Where the sới vật scenery goes. Art_SoiVat uses <see cref="ReviewLayout"/>; ArtMan1Dresser lays it
        /// along the whole of Man1_HaDe with the ring on the locked arena.</summary>
        public struct SceneryLayout
        {
            public float cameraStartX;   // camera X when the scene starts (parallax origin)
            public int groundFromX, groundToX;
            public bool groundCollider;  // false when the scene already has its own ground collider
            public float propsOffsetX;   // shifts the whole sới vật prop set
            public float spanToX;        // trees and grass repeat up to here
            public bool scaleReference;
        }

        public static SceneryLayout ReviewLayout => new SceneryLayout
        {
            cameraStartX = AreaMinX, groundFromX = GroundFromX, groundToX = GroundToX, groundCollider = true,
            propsOffsetX = 0f, spanToX = AreaMaxX, scaleReference = true,
        };

        private const float TreePatternPeriod = 52f;
        private const float GrassPatternPeriod = 56f;

        static ArtAreaBuilder()
        {
            if (Application.isBatchMode) return;
            EditorApplication.delayCall += AutoBuildOnce;
        }

        /// <summary>Builds Art_SoiVat once per AutoBuildVersion without touching the open scenes: the new
        /// scene is made additively, saved and closed. Waits while compiling, importing, playing or building.</summary>
        private static void AutoBuildOnce()
        {
            if (EditorPrefs.GetString(AutoBuildPrefKey, "") == AutoBuildVersion) return;
            if (EditorApplication.isCompiling || EditorApplication.isUpdating || BuildPipeline.isBuildingPlayer)
            {
                EditorApplication.delayCall += AutoBuildOnce;
                return;
            }

            if (EditorApplication.isPlayingOrWillChangePlaymode) return; // try again after the next reload
            for (int i = 0; i < SceneManager.sceneCount; i++)
            {
                // Unity cannot add a second untitled scene: wait until the open one is saved.
                if (string.IsNullOrEmpty(SceneManager.GetSceneAt(i).path)) return;
            }

            Build(additive: true);
            EditorPrefs.SetString(AutoBuildPrefKey, AutoBuildVersion);
        }

        [MenuItem("HacHo/Art/Dựng khu sới vật (Art_SoiVat)", priority = 100)]
        public static void BuildMenu()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            Build(additive: false);
            if (SceneView.lastActiveSceneView != null)
            {
                SceneView.lastActiveSceneView.in2DMode = true;
                SceneView.lastActiveSceneView.LookAt(new Vector3(AreaMinX, CameraY, 0f), Quaternion.identity, 9f);
                SceneView.lastActiveSceneView.Repaint();
            }
        }

        [MenuItem("HacHo/Art/Tạo tile cho mọi dải đất", priority = 110)]
        public static void BuildAllGroundTilesMenu()
        {
            ArtImportPostprocessor.ReimportOutdated();
            int n = 0;
            foreach (string path in Directory.GetFiles(PixelMan1 + "/Ground", "*.png"))
            {
                if (EnsureGroundTile(Path.GetFileNameWithoutExtension(path)) != null) n++;
            }

            AssetDatabase.SaveAssets();
            Debug.Log($"[HacHo Art] {n} tile dải đất trong {TilesDir}.");
        }

        /// <param name="additive">true: build next to the open scenes, save, close (nothing the user has open
        /// changes). false: replace the open scene with the new one, left open.</param>
        public static Scene Build(bool additive)
        {
            int reimported = ArtImportPostprocessor.ReimportOutdated();
            if (reimported > 0) Debug.Log($"[HacHo Art] Nhập lại {reimported} ảnh map theo quy tắc mới.");

            EnsureFolder(MaterialsDir);
            EnsureFolder(TilesDir);

            Scene previous = SceneManager.GetActiveScene();
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, additive ? NewSceneMode.Additive : NewSceneMode.Single);
            if (additive) SceneManager.SetActiveScene(scene);

            Camera cam = CreateCamera();
            CreateGlobalLight();

            var root = new GameObject("KhuSoiVat").transform;
            BuildSceneryInto(root, cam.transform, ReviewLayout, cam.transform);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, ScenePath);
            if (additive)
            {
                if (previous.IsValid() && previous.isLoaded) SceneManager.SetActiveScene(previous);
                EditorSceneManager.CloseScene(scene, true);
            }
            Debug.Log($"[HacHo Art] Đã dựng {ScenePath}. Bấm Play: camera tự đi qua lại, A/D để tự đi, F bật tắt FPS.");
            return scene;
        }

        /// <summary>Creates the sới vật scenery (wind, parallax layers, clouds, ground, trees, props, grass, birds,
        /// petals) under <paramref name="root"/>. Imports and materials are ensured first.</summary>
        /// <param name="petalParent">Object the petal emitter follows (the camera, or a camera-locked layer).</param>
        public static void BuildSceneryInto(Transform root, Transform cam, SceneryLayout layout, Transform petalParent)
        {
            int reimported = ArtImportPostprocessor.ReimportOutdated();
            if (reimported > 0) Debug.Log($"[HacHo Art] Nhập lại {reimported} ảnh map theo quy tắc mới.");
            EnsureFolder(MaterialsDir);
            EnsureFolder(TilesDir);

            (Material windTree, Material windGrass, Material windFlag) = EnsureWindMaterials();

            var wind = new GameObject("WindController");
            wind.transform.SetParent(root, false);
            wind.AddComponent<WindController>();

            // Mountains and far layer come from the same source image: same bottom keeps them registered.
            string farPath = Man1 + "/Far/man1_soi_vat_xa.png";
            float farBottom = GroundY - 0.25f - OpaqueBottomRow(farPath) / ArtPpu;
            CreateLoopLayer("L0_NuiChung", root, Load(Man1 + "/Far/man1_nui_chung.png"), cam, 0.9f, layout.cameraStartX, farBottom, OrderMountain);
            CreateLoopLayer("L1_PhongXa", root, Load(farPath), cam, 0.7f, layout.cameraStartX, farBottom, OrderFar);

            CreateClouds(root, cam);
            CreateGround(root, Load(Man1 + "/Ground/man1_soi_vat_dat.png"), layout.groundFromX, layout.groundToX, layout.groundCollider);
            CreateMidTrees(root, cam, windTree, layout.spanToX);
            CreateProps(root, windFlag, layout.propsOffsetX);
            CreateGrass(root, windGrass, layout.spanToX);
            CreateGroundFringe(root, layout.groundFromX, layout.groundToX, windGrass, 11);
            CreateBirds(root);
            CreatePetals(petalParent);
            if (layout.scaleReference) CreateScaleReference(root, layout.propsOffsetX);
        }

        /// <summary>The three HacHo/WindSway materials (trees, grass, flags), created or updated and saved.</summary>
        internal static (Material tree, Material grass, Material flag) EnsureWindMaterials()
        {
            EnsureFolder(MaterialsDir);
            Material tree = EnsureWindMaterial("WindSway_Cay", new WindLook { maxOffset = 0.25f, swayHeight = 7f, curve = 1.8f, speed = 1.6f, lean = 0.3f });
            Material grass = EnsureWindMaterial("WindSway_Co", new WindLook { maxOffset = 0.1875f, swayHeight = 2.5f, curve = 1.3f, speed = 2.6f, lean = 0.25f });
            Material flag = EnsureWindMaterial("WindSway_CoHoi", new WindLook { maxOffset = 0.25f, swayHeight = 10f, curve = 3f, speed = 2.2f, lean = 0.4f });
            AssetDatabase.SaveAssets();
            return (tree, grass, flag);
        }

        // ---------------------------------------------------------------- camera, light

        private static Camera CreateCamera() => CreateCamera(AreaMinX, AreaMaxX);

        /// <summary>Review camera: same framing as Man1_HaDe, walked by ArtPreviewPan between minX and maxX.</summary>
        internal static Camera CreateCamera(float minX, float maxX)
        {
            var go = new GameObject("Main Camera") { tag = "MainCamera" };
            go.transform.position = new Vector3(minX, CameraY, -10f);
            var cam = go.AddComponent<Camera>();
            go.AddComponent<AudioListener>();
            go.AddComponent<UniversalAdditionalCameraData>();

            cam.orthographic = true;
            cam.orthographicSize = 216f / 2f / Ppu; // 13.5 units high, as in Man1_HaDe
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = DongHoPalette.TrangDiep; // sky = giấy điệp, one flat colour
            cam.allowHDR = false;
            cam.allowMSAA = false;
            cam.allowDynamicResolution = false;

            go.AddComponent<ArtPreviewPan>().Configure(minX, maxX, 4f);
            return cam;
        }

        internal static void CreateGlobalLight()
        {
            var light = new GameObject("Global Light 2D").AddComponent<Light2D>();
            light.lightType = Light2D.LightType.Global;
            light.intensity = 1f;
            light.color = Color.white;
        }

        // ---------------------------------------------------------------- layers

        /// <summary>Seamless far art repeated under the camera: a Tiled sprite wide enough for one screen on
        /// each side of a repeat, moved by ParallaxLayer in whole repeats.</summary>
        internal static void CreateLoopLayer(string name, Transform parent, Sprite sprite, Transform cam, float factor, float startX, float bottomY, int order)
        {
            if (sprite == null) return;
            var layer = new GameObject(name);
            layer.transform.SetParent(parent, false);
            layer.transform.position = new Vector3(startX, bottomY, 0f);
            float loop = sprite.rect.width / sprite.pixelsPerUnit;
            AddParallax(layer, cam, factor, loop);

            var sr = NewRenderer("Art", layer.transform, sprite, Vector2.zero, order);
            sr.drawMode = SpriteDrawMode.Tiled;
            sr.tileMode = SpriteTileMode.Continuous;
            sr.size = new Vector2(loop * 2f + ScreenWidth, sprite.rect.height / sprite.pixelsPerUnit);
        }

        internal static void CreateClouds(Transform parent, Transform cam)
        {
            // (sprite, x, y, drift units/s). Parallax 0.95: almost glued to the sky; loop 60 so each
            // cloud comes back every couple of screens.
            var clouds = new (string file, float x, float y, float drift)[]
            {
                ("dong_may_04", -4f, 9.5f, 0.25f),
                ("dong_may_02", 14f, 10.75f, 0.18f),
                ("dong_may_01", 33f, 8.75f, 0.3f),
            };
            var group = new GameObject("L0b_May").transform;
            group.SetParent(parent, false);
            foreach (var c in clouds)
            {
                Sprite s = Load($"{Man1}/Dong/dong_may/{c.file}.png");
                if (s == null) continue;
                var go = new GameObject(c.file);
                go.transform.SetParent(group, false);
                go.transform.position = new Vector3(c.x, c.y, 0f);
                AddParallax(go, cam, 0.95f, 60f, c.drift);
                NewRenderer("Art", go.transform, s, Vector2.zero, OrderCloud);
            }
        }

        /// <summary>The seamless ground strip repeated along x (Tiled sprite, pivot Bottom Center), placed so its walk
        /// line (<see cref="GroundTuftUnits"/> below the top) is at <see cref="GroundY"/>. Optional box collider
        /// on the Ground layer with its top on the walk line.</summary>
        internal static GameObject CreateGround(Transform parent, Sprite strip, float fromX, float toX, bool withCollider,
            int order = OrderGround, string name = "L4_Dat")
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            int groundLayer = LayerMask.NameToLayer("Ground");
            if (groundLayer >= 0) go.layer = groundLayer;
            float height = strip != null ? strip.rect.height / strip.pixelsPerUnit : GroundTuftUnits + GroundDepth;
            float walkLine = height - GroundTuftUnits; // above the pivot
            go.transform.localPosition = new Vector3((fromX + toX) * 0.5f, GroundY - walkLine, 0f);

            if (withCollider)
            {
                var box = go.AddComponent<BoxCollider2D>(); // no Rigidbody2D: a static collider
                box.size = new Vector2(toX - fromX, GroundDepth);
                box.offset = new Vector2(0f, walkLine - GroundDepth * 0.5f);
            }

            if (strip == null) return go;
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = strip;
            sr.sortingOrder = order;
            sr.drawMode = SpriteDrawMode.Tiled;
            sr.tileMode = SpriteTileMode.Continuous;
            sr.size = new Vector2(toX - fromX, height);
            return go;
        }

        private static void CreateMidTrees(Transform parent, Transform cam, Material wind, float spanToX)
        {
            // Parallax 0.3: slower than the arena, so they read as standing behind it.
            var layer = new GameObject("L2_CayGiua");
            layer.transform.SetParent(parent, false);
            AddParallax(layer, cam, 0.3f);

            var trees = new (string file, float x, bool flip)[]
            {
                ("dong_cay_01", -9f, false),   // bụi tre
                ("dong_cay_04", -3f, false),   // cau
                ("dong_cay_03", 6f, false),    // gạo
                ("dong_cay_01", 15f, true),
                ("dong_cay_05", 22f, false),   // chuối
                ("dong_cay_04", 29f, true),
                ("dong_cay_01", 36f, false),
                ("dong_cay_03", 43f, true),
            };
            // A tree at x is on screen while the camera is near x / 0.7, so the pattern repeats to 0.7 * span + a screen.
            float treesToX = spanToX * 0.7f + ScreenWidth;
            for (float shift = 0f; shift == 0f || trees[0].x + shift <= treesToX; shift += TreePatternPeriod)
            {
                foreach (var t in trees)
                {
                    if (shift > 0f && t.x + shift > treesToX) continue;
                    Sprite s = Load($"{Man1}/Dong/dong_cay/{t.file}.png");
                    var sr = NewRenderer(t.file, layer.transform, s, new Vector2(t.x + shift, StandY), OrderTrees, wind);
                    if (sr != null) sr.flipX = t.flip;
                }
            }
        }

        internal static void CreateProps(Transform parent, Material windFlag, float offsetX)
        {
            var layer = new GameObject("L3_DoVat").transform;
            layer.SetParent(parent, false);
            layer.localPosition = new Vector3(Snap(offsetX), 0f, 0f);
            string props = Man1 + "/Props/man1_soi_vat_do_vat/man1_soi_vat_do_vat_";
            string coHoi = Man1 + "/Dong/dong_co_hoi/dong_co_hoi_";

            // Sới vật: flag poles at both ends, fences around the ring, the drum, a bench, a haystack.
            NewRenderer("CotCo_Trai", layer, Load(props + "01.png"), new Vector2(1f, StandY), OrderProps, windFlag);
            NewRenderer("HangRao_1", layer, Load(props + "02.png"), new Vector2(7f, StandY), OrderProps);
            NewRenderer("Trong", layer, Load(props + "03.png"), new Vector2(13f, StandY), OrderProps);
            NewRenderer("CoVuong", layer, Load(coHoi + "02.png"), new Vector2(18.5f, StandY), OrderProps - 1, windFlag);
            NewRenderer("HangRao_2", layer, Load(props + "02.png"), new Vector2(31f, StandY), OrderProps);
            NewRenderer("Ghe", layer, Load(props + "04.png"), new Vector2(36f, StandY), OrderProps);
            NewRenderer("DongRom", layer, Load(props + "05.png"), new Vector2(42f, StandY), OrderProps);
            NewRenderer("CotCo_Phai", layer, Load(coHoi + "01.png"), new Vector2(48f, StandY), OrderProps - 1, windFlag);
            NewRenderer("DayDen", layer, Load(coHoi + "05.png"), new Vector2(-6f, StandY), OrderProps);

            // Lantern gallows: the lantern is a separate sprite (pivot = hook) so it can swing.
            const string lanternPath = Man1 + "/Dong/dong_den_long_treo/dong_den_long_treo_01";
            Vector2 gallowsAt = new Vector2(25f, StandY);
            NewRenderer("GiaTreoDen", layer, Load(coHoi + "04.png"), gallowsAt, OrderProps);
            var info = LoadHook(lanternPath + ".json");
            Sprite lanternSprite = Load(lanternPath + ".png");
            if (info != null && lanternSprite != null)
            {
                float hookPpu = info.ppu > 0f ? info.ppu : Ppu; // pixel-set json has no ppu
                Vector2 hook = gallowsAt + new Vector2(info.hook_px[0], info.hook_px[1]) / hookPpu;
                var lantern = NewRenderer("DenLong", layer, lanternSprite, hook, OrderLantern);
                var sway = lantern.gameObject.AddComponent<PendulumSway>();
                SetSerialized(sway, "snapToWholeDegrees", false); // smooth swing for the HD art
            }
        }

        private static void CreateGrass(Transform parent, Material wind, float spanToX)
        {
            var layer = new GameObject("L5_Co").transform;
            layer.SetParent(parent, false);
            // (sprite, x, in front of the characters?)
            var grass = new (string file, float x, bool front)[]
            {
                ("dong_co_08", -2f, false), ("dong_co_10", 4f, true), ("dong_co_13", 10f, false),
                ("dong_co_09", 16f, false), ("dong_co_12", 20.5f, true), ("dong_co_08", 28f, false),
                ("dong_co_11", 33.5f, true), ("dong_co_10", 39f, false), ("dong_co_09", 45f, true),
                ("dong_co_12", 51f, false),
            };
            float grassToX = spanToX + ScreenWidth * 0.5f;
            for (float shift = 0f; shift == 0f || grass[0].x + shift <= grassToX; shift += GrassPatternPeriod)
            {
                foreach (var g in grass)
                {
                    if (shift > 0f && g.x + shift > grassToX) continue;
                    NewRenderer(g.file, layer, Load($"{Man1}/Dong/dong_co/{g.file}.png"), new Vector2(g.x + shift, StandY),
                        g.front ? OrderGrassFront : OrderGrassBack, wind);
                }
            }
        }

        internal const int OrderFringe = OrderGround + 2; // over the ground's top contour, under the fighters (5+)
        private const float FringeSink = 0.3f;            // tuft bases go under the black walk-line contour

        /// <summary>A loose row of small tufts, single blades and the odd shrub along the ground's top edge, drawn over the
        /// ground's contour. It hides the straight cut where trees, grass and the far layer meet the ground, so nothing
        /// looks sliced off. Deterministic per <paramref name="seed"/>.</summary>
        internal static void CreateGroundFringe(Transform parent, float fromX, float toX, Material wind, int seed)
        {
            string co = Man1 + "/Dong/dong_co/dong_co_";
            string noi = Man1 + "/Props/man1_do_vat_noi/man1_do_vat_noi_";
            Sprite tuft = Load(co + "06.png"), bigTuft = Load(co + "07.png"), shrub = Load(noi + "06.png");
            var blades = new Sprite[5];
            for (int i = 0; i < blades.Length; i++) blades[i] = Load($"{co}0{i + 1}.png");
            if (tuft == null) return;

            var layer = new GameObject("L4b_CoMepDat").transform;
            layer.SetParent(parent, false);
            var rng = new System.Random(seed);
            float nextShrub = fromX + 3f + (float)rng.NextDouble() * 6f;
            int n = 0;
            for (float x = fromX + 0.3f; x < toX - 0.3f; x += 0.55f + (float)rng.NextDouble() * 0.6f)
            {
                double pick = rng.NextDouble();
                Sprite s;
                if (shrub != null && x >= nextShrub)
                {
                    s = shrub;
                    nextShrub = x + 7f + (float)rng.NextDouble() * 6f;
                }
                else if (pick < 0.45) s = tuft;
                else if (pick < 0.62) s = bigTuft;
                else if (pick < 0.9) s = blades[rng.Next(blades.Length)];
                else continue; // a gap now and then keeps the row from reading as a hedge

                if (s == null) continue;
                SpriteRenderer sr = NewRenderer($"Co_{n++}", layer, s, new Vector2(x, GroundY - FringeSink), OrderFringe, wind);
                if (sr != null) sr.flipX = rng.Next(2) == 0;
            }
        }

        internal static void CreateBirds(Transform parent)
        {
            // Small resamples (24 px, half of Truong). The art faces left; SpriteFlipbook turns it to its drift.
            Sprite up = Load(Man1 + "/Dong/dong_hat/dong_hat_06_nho.png");
            Sprite down = Load(Man1 + "/Dong/dong_hat/dong_hat_07_nho.png");
            if (up == null || down == null) return;
            var layer = new GameObject("L0c_Chim").transform;
            layer.SetParent(parent, false);
            // One with the wind (right), one against it (left, slower); each faces the way it flies.
            var birds = new (Vector2 at, Vector2 drift)[] { (new Vector2(-6f, 9f), new Vector2(1.6f, 0.04f)), (new Vector2(40f, 10.25f), new Vector2(-1.1f, 0f)) };
            for (int i = 0; i < birds.Length; i++)
            {
                var sr = NewRenderer("Chim_" + (i + 1), layer, up, birds[i].at, OrderCloud + 1);
                var flip = sr.gameObject.AddComponent<SpriteFlipbook>();
                var so = new SerializedObject(flip);
                SerializedProperty frames = so.FindProperty("frames");
                frames.arraySize = 2;
                frames.GetArrayElementAtIndex(0).objectReferenceValue = up;
                frames.GetArrayElementAtIndex(1).objectReferenceValue = down;
                so.FindProperty("framesPerSecond").floatValue = 6f;
                so.FindProperty("driftVelocity").vector2Value = birds[i].drift;
                so.FindProperty("wrapDistance").floatValue = 70f;
                so.FindProperty("artFacesRight").boolValue = false;
                so.ApplyModifiedPropertiesWithoutUndo();
            }
        }

        /// <summary>Cotton-tree (hoa gạo) petals drifting down across the screen. Child of the camera so they
        /// always fall in view, simulated in world space so they do not slide with it. At most 30.</summary>
        internal static void CreatePetals(Transform cam)
        {
            Sprite petal = Load(Man1 + "/Dong/dong_hat/dong_hat_03_nho.png"); // 28 px HD = 0.5 unit
            if (petal == null) return;

            var go = new GameObject("Particle_HoaGao");
            go.transform.SetParent(cam, false);
            // Wind blows to the right (WindSway leans +x, clouds drift +x): spawn a little upwind.
            go.transform.localPosition = new Vector3(-3f, 7.5f, 10f);

            var ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = ps.main;
            main.maxParticles = 30;
            main.duration = 10f;
            main.loop = true;
            main.prewarm = true;
            main.startLifetime = new ParticleSystem.MinMaxCurve(9f, 12f);
            main.startSpeed = 0f;
            main.startSize = new ParticleSystem.MinMaxCurve(0.4f, 0.5f); // ~ the sprite's own 0.5 unit
            main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
            main.gravityModifier = 0.015f;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.scalingMode = ParticleSystemScalingMode.Hierarchy;

            var emission = ps.emission;
            emission.rateOverTime = 2.5f;

            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(ScreenWidth + 8f, 0.5f, 0.1f);

            var vel = ps.velocityOverLifetime;
            vel.enabled = true;
            vel.space = ParticleSystemSimulationSpace.World;
            vel.x = new ParticleSystem.MinMaxCurve(0.3f, 0.9f); // downwind
            vel.y = new ParticleSystem.MinMaxCurve(-0.6f, -0.35f);
            vel.z = new ParticleSystem.MinMaxCurve(0f, 0f);

            var rot = ps.rotationOverLifetime;
            rot.enabled = true;
            rot.z = new ParticleSystem.MinMaxCurve(-1.2f, 1.2f);

            var noise = ps.noise;
            noise.enabled = true;
            noise.strength = 0.35f;
            noise.frequency = 0.3f;

            var sheet = ps.textureSheetAnimation;
            sheet.enabled = true;
            sheet.mode = ParticleSystemAnimationMode.Sprites;
            sheet.AddSprite(petal); // Sprites mode needs every sprite on one texture: petals only

            var renderer = go.GetComponent<ParticleSystemRenderer>();
            renderer.renderMode = ParticleSystemRenderMode.Billboard;
            renderer.sharedMaterial = AssetDatabase.LoadAssetAtPath<Material>(SpriteUnlitMaterialPath);
            renderer.sortingOrder = OrderPetals;
            ps.Play();
        }

        internal static void CreateScaleReference(Transform parent, float offsetX)
        {
            Sprite white = Load(WhiteSpritePath);
            if (white == null) return;
            var go = new GameObject("ThuocDo_Truong_48px");
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3(21.5f + offsetX, GroundY + 1.5f, 0f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = white;
            sr.color = DongHoPalette.NauDat;
            sr.sortingOrder = OrderScaleRef;
            // pixel_white is imported by M0SceneBuilder; scale it to exactly 1 x 3 units whatever its PPU.
            Vector2 size = white.bounds.size;
            go.transform.localScale = new Vector3(1f / size.x, 3f / size.y, 1f);
        }

        // ---------------------------------------------------------------- assets

        private static Material EnsureWindMaterial(string name, WindLook look)
        {
            Shader shader = Shader.Find("HacHo/WindSway");
            if (shader == null)
            {
                Debug.LogError("[HacHo Art] Không tìm thấy shader HacHo/WindSway (Art/Shaders/WindSway.shader). Cây, cỏ, cờ sẽ đứng yên.");
                return null;
            }

            string path = $"{MaterialsDir}/{name}.mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                mat = new Material(shader);
                AssetDatabase.CreateAsset(mat, path);
            }

            mat.shader = shader;
            mat.SetFloat("_MaxOffset", look.maxOffset);
            mat.SetFloat("_SwayHeight", look.swayHeight);
            mat.SetFloat("_Curve", look.curve);
            mat.SetFloat("_Speed", look.speed);
            mat.SetFloat("_Lean", look.lean);
            mat.SetFloat("_PixelSnap", 0f); // HD art: smooth sway
            mat.SetFloat("_PixelsPerUnit", ArtPpu);
            EditorUtility.SetDirty(mat);
            return mat;
        }

        /// <summary>One GroundStripTile per strip, holding its 16 px slices in row order (row 0 = tufts).</summary>
        public static GroundStripTile EnsureGroundTile(string baseName)
        {
            string texPath = $"{PixelMan1}/Ground/{baseName}.png";
            if (!ArtImportPostprocessor.TryReadPngSize(texPath, out int w, out int h))
            {
                Debug.LogError($"[HacHo Art] Thiếu dải đất {texPath}. Chạy Tools/pixel/export_to_unity.py.");
                return null;
            }

            int cols = w / ArtImportPostprocessor.TileSize;
            int rows = h / ArtImportPostprocessor.TileSize;
            var byName = new Dictionary<string, Sprite>();
            foreach (Object o in AssetDatabase.LoadAllAssetsAtPath(texPath))
            {
                if (o is Sprite s) byName[s.name] = s;
            }

            var slices = new Sprite[cols * rows];
            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    if (!byName.TryGetValue(ArtImportPostprocessor.TileName(baseName, r, c), out Sprite s))
                    {
                        Debug.LogError($"[HacHo Art] {texPath} chưa được cắt ô 16 px (thiếu {ArtImportPostprocessor.TileName(baseName, r, c)}). " +
                                       "Chạy HacHo > Art > Nhập lại toàn bộ ảnh map.");
                        return null;
                    }

                    slices[r * cols + c] = s;
                }
            }

            string tilePath = $"{TilesDir}/{baseName}_tile.asset";
            var tile = AssetDatabase.LoadAssetAtPath<GroundStripTile>(tilePath);
            if (tile == null)
            {
                tile = ScriptableObject.CreateInstance<GroundStripTile>();
                AssetDatabase.CreateAsset(tile, tilePath);
            }

            tile.Configure(slices, cols, rows, 1);
            EditorUtility.SetDirty(tile);
            return tile;
        }

        internal static SpriteRenderer NewRenderer(string name, Transform parent, Sprite sprite, Vector2 position, int order, Material material = null)
        {
            if (sprite == null) return null;
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            // Local to the parent layer: parallax layers, clouds and the shifted prop set place children relative to themselves.
            go.transform.localPosition = new Vector3(Snap(position.x), Snap(position.y), 0f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = order;
            if (material != null) sr.sharedMaterial = material;
            return sr;
        }

        private static float Snap(float v) => Mathf.Round(v * ArtPpu) / ArtPpu;

        /// <summary>ParallaxLayer without pixel snapping (the HD scenery runs on a camera that is not pixel perfect).</summary>
        public static void AddParallax(GameObject go, Transform cam, float factor, float loop = 0f, float drift = 0f)
        {
            var parallax = go.AddComponent<ParallaxLayer>();
            parallax.Configure(cam, factor, loop, drift);
            SetSerialized(parallax, "snapToPixel", false); // the camera is not pixel perfect any more
        }

        internal static void SetSerialized(Object target, string property, bool value)
        {
            var so = new SerializedObject(target);
            SerializedProperty p = so.FindProperty(property);
            if (p == null)
            {
                Debug.LogError($"[HacHo Art] {target.GetType().Name} không có trường {property}.");
                return;
            }

            p.boolValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        internal static Sprite Load(string path)
        {
            var s = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (s == null) Debug.LogWarning($"[HacHo Art] Thiếu sprite {path}");
            return s;
        }

        private static HookInfo LoadHook(string path)
        {
            var text = AssetDatabase.LoadAssetAtPath<TextAsset>(path);
            if (text == null)
            {
                Debug.LogWarning($"[HacHo Art] Thiếu {path} (vị trí móc đèn lồng, do pixelize.py ghi).");
                return null;
            }

            var info = JsonUtility.FromJson<HookInfo>(text.text);
            return info != null && info.hook_px != null && info.hook_px.Length == 2 ? info : null;
        }

        /// <summary>Pixels from the image bottom to its lowest opaque pixel.</summary>
        internal static int OpaqueBottomRow(string path)
        {
            var tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            try
            {
                if (!tex.LoadImage(File.ReadAllBytes(path))) return 0;
                Color32[] px = tex.GetPixels32();
                int w = tex.width;
                for (int y = 0; y < tex.height; y++)
                {
                    for (int x = 0; x < w; x++)
                    {
                        if (px[y * w + x].a > 0) return y;
                    }
                }

                return 0;
            }
            finally
            {
                Object.DestroyImmediate(tex);
            }
        }

        internal static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            string parent = Path.GetDirectoryName(path)?.Replace('\\', '/');
            if (!string.IsNullOrEmpty(parent)) EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
        }

        // ---------------------------------------------------------------- batch check

        /// <summary>
        /// Batchmode entry (Unity closed): builds the scene, checks the WindSway shader compiled, renders the
        /// camera at a few X positions into one PNG, exits with 0 if all is fine.
        ///   Unity.exe -batchmode -projectPath . -executeMethod HacHo.Editor.ArtAreaBuilder.BuildAndCaptureBatch
        ///             -artCaptureOut C:/path/capture.png -logFile C:/path/log.txt
        /// </summary>
        public static void BuildAndCaptureBatch()
        {
            int exit = 0;
            try
            {
                Build(additive: false);
                Shader shader = Shader.Find("HacHo/WindSway");
                if (shader == null || ShaderUtil.ShaderHasError(shader))
                {
                    exit = 2;
                    Debug.LogError("[HacHo Art] WindSway shader lỗi hoặc không có.");
                    if (shader != null)
                    {
                        foreach (ShaderMessage m in ShaderUtil.GetShaderMessages(shader))
                            Debug.LogError($"[HacHo Art] shader: {m.message} (line {m.line})");
                    }
                }
                else
                {
                    Debug.Log("[HacHo Art] WindSway shader biên dịch OK.");
                }

                string outPath = ArgValue("-artCaptureOut");
                if (!string.IsNullOrEmpty(outPath)) Capture(outPath, new[] { 0f, 12f, 20f });
            }
            catch (Exception e)
            {
                Debug.LogException(e);
                exit = 1;
            }

            EditorApplication.Exit(exit);
        }

        internal static void Capture(string outPath, float[] cameraXs)
        {
            Camera cam = Camera.main;
            // One screen at the art's own resolution (24 x 13.5 units at 56 px per unit).
            int w = Mathf.RoundToInt(ScreenWidth * ArtPpu), h = Mathf.RoundToInt(cam.orthographicSize * 2f * ArtPpu);
            var rt = new RenderTexture(w, h, 24, RenderTextureFormat.ARGB32);
            var sheet = new Texture2D(w, h * cameraXs.Length, TextureFormat.RGBA32, false);
            var shot = new Texture2D(w, h, TextureFormat.RGBA32, false);
            Vector3 start = cam.transform.position;
            try
            {
                cam.targetTexture = rt;
                for (int i = 0; i < cameraXs.Length; i++)
                {
                    cam.transform.position = new Vector3(cameraXs[i], start.y, start.z);
                    cam.Render();
                    RenderTexture.active = rt;
                    shot.ReadPixels(new Rect(0, 0, w, h), 0, 0);
                    shot.Apply();
                    sheet.SetPixels(0, h * (cameraXs.Length - 1 - i), w, h, shot.GetPixels());
                }

                sheet.Apply();
                File.WriteAllBytes(outPath, sheet.EncodeToPNG());
                Debug.Log($"[HacHo Art] Ảnh chụp: {outPath}");
            }
            finally
            {
                RenderTexture.active = null;
                cam.targetTexture = null;
                cam.transform.position = start;
                Object.DestroyImmediate(rt);
                Object.DestroyImmediate(sheet);
                Object.DestroyImmediate(shot);
            }
        }

        internal static string ArgValue(string name)
        {
            string[] args = Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length - 1; i++)
            {
                if (args[i] == name) return args[i + 1];
            }

            return null;
        }
    }
}
