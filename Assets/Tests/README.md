# Purrventure automated tests

This folder holds the automated tests for Purrventure, a 2D platformer made in Unity 6.
The tests are written in C# with the Unity Test Framework. They run in Play mode inside the Unity Editor, simulate keyboard input and read the state of objects in the scene.

The test cases come from the test plan in `TEST_CASES.md` in this folder.

## What the suite covers

| ID | Priority | What it checks |
|---|---|---|
| SMK-01 | P1 | The scene loads, the player, the ground and the camera exist, and no error or exception is logged at start-up |
| SMK-02 | P1 | The player spawns and settles on the ground |
| MOV-01 | P1 | The player moves left and right with `A`, `D` and the arrow keys, at the speed set in the game |
| MOV-02 | P1 | The player stops when the key is released and does not slide |
| MOV-03 | P1 | The sprite faces the direction of movement and keeps it after release |
| JMP-01 | P1 | The player jumps from the ground and lands at the starting height |
| JMP-02 | P1 | The player cannot jump again in the air |
| IDL-01 | P2 | Long idle starts after the long idle time set in the game, keeps playing and the player does not move |
| IDL-02 | P2 | Moving right, moving left or jumping ends long idle, and the player runs or jumps as usual |
| IDL-03 | P2 | The long idle timer starts again after a short move or a jump |

The other P2 cases from the test plan (JMP-03, ANI-01, INP-01) will be added later.

Current key bindings used by the tests: left is `A` or `Left Arrow`, right is `D` or `Right Arrow`, jump is `Space`.

## Approach

- The tests check behaviour, not exact numbers. For example "the cat moved right", not "the cat is at x = 1.8".
- Tuning values, such as the player speed, are read from the game. Changing them does not break the tests.
- Every test loads the scene again, so each test starts from the same state and does not depend on other tests.
- The tests wait for a state, such as "the player is on the ground and not moving", instead of waiting a fixed time. The long idle tests (IDL) are the exception: they have to wait for the long idle time set in the game, so they are slower than the other tests.
- Keys are pressed on a test keyboard that only the tests use. The game reads them through its normal input actions. The test keyboard is removed at the end of every test, also when the test fails.
- Unity fails a test if an error or exception is logged while it runs.
- Object names, timeouts and tolerances are kept in one config file.

## Structure

```
Tests/
  TEST_CASES.md            test plan
  README.md
  PlayMode/
    Purrventure.Tests.PlayMode.asmdef   test assembly, only compiled when tests run
    Framework/
      TestConfig.cs         scene and object names, timeouts, tolerances
      TestCategories.cs     category names for [Category(...)]
      PlayModeTestBase.cs   before each test: load the scene and wait until the player settles
      PlayerActor.cs        PlayerActor: values from the player script, waits and actions
      VirtualKeyboard.cs    hold and press keys
      Waits.cs              Waits.Until helper
    Tests/
      SmokeTests.cs         SMK cases
      MovementTests.cs      MOV cases
      JumpTests.cs          JMP cases
      IdleTests.cs          IDL cases
```

The tests only use the actors, not the game objects directly. If a name in the game changes, it is fixed in one place.

## How to run

You need the Unity Editor 6000.0.85f2. The Unity Test Framework package is already in the project.

1. Open the project in Unity and wait until the scripts compile. The Console should show no errors.
2. Open **Window > General > Test Runner**.
3. Open the **PlayMode** tab.
4. Click **Run All**. Unity enters Play mode, runs the tests and goes back to Edit mode.

Run only some tests: select a test or a class and click **Run Selected**. You can also filter by category.

- `P1`: the suite for every build (smoke, movement and jump). In the test plan all P1 cases count as smoke tests.
- `Smoke`: only the start-up checks (SMK-01 and SMK-02).
- `Movement`, `Jump` or `Idle`: one area. Planned areas: `Animation`, `Input`.
- `P2`: core regression, run before merging gameplay changes.
- `KnownIssue`: known bugs, skipped with the bug ID until fixed.

Do not press keys or click in the Game view while the tests run.

## Adding tests for a new feature

1. A new player feature: add a property or an action to `PlayerActor`.
2. A new kind of object, for example an enemy: add `Framework/EnemyActor.cs` with the values and actions the tests need.
3. Add the test cases in a `PlayMode/Tests/<Area>Tests.cs` file that inherits from `PlayModeTestBase`, with the categories from `TestCategories`, for example `[Category(TestCategories.P1)]`.
4. A known bug stays in the suite with the category `KnownIssue` and `[Ignore]` with the bug ID, until it is fixed.
