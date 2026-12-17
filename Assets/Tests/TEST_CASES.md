# Purrventure Test Plan

**Under test:** the playable game scene, Unity 6
**Automation:** Unity Test Framework (Play Mode tests in C#). AltTester stays in the project for later.

This plan describes what the game should do, not how the code is built. Names of objects, scripts, fields and settings are kept in the test code and its README, because they can change.

---

## 1. Test strategy

The game is at an early stage, and the player mechanics, levels and enemies will change a lot. Because of that, I keep the automated suite small and focused on one question: is the game still playable?

- The suite checks behaviour, not exact numbers. For example "the cat moved right" or "the cat came back to the same height", rather than exact coordinates.
- Tuning values, such as the running speed and the jump strength, are read from the game, so changing them does not break the tests.
- Times and tolerances are kept in one test configuration, not in this plan.
- Known risks get a short manual check first. I automate one only when it turns out to be a real bug.

---

## 2. Test environment

- Unity Editor with the Unity Test Framework
- Tests run in Play mode from the Test Runner
- Keyboard input comes from a test keyboard that only the tests use, so the game reads it like a real keyboard

---

## 3. Automated test cases (core suite)

Priority: **P1** = smoke, run on every build. **P2** = core regression, run before merging gameplay changes.

Controls: the game has keys to move left, move right and jump, with two keys for each direction. The current key bindings are listed in the README.

| ID | Pri | Title | Steps | Expected result |
|---|---|---|---|---|
| **SMK-01** | P1 | Game starts and the scene is playable | Load the game scene | The scene is loaded; the cat, the ground and the camera exist; no error or exception is logged at start-up. *Catches R-01* |
| **SMK-02** | P1 | Cat spawns and settles on the ground | Load the game scene and wait a short time | The cat stands on the ground (not inside it, not falling) and does not move |
| **MOV-01** | P1 | Move left and right with the keyboard | Hold a movement key for a short time. One test case per key: both right keys and both left keys | The cat moves in the direction of the key, stays at the same height and runs at the speed set in the game |
| **MOV-02** | P1 | Cat stops when the key is released | Hold right, release, wait | The cat stops and does not slide |
| **MOV-03** | P1 | Cat faces the direction it moves | Hold left, then right | The cat faces left while moving left and right while moving right; it keeps facing that way after the key is released |
| **JMP-01** | P1 | Jump from the ground and land | Press jump while standing on the ground | The cat goes up, leaves the ground, and within a few seconds stands on the ground again at the starting height |
| **JMP-02** | P1 | No jump in the air | Jump, then press jump again while falling | Only one jump: the highest point is the same as a single jump, and the cat does not stay in the air longer |
| **JMP-03** | P2 | Jump while running keeps horizontal movement | Hold right, press jump | The cat keeps its running speed during the jump and lands to the right of the take-off point |
| **ANI-01** | P2 | Animation follows the cat's state | Stand still, then run, then jump | The idle animation plays when standing still, the run animation when running, and the jump or fall animation in the air |
| **INP-01** | P2 | Up or down does not change the running speed | Hold right alone, then right together with up | The running speed is the same in both cases. ***Expected to fail today (R-02).*** Kept in the suite as a known issue, skipped until the owner decides |

A suite this size runs in about 1 minute. It stays valid through most tuning and level
changes, because it checks behaviour and relations, not exact coordinates.

---

## 4. Risks and exploratory checks (Windows)

These are the risks I see for the Windows build with keyboard at this stage. I will add new ones as the game grows, and add risks for other platforms and devices only when I plan to support them.

Status on 2026-12-17, after the first full P1 run in the Editor (all P1 tests passed) and manual checks:

| ID | Risk | How to check | Status |
|---|---|---|---|
| **R-01** | The controls are not set up in the build, so the cat cannot move or jump at all. | Start a Windows build and check the game log. Covered in the Editor by SMK-01. | Checked. SMK-01 passes in the Editor, and a manual check of the Windows build found no problem. |
| **R-02** | Holding up or down together with left or right makes the cat run slower. | INP-01, plus a manual check with the arrow keys and WASD. | Open. Not checked yet. INP-01 is a P2 case. |
| **R-03** | The cat can jump again while it is still close to the ground: right after take-off or just before landing. This can give a second or higher jump. | Press jump very fast several times on take-off, and press it again just before landing. Compare the jumps with a normal one. | Checked manually, no problem found. JMP-02 only covers a second press high in the air. |
| **R-04** | The cat can jump in the air while touching the side of a platform. | Fall next to the platform edge while pushing towards it, then press jump. | Open. The current scene has no platform to test it on. Check when platforms are added. |

---

## 5. Framework structure

The suite has these parts. The README in this folder lists the files.

- **Test configuration:** names, times and tolerances in one place.
- **Waits:** wait until a state is reached, with a time limit and a clear failure message.
- **Test keyboard:** holds and presses keys for the tests.
- **Actors:** one class per kind of game object (the cat now; enemies and collectibles when they exist). Only the actors read or control the game.
- **Test base:** before each test, loads the game scene again and waits until the cat settles.
- **Test classes:** one class per area, named after the ID prefix: smoke (SMK), movement (MOV, INP), jump (JMP), animation (ANI).

Every test is tagged with its priority and its area, and known bugs get a separate tag. The suite for every build is all P1 tests. The exact tag names are listed in the README.

Rules:

1. Tests use the actors, not the game objects directly. If something in the game is renamed, I fix it in one place.
2. No fixed level coordinates in tests. Positions are compared to the spawn point.
3. Every new mechanic gets 1 to 3 cases: it works, it is blocked when it should be, and its animation is correct.
4. Known bugs stay in the suite with the known-bug tag and are skipped with the bug ID, until they are fixed.

---

## 6. Coverage plan for upcoming features

When a feature is delivered, I pick the 1 to 3 most important cases from this table and add them to the suite.

| Feature | First cases to add |
|---|---|
| Long idle state and animation | Long idle starts after the set time without input; any move or jump input ends it; the cat can move and jump straight from long idle; the timer starts again after each input |
| New player mechanics | Action works when allowed; blocked when not allowed (e.g. in air); animation is correct; no conflict with jump/move |
| Lives, damage, immunity | Hit reduces lives by 1; no second hit during immunity; immunity ends after the set time; game over at 0 lives |
| Enemies | Contact damages the player; the player can defeat the enemy (if designed); enemy stays in its patrol area |
| Environment (platforms, hazards, tilemaps) | Can land on and jump from each new platform type; hazard damages/kills; no wall-jump or stuck spots on edges |
| Death / respawn / falling off | Falling below the level ends the run or respawns; state resets correctly after respawn |
| Collectibles | Pick-up increases the counter once; object disappears; sound plays |
| Level end | Reaching the goal shows the win state; input disabled or next level loads |
| Camera | Follows the player; player stays in view while moving and jumping |
| UI / menus / pause | Start, pause and resume, restart; input does not reach the player while paused |
| Audio | Jump/hit/coin sounds play once per event |

---

## 7. Entry and exit criteria

- **Entry:** the project compiles with no errors; SMK-01 passes.
- **Exit for a gameplay change:** all P1 pass; P2 pass or are skipped with a logged bug;
  risks from section 4 that the change touches were re-checked manually.
