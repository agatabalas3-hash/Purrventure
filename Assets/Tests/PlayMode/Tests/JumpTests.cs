using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Purrventure.Tests
{
    /// <summary>JMP: jumping (P1).</summary>
    [Category(TestCategories.P1)]
    [Category(TestCategories.Jump)]
    public class JumpTests : PlayModeTestBase
    {
        [UnityTest]
        public IEnumerator JMP01_JumpFromGroundAndLand()
        {
            var jump = new JumpResult();
            yield return Player.JumpAndLand(jump);

            Assert.Greater(jump.MaxRise, TestConfig.MinJumpRise, "the cat did not rise");
            Assert.IsTrue(jump.LeftGround, "isGrounded never turned false");
            Assert.AreEqual(jump.StartY, Player.Position.y, TestConfig.PositionTolerance,
                "the cat did not land at the starting height");
        }

        [UnityTest]
        public IEnumerator JMP02_NoJumpInTheAir()
        {
            var single = new JumpResult();
            yield return Player.JumpAndLand(single);
            yield return Player.WaitUntilSettled(TestConfig.SettleTimeout);

            var withSecondPress = new JumpResult();
            yield return Player.JumpAndLand(withSecondPress, pressAgainOnDescent: true);

            Assert.IsTrue(withSecondPress.SecondPressSent, "the test could not press Space during the descent");
            Assert.AreEqual(single.MaxRise, withSecondPress.MaxRise, TestConfig.JumpHeightTolerance,
                "max height differs from a single jump, so the cat jumped in the air");
            Assert.LessOrEqual(withSecondPress.AirTime, single.AirTime + TestConfig.AirTimeTolerance,
                "landing took longer than a single jump, so the cat jumped in the air");
        }
    }
}
