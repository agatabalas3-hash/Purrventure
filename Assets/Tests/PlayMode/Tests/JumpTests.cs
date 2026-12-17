using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Purrventure.Tests
{
    /// <summary>JMP: jumping (P1).</summary>
    [Category("P1")]
    [Category("Jump")]
    public class JumpTests : PlayModeTestBase
    {
        /// <summary>What happened during one jump.</summary>
        private class JumpResult
        {
            public float StartY;
            public float MaxRise;            // highest point above StartY
            public float AirTime;            // seconds from the jump press until settled again
            public bool LeftGround;          // isGrounded turned false at some point
            public bool SecondPressSent;     // JMP-02: Space was pressed again during the descent
        }

        /// <summary>
        /// Jump, then follow the cat frame by frame until it stands still on the ground again.
        /// With pressAgainOnDescent, Space is pressed once more when the cat starts to fall.
        /// </summary>
        private IEnumerator DoJump(JumpResult result, bool pressAgainOnDescent)
        {
            result.StartY = Player.Position.y;
            float startTime = Time.time;

            yield return Player.Jump();

            while (true)
            {
                result.MaxRise = Mathf.Max(result.MaxRise, Player.Position.y - result.StartY);
                if (!Player.IsGrounded)
                {
                    result.LeftGround = true;
                }
                if (result.LeftGround && Player.IsSettled)
                {
                    break;
                }
                if (Time.time - startTime > TestConfig.LandTimeout)
                {
                    Assert.Fail($"the cat did not land within {TestConfig.LandTimeout} s");
                }

                if (pressAgainOnDescent && !result.SecondPressSent && result.LeftGround && Player.Velocity.y < 0f)
                {
                    result.SecondPressSent = true;
                    yield return Player.Jump();
                    continue;
                }
                yield return null;
            }

            result.AirTime = Time.time - startTime;
        }

        [UnityTest]
        public IEnumerator JMP01_JumpFromGroundAndLand()
        {
            var jump = new JumpResult();
            yield return DoJump(jump, pressAgainOnDescent: false);

            Assert.Greater(jump.MaxRise, TestConfig.MinJumpRise, "the cat did not rise");
            Assert.IsTrue(jump.LeftGround, "isGrounded never turned false");
            Assert.AreEqual(jump.StartY, Player.Position.y, TestConfig.PositionTolerance,
                "the cat did not land at the starting height");
        }

        [UnityTest]
        public IEnumerator JMP02_NoJumpInTheAir()
        {
            var single = new JumpResult();
            yield return DoJump(single, pressAgainOnDescent: false);
            yield return Player.WaitUntilSettled(TestConfig.SettleTimeout);

            var withSecondPress = new JumpResult();
            yield return DoJump(withSecondPress, pressAgainOnDescent: true);

            Assert.IsTrue(withSecondPress.SecondPressSent, "the test could not press Space during the descent");
            Assert.AreEqual(single.MaxRise, withSecondPress.MaxRise, TestConfig.JumpHeightTolerance,
                "max height differs from a single jump, so the cat jumped in the air");
            Assert.LessOrEqual(withSecondPress.AirTime, single.AirTime + TestConfig.AirTimeTolerance,
                "landing took longer than a single jump, so the cat jumped in the air");
        }
    }
}
