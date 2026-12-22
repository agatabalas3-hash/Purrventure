using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Purrventure.Tests
{
    /// <summary>
    /// Before each test: load SampleScene again, add the test keyboard,
    /// and wait until the cat stands still on the ground.
    /// After each test: remove the test keyboard.
    /// </summary>
    public abstract class PlayModeTestBase
    {
        protected VirtualKeyboard Keyboard;
        protected PlayerActor Player;

        /// <summary>Game time when the scene finished loading. The game's timers cannot be older than this.</summary>
        protected float SceneLoadedTime;

        /// <summary>Smoke tests set this to false, because they check the start-up itself.</summary>
        protected virtual bool SettlePlayerBeforeTest => true;

        [UnitySetUp]
        public IEnumerator LoadSceneAndPlayer()
        {
            Keyboard = new VirtualKeyboard();
            yield return LoadScene();
            SceneLoadedTime = Time.time;
            Player = new PlayerActor(FindObject(TestConfig.PlayerName), Keyboard);

            if (SettlePlayerBeforeTest)
            {
                yield return Player.WaitUntilSettled(TestConfig.SettleTimeout);
            }
        }

        [UnityTearDown]
        public IEnumerator RemoveKeyboard()
        {
            Keyboard?.Dispose();
            Keyboard = null;
            Player = null;
            yield return null;
        }

        protected static IEnumerator LoadScene()
        {
            AsyncOperation load = SceneManager.LoadSceneAsync(TestConfig.SceneName, LoadSceneMode.Single);
            Assert.IsNotNull(load,
                $"Scene '{TestConfig.SceneName}' could not be loaded. Is it in the scene list of the build profile?");
            yield return Waits.Until(() => load.isDone, TestConfig.SceneLoadTimeout,
                $"Scene '{TestConfig.SceneName}' did not finish loading");
        }

        protected static GameObject FindObject(string name)
        {
            GameObject found = GameObject.Find(name);
            Assert.IsNotNull(found, $"'{name}' not found in the scene");
            return found;
        }
    }
}
