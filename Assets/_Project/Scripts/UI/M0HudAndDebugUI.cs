using UnityEngine;
using UnityEngine.InputSystem;

namespace HacHo
{
    /// <summary>
    /// M0-09 + M1 HUD: Vietnamese HUD (HP, visible 100 Guard Stamina bar, active 3-segment Nội khí bar,
    /// Charge gauge, Grapple & Drum Cue overlay, last attack) + toggleable F1 Debug Overlay.
    /// Hidden Tâm is NEVER shown on the player HUD (GDD v2 §15.2) — only visible inside the F1 Debug Panel.
    /// </summary>
    public class M0HudAndDebugUI : MonoBehaviour
    {
        [SerializeField] private string playerLabel = "TRƯỜNG";
        [SerializeField] private HealthComponent playerHealth;
        [SerializeField] private GuardSystem playerGuard;
        [SerializeField] private InnerEnergy playerInnerEnergy;
        [SerializeField] private GrappleSystem playerGrapple;
        [SerializeField] private DifficultyConfig difficultyConfig;

        private WeaponHolder _playerWeapon;
        private string _weaponLine;
        private CoinWallet _playerWallet;
        private string _coinLine;
        private bool _showDebugPanel;
        private Texture2D _flatTex;
        private GUIStyle _labelStyle;
        private GUIStyle _smallStyle;
        private GUIStyle _buttonStyle;
        private GUIStyle _bannerStyle;
        private Font _vietnameseFont;

        public void SetPlayerLabel(string label) => playerLabel = label;

        public void Configure(
            HealthComponent health,
            GuardSystem guard,
            DifficultyConfig diffConfig,
            InnerEnergy innerEnergy = null,
            GrappleSystem grapple = null)
        {
            playerHealth = health;
            playerGuard = guard;
            difficultyConfig = diffConfig;
            playerInnerEnergy = innerEnergy;
            playerGrapple = grapple;
        }

        private void Awake()
        {
            M0DebugState.ResetOnSceneLoad();
            M0DebugState.ActiveDifficultyConfig = difficultyConfig;

            if (playerHealth != null)
            {
                if (playerInnerEnergy == null) playerInnerEnergy = playerHealth.GetComponent<InnerEnergy>();
                if (playerGrapple == null) playerGrapple = playerHealth.GetComponent<GrappleSystem>();
                _playerWeapon = playerHealth.GetComponent<WeaponHolder>();
                _playerWallet = playerHealth.GetComponent<CoinWallet>();
            }

            _flatTex = new Texture2D(1, 1);
            _flatTex.SetPixel(0, 0, Color.white);
            _flatTex.Apply();

            if (_playerWeapon != null) _playerWeapon.OnWeaponChanged += RefreshWeaponLine;
            RefreshWeaponLine();

            if (_playerWallet != null) _playerWallet.OnChanged += RefreshCoinLine;
            RefreshCoinLine(_playerWallet != null ? _playerWallet.Amount : 0);

            _vietnameseFont = Font.CreateDynamicFontFromOSFont(new[] { "Segoe UI", "Tahoma", "Arial" }, 14);
        }

        private void OnDestroy()
        {
            M0DebugState.SetSlowMotion(false);
            if (_playerWeapon != null) _playerWeapon.OnWeaponChanged -= RefreshWeaponLine;
            if (_playerWallet != null) _playerWallet.OnChanged -= RefreshCoinLine;
            if (_flatTex != null) Destroy(_flatTex);
        }

        private void RefreshCoinLine(int amount) => _coinLine = $"Tiền: {amount}";

        private void RefreshWeaponLine()
        {
            WeaponDef weapon = _playerWeapon != null ? _playerWeapon.CurrentWeapon : null;
            if (weapon == null)
            {
                _weaponLine = "Binh khí: tay không";
                return;
            }

            string durability = weapon.maxDurability > 0
                ? $"{_playerWeapon.Durability}/{weapon.maxDurability}"
                : "không gãy";
            string state = _playerWeapon.IsDrawn ? "đang cầm" : "đã cất";
            _weaponLine = $"Binh khí: {weapon.displayName} — bền {durability} ({state})";
        }

        private void Update()
        {
            Keyboard kb = Keyboard.current;
            if (kb == null) return;

            if (kb.f1Key.wasPressedThisFrame) _showDebugPanel = !_showDebugPanel;
            if (kb.f2Key.wasPressedThisFrame && playerHealth != null) playerHealth.HealFull();
            if (kb.f3Key.wasPressedThisFrame) M0DebugState.ToggleSlowMotion();
            if (kb.f4Key.wasPressedThisFrame) M0DebugState.CycleDifficulty();
            if (kb.f5Key.wasPressedThisFrame && playerInnerEnergy != null) playerInnerEnergy.FillFull();
            if (kb.hKey.wasPressedThisFrame) M0DebugState.ToggleShowHitboxes();
        }

        private void EnsureStyles()
        {
            if (_labelStyle != null) return;

            _labelStyle = new GUIStyle(GUI.skin.label)
            {
                font = _vietnameseFont,
                fontSize = 14,
                fontStyle = FontStyle.Bold,
                normal = { textColor = DongHoPalette.DenThan }
            };

            _smallStyle = new GUIStyle(GUI.skin.label)
            {
                font = _vietnameseFont,
                fontSize = 12,
                normal = { textColor = DongHoPalette.DenThan }
            };

            _buttonStyle = new GUIStyle(GUI.skin.button)
            {
                font = _vietnameseFont,
                fontSize = 12
            };

            _bannerStyle = new GUIStyle(GUI.skin.label)
            {
                font = _vietnameseFont,
                fontSize = 18,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter,
                normal = { textColor = DongHoPalette.DoSon }
            };
        }

        private void OnGUI()
        {
            EnsureStyles();
            DrawMinimalHud();
            DrawGrappleAndDrumOverlay();
            DrawControlHint();

            if (_showDebugPanel)
            {
                DrawDebugPanel();
            }
        }

        private void DrawMinimalHud()
        {
            Rect box = new Rect(14f, 14f, 365f, 178f);
            DrawBox(box, DongHoPalette.TrangDiep, DongHoPalette.DenThan);

            int hp = playerHealth != null ? playerHealth.CurrentHealth : 0;
            int maxHp = playerHealth != null ? playerHealth.MaxHealth : 100;
            float hpRatio = maxHp > 0 ? Mathf.Clamp01((float)hp / maxHp) : 0f;

            GUI.Label(new Rect(24f, 20f, 220f, 22f), $"{playerLabel} — Máu: {hp}/{maxHp}", _labelStyle);
            GUI.Label(new Rect(255f, 20f, 115f, 22f), $"Độ khó: {M0DebugState.CurrentDifficulty.ToVietnameseName()}", _smallStyle);

            // HP bar
            DrawBox(new Rect(24f, 44f, 343f, 14f), DongHoPalette.DenThan, DongHoPalette.DenThan);
            if (hpRatio > 0f)
            {
                DrawBox(new Rect(26f, 46f, 339f * hpRatio, 10f), DongHoPalette.DoSon, DongHoPalette.DoSon);
            }

            // Visible Guard Stamina bar (GDD v2 §5: 100 max)
            float gCur = playerGuard != null ? playerGuard.CurrentStamina : 100f;
            float gMax = playerGuard != null ? playerGuard.MaxStamina : 100f;
            float gRatio = playerGuard != null ? playerGuard.StaminaNormalized : 1f;
            bool guardBroken = playerGuard != null && playerGuard.IsGuardBroken;
            string guardLabel = guardBroken ? "Sức đỡ: VỠ ĐỠ!" : $"Sức đỡ: {gCur:F0}/{gMax:F0}";
            GUI.Label(new Rect(24f, 62f, 145f, 20f), guardLabel, _smallStyle);

            DrawBox(new Rect(154f, 65f, 213f, 12f), DongHoPalette.DenThan, DongHoPalette.DenThan);
            if (gRatio > 0f)
            {
                Color gColor = guardBroken ? DongHoPalette.DoSon : DongHoPalette.VangHoaHoe;
                DrawBox(new Rect(156f, 67f, 209f * gRatio, 8f), gColor, gColor);
            }

            // M1-05: Active 3-segment Nội khí bar (3 x 100 = 300)
            float qiPts = playerInnerEnergy != null ? playerInnerEnergy.CurrentPoints : 0f;
            int qiSegs = playerInnerEnergy != null ? playerInnerEnergy.FullSegments : 0;
            GUI.Label(new Rect(24f, 84f, 95f, 20f), $"Nội khí ({qiSegs}/3):", _smallStyle);
            for (int i = 0; i < 3; i++)
            {
                Rect slot = new Rect(112f + i * 40f, 87f, 34f, 12f);
                DrawBox(slot, new Color(0.85f, 0.80f, 0.70f, 1f), DongHoPalette.DenThan);

                float fill = playerInnerEnergy != null ? playerInnerEnergy.GetSegmentFill(i) : 0f;
                if (fill > 0.001f)
                {
                    Color fillColor = fill >= 0.999f ? DongHoPalette.DoSon : DongHoPalette.VangHoaHoe;
                    DrawBox(new Rect(slot.x + 2f, slot.y + 2f, (slot.width - 4f) * fill, slot.height - 4f), fillColor, fillColor);
                }
            }

            if (M0DebugState.ActiveChargeRatio > 0f)
            {
                GUI.Label(new Rect(236f, 84f, 52f, 20f), "Tụ lực:", _smallStyle);
                DrawBox(new Rect(284f, 87f, 83f, 12f), DongHoPalette.DenThan, DongHoPalette.DenThan);
                Color cColor = M0DebugState.ActiveChargeRatio >= 0.99f ? DongHoPalette.DoSon : DongHoPalette.VangHoaHoe;
                DrawBox(new Rect(286f, 89f, 79f * M0DebugState.ActiveChargeRatio, 8f), cColor, cColor);
            }
            else if (playerInnerEnergy != null)
            {
                GUI.Label(new Rect(236f, 84f, 130f, 20f), $"{qiPts:F0}/{playerInnerEnergy.MaxPoints:F0}", _smallStyle);
            }

            // Last attack / status
            GUI.Label(new Rect(24f, 108f, 345f, 20f), $"Đòn: {M0DebugState.LastAttackSummary}", _smallStyle);

            GUI.Label(new Rect(24f, 128f, 270f, 20f), _weaponLine, _smallStyle);
            GUI.Label(new Rect(298f, 128f, 72f, 20f), _coinLine, _smallStyle);

            if (!string.IsNullOrEmpty(M0DebugState.ArenaStatusText))
            {
                GUI.Label(new Rect(24f, 154f, 345f, 20f), M0DebugState.ArenaStatusText, _labelStyle);
            }
        }

        private void DrawGrappleAndDrumOverlay()
        {
            bool grappling = playerGrapple != null && playerGrapple.IsGrappling;
            DrumCueType cue = DrumCueService.Active != null ? DrumCueService.Active.ActiveCue : DrumCueType.None;

            if (!grappling && cue == DrumCueType.None) return;

            float w = 380f;
            float h = grappling ? 116f : 44f;
            float x = (Screen.width - w) * 0.5f;
            float y = 16f;

            DrawBox(new Rect(x, y, w, h), DongHoPalette.TrangDiep, DongHoPalette.DenThan);

            if (cue != DrumCueType.None)
            {
                GUI.Label(new Rect(x + 10f, y + 6f, w - 20f, 28f), $"[TRỐNG] {cue.ToShortBanner()}", _bannerStyle);
            }

            if (!grappling) return;

            float adv = playerGrapple.AdvantageNormalized;
            string modeTitle = playerGrapple.IsPlayerInitiator ? "THẾ VẬT — GHÌ BẰNG PHÍM [J]" : "BỊ NẮM — GHÌ [J] CHỜ THOÁT!";
            GUI.Label(new Rect(x + 14f, y + 36f, w - 28f, 20f), $"{modeTitle} ({adv * 100f:F0}%)", _labelStyle);

            // Advantage bar
            DrawBox(new Rect(x + 14f, y + 58f, w - 28f, 12f), DongHoPalette.DenThan, DongHoPalette.DenThan);
            Color advColor = adv >= 0.5f ? DongHoPalette.XanhLa : DongHoPalette.DoSon;
            DrawBox(new Rect(x + 16f, y + 60f, (w - 32f) * adv, 8f), advColor, advColor);

            if (playerGrapple.Phase == GrapplePhase.SapNgaWindow)
            {
                string promptTxt = playerGrapple.IsPlayerInitiator
                    ? $"BẤM ĐÚNG HƯỚNG: {playerGrapple.PromptDirection.ToVietnameseLabel()}"
                    : $"Mũi tên {playerGrapple.PromptDirection.ToVietnameseLabel()} → BẤM NGƯỢC: {playerGrapple.RequiredDirection.ToVietnameseLabel()}";
                GUI.Label(new Rect(x + 10f, y + 74f, w - 20f, 24f), promptTxt, _bannerStyle);

                float ratio = playerGrapple.SapNgaTotalSeconds > 0f
                    ? Mathf.Clamp01(playerGrapple.SapNgaRemainingSeconds / playerGrapple.SapNgaTotalSeconds)
                    : 0f;
                DrawBox(new Rect(x + 14f, y + 100f, w - 28f, 8f), DongHoPalette.DenThan, DongHoPalette.DenThan);
                DrawBox(new Rect(x + 16f, y + 102f, (w - 32f) * ratio, 4f), DongHoPalette.DoSon, DongHoPalette.DoSon);
            }
            else
            {
                GUI.Label(new Rect(x + 14f, y + 78f, w - 28f, 22f), "Đang giằng co... Bấm liên tục [J], chờ trống dồn Sắp Ngã!", _smallStyle);
            }
        }

        private void DrawControlHint()
        {
            float y = Screen.height - 34f;
            DrawBox(new Rect(14f, y, Screen.width - 28f, 24f), new Color(0.94f, 0.90f, 0.82f, 0.92f), DongHoPalette.DenThan);
            GUI.Label(
                new Rect(22f, y + 3f, Screen.width - 44f, 20f),
                "A/D: Đi | W/Space: Nhảy | S: Ngồi né Cao | J: Chuỗi / S+J Quét / Giữ J Tụ lực | K: Vật / Ném binh khí | Q: Rút, cất | I: Chiêu (Lùi+I: Hổ Khiếu) | L: Đỡ & Hóa giải (L khi tụ: Nhử) | F1: Debug",
                _smallStyle);
        }

        private void DrawDebugPanel()
        {
            float w = 385f;
            float x = Screen.width - w - 14f;
            Rect panel = new Rect(x, 14f, w, 378f);
            DrawBox(panel, DongHoPalette.TrangDiep, DongHoPalette.DenThan);

            GUI.Label(new Rect(x + 10f, 20f, w - 20f, 22f), "MÀN DEBUG M0+M1 · GDD v2 (F1 đóng/mở)", _labelStyle);

            if (GUI.Button(new Rect(x + 10f, 46f, 178f, 24f), M0DebugState.ShowHitboxes ? "[H] Hitbox: BẬT" : "[H] Hitbox: TẮT", _buttonStyle))
            {
                M0DebugState.ToggleShowHitboxes();
            }

            if (GUI.Button(new Rect(x + 196f, 46f, 178f, 24f), "[F2] Hồi đầy máu", _buttonStyle))
            {
                if (playerHealth != null) playerHealth.HealFull();
            }

            if (GUI.Button(new Rect(x + 10f, 76f, 178f, 24f), M0DebugState.SlowMotionActive ? "[F3] Chậm 0.25x: BẬT" : "[F3] Chậm 0.25x: TẮT", _buttonStyle))
            {
                M0DebugState.ToggleSlowMotion();
            }

            if (GUI.Button(new Rect(x + 196f, 76f, 178f, 24f), $"[F4] Độ khó: {M0DebugState.CurrentDifficulty.ToVietnameseName()}", _buttonStyle))
            {
                M0DebugState.CycleDifficulty();
            }

            if (GUI.Button(new Rect(x + 10f, 106f, 178f, 24f), "[F5] Đầy nội khí", _buttonStyle))
            {
                if (playerInnerEnergy != null) playerInnerEnergy.FillFull();
            }

            if (GUI.Button(new Rect(x + 196f, 106f, 178f, 24f), M0DebugState.LogAttackFrames ? "Log khung: BẬT" : "Log khung: TẮT", _buttonStyle))
            {
                M0DebugState.LogAttackFrames = !M0DebugState.LogAttackFrames;
            }

            DifficultySettings d = M0DebugState.CurrentDifficultySettings;
            GUI.Label(new Rect(x + 10f, 136f, w - 20f, 18f), $"Hóa giải: {d.parryFrames}f | Sắp ngã: {d.sapNgaWindowSeconds:F2}s | Báo nắm: {d.grappleWarnSeconds:F2}s", _smallStyle);

            int curAtk = EnemyDirector.Active != null ? EnemyDirector.Active.ActiveAttackerCount : 0;
            int maxAtk = EnemyDirector.Active != null ? EnemyDirector.Active.CurrentAllowedAttackers : d.maxSimultaneousAttackers;
            GUI.Label(new Rect(x + 10f, 156f, w - 20f, 18f), $"Địch đánh cùng lúc: {curAtk}/{maxAtk} (Dmg ×{d.enemyDamageMultiplier:F1}, Hao đỡ ×{d.guardDrainMultiplier:F1})", _smallStyle);

            string tamLine = TamService.Active != null
                ? $"Tâm ẩn (chỉ debug): {TamService.Active.Score}/100 ({TamService.Active.Tier}) | Tha: {TamService.Active.SparedEnemiesCount} | Quá tay: {TamService.Active.OverkillCount}"
                : "Tâm ẩn: chưa khởi tạo";
            GUI.Label(new Rect(x + 10f, 176f, w - 20f, 18f), tamLine, _smallStyle);

            GUI.Label(new Rect(x + 10f, 200f, w - 20f, 20f), "Log khung hình gần nhất:", _labelStyle);
            int count = M0DebugState.GetFrameLogCount();
            for (int i = 0; i < count && i < 8; i++)
            {
                GUI.Label(new Rect(x + 10f, 222f + i * 18f, w - 20f, 18f), M0DebugState.GetFrameLogAt(i), _smallStyle);
            }
        }

        private void DrawBox(Rect rect, Color fill, Color border)
        {
            Color prev = GUI.color;
            GUI.color = border;
            GUI.DrawTexture(rect, _flatTex);
            GUI.color = fill;
            GUI.DrawTexture(new Rect(rect.x + 2f, rect.y + 2f, Mathf.Max(0f, rect.width - 4f), Mathf.Max(0f, rect.height - 4f)), _flatTex);
            GUI.color = prev;
        }
    }
}
