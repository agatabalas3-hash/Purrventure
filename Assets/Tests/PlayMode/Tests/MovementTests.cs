using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.TestTools;

namespace Purrventure.Tests
{
    /// <summary>MOV: walking left and right (P1).</summary>
    [Category(TestCategories.P1)]
    [Category(TestCategories.Movement)]
    public class MovementTests : PlayModeTestBase
    {
        private const int Right = PlayerActor.Right;
        private const int Left = PlayerActor.Left;

        public struct MoveCase
        {
            public Key Key;
            public int Direction;

            public MoveCase(Key key, int direction)
            {
                Key = key;
                Direction = direction;
            }

            // Shown as the test name in the Test Runner, for example "D-right".
            public override string ToString() => $"{Key}-{(Direction == Right ? "right" : "left")}";
        }

        public static readonly MoveCase[] MoveCases =
        {
            new MoveCase(Key.D, Right),
            new MoveCase(Key.RightArrow, Right),
            new MoveCase(Key.A, Left),
            new MoveCase(Key.LeftArrow, Left),
        };

        [UnityTest]
        public IEnumerator MOV01_MoveWithKeyboard([ValueSource(nameof(MoveCases))] MoveCase move)
        {
            Vector2 start = Player.Position;
            float speed = Player.Speed;

            yield return Player.StartMoving(move.Key);
            yield return new WaitForSeconds(TestConfig.HoldSeconds);
            Vector2 velocity = Player.Velocity;   // read while the key is still down
            Vector2 end = Player.Position;
            yield return Player.StopMoving(move.Key);

            string direction = move.Direction == Right ? "right" : "left";
            Assert.Greater((end.x - start.x) * move.Direction, 0f, $"the cat did not move {direction}");
            Assert.AreEqual(start.y, end.y, TestConfig.PositionTolerance, "height changed while walking");
            Assert.AreEqual(speed, Mathf.Abs(velocity.x), TestConfig.SpeedTolerance, "|linearVelocity.x| is not speed");
            Assert.Greater(velocity.x * move.Direction, 0f, "velocity points the wrong way");
        }

        [UnityTest]
        public IEnumerator MOV02_PlayerStopsWhenKeyReleased()
        {
            yield return Player.Move(PlayerActor.RightKey, TestConfig.HoldSeconds);
            yield return new WaitForSeconds(TestConfig.ReleaseWait);

            Assert.AreEqual(0f, Player.Velocity.x, TestConfig.VelocityZero, "linearVelocity.x is not 0");

            float xBefore = Player.Position.x;
            yield return new WaitForSeconds(TestConfig.SlideCheck);
            Assert.AreEqual(xBefore, Player.Position.x, TestConfig.PositionTolerance, "the cat is still sliding");
        }

        [UnityTest]
        public IEnumerator MOV03_SpriteFacesMovementDirection()
        {
            yield return Player.StartMoving(PlayerActor.LeftKey);
            yield return new WaitForSeconds(TestConfig.HoldSeconds);
            Assert.AreEqual(Left, Player.Facing, "not facing left while moving left");
            yield return Player.StopMoving(PlayerActor.LeftKey);
            yield return new WaitForSeconds(TestConfig.FacingCheck);
            Assert.AreEqual(Left, Player.Facing, $"facing changed after releasing {PlayerActor.LeftKey}");

            yield return Player.StartMoving(PlayerActor.RightKey);
            yield return new WaitForSeconds(TestConfig.HoldSeconds);
            Assert.AreEqual(Right, Player.Facing, "not facing right while moving right");
            yield return Player.StopMoving(PlayerActor.RightKey);
            yield return new WaitForSeconds(TestConfig.FacingCheck);
            Assert.AreEqual(Right, Player.Facing, $"facing changed after releasing {PlayerActor.RightKey}");
        }
    }
}
