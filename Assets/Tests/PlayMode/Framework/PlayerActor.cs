using System.Collections;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Purrventure.Tests
{
    /// <summary>
    /// The only place where tests read or control the cat.
    /// Player.cs has no assembly definition, so the tests cannot use the Player type directly.
    /// They read its fields by name instead. If a name in Player.cs changes, fix it here.
    /// </summary>
    public class PlayerActor
    {
        private const string ScriptName = "Player";             // Assets/Scripts/Player.cs
        private const string IsGroundedField = "_isGrounded";   // private field
        private const string SpeedField = "speed";
        private const string JumpForceField = "jumpForce";
        private const Key JumpKey = Key.Space;

        private const BindingFlags AnyInstanceField =
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

        private readonly Component _script;
        private readonly Rigidbody2D _body;
        private readonly Collider2D _collider;
        private readonly VirtualKeyboard _keyboard;

        public GameObject GameObject { get; }

        public PlayerActor(GameObject gameObject, VirtualKeyboard keyboard)
        {
            GameObject = gameObject;
            _keyboard = keyboard;
            _script = FindScript(gameObject, ScriptName);
            _body = gameObject.GetComponent<Rigidbody2D>();
            _collider = gameObject.GetComponent<Collider2D>();
            Assert.IsNotNull(_script, $"'{gameObject.name}' has no {ScriptName} component");
            Assert.IsNotNull(_body, $"'{gameObject.name}' has no Rigidbody2D");
            Assert.IsNotNull(_collider, $"'{gameObject.name}' has no Collider2D");
        }

        // ---------- values from the game ----------

        public Vector2 Position => GameObject.transform.position;
        public Vector2 Velocity => _body.linearVelocity;
        public Bounds Bounds => _collider.bounds;

        /// <summary>1 when the sprite faces right, -1 when it faces left.</summary>
        public int Facing => GameObject.transform.localScale.x < 0 ? -1 : 1;

        public bool IsGrounded => Read<bool>(IsGroundedField);

        /// <summary>Read from the game, so tests do not break when it is tuned.</summary>
        public float Speed => Read<float>(SpeedField);
        public float JumpForce => Read<float>(JumpForceField);

        /// <summary>On the ground and not moving.</summary>
        public bool IsSettled =>
            IsGrounded
            && Mathf.Abs(Velocity.x) <= TestConfig.VelocityZero
            && Mathf.Abs(Velocity.y) <= TestConfig.VelocityZero;

        // ---------- waiting ----------

        /// <summary>Wait until the cat is settled for several frames in a row.</summary>
        public IEnumerator WaitUntilSettled(float timeout)
        {
            int framesInARow = 0;
            yield return Waits.Until(() =>
            {
                framesInARow = IsSettled ? framesInARow + 1 : 0;
                return framesInARow >= TestConfig.SettledFramesInARow;
            }, timeout, "Player did not settle on the ground");
        }

        // ---------- actions ----------

        public IEnumerator Move(Key key, float seconds)
        {
            yield return _keyboard.HoldFor(key, seconds);
        }

        public IEnumerator Jump()
        {
            yield return _keyboard.Press(JumpKey);
        }

        /// <summary>
        /// Finds a script on the object by its class name.
        /// GetComponent(string) does not find it from the test assembly, so the components are checked one by one.
        /// </summary>
        private static Component FindScript(GameObject gameObject, string className)
        {
            foreach (MonoBehaviour behaviour in gameObject.GetComponents<MonoBehaviour>())
            {
                if (behaviour != null && behaviour.GetType().Name == className)
                {
                    return behaviour;
                }
            }
            return null;
        }

        private T Read<T>(string fieldName)
        {
            FieldInfo field = _script.GetType().GetField(fieldName, AnyInstanceField);
            Assert.IsNotNull(field, $"Field '{fieldName}' not found in {ScriptName}. Was it renamed in Player.cs?");
            return (T)field.GetValue(_script);
        }
    }
}
