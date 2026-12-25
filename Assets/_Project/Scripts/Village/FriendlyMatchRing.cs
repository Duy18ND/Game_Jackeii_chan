using UnityEngine;

namespace HacHo
{
    /// <summary>
    /// M3-02/M3-04: friendly matches, best of N throws, against one or more village wrestlers in turn.
    /// Used by the thi vật with trai làng and by the side ring at the gốc gạo (with a coin reward).
    /// </summary>
    public class FriendlyMatchRing : VillageRingBehaviour
    {
        [SerializeField] private FriendlyWrestler[] opponents;
        [SerializeField] private string questId = VillageQuestIds.ThiVat;
        [SerializeField] private bool paysSideRingCoins;
        [SerializeField] private string title = "Thi vật với trai làng";

        private FriendlyBout _bout;
        private FriendlyWrestler _opponent;
        private int _opponentIndex;
        private float _grabTimer;
        private float _warnTimer;
        private float _restTimer;
        private string _notice = "";

        public void Configure(FriendlyWrestler[] wrestlers, string quest, bool payCoins, string ringTitle)
        {
            opponents = wrestlers;
            questId = quest;
            paysSideRingCoins = payCoins;
            title = ringTitle;
        }

        protected override string EntryPrompt => $"L: {title} (tạm)";

        protected override void Begin()
        {
            // Opponents already beaten stay beaten until the whole set is won.
            if (_opponentIndex >= opponents.Length) _opponentIndex = 0;
            Face(opponents[_opponentIndex]);
            _notice = "Bấm K để vật. Bị nắm thì bấm J ghì, trống dồn thì bấm NGƯỢC mũi tên (tạm)";
        }

        protected override void Tick(float dt)
        {
            if (_restTimer > 0f)
            {
                _restTimer -= dt;
                if (_restTimer <= 0f) AfterRest();
                return;
            }

            if (Grapple.IsGrappling)
            {
                _warnTimer = 0f;
                _grabTimer = 0f;
                return;
            }

            _opponent.Available = true;
            float dx = PlayerPosition.x - _opponent.transform.position.x;
            bool inReach = Mathf.Abs(dx) <= Settings.villagerGrabReach;
            if (!inReach) Approach(dt);

            if (_warnTimer > 0f)
            {
                _warnTimer -= dt;
                // Jumping, crouching or stepping away makes him miss.
                if (_warnTimer <= 0f)
                {
                    _grabTimer = 0f;
                    if (inReach) Grapple.TryStartEnemyGrab(_opponent);
                }

                return;
            }

            _grabTimer += dt;
            if (_grabTimer < Settings.villagerGrabDelaySeconds || !inReach) return;

            _warnTimer = M0DebugState.CurrentDifficultySettings.grappleWarnSeconds + Settings.villagerWarnBonusSeconds;
            if (DrumCueService.Active != null)
            {
                DrumCueService.Active.TriggerCue(DrumCueType.VaoThe, _opponent.transform, _warnTimer);
            }
        }

        protected override void End()
        {
            foreach (FriendlyWrestler wrestler in opponents)
            {
                DropGrapple(wrestler);
                Unsubscribe(wrestler);
                wrestler.ResetStance();
            }

            _restTimer = 0f;
            _warnTimer = 0f;
        }

        private void Face(FriendlyWrestler wrestler)
        {
            if (_opponent != null) Unsubscribe(_opponent);
            _opponent = wrestler;
            _opponent.ResetStance();
            _opponent.OnThrown += HandlePlayerThrow;
            _opponent.OnWonThrow += HandleOpponentThrow;
            _opponent.OnBrokeAway += HandleEscape;
            _bout = new FriendlyBout(Settings.throwsToWin);
            _grabTimer = 0f;
            _warnTimer = 0f;
            _restTimer = 0f;
        }

        private void Unsubscribe(FriendlyWrestler wrestler)
        {
            wrestler.OnThrown -= HandlePlayerThrow;
            wrestler.OnWonThrow -= HandleOpponentThrow;
            wrestler.OnBrokeAway -= HandleEscape;
        }

        private void Approach(float dt)
        {
            float center = transform.position.x;
            float half = Settings.villagerRingHalfWidth;
            float target = Mathf.Clamp(PlayerPosition.x, center - half, center + half);
            Vector3 position = _opponent.transform.position;
            position.x = Mathf.MoveTowards(position.x, target, Settings.villagerApproachSpeed * dt);
            _opponent.transform.position = position;
        }

        private void HandlePlayerThrow()
        {
            _bout.RecordPlayerThrow();
            _notice = "Lấm lưng trắng bụng! (tạm)";
            _restTimer = Settings.restSeconds;
        }

        private void HandleOpponentThrow()
        {
            _bout.RecordOpponentThrow();
            _notice = "Trai làng thắng hiệp này (tạm)";
            _opponent.Available = false;
            _restTimer = Settings.restSeconds;
        }

        private void HandleEscape()
        {
            _notice = "Thoát được rồi! (tạm)";
            _grabTimer = 0f;
        }

        private void AfterRest()
        {
            if (!_bout.IsOver)
            {
                _opponent.ResetStance();
                _grabTimer = 0f;
                return;
            }

            if (!_bout.PlayerWon)
            {
                Stop(restoreHealth: true);
                return;
            }

            _opponentIndex++;
            if (_opponentIndex < opponents.Length)
            {
                Face(opponents[_opponentIndex]);
                _notice = "Trai làng tiếp theo bước vào sới (tạm)";
                return;
            }

            if (progress != null) progress.TryComplete(questId, paysSideRingCoins ? Settings.sideRingCoins : 0);
            Stop(restoreHealth: true);
        }

        protected override void DrawRing()
        {
            MiniGameGui.Label(Screen.height * 0.14f,
                $"{title}: Trường {_bout.PlayerThrows} - {_bout.OpponentThrows} Trai làng (tạm)", 24,
                DongHoPalette.VangHoaHoe);
            MiniGameGui.Label(Screen.height * 0.2f, _notice, 18, DongHoPalette.TrangDiep);
            if (Grapple.IsGrappling && Grapple.Phase == GrapplePhase.SapNgaWindow)
            {
                MiniGameGui.Label(Screen.height * 0.27f, $"Bấm {Grapple.RequiredDirection.ToVietnameseLabel()}", 28,
                    DongHoPalette.DoSon);
            }
        }
    }
}
