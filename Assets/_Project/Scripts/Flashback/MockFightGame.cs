using UnityEngine;

namespace HacHo
{
    /// <summary>
    /// "Đánh trận giả bằng que với lũ trẻ" (docs/04 §4 HT-c). A game of touches: sticks deal 0 damage, no child is
    /// hurt, no Tâm changes, and either result counts as played.
    /// </summary>
    public class MockFightGame : FlashbackActivity
    {
        [SerializeField] private Playmate[] children;
        [SerializeField] private Vector2[] spawns;
        [SerializeField] private BoxCollider2D leftWall;
        [SerializeField] private BoxCollider2D rightWall;
        [SerializeField] private float centerX;
        [SerializeField] private StageCameraController cameraController;

        private MockFightRound _round;
        private HealthComponent _lamHealth;

        public override FlashbackStep Step => FlashbackStep.MockFight;
        public override bool IsRunning => _round != null && _round.State == MockFightState.Running;

        protected override string Prompt => FlashbackText.MockPrompt;
        protected override string Status => string.Format(FlashbackText.MockStatus, _round.ChildrenLeft, _round.TouchesLeftForLam);

        public void Configure(Playmate[] playmates, Vector2[] spawnPoints, BoxCollider2D left, BoxCollider2D right,
            float cameraX, StageCameraController cam)
        {
            children = playmates;
            spawns = spawnPoints;
            leftWall = left;
            rightWall = right;
            centerX = cameraX;
            cameraController = cam;
        }

        protected override void Awake()
        {
            base.Awake();
            if (!enabled) return;
            _round = new MockFightRound(Config.mockFight);
            _lamHealth = Player.GetComponent<HealthComponent>();
            foreach (Playmate child in children) child.SetUp(Config.mockFight, Config.stickTap);
            SetWalls(false);
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            if (_lamHealth != null) _lamHealth.OnDamaged += HandleLamTapped;
            foreach (Playmate child in children) child.OnSatDown += HandleSatDown;
        }

        protected override void OnDisable()
        {
            if (_lamHealth != null) _lamHealth.OnDamaged -= HandleLamTapped;
            foreach (Playmate child in children)
            {
                if (child != null) child.OnSatDown -= HandleSatDown;
            }
            base.OnDisable();
        }

        protected override void Tick()
        {
            if (!IsRunning)
            {
                if (InZone && GuardPressed) Begin();
                return;
            }

            bool stickUp = false;
            foreach (Playmate child in children) stickUp |= child.IsStriking;

            foreach (Playmate child in children)
            {
                child.TickPlaying(Time.deltaTime, Player.transform.position, mayStrike: !stickUp);
                stickUp |= child.IsStriking;
                if (!IsRunning) return; // that tap ended the round
            }
        }

        private void Begin()
        {
            SetWalls(true);
            if (cameraController != null) cameraController.LockBounds(centerX, centerX);
            _round.Start(children.Length);
            for (int i = 0; i < children.Length; i++)
            {
                children[i].BeginPlaying(spawns[i], (i + 1) * Config.mockFight.startStaggerSeconds);
            }
        }

        private void HandleLamTapped(HitInfo hit, int damage, bool guarded, bool parried)
        {
            if (!IsRunning || guarded || parried) return;
            _round.LamTouched();
            if (_round.State == MockFightState.ChildrenWon) EndRound(FlashbackText.MockChildrenWon);
        }

        private void HandleSatDown()
        {
            if (!IsRunning) return;
            _round.ChildSatDown();
            if (_round.State == MockFightState.LamWon) EndRound(FlashbackText.MockLamWon);
        }

        private void EndRound(string message)
        {
            Restore();
            Finish(message);
        }

        protected override void Cancel()
        {
            if (!IsRunning) return;
            _round.Cancel();
            Restore();
        }

        private void Restore()
        {
            SetWalls(false);
            if (cameraController != null) cameraController.UnlockBounds();
            foreach (Playmate child in children)
            {
                if (child != null) child.StopPlaying();
            }
        }

        private void SetWalls(bool solid)
        {
            if (leftWall != null) leftWall.enabled = solid;
            if (rightWall != null) rightWall.enabled = solid;
        }
    }
}
