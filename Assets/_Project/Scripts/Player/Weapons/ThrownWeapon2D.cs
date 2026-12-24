using UnityEngine;

namespace HacHo
{
    /// <summary>
    /// M2-01: the single reusable projectile for a thrown weapon. Flies straight, hits the first valid
    /// Hurtbox, then disappears (the weapon is lost, GDD v2 §8).
    /// </summary>
    public class ThrownWeapon2D : MonoBehaviour
    {
        private readonly Collider2D[] _buffer = new Collider2D[8];
        private ContactFilter2D _filter;
        private SpriteRenderer _renderer;

        private AttackDef _attack;
        private GameObject _attacker;
        private Vector2 _size;
        private int _damage;
        private int _direction = 1;
        private float _speed;
        private float _remainingRange;

        public void Initialize(SpriteRenderer renderer)
        {
            _renderer = renderer;
            _filter = new ContactFilter2D { useLayerMask = true, useTriggers = true };
            _filter.SetLayerMask(1 << 9); // Layer 9: Hurtbox
            gameObject.SetActive(false);
        }

        public void Launch(WeaponDef weapon, GameObject attacker, int direction, Vector2 start)
        {
            if (weapon == null || weapon.throwAttack == null) return;

            _attack = weapon.throwAttack;
            _attacker = attacker;
            _damage = weapon.throwDamage;
            _direction = direction >= 0 ? 1 : -1;
            _speed = weapon.throwSpeed;
            _remainingRange = weapon.throwRange;
            _size = weapon.throwHitboxSize;

            transform.position = start;
            if (_renderer != null)
            {
                _renderer.color = weapon.color;
                _renderer.transform.localScale = new Vector3(weapon.visualSize.x, weapon.visualSize.y, 1f);
            }
            gameObject.SetActive(true);
        }

        public void Despawn() => gameObject.SetActive(false);

        private void FixedUpdate()
        {
            float step = _speed * Time.fixedDeltaTime;
            transform.position += new Vector3(step * _direction, 0f, 0f);
            _remainingRange -= step;

            int count = Physics2D.OverlapBox((Vector2)transform.position, _size, 0f, _filter, _buffer);
            for (int i = 0; i < count; i++)
            {
                if (_buffer[i] == null || !_buffer[i].TryGetComponent(out Hurtbox2D hurtbox)) continue;

                var hit = new HitInfo(_attack, _attacker, _direction, isFromEnemy: false, damageOverride: _damage);
                if (hurtbox.TryReceiveHit(hit))
                {
                    Despawn();
                    return;
                }
            }

            if (_remainingRange <= 0f) Despawn();
        }
    }
}
