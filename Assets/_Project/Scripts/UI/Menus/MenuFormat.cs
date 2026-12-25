using System;
using System.Globalization;
using UnityEngine;

namespace HacHo
{
    /// <summary>Pure text formatting and menu rules.</summary>
    public static class MenuFormat
    {
        public static string PlayTime(double seconds)
        {
            long total = double.IsNaN(seconds) || seconds < 0d ? 0L : (long)seconds;
            return total >= 3600
                ? $"{total / 3600}:{total / 60 % 60:00}:{total % 60:00}"
                : $"{total / 60}:{total % 60:00}";
        }

        public static string SlotLabel(StringTable table, in SaveSlotSummary slot)
        {
            string name = MenuStrings.Format(table, "ui.slot.name", slot.SlotIndex + 1);
            switch (slot.State)
            {
                case SaveResult.Ok: break;
                case SaveResult.Empty: return name + ": " + MenuStrings.Get(table, "ui.slot.empty");
                case SaveResult.Corrupt: return name + ": " + MenuStrings.Get(table, "ui.slot.corrupt");
                case SaveResult.UnsupportedVersion: return name + ": " + MenuStrings.Get(table, "ui.slot.too_new");
                default: return name + ": " + MenuStrings.Get(table, "ui.slot.io_error");
            }

            long ticks = slot.SavedAtUtcTicks;
            string saved = ticks > 0 && ticks <= DateTime.MaxValue.Ticks
                ? new DateTime(ticks, DateTimeKind.Utc).ToLocalTime().ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture)
                : "—";
            return name + ": " + MenuStrings.Format(table, "ui.slot.details",
                MenuStrings.Get(table, "ui.stage." + slot.StageId), slot.Difficulty.ToVietnameseName(),
                slot.Coins, PlayTime(slot.PlayTimeSeconds), saved);
        }

        /// <summary>A browser tab cannot be closed by the game.</summary>
        public static bool CanQuit(RuntimePlatform platform) => platform != RuntimePlatform.WebGLPlayer;

        /// <summary>Newest readable slot for "Chơi tiếp", or -1.</summary>
        public static int LatestSlot(SaveSlotSummary[] slots)
        {
            int best = -1;
            long newest = long.MinValue;
            if (slots == null) return best;
            foreach (SaveSlotSummary slot in slots)
            {
                if (slot.State != SaveResult.Ok || slot.SavedAtUtcTicks <= newest) continue;
                newest = slot.SavedAtUtcTicks;
                best = slot.SlotIndex;
            }

            return best;
        }
    }
}
