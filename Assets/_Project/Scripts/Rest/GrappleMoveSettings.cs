using System;

namespace HacHo
{
    /// <summary>The four moves of GDD v2 §7.3 with their spec numbers, in offer order.</summary>
    [Serializable]
    public class GrappleMoveSettings
    {
        // TODO(thiết kế): "thêm một hướng quật" = the throw prompt may also be Up; the longer sap_nga window
        // applies to both throwing and escaping; "lợi thế khi giằng co +30%" = +0.3 starting advantage.
        public GrappleMoveEntry[] moves =
        {
            new GrappleMoveEntry
            {
                id = GrappleMoveIds.NgangChan, displayName = "Ngáng chân",
                description = "Thêm một hướng quật, trống dồn cho thêm 0,1 giây",
                addsThrowDirection = true, sapNgaBonusSeconds = 0.1f
            },
            new GrappleMoveEntry
            {
                id = GrappleMoveIds.GhiVai, displayName = "Ghì vai",
                description = "Lợi thế khi giằng co +30%", struggleAdvantageBonus = 0.3f
            },
            new GrappleMoveEntry
            {
                id = GrappleMoveIds.GongThoat, displayName = "Gồng thoát",
                description = "Bị nắm có thêm 0,15 giây để thoát", escapeBonusSeconds = 0.15f
            },
            new GrappleMoveEntry
            {
                id = GrappleMoveIds.DungTanVung, displayName = "Đứng tấn vững",
                description = "Sức đỡ +20", guardStaminaBonus = 20f
            }
        };
    }
}
