using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.TestTools;

namespace Purrventure.Tests
{
    /// <summary>IDL: long idle animation (P2).</summary>
    [Category(TestCategories.P2)]
    [Category(TestCategories.Idle)]
    public class IdleTests : PlayModeTestBase
    {
        /// <summary>The input used in a test case. Shown as the test name in the Test Runner.</summary>
        public enum IdleInput
        {
            Right,
            Left,
            Jump,
        }

        public static readonly IdleInput[] EndInputs = { IdleInput.Right, IdleInput.Left, IdleInput.Jump };
        public static readonly IdleInput[] TapInputs = { IdleInput.Right, IdleInput.Jump };

        [UnityTest]
        public IEnumerator IDL01_LongIdleStartsAfterSetTime()
        {
            float longIdleTime = Player.LongIdleTime;
            Vector2 start = Player.Position;
            float deadline = Time.time + longIdleTime + TestConfig.LongIdleStartMargin;

            // Before the set time: normal idle in every frame (a flicker here is R-05).
            while (!Player.IsInLongIdle)
            {
                Assert.IsTrue(Player.IsInIdleAnimation,
                    $"normal idle did not play while the cat stood still (animation: {Player.AnimationName}). See R-05.");
                if (Time.time > deadline)
                {
                    Assert.Fail($"long idle did not start within {longIdleTime + TestConfig.LongIdleStartMargin} s");
                }
                yield return null;
            }

            // The game's timer cannot be older than the scene, so long idle cannot start earlier than this.
            float sinceSceneLoaded = Time.time - SceneLoadedTime;
            Assert.GreaterOrEqual(sinceSceneLoaded, longIdleTime - TestConfig.LongIdleTimingTolerance,
                $"long idle started {sinceSceneLoaded:F2} s after the scene loaded, before the set time of {longIdleTime} s");

            // With no input, long idle keeps playing and does not go back to normal idle.
            float watchEnd = Time.time + longIdleTime * TestConfig.LongIdleWatchFactor;
            while (Time.time < watchEnd)
            {
                Assert.IsTrue(Player.IsInLongIdle,
                    $"long idle stopped without input (animation: {Player.AnimationName})");
                yield return null;
            }

            Assert.IsTrue(Player.IsInLongIdleLoop, "the long idle loop did not follow the long idle start");
            Assert.AreEqual(start.x, Player.Position.x, TestConfig.PositionTolerance, "the cat moved during idle");
            Assert.AreEqual(start.y, Player.Position.y, TestConfig.PositionTolerance, "the cat moved during idle");
        }

        [UnityTest]
        public IEnumerator IDL02_MoveOrJumpEndsLongIdle([ValueSource(nameof(EndInputs))] IdleInput input)
        {
            // Wait for the long idle loop, not only the first frame of long idle,
            // so the input comes when long idle is fully visible.
            yield return Player.WaitUntilLongIdleLoop(
                Player.LongIdleTime + TestConfig.LongIdleStartMargin + TestConfig.LongIdleStartPartTimeout);
            Assert.IsTrue(Player.IsInLongIdle, "long idle is not playing before the input");

            if (input == IdleInput.Jump)
            {
                var fromLongIdle = new JumpResult();
                yield return Player.JumpAndLand(fromLongIdle);
                yield return WaitForNormalIdle("after landing");

                // Reference: the same jump from normal idle.
                var fromNormalIdle = new JumpResult();
                yield return Player.JumpAndLand(fromNormalIdle);

                Assert.IsTrue(fromLongIdle.SawAirAnimation, "the jump or fall animation did not play");
                Assert.Greater(fromLongIdle.MaxRise, TestConfig.MinJumpRise, "the cat did not rise");
                Assert.AreEqual(fromNormalIdle.MaxRise, fromLongIdle.MaxRise, TestConfig.JumpHeightTolerance,
                    "the jump from long idle is not as high as a jump from normal idle");
            }
            else
            {
                Key key = input == IdleInput.Right ? PlayerActor.RightKey : PlayerActor.LeftKey;
                int direction = input == IdleInput.Right ? PlayerActor.Right : PlayerActor.Left;
                float startX = Player.Position.x;

                yield return Player.StartMoving(key);
                yield return Waits.Until(() => Player.IsInRunAnimation, TestConfig.AnimationChangeTimeout,
                    $"the run animation did not play after holding {key}");
                yield return new WaitForSeconds(TestConfig.HoldSeconds);
                Vector2 velocity = Player.Velocity;   // read while the key is still down
                float endX = Player.Position.x;
                yield return Player.StopMoving(key);

                Assert.Greater((endX - startX) * direction, 0f, $"the cat did not move {input.ToString().ToLower()}");
                Assert.AreEqual(Player.Speed, Mathf.Abs(velocity.x), TestConfig.SpeedTolerance,
                    "the cat did not run at the speed set in the game");

                yield return Player.WaitUntilSettled(TestConfig.SettleTimeout);
                yield return WaitForNormalIdle("after stopping");
            }
        }

        [UnityTest]
        public IEnumerator IDL03_TimerStartsAgainAfterInput([ValueSource(nameof(TapInputs))] IdleInput input)
        {
            float longIdleTime = Player.LongIdleTime;

            // Stand still for most of the set time. The game's timer cannot be older than the scene,
            // so long idle cannot start before SceneLoadedTime + longIdleTime.
            float tapAt = SceneLoadedTime + longIdleTime - TestConfig.TapLeadTime;
            yield return new WaitForSeconds(Mathf.Max(0f, tapAt - Time.time));
            Assert.IsFalse(Player.IsInLongIdle, "long idle started before the tap, so the test could not check the timer");

            bool leftIdle = false;
            if (input == IdleInput.Jump)
            {
                yield return Player.Jump();
            }
            else
            {
                yield return Player.StartMoving(PlayerActor.RightKey);
                float tapEnd = Time.time + TestConfig.TapSeconds;
                while (Time.time < tapEnd)
                {
                    leftIdle |= !Player.IsInIdleAnimation;
                    yield return null;
                }
                yield return Player.StopMoving(PlayerActor.RightKey);
            }

            // Follow the cat until long idle starts. idleSince is when normal idle started again.
            float idleSince = -1f;
            float deadline = Time.time + TestConfig.LandTimeout + longIdleTime + TestConfig.LongIdleStartMargin;
            while (!Player.IsInLongIdle)
            {
                if (Player.IsInIdleAnimation)
                {
                    if (idleSince < 0f)
                    {
                        idleSince = Time.time;
                    }
                }
                else
                {
                    leftIdle = true;
                    idleSince = -1f;
                }

                if (Time.time > deadline)
                {
                    Assert.Fail($"long idle did not start again within {longIdleTime + TestConfig.LongIdleStartMargin} s " +
                                $"after the cat stood still (animation: {Player.AnimationName})");
                }
                yield return null;
            }

            Assert.IsTrue(leftIdle, $"{input} did not end normal idle, so the test could not check the timer");
            Assert.GreaterOrEqual(idleSince, 0f, "long idle started without normal idle before it");

            float idleTime = Time.time - idleSince;
            Assert.GreaterOrEqual(idleTime, longIdleTime - TestConfig.LongIdleTimingTolerance,
                $"long idle started {idleTime:F2} s after the cat stood still again, but the set time is {longIdleTime} s. " +
                "The timer did not start again after the input.");
            Assert.LessOrEqual(idleTime, longIdleTime + TestConfig.LongIdleStartMargin,
                $"long idle started {idleTime:F2} s after the cat stood still again, later than the set time of {longIdleTime} s");

            // Long idle must also play in full: the start part ends and the loop follows.
            yield return Player.WaitUntilLongIdleLoop(TestConfig.LongIdleStartPartTimeout);
        }

        private IEnumerator WaitForNormalIdle(string when)
        {
            yield return Waits.Until(() => Player.IsInIdleAnimation, TestConfig.AnimationChangeTimeout,
                $"normal idle did not play {when} (animation: {Player.AnimationName})");
        }
    }
}
