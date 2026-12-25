using System.IO;
using UnityEditor;
using UnityEngine;

namespace HacHo.Editor
{
    /// <summary>
    /// M2-01/02/08: creates the weapon and special-move assets and wires them into the grey-box scene.
    /// Called by M0SceneBuilder, whose build version triggers the automatic run.
    /// Numbers marked "Đề xuất" are not in the GDD and are meant to be tuned by playing.
    /// </summary>
    internal static class M2DataBuilder
    {
        private const string WeaponsDir = "Assets/_Project/Data/Weapons";
        private const string MovesDir = "Assets/_Project/Data/Moves";

        // Đề xuất: a weapon hitbox starts this far in front of the fighter's centre and ends at the weapon's reach.
        private const float HitboxNearEdge = 0.4f;

        internal struct Content
        {
            public WeaponDef gayTre;
            public WeaponDef con;
            public WeaponDef xich;
            public WeaponDef dao;
            public SpecialMoveDef hoXuatSon;
            public SpecialMoveDef hoKhieu;
            public SpecialMoveDef hoViTao;
            public SpecialMoveDef hoTrao;
            public SpecialMoveDef hoPhuc;
        }

        internal static Content EnsureAll()
        {
            // Reach, light/heavy damage and durability: GDD v2 §8. Frames, knockback and colours: Đề xuất.
            var content = new Content
            {
                gayTre = EnsureWeapon("gay_tre", "Gậy tre", "Tầm xa, quét được đám đông", "Yếu khi bị áp sát",
                    reach: 2.0f, durability: 20, lightDamage: 5, heavyDamage: 10,
                    lightFrames: new Vector3Int(6, 4, 12), heavyFrames: new Vector3Int(12, 5, 18),
                    kind: AttackDeliveryKind.AreaOfEffect, breaksGuard: false, mode: WeaponThrowMode.Throw,
                    color: DongHoPalette.VangHoaHoe, visualSize: new Vector2(1.9f, 0.14f)),

                con = EnsureWeapon("con", "Côn", "Đòn nặng, phá thế đỡ", "Chậm",
                    reach: 1.6f, durability: 25, lightDamage: 6, heavyDamage: 18,
                    lightFrames: new Vector3Int(10, 4, 18), heavyFrames: new Vector3Int(20, 5, 28),
                    kind: AttackDeliveryKind.DirectMelee, breaksGuard: true, mode: WeaponThrowMode.Throw,
                    color: DongHoPalette.DenThan, visualSize: new Vector2(1.5f, 0.22f)),

                xich = EnsureWeapon("xich", "Xích", "Kéo địch lại gần để vật", "Dễ bị hóa giải",
                    reach: 3.0f, durability: 18, lightDamage: 4, heavyDamage: 6,
                    lightFrames: new Vector3Int(8, 4, 16), heavyFrames: new Vector3Int(14, 5, 22),
                    kind: AttackDeliveryKind.DirectMelee, breaksGuard: false, mode: WeaponThrowMode.Pull,
                    color: DongHoPalette.XanhCham, visualSize: new Vector2(1.4f, 0.08f)),

                dao = EnsureWeapon("dao", "Đao", "Sát thương cao", "Không vào thế vật khi đang cầm",
                    reach: 1.3f, durability: 15, lightDamage: 8, heavyDamage: 20,
                    lightFrames: new Vector3Int(5, 3, 11), heavyFrames: new Vector3Int(12, 4, 20),
                    kind: AttackDeliveryKind.DirectMelee, breaksGuard: false, mode: WeaponThrowMode.Throw,
                    color: DongHoPalette.DoSon, visualSize: new Vector2(0.95f, 0.18f))
            };

            // GDD v2 §7.2: names, 1 segment, inputs, Hổ Khiếu range 3. Damage, frames, knockback, lunge: Đề xuất.
            AttackDef xuatSon = M0SceneBuilder.EnsureAttack("Attack_ho_xuat_son", "ho_xuat_son", "Hổ Xuất Sơn", AttackHeight.Giua,
                14, 10, 6, 18, 8f, 0.55f, true, true, false, 8, 0.14f,
                new Vector2(1.6f, 1.1f), new Vector2(1.2f, 1.7f), directory: MovesDir, overwrite: false);
            AttackDef khieu = M0SceneBuilder.EnsureAttack("Attack_ho_khieu", "ho_khieu", "Hổ Khiếu", AttackHeight.Giua,
                10, 14, 8, 22, 10f, 0.6f, true, true, false, 6, 0.16f,
                new Vector2(2.6f, 2.4f), new Vector2(1.7f, 1.5f), AttackDeliveryKind.AreaOfEffect, MovesDir, overwrite: false);

            content.hoXuatSon = EnsureMove("ho_xuat_son", "Hổ Xuất Sơn", "trang_1", SpecialMoveInput.Neutral, xuatSon, 7f);
            content.hoKhieu = EnsureMove("ho_khieu", "Hổ Khiếu", "trang_4", SpecialMoveInput.Back, khieu, 0f);

            // GDD v2 §7.2: names, inputs, cost; Vĩ Tảo sweeps low, Trảo breaks guard. Numbers: Đề xuất.
            AttackDef viTao = M0SceneBuilder.EnsureAttack("Attack_ho_vi_tao", "ho_vi_tao", "Hổ Vĩ Tảo", AttackHeight.Thap,
                12, 10, 5, 20, 6f, 0.65f, true, false, true, 6, 0.12f,
                new Vector2(2.2f, 0.7f), new Vector2(1.2f, 0.45f), AttackDeliveryKind.AreaOfEffect, MovesDir, overwrite: false);
            AttackDef trao = M0SceneBuilder.EnsureAttack("Attack_ho_trao", "ho_trao", "Hổ Trảo", AttackHeight.Giua,
                14, 12, 4, 18, 4f, 0.5f, true, true, false, 8, 0.12f,
                new Vector2(1.3f, 1.0f), new Vector2(1.1f, 1.8f), directory: MovesDir, overwrite: false);
            AttackDef phuc = M0SceneBuilder.EnsureAttack("Attack_ho_phuc", "ho_phuc", "Hổ Phục", AttackHeight.Giua,
                16, 4, 5, 16, 8f, 0.6f, true, true, false, 8, 0.14f,
                new Vector2(1.6f, 1.4f), new Vector2(1.1f, 1.5f), directory: MovesDir, overwrite: false);

            content.hoViTao = EnsureMove("ho_vi_tao", "Hổ Vĩ Tảo", "trang_2", SpecialMoveInput.Down, viTao, 0f);
            content.hoTrao = EnsureMove("ho_trao", "Hổ Trảo", "trang_3", SpecialMoveInput.Forward, trao, 3f);
            content.hoPhuc = EnsureMove("ho_phuc", "Hổ Phục", "trang_5", SpecialMoveInput.Counter, phuc, 0f, costSegments: 0);
            return content;
        }

        internal static void AddToTruong(GameObject truong, Sprite sprite, Content content)
        {
            var held = new GameObject("HeldWeapon");
            held.transform.SetParent(truong.transform.Find("Visual"), false);
            var renderer = held.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sortingOrder = 13;
            renderer.enabled = false;

            var holder = truong.AddComponent<WeaponHolder>();
            holder.Configure(truong.GetComponentInChildren<Hitbox2D>(), renderer, sprite);

            var runner = truong.AddComponent<SpecialMoveRunner>();
            // TODO(thiết kế): both pages are granted in the grey-box scene until page pickups exist.
            runner.Configure(Moves(content), new[] { "trang_1", "trang_4" });
        }

        /// <summary>All moves of the first release; each stays dead until its page is held.</summary>
        internal static SpecialMoveDef[] Moves(in Content content) =>
            new[] { content.hoXuatSon, content.hoViTao, content.hoTrao, content.hoKhieu, content.hoPhuc };

        internal static void BuildPickups(Sprite sprite, Content content)
        {
            var root = new GameObject("M2_Pickups").transform;
            BuildPickup(root, sprite, content.gayTre, new Vector2(6f, 0f));
            BuildPickup(root, sprite, content.dao, new Vector2(30f, 0f));
        }

        private static void BuildPickup(Transform parent, Sprite sprite, WeaponDef weapon, Vector2 position)
        {
            var go = new GameObject("Pickup_" + weapon.weaponId);
            go.transform.SetParent(parent, false);
            go.transform.position = position;

            var visual = new GameObject("Visual");
            visual.transform.SetParent(go.transform, false);
            var renderer = visual.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sortingOrder = 6;

            go.AddComponent<WeaponPickup2D>().Configure(weapon, 0, renderer);
        }

        private static WeaponDef EnsureWeapon(
            string id,
            string displayName,
            string strength,
            string weakness,
            float reach,
            int durability,
            int lightDamage,
            int heavyDamage,
            Vector3Int lightFrames,
            Vector3Int heavyFrames,
            AttackDeliveryKind kind,
            bool breaksGuard,
            WeaponThrowMode mode,
            Color color,
            Vector2 visualSize)
        {
            float length = reach - HitboxNearEdge;
            var size = new Vector2(length, 0.9f);
            var offset = new Vector2(HitboxNearEdge + length * 0.5f, 1.7f);

            AttackDef light = M0SceneBuilder.EnsureAttack($"Attack_{id}_nhe", $"{id}_nhe", $"{displayName} (nhẹ)", AttackHeight.Giua,
                lightDamage, lightFrames.x, lightFrames.y, lightFrames.z, 3.5f, 0.28f, false, breaksGuard, false, 4, 0f,
                size, offset, kind, WeaponsDir, overwrite: false);
            AttackDef heavy = M0SceneBuilder.EnsureAttack($"Attack_{id}_nang", $"{id}_nang", $"{displayName} (nặng)", AttackHeight.Giua,
                heavyDamage, heavyFrames.x, heavyFrames.y, heavyFrames.z, 8f, 0.5f, true, true, false, 8, 0.14f,
                size, offset, kind, WeaponsDir, overwrite: false);
            AttackDef thrown = M0SceneBuilder.EnsureAttack($"Attack_{id}_nem", $"{id}_nem", $"Ném {displayName}", AttackHeight.Giua,
                heavyDamage, 1, 1, 1, 8f, 0.5f, true, true, false, 8, 0.1f,
                new Vector2(1.0f, 0.5f), Vector2.zero, AttackDeliveryKind.ThrownWeapon, WeaponsDir, overwrite: false);

            Directory.CreateDirectory(WeaponsDir);
            string path = $"{WeaponsDir}/Weapon_{id}.asset";
            var asset = AssetDatabase.LoadAssetAtPath<WeaponDef>(path);
            bool isNew = asset == null;
            if (isNew) asset = ScriptableObject.CreateInstance<WeaponDef>();
            else return asset; // created once; later builds never overwrite Inspector tuning

            asset.weaponId = id;
            asset.displayName = displayName;
            asset.strength = strength;
            asset.weakness = weakness;
            asset.reach = reach;
            asset.maxDurability = durability;
            asset.lightAttack = light;
            asset.heavyAttack = heavy;
            asset.throwAttack = thrown;
            asset.throwMode = mode;
            asset.throwDamage = heavyDamage; // GDD v2 §8: thrown damage = the weapon's heavy attack
            asset.color = color;
            asset.visualSize = visualSize;

            if (isNew) AssetDatabase.CreateAsset(asset, path);
            else EditorUtility.SetDirty(asset);
            return asset;
        }

        private static SpecialMoveDef EnsureMove(
            string id,
            string displayName,
            string pageId,
            SpecialMoveInput input,
            AttackDef attack,
            float lungeSpeed,
            int costSegments = 1)
        {
            Directory.CreateDirectory(MovesDir);
            string path = $"{MovesDir}/Move_{id}.asset";
            var asset = AssetDatabase.LoadAssetAtPath<SpecialMoveDef>(path);
            bool isNew = asset == null;
            if (isNew) asset = ScriptableObject.CreateInstance<SpecialMoveDef>();
            else return asset; // created once; later builds never overwrite Inspector tuning

            asset.moveId = id;
            asset.displayName = displayName;
            asset.costSegments = costSegments;
            asset.requiresUnlock = true;
            asset.unlockPageId = pageId;
            asset.input = input;
            asset.attack = attack;
            asset.lungeSpeed = lungeSpeed;

            if (isNew) AssetDatabase.CreateAsset(asset, path);
            else EditorUtility.SetDirty(asset);
            return asset;
        }
    }
}
