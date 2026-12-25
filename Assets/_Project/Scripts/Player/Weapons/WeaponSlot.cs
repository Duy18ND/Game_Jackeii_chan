namespace HacHo
{
    /// <summary>The single weapon slot plus bare hands (GDD v2 §8). Plain state, no scene access.</summary>
    public class WeaponSlot
    {
        public WeaponDef Weapon { get; private set; }
        public int Durability { get; private set; }
        public bool IsDrawn { get; private set; }
        public bool HasWeapon => Weapon != null;
        /// <summary>While true the weapon stays sheathed (duel with Lam, GDD v2 §13.3).</summary>
        public bool DrawLocked { get; private set; }

        public void SetDrawLocked(bool locked)
        {
            DrawLocked = locked;
            if (locked) IsDrawn = false;
        }

        /// <summary>Put a weapon in the slot (drawn) and hand back whatever it replaced.</summary>
        public void Equip(WeaponDef weapon, int durability, out WeaponDef replaced, out int replacedDurability)
        {
            replaced = Weapon;
            replacedDurability = Durability;
            Weapon = weapon;
            Durability = weapon == null ? 0 : (durability > 0 ? durability : weapon.maxDurability);
            IsDrawn = weapon != null && !DrawLocked;
        }

        /// <summary>Q: draw or sheathe. Does nothing with an empty slot.</summary>
        public bool ToggleDrawn()
        {
            if (!HasWeapon || DrawLocked) return false;
            IsDrawn = !IsDrawn;
            return true;
        }

        public void Sheathe() => IsDrawn = false;

        /// <summary>One landed hit. Returns true when the weapon broke (the slot is then empty).</summary>
        public bool ApplyHitWear()
        {
            if (!HasWeapon) return false;
            Durability = WeaponRules.ApplyWear(Durability, Weapon.maxDurability);
            if (!WeaponRules.IsBroken(Durability, Weapon.maxDurability)) return false;
            Clear();
            return true;
        }

        public void Clear()
        {
            Weapon = null;
            Durability = 0;
            IsDrawn = false;
        }
    }
}
