using NUnit.Framework;
using UnityEngine;

namespace HacHo.Tests
{
    public class MovementConfigTests
    {
        [Test]
        public void JumpPhysics_ReachesConfiguredApexHeightAtApexTime()
        {
            const float jumpHeight = 2.5f;
            const float apexTime = 0.35f;

            float g = MovementConfig.ComputeGravity(jumpHeight, apexTime);
            float v0 = MovementConfig.ComputeJumpVelocity(jumpHeight, apexTime);

            // Velocity at apex: v0 + g * t == 0
            Assert.That(v0 + g * apexTime, Is.EqualTo(0f).Within(0.001f));

            // Displacement at apex: v0 * t + 0.5 * g * t^2 == jumpHeight
            float displacement = v0 * apexTime + 0.5f * g * apexTime * apexTime;
            Assert.That(displacement, Is.EqualTo(jumpHeight).Within(0.001f));
        }

        [Test]
        public void CrouchHeight_IsSixtyPercentOfStandingHeight()
        {
            float crouchHeight = MovementConfig.ComputeCrouchHeight(3.0f, 0.6f);
            Assert.That(crouchHeight, Is.EqualTo(1.8f).Within(0.0001f));
        }
    }
}
