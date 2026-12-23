namespace Purrventure.Tests
{
    /// <summary>
    /// Category names for [Category(...)]. Use these constants instead of typing the names,
    /// so a typo is a compile error and not a new, silent category.
    /// The names match the test plan and the README.
    /// </summary>
    public static class TestCategories
    {
        // Priority
        public const string P1 = "P1";   // smoke, run on every build
        public const string P2 = "P2";   // core regression, run before merging gameplay changes

        // Area
        public const string Smoke = "Smoke";
        public const string Movement = "Movement";
        public const string Jump = "Jump";
        public const string Idle = "Idle";
        public const string Animation = "Animation";
        public const string Input = "Input";

        // Known bugs, skipped with [Ignore] and the bug ID until they are fixed
        public const string KnownIssue = "KnownIssue";
    }
}
