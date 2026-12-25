using UnityEngine;

namespace HacHo
{
    /// <summary>Where Chú Kép goes: a spot behind Truong, teleporting there when he is left far behind.</summary>
    public static class CompanionFollowRules
    {
        public static Vector2 Step(Vector2 self, Vector2 leader, int leaderFacing, bool leaderGrounded, float dt,
            CompanionSettings settings, out bool teleported)
        {
            var target = new Vector2(leader.x - (leaderFacing >= 0 ? 1 : -1) * settings.followDistance,
                leaderGrounded ? leader.y : self.y);

            teleported = leaderGrounded && (Mathf.Abs(leader.x - self.x) > settings.teleportDistance
                || Mathf.Abs(leader.y - self.y) > settings.teleportHeight);
            if (teleported) return target;

            float step = settings.followSpeed * dt;
            if (Mathf.Abs(target.x - self.x) > settings.stopTolerance) self.x = Mathf.MoveTowards(self.x, target.x, step);
            self.y = Mathf.MoveTowards(self.y, target.y, step);
            return self;
        }
    }
}
