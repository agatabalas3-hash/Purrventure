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
        private const string LongIdleTimeField = "longIdleTime";
        private const Key JumpKey = Key.Space;

        // Keys and directions shared by the tests
        public const Key RightKey = Key.D;
        public const Key LeftKey = Key.A;
        public const int Right = 1;    // same values as Facing
        public const int Left = -1;

        // Animator state names (Assets/Animations/Player.controller)
        private const string IdleState = "PlayerIdle";
        private const string LongIdleStartState = "PlayerLongIdleStart";
        private const string LongIdleState = "PlayerLongIdle";
        private const string RunState = "PlayerRun";
        private const string AirState = "PlayerAir";

        private static readonly string[] KnownStates =
        {
            IdleState, LongIdleStartState, LongIdleState, RunState, AirState,
        };

        private const BindingFlags AnyInstanceField =
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

        private readonly Component _script;
        private readonly Rigidbody2D _body;
        private readonly Collider2D _collider;
        private readonly Animator _animator;
        private readonly VirtualKeyboard _keyboard;

        public GameObject GameObject { get; }

        public PlayerActor(GameObject gameObject, VirtualKeyboard keyboard)
        {
            GameObject = gameObject;
            _keyboard = keyboard;
            _script = FindScript(gameObject, ScriptName);
            _body = gameObject.GetComponent<Rigidbody2D>();
            _collider = gameObject.GetComponent<Collider2D>();
            _animator = gameObject.GetComponent<Animator>();
            Assert.IsNotNull(_script, $"'{gameObject.name}' has no {ScriptName} component");
            Assert.IsNotNull(_body, $"'{gameObject.name}' has no Rigidbody2D");
            Assert.IsNotNull(_collider, $"'{gameObject.name}' has no Collider2D");
            Assert.IsNotNull(_animator, $"'{gameObject.name}' has no Animator");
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

        /// <summary>Seconds of standing still before long idle starts. Read from the game.</summary>
        public float LongIdleTime => Read<float>(LongIdleTimeField);

        /// <summary>On the ground and not moving.</summary>
        public bool IsSettled =>
            IsGrounded
            && Mathf.Abs(Velocity.x) <= TestConfig.VelocityZero
            && Mathf.Abs(Velocity.y) <= TestConfig.VelocityZero;

        // ---------- animation ----------

        /// <summary>The normal idle animation plays (not long idle).</summary>
        public bool IsInIdleAnimation => InState(IdleState);

        /// <summary>The long idle animation plays: its start part or its loop.</summary>
        public bool IsInLongIdle => InState(LongIdleStartState) || InState(LongIdleState);

        /// <summary>The loop part of long idle plays (after its start part).</summary>
        public bool IsInLongIdleLoop => InState(LongIdleState);

        public bool IsInRunAnimation => InState(RunState);
        public bool IsInAirAnimation => InState(AirState);

        /// <summary>Name of the current animator state, for failure messages.</summary>
        public string AnimationName
        {
            get
            {
                foreach (string state in KnownStates)
                {
                    if (InState(state))
                    {
                        return state;
                    }
                }
                return "unknown";
            }
        }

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

        /// <summary>
        /// Wait until the long idle loop plays, so the start part of long idle has finished
        /// and long idle is fully visible.
        /// </summary>
        public IEnumerator WaitUntilLongIdleLoop(float timeout)
        {
            yield return Waits.Until(() => IsInLongIdleLoop, timeout,
                $"the long idle loop did not start (animation: {AnimationName})");
        }

        // ---------- actions ----------

        /// <summary>Start holding a movement key. The cat keeps moving until StopMoving.</summary>
        public IEnumerator StartMoving(Key key)
        {
            yield return _keyboard.Hold(key);
        }

        /// <summary>Release a movement key.</summary>
        public IEnumerator StopMoving(Key key)
        {
            yield return _keyboard.Release(key);
        }

        /// <summary>Hold a movement key for the given time, then release it.</summary>
        public IEnumerator Move(Key key, float seconds)
        {
            yield return _keyboard.HoldFor(key, seconds);
        }

        public IEnumerator Jump()
        {
            yield return _keyboard.Press(JumpKey);
        }

        /// <summary>
        /// Jump, then follow the cat frame by frame until it stands still on the ground again.
        /// With pressAgainOnDescent, jump is pressed once more when the cat starts to fall (JMP-02).
        /// </summary>
        public IEnumerator JumpAndLand(JumpResult result, bool pressAgainOnDescent = false)
        {
            result.StartY = Position.y;
            float startTime = Time.time;

            yield return Jump();

            while (true)
            {
                result.MaxRise = Mathf.Max(result.MaxRise, Position.y - result.StartY);
                result.SawAirAnimation |= IsInAirAnimation;
                if (!IsGrounded)
                {
                    result.LeftGround = true;
                }
                if (result.LeftGround && IsSettled)
                {
                    break;
                }
                if (Time.time - startTime > TestConfig.LandTimeout)
                {
                    Assert.Fail($"the cat did not land within {TestConfig.LandTimeout} s");
                }

                if (pressAgainOnDescent && !result.SecondPressSent && result.LeftGround && Velocity.y < 0f)
                {
                    result.SecondPressSent = true;
                    yield return Jump();
                    continue;
                }
                yield return null;
            }

            result.AirTime = Time.time - startTime;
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

        private bool InState(string stateName)
        {
            return _animator.GetCurrentAnimatorStateInfo(0).shortNameHash == Animator.StringToHash(stateName);
        }

        private T Read<T>(string fieldName)
        {
            FieldInfo field = _script.GetType().GetField(fieldName, AnyInstanceField);
            Assert.IsNotNull(field, $"Field '{fieldName}' not found in {ScriptName}. Was it renamed in Player.cs?");
            return (T)field.GetValue(_script);
        }
    }

    /// <summary>What happened during one jump. Filled in by PlayerActor.JumpAndLand.</summary>
    public class JumpResult
    {
        public float StartY;
        public float MaxRise;            // highest point above StartY
        public float AirTime;            // seconds from the jump press until settled again
        public bool LeftGround;          // isGrounded turned false at some point
        public bool SawAirAnimation;     // the jump or fall animation played
        public bool SecondPressSent;     // JMP-02: jump was pressed again during the descent
    }
}
