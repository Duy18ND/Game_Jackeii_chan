using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace HacHo.Editor
{
    /// <summary>M6: joins Lam's flashback (M6LamBuilder) to menus, story, sound and the course of the game.</summary>
    public static partial class M0SceneBuilder
    {
        private const string Flashback = "hoi_tuong_lam";

        [MenuItem("HacHo/M6/Dựng hồi tưởng của Lam (HoiTuong_Lam)", priority = 2)]
        public static void BuildFlashbackStage()
        {
            M6LamBuilder.BuildFlashbackScene(); // leaves the scene open
            var director = Object.FindAnyObjectByType<FlashbackDirector>();
            if (director == null) return;

            Scene scene = director.gameObject.scene;
            foreach (GameObject old in scene.GetRootGameObjects())
            {
                if (old.name == "StageMenus" || old.name == "StageFlow" || old.name == "Audio" || old.name == "Vfx") Object.DestroyImmediate(old);
            }

            director.SetSequences(LoadSequence("hoi_tuong_mo_dau"), LoadSequence("hoi_tuong_ket"));
            director.GetComponent<M0HudAndDebugUI>().SetPlayerLabel("LAM");

            // The director plays its own panels, so the flow gets no story player.
            StageMenus menus = M3UiBuilder.BuildInto(null, 0f, Flashback);
            new GameObject("StageFlow").AddComponent<StageFlow>().Configure(Flashback, null, null, menus, null, null, director,
                new[] { "lam", "ong_hac_ho" });

            AddPresentation(new StageCore { scene = scene });
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
        }
    }
}
