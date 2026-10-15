# Queens

A portrait Unity logic puzzle: place exactly one queen in every row, column,
and colored region. Queens cannot touch, including diagonally. Distant diagonal
queens are allowed.

Open `Assets/Scenes/Landing_Page.unity` and press Play. The existing landing and
gameplay scenes now bootstrap Queens through `QueensGame`. The new campaign has
**two playable levels**, with **500 levels planned**. Level 2 unlocks after Level 1.
The remaining 498 puzzles are not generated or presented as playable content.

Tap a cell to cycle **empty → X → queen → empty**. Conflicting queens are outlined
and described in text. Undo, undoable Clear, rule-based Hint, saved boards, and
completion progress are included. Hints explain a deduction and highlight its
square; they do not place a queen automatically or read the stored solution.
Colors also have letter labels and heavy boundaries for clarity.

## Puzzle design

See [the detailed opening puzzle designs](Docs/OpeningLevels.md), including region
maps, intended learning goals, solutions, and the future difficulty structure.
Data lives in `Assets/Resources/QueensLevels/level_001.json` and `level_002.json`.
IDs must be consecutive. Every board is checked for connected regions, exactly
one region per board row, a legal stored solution, and exactly one solution.

## Validation

Use **Tools → Queens → Validate Opening Puzzles** in Unity, or run:

```sh
Unity -batchmode -nographics -projectPath "$PWD" \
  -executeMethod Queens.Editor.QueensValidation.Run -quit -logFile /tmp/queens.log
```

This checks uniqueness, connected regions, local diagonal rules, conflicts,
interaction state, save validation, Undo/Clear, and full logical hint walkthroughs
without guessing. Reports are written to `Docs/`. The copied project targeted
Unity 6000.3.23f1; local validation uses the installed 6000.3.26f1 patch.

## Project identity

Product: **Queens**. Local package identifier: `com.herma.queensgame`.
Queens progress uses `Queens.v1.*` PlayerPrefs keys, separate from the old game.
The old levels, Number Trail code, ads/hint-credit economy, editor tests, store
screenshots, icons, and release automation have been removed. Android project
setup and the Unity rendering/input packages remain available. Configure a new
app icon, signing identity, and store listing before release.
