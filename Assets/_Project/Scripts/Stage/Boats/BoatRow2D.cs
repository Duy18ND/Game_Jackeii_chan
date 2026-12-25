using UnityEngine;

namespace HacHo
{
    /// <summary>
    /// M5-01: boats moored in one stretch of water. Truong loses HP in the water and climbs back on the nearest
    /// boat; enemies are out of the fight. Neither changes Tâm.
    /// </summary>
    [DefaultExecutionOrder(-50)] // before FighterMotor, so a teleport is not undone by its MovePosition
    public class BoatRow2D : MonoBehaviour
    {
        private const int FighterMask = 1 << 7;
        private const float WaterProbeHeight = 12f;

        [SerializeField] private RockingBoatConfig config;
        [SerializeField] private RockingBoat2D[] boats;
        [Tooltip("World X range of the water, boats included.")]
        [SerializeField] private float minX;
        [SerializeField] private float maxX;

        private readonly Collider2D[] _buffer = new Collider2D[8];
        private ContactFilter2D _filter;
        private float[] _centers;
        private float[] _halfWidths;
        private bool[] _accepts;

        public RockingBoat2D[] Boats => boats;
        public float MinX => minX;
        public float MaxX => maxX;

        public void Configure(RockingBoatConfig boatConfig, RockingBoat2D[] rowBoats, float waterMinX, float waterMaxX)
        {
            config = boatConfig;
            boats = rowBoats;
            minX = waterMinX;
            maxX = waterMaxX;
        }

        private void Awake()
        {
            if (config == null || boats == null || boats.Length == 0)
            {
                Debug.LogError("[BoatRow2D] Missing config or boats; run M5BossBuilder again", this);
                enabled = false;
                return;
            }
            _filter = new ContactFilter2D { useLayerMask = true, useTriggers = false };
            _filter.SetLayerMask(FighterMask);
            _centers = new float[boats.Length];
            _halfWidths = new float[boats.Length];
            _accepts = new bool[boats.Length];
            for (int i = 0; i < boats.Length; i++) boats[i].SetRow(this);
        }

        public void ResetTilt()
        {
            for (int i = 0; i < boats.Length; i++) boats[i].ResetTilt();
        }

        private void FixedUpdate()
        {
            float surface = boats[0].DeckY - config.settings.fallDepth;
            var center = new Vector2((minX + maxX) * 0.5f, surface - WaterProbeHeight * 0.5f);
            int count = Physics2D.OverlapBox(center, new Vector2(maxX - minX, WaterProbeHeight), 0f, _filter, _buffer);
            for (int i = 0; i < count; i++)
            {
                if (!_buffer[i].TryGetComponent(out FighterMotor motor)) continue;
                if (motor.transform.position.y < surface) DropIntoWater(motor);
            }
        }

        /// <summary>Whatever put him there: a missed jump, a slide or a pull. Bosses and the dead are ignored.</summary>
        public void DropIntoWater(FighterMotor motor)
        {
            if (!isActiveAndEnabled || motor == null) return;
            if (!motor.TryGetComponent(out HealthComponent health) || health.IsDead) return;

            if (motor.TryGetComponent(out PlayerController _)) DropTruong(motor, health);
            else if (motor.TryGetComponent(out EnemyBrain enemy)) RemoveEnemy(motor, health, enemy);
        }

        private void DropTruong(FighterMotor motor, HealthComponent health)
        {
            // First, so a drawn weapon is not taken as knocked away in a throw.
            GrappleSystem grapple = GrappleSystem.Active;
            if (grapple != null && grapple.IsGrappling) grapple.CancelGrapple(staggerEnemy: false);
            if (motor.TryGetComponent(out ComboRunner combo)) combo.CancelCurrentAttack();

            ReturnToNearestBoat(motor);
            RockingBoatSettings settings = config.settings;
            M0DebugState.PushFrameLog($"[Thuyền] Trường rơi xuống nước (-{settings.waterDamage} máu)");
            health.ApplyDirectDamage(settings.waterDamage, 0f, settings.waterHitstunSeconds, triggerInvuln: true);
        }

        private void RemoveEnemy(FighterMotor motor, HealthComponent health, EnemyBrain enemy)
        {
            ReturnToNearestBoat(motor); // the weapon he drops must land on a deck, not under water
            M0DebugState.PushFrameLog($"[Thuyền] {enemy.name} rơi xuống nước -> bị loại");
            health.ApplyDirectDamage(health.CurrentHealth, 0f, 0f, triggerInvuln: false); // counts as beaten, Tâm unchanged
            enemy.gameObject.SetActive(false);
        }

        private void ReturnToNearestBoat(FighterMotor motor)
        {
            for (int i = 0; i < boats.Length; i++)
            {
                _centers[i] = boats[i].CenterX;
                _halfWidths[i] = boats[i].HalfWidth;
                _accepts[i] = boats[i].isActiveAndEnabled && boats[i].AcceptsSwimmers;
            }
            int nearest = BoatRules.FindNearest(motor.transform.position.x, _centers, _halfWidths, _accepts);
            if (nearest < 0) nearest = 0;
            motor.TeleportTo(new Vector2(boats[nearest].CenterX, boats[nearest].DeckY));
        }
    }
}
