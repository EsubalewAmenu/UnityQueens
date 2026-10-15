# Queens

A portrait Unity logic puzzle: place exactly one queen in every row, column,
and colored region. Queens cannot touch, including diagonally. Distant diagonal
queens are allowed.

Open `Assets/Scenes/Landing_Page.unity` and press Play. The existing landing and
gameplay scenes now bootstrap Queens through `QueensGame`. The new campaign has
**ten playable tutorials**, with **500 levels planned**. Each level unlocks after
the previous one. The chooser scrolls through all ten lessons; the remaining 490
levels are design ideas only.

Tap a cell to cycle **empty → X → queen → empty**. Conflicting queens are outlined
and described in text. Undo, undoable Clear, rule-based Hint, saved boards, and
completion progress are included. Hints explain a deduction and highlight its
square; they do not place a queen automatically or read the stored solution.
Colors also have letter labels and heavy boundaries for clarity. Queens labeled
**FIXED** are tutorial givens and cannot be removed by tapping, Undo, or Clear.
Level 1 asks for only two placements; Level 2 asks for three. Levels 9 and 10
include short guided X/Undo exercises, with their progress saved across sessions.
Level 8 uses 5×5 with two givens to demonstrate an actual distant-diagonal pair;
all other current levels are 4×4.

The revised campaign starts fresh under `Queens.v2.*` keys, so old two-level
completion does not bypass the tutorials. Prior saved preferences are retained.

## Puzzle design

See [the detailed opening puzzle designs](Docs/OpeningLevels.md), including region
maps, intended learning goals, solutions, and the future difficulty structure.
Data lives in `Assets/Resources/QueensLevels/level_001.json` through `level_010.json`.
IDs must be consecutive. Every board is checked for connected regions, exactly
one region per board row, a legal stored solution, and exactly one solution.

## Validation

Use **Tools → Queens → Validate Tutorial Campaign** in Unity, or run:

```sh
Unity -batchmode -nographics -projectPath "$PWD" \
  -executeMethod Queens.Editor.QueensValidation.Run -quit -logFile /tmp/queens.log
```

This checks uniqueness, connected regions, local diagonal rules, conflicts,
interaction state, save validation, Undo/Clear, and full logical hint walkthroughs
without guessing. **Tools → Queens → Render Tutorial Previews** additionally
checks all ten tutorials through their UI buttons, progression, fixed-queen
buttons, and scroll access to Level 10, then renders initial and completed screens.
Preview validation restores player preferences afterward. Reports are written to `Docs/`. The copied project targeted
Unity 6000.3.23f1; local validation uses the installed 6000.3.26f1 patch.

## Project identity

Product: **Queens**. Local package identifier: `com.herma.queensgame`.
Queens progress uses `Queens.v2.*` PlayerPrefs keys, separate from the old game.
The old levels, Number Trail code, ads/hint-credit economy, editor tests, store
screenshots, icons, and release automation have been removed. Android project
setup and the Unity rendering/input packages remain available. Configure a new
app icon, signing identity, and store listing before release.
