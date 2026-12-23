namespace Purrventure.Tests
{
    /// <summary>
    /// Settings for the Play Mode suite. Change values here, not in the tests.
    /// </summary>
    public static class TestConfig
    {
        // Scene and GameObject names (checked in SampleScene.unity)
        public const string SceneName = "SampleScene";
        public const string PlayerName = "Player";
        public const string GroundName = "ground_0";
        public const string CameraName = "Main Camera";

        // Timeouts in seconds
        public const float SceneLoadTimeout = 10f;
        public const float SettleTimeout = 3f;      // SMK-02: player must be on the ground within this time
        public const float LandTimeout = 3f;        // JMP-01: player must land within this time
        public const int SettledFramesInARow = 5;   // so one lucky frame at the top of a bounce does not count

        // Input timing in seconds
        public const float HoldSeconds = 0.5f;      // how long a movement key is held
        public const float ReleaseWait = 0.5f;      // MOV-02: wait after the key is released
        public const float SlideCheck = 0.3f;       // MOV-02: time between two x reads to check for sliding
        public const float FacingCheck = 0.1f;      // MOV-03: wait after release before facing is checked again

        // Tolerances
        public const float SpeedTolerance = 0.05f;      // |linearVelocity.x| compared to speed
        public const float PositionTolerance = 0.05f;   // same height, same x, no sliding
        public const float VelocityZero = 0.05f;        // "not moving"
        public const float MinJumpRise = 0.1f;          // JMP-01: the player clearly went up
        public const float JumpHeightTolerance = 0.1f;  // JMP-02: max height compared to a single jump
        public const float AirTimeTolerance = 0.1f;     // JMP-02: landing time compared to a single jump

        // Long idle (IDL). The long idle time itself is read from the game.
        public const float LongIdleStartMargin = 0.5f;      // long idle must start within long idle time + this
        public const float LongIdleTimingTolerance = 0.1f;  // long idle may start this much earlier (frame timing)
        public const float LongIdleWatchFactor = 1f;        // IDL-01: keep watching long idle for this many long idle times
        public const float LongIdleStartPartTimeout = 2f;   // IDL-02, IDL-03: the start part of long idle must end within this time
        public const float AnimationChangeTimeout = 0.2f;   // IDL-02: the animation must change within this time after input
        public const float TapSeconds = 0.1f;               // IDL-03: how long a short tap holds the key
        public const float TapLeadTime = 0.5f;              // IDL-03: tap this long before long idle could start
    }
}
