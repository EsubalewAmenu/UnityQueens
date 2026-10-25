# Queens: Color Kingdoms

A portrait Unity logic puzzle: place exactly one queen in every row, column,
and colored region. Queens cannot touch, including diagonally. Distant diagonal
queens are allowed.

Open `Assets/Scenes/Landing_Page.unity` and press Play. The existing landing and
gameplay scenes now bootstrap Queens through `QueensGame`. The new campaign has
**500 playable levels**, completing the full campaign. Levels 1–2 are guided
introductions; Levels 3–500 are normal puzzles with no prefilled queens, forced
exercises, or automatic target highlights. Each level unlocks after the previous
one. The chooser scrolls through all 500 levels.
It opens centered on the latest unfinished unlocked level, highlights that row,
and allows normal manual scrolling. When all levels are complete, it opens at the last level.

Tap a cell to cycle **empty → X → queen → empty**. **Drag across empty cells to
mark X**: fast movement paints crossed cells, starting on an X erases marks, queens are kept,
and one Undo reverts the whole painting or erasing stroke.
Completed levels reopen clean, preserving tutorial givens and completion/unlocks.
Unfinished levels continue to resume saved moves. Level 339 revision 2 rejects the old
board save while preserving completion/unlock progress. Releasing a drag does not add another tap.
Undo, undoable Clear,
rule-based hints, saved boards, conflict highlighting, and completion progress are
included. Tutorial queens marked **FIXED** are immutable. Level 1 asks for two
placements; Level 2 asks for three. Levels 8, 24, and 26–29 are 5×5.
Levels 31–70 are also 5×5 except the 4×4 recovery at Level 35.
Levels 71–110 introduce 6×6 boards at the catalog’s designated levels; the
remaining boards in that range are 5×5. Levels 111–150 are 6×6 except the
5×5 recovery at Level 115. Levels 151–190 are 6×6 except Levels 184 and
186–189, which introduce 7×7 boards. Levels 191–230 are 7×7 except the
6×6 boards at Levels 195, 201–203, 205, 210, and 215. Levels 231–300 are all 7×7. Levels 301–310 are 7×7 except Levels 304 and
306–309, which introduce 8×8 boards. Every color in Levels 301–320 has at least
three cells; these boards start with exclusions. Levels 311–350 are 8×8 except the
7×7 boards at Levels 315, 321–323, 325, 330, and 335. Levels 351–390 are all 8×8.
Levels 391–430 follow the catalog: Levels 401–403, 405, 410, and 415 are 7×7;
Levels 424 and 426–429 are 9×9; the rest are 8×8. Levels 431–470 are 9×9 except the 8×8 boards at Levels 435, 441–443, 445, 450,
455, 461–463, 465, and 470. Levels 471–500 are 9×9 except the 8×8 boards at Levels 475, 481–483, 485,
490, and 495. Earlier boards not listed here are 4×4.
Level 500 ends with four forced crowns and a campaign-complete message.

**Ads start at Level 5**. Android release builds use the supplied production IDs;
Unity Editor and development builds always use Google test IDs. iOS remains in
test mode until its production IDs are provided. Eligible gameplay has an
adaptive top banner, completion-only interstitials with a 60-second fullscreen
gap, and voluntary rewarded ads granting 3 hint credits. Levels 1–4 have free
hints; each new actionable hint costs 1 credit from Level 5. Undo/Clear stay free.
The editor shows labeled simulations; development mobile builds use native
Google test ads.
See [ads configuration and device checks](Docs/Ads.md).

Tutorial progress stays under `Queens.v2.*`. Normal-board revisions were increased
so saved prefilled tutorial boards for Levels 3–10 do not restore into regular
puzzles. Existing completion/unlock progress and earned hint credits are preserved.


## Daily play and feedback

The home screen offers a **daily 6×6 puzzle** and a month calendar with completion
crowns, current streak, and best streak. Daily play uses 365 separately authored,
uniquely solvable boards, rotating by local device date from 20 October 2026.
It works offline. The active puzzle keeps its starting date across midnight;
returning home picks up the new day. Daily saves and completion history are
separate from campaign progress; unfinished boards resume and completed replays
start clean. Replaying never adds a streak day. Yesterday's streak remains visible
until today's opportunity has passed. Daily hints use the existing wallet and
voluntary rewarded ads; daily play follows the Level 5 ad policy and 60-second gap.

**Settings** offers separate sound, animation, and completion-haptics toggles.
Placement has a gentle crown pop and soft synthesized tones; completion adds a
brief crown wave and chime before any eligible ad. Sounds and animations default
on; completion haptics default off. Settings persist across sessions. Native sound
and vibration should also be checked on a physical mobile device.

X hints highlight every currently available square justified by the same
reservation, shared conflict, pair, or triple. One credit covers the whole group.
Marking some highlighted squares keeps the remaining targets visible; asking
again for that same unfinished group is free. Players still mark the squares
manually, including by dragging. Changing a queen or an unrelated mark cancels
the group so stale guidance cannot persist. Queen-placement hints remain single-cell.

Hint checks identify queens that cannot appear in any legal completion, using
the rules rather than the stored answer. These queens turn red, with a direct
removal message, at no hint-credit cost. Incorrect X marks do not make a valid
queen red, and no moves are removed automatically.

See [daily and presentation validation](Docs/daily-feedback-validation.txt).

Daily challenge reminders are opt-in, default to 19:00 local time, and use 12 rotating messages.
Settings includes a reminder hour and off switch. [Reminder behavior and device checks](Docs/DailyReminders.md).

Completing a puzzle opens a popup with Next Level and Share. Native sharing includes the
achievement and Google Play link; [sharing behavior and device checks](Docs/Sharing.md).

## Puzzle design

See [the detailed opening puzzle designs](Docs/OpeningLevels.md), [Levels 11–30](Docs/Levels11-30.md), [Levels 31–70](Docs/Levels31-70.md), [Levels 71–110](Docs/Levels71-110.md), [Levels 111–150](Docs/Levels111-150.md), [Levels 151–190](Docs/Levels151-190.md), [Levels 191–230](Docs/Levels191-230.md), [Levels 231–270](Docs/Levels231-270.md), [Levels 271–310](Docs/Levels271-310.md), [Levels 311–350](Docs/Levels311-350.md), [Levels 351–390](Docs/Levels351-390.md), [Levels 391–430](Docs/Levels391-430.md), [Levels 431–470](Docs/Levels431-470.md), and [Levels 471–500](Docs/Levels471-500.md), including region
maps, intended learning goals, solutions, and the current onboarding policy.
Data lives in `Assets/Resources/QueensLevels/level_001.json` through `level_500.json`.
IDs must be consecutive. Every board is checked for connected regions, exactly
one region per board row, a legal stored solution, and exactly one solution.

## Validation

Use **Tools → Queens → Validate Campaign** in Unity, or run:

```sh
Unity -batchmode -nographics -projectPath "$PWD" \
  -executeMethod Queens.Editor.QueensValidation.Run -quit -logFile /tmp/queens.log
```

This checks uniqueness, connected regions, local diagonal rules, conflicts,
interaction state, save validation, Undo/Clear, and full logical hint walkthroughs
without guessing. Incorrect queens receive a direct red highlight; if X marks block completion, hints
give free Undo/Clear guidance without changing the board or consulting its stored answer.
Row and column reservation hints explain why a color owns a line
even before its queen is placed. Shared-touch and mixed-conflict hints explain
all-candidate exclusions; line-to-color hints explain when a row or column owns
a color. Two-color hints name the two rows or columns reserved by a pair,
without choosing either queen. Three-color hints reserve the union of three rows
or columns, allowing the colors to use different subsets of those lines. Line-pair hints explain when two rows reserve
two columns or two columns reserve two rows. **Tools → Queens → Render Campaign Previews** additionally
checks all 500 puzzles through their UI buttons, progression, fixed tutorial queen
buttons, and scroll access to Level 500, then renders initial and completed screens.
Preview validation restores player preferences afterward. Reports are written to `Docs/`. The copied project targeted
Unity 6000.3.23f1; local validation uses the installed 6000.3.26f1 patch.

## Project identity

Product: **Queens: Color Kingdoms**. Local package identifier: `com.herma.queensgame`.
Queens progress uses `Queens.v2.*` PlayerPrefs keys, separate from the old game.
The old levels, Number Trail puzzle code, editor tests, store
screenshots, icons, and release automation have been removed. Queens now has its
own test-ad and hint-credit integration. Android project
setup and the Unity rendering/input packages remain available. Configure a new
app icon, signing identity, and store listing before release.

## App Store

The iOS export pipeline, App Store copy, iPhone/iPad screenshot sets and account setup instructions are in [Docs/AppStoreRelease.md](Docs/AppStoreRelease.md). iOS sharing uses the configured Apple app ID; test builds omit the store link until that ID is available. iOS ads wait for UMP consent and Apple's tracking permission result before initialization. The production export checks that test IDs and missing public URLs have been replaced. Apple signing, App Store Connect details, production iOS AdMob IDs and physical device validation are still required.
