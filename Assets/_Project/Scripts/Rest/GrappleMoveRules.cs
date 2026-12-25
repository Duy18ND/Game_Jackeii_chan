using System;
using System.Collections.Generic;

namespace HacHo
{
    /// <summary>Pure rules over learned moves.</summary>
    public static class GrappleMoveRules
    {
        public static GrappleMoveEntry Find(GrappleMoveSettings settings, string id)
        {
            if (settings?.moves == null || string.IsNullOrEmpty(id)) return null;
            foreach (GrappleMoveEntry move in settings.moves)
            {
                if (move != null && move.id == id) return move;
            }

            return null;
        }

        /// <summary>Unknown and duplicate ids are ignored.</summary>
        public static GrappleMoveBonuses Aggregate(GrappleMoveSettings settings, string[] learnedIds)
        {
            var total = new GrappleMoveBonuses();
            if (settings?.moves == null || learnedIds == null) return total;

            foreach (GrappleMoveEntry move in settings.moves)
            {
                if (move == null || Array.IndexOf(learnedIds, move.id) < 0) continue;
                total.extraThrowDirection |= move.addsThrowDirection;
                total.sapNgaBonusSeconds += move.sapNgaBonusSeconds;
                total.struggleAdvantageBonus += move.struggleAdvantageBonus;
                total.escapeBonusSeconds += move.escapeBonusSeconds;
                total.guardStaminaBonus += move.guardStaminaBonus;
            }

            return total;
        }

        /// <summary>The first <paramref name="count"/> moves not learned yet, in catalog order.</summary>
        public static List<GrappleMoveEntry> Offer(GrappleMoveSettings settings, string[] learnedIds, int count)
        {
            // TODO(thiết kế): GDD does not say which two moves a village offers.
            var offers = new List<GrappleMoveEntry>();
            if (settings?.moves == null) return offers;

            foreach (GrappleMoveEntry move in settings.moves)
            {
                if (offers.Count >= count) break;
                if (move == null || (learnedIds != null && Array.IndexOf(learnedIds, move.id) >= 0)) continue;
                offers.Add(move);
            }

            return offers;
        }
    }
}
