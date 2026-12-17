using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace Purrventure.Tests
{
    /// <summary>
    /// A keyboard that only the tests use. Keys are pressed by sending input events to it,
    /// so the game reads them through its normal input actions (Player/Move, Player/Jump).
    /// The real keyboard is not touched.
    /// </summary>
    public class VirtualKeyboard : IDisposable
    {
        private readonly Keyboard _keyboard;
        private readonly HashSet<Key> _held = new HashSet<Key>();
        private readonly InputSettings.BackgroundBehavior _originalBackgroundBehavior;
#if UNITY_EDITOR
        private readonly InputSettings.EditorInputBehaviorInPlayMode _originalEditorBehavior;
#endif

        public VirtualKeyboard()
        {
            // Change two input settings during the test, so keyboard input reaches the game
            // even when the Game view or the editor does not have focus (for example while the
            // Test Runner window is focused). The old values are restored in Dispose().
            // The settings object itself is not replaced: the Input System destroys
            // settings that are not saved as an asset when they are replaced.
            InputSettings settings = InputSystem.settings;
            _originalBackgroundBehavior = settings.backgroundBehavior;
            settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
#if UNITY_EDITOR
            _originalEditorBehavior = settings.editorInputBehaviorInPlayMode;
            settings.editorInputBehaviorInPlayMode =
                InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
#endif

            _keyboard = InputSystem.AddDevice<Keyboard>("TestKeyboard");
        }

        /// <summary>Press the key and keep it down. The game sees it in the next frame.</summary>
        public IEnumerator Hold(Key key)
        {
            _held.Add(key);
            SendState();
            yield return null;
        }

        /// <summary>Let go of the key. The game sees it in the next frame.</summary>
        public IEnumerator Release(Key key)
        {
            _held.Remove(key);
            SendState();
            yield return null;
        }

        /// <summary>Hold the key for the given time (game time), then release it.</summary>
        public IEnumerator HoldFor(Key key, float seconds)
        {
            yield return Hold(key);
            yield return new WaitForSeconds(seconds);
            yield return Release(key);
        }

        /// <summary>A short press: down for one frame, then up.</summary>
        public IEnumerator Press(Key key)
        {
            yield return Hold(key);
            yield return Release(key);
        }

        private void SendState()
        {
            var keys = new Key[_held.Count];
            _held.CopyTo(keys);
            InputSystem.QueueStateEvent(_keyboard, new KeyboardState(keys));
        }

        public void Dispose()
        {
            if (_keyboard != null && _keyboard.added)
            {
                InputSystem.RemoveDevice(_keyboard);
            }

            InputSettings settings = InputSystem.settings;
            if (settings != null)
            {
                settings.backgroundBehavior = _originalBackgroundBehavior;
#if UNITY_EDITOR
                settings.editorInputBehaviorInPlayMode = _originalEditorBehavior;
#endif
            }
        }
    }
}
