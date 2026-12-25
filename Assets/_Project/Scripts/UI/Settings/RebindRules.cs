using System;
using System.Collections.Generic;

namespace HacHo
{
    /// <summary>
    /// Pure rules for rebinding. Menu keys and the secondary bindings (arrows, Space, sticks) stay fixed,
    /// and a key already used by another slot of the same device is swapped, so no two actions share one.
    /// </summary>
    public static class RebindRules
    {
        public static readonly RebindableSlot[] Slots =
        {
            Key("Move", "left", "ui.key.left"),
            Key("Move", "right", "ui.key.right"),
            Key("Jump", null, "ui.key.jump"),
            Key("Crouch", null, "ui.key.crouch"),
            Key("Attack", null, "ui.key.attack"),
            Key("Grab", null, "ui.key.grab"),
            Key("Guard", null, "ui.key.guard"),
            Key("Special", null, "ui.key.special"),
            Key("WeaponSwitch", null, "ui.key.weapon"),
            Pad("Jump", "ui.key.jump"),
            Pad("Attack", "ui.key.attack"),
            Pad("Grab", "ui.key.grab"),
            Pad("Guard", "ui.key.guard"),
            Pad("Special", "ui.key.special"),
            Pad("WeaponSwitch", "ui.key.weapon"),
        };

        private static readonly string[] Reserved =
        {
            "<Keyboard>/escape", "<Keyboard>/enter", "<Keyboard>/numpadEnter", "<Keyboard>/space",
            "<Keyboard>/upArrow", "<Keyboard>/downArrow", "<Keyboard>/leftArrow", "<Keyboard>/rightArrow",
            "<Keyboard>/anyKey", "<Gamepad>/start", "<Gamepad>/select"
        };

        public static RebindableSlot Find(string id)
        {
            foreach (RebindableSlot slot in Slots)
            {
                if (slot.Id == id) return slot;
            }

            return null;
        }

        public static bool IsAllowed(RebindableSlot slot, string path)
        {
            if (slot == null || string.IsNullOrEmpty(path)) return false;
            if (!path.StartsWith("<" + slot.Device + ">/", StringComparison.Ordinal)) return false;
            if (path.Contains("Stick") || path.Contains("dpad")) return path.EndsWith("StickPress", StringComparison.Ordinal);
            return Array.IndexOf(Reserved, path) < 0;
        }

        public static string PathOf(IReadOnlyList<KeyOverride> overrides, string slotId, Func<string, string> defaultPath)
        {
            if (overrides != null)
            {
                for (int i = 0; i < overrides.Count; i++)
                {
                    if (overrides[i].slot == slotId) return overrides[i].path;
                }
            }

            return defaultPath(slotId);
        }

        /// <summary>Changes one slot. False (and nothing changed) when the control is reserved.</summary>
        public static bool TryAssign(List<KeyOverride> overrides, string slotId, string path,
            Func<string, string> defaultPath)
        {
            RebindableSlot slot = Find(slotId);
            if (overrides == null || !IsAllowed(slot, path)) return false;

            string previous = PathOf(overrides, slotId, defaultPath);
            foreach (RebindableSlot other in Slots)
            {
                if (other.Id == slotId || other.Device != slot.Device) continue;
                if (PathOf(overrides, other.Id, defaultPath) == path) Set(overrides, other.Id, previous, defaultPath);
            }

            Set(overrides, slotId, path, defaultPath);
            return true;
        }

        private static void Set(List<KeyOverride> overrides, string slotId, string path, Func<string, string> defaultPath)
        {
            overrides.RemoveAll(o => o.slot == slotId);
            if (!string.IsNullOrEmpty(path) && path != defaultPath(slotId)) overrides.Add(new KeyOverride(slotId, path));
        }

        private static RebindableSlot Key(string action, string part, string label) =>
            new RebindableSlot(RebindableSlot.Keyboard, action, part, label);

        private static RebindableSlot Pad(string action, string label) =>
            new RebindableSlot(RebindableSlot.Gamepad, action, null, label);
    }
}
