using UnityEngine;

namespace HacHo
{
    public readonly struct HitInfo
    {
        public readonly AttackDef Attack;
        public readonly GameObject Attacker;
        public readonly int FacingDirection;
        public readonly int DamageOverride;
        public readonly bool IsFromEnemy;

        public int EffectiveDamage => DamageOverride > 0 ? DamageOverride : (Attack != null ? Attack.damage : 0);
        public int KnockbackDirection => FacingDirection;

        public HitInfo(AttackDef attack, GameObject attacker, int facingDirection, bool isFromEnemy, int damageOverride = 0)
        {
            Attack = attack;
            Attacker = attacker;
            FacingDirection = facingDirection >= 0 ? 1 : -1;
            IsFromEnemy = isFromEnemy;
            DamageOverride = damageOverride;
        }
    }
}
