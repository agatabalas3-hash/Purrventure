using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Purrventure.Tests
{
    /// <summary>SMK: is the game still playable? (P1)</summary>
    [Category(TestCategories.P1)]
    [Category(TestCategories.Smoke)]
    public class SmokeTests : PlayModeTestBase
    {
        protected override bool SettlePlayerBeforeTest => false;

        [UnityTest]
        public IEnumerator SMK01_GameStartsAndSceneIsPlayable()
        {
            // Let the scene run a few frames, so Awake, Start and the first Updates have run.
            for (int i = 0; i < 10; i++)
            {
                yield return null;
            }

            Assert.AreEqual(TestConfig.SceneName, SceneManager.GetActiveScene().name, "wrong scene is active");
            FindObject(TestConfig.PlayerName);
            FindObject(TestConfig.GroundName);
            FindObject(TestConfig.CameraName);

            // Catches R-01: Player.Awake throws if Player/Move or Player/Jump is missing.
            LogAssert.NoUnexpectedReceived();
        }

        [UnityTest]
        public IEnumerator SMK02_PlayerSpawnsAndSettlesOnTheGround()
        {
            yield return Player.WaitUntilSettled(TestConfig.SettleTimeout);

            Bounds ground = FindObject(TestConfig.GroundName).GetComponent<Collider2D>().bounds;
            Bounds cat = Player.Bounds;

            Assert.IsTrue(Player.IsGrounded, "isGrounded is false");
            Assert.AreEqual(0f, Player.Velocity.x, TestConfig.VelocityZero, "linearVelocity.x is not 0");
            Assert.AreEqual(0f, Player.Velocity.y, TestConfig.VelocityZero, "linearVelocity.y is not 0");
            Assert.GreaterOrEqual(cat.min.y, ground.max.y - TestConfig.PositionTolerance,
                "the cat is sunk into the ground");
            Assert.That(Player.Position.x, Is.InRange(ground.min.x, ground.max.x),
                $"the cat is not above {TestConfig.GroundName}");
        }
    }
}
