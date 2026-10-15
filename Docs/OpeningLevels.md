# Queens: Color Kingdoms — current Levels 1–10

Only **Levels 1 and 2** are guided tutorials. **Levels 3–10** start empty and have
no fixed queens, required X/Undo exercises, or automatic target highlighting.
The remaining campaign ideas follow this onboarding policy as levels are authored.

Tap cycles **empty → X → queen → empty**. Drag from an empty square marks X; drag from an X removes marks. Queens are
preserved, and each stroke is undone in one step. Normal puzzles still offer Undo, Clear,
optional rule-based hints, conflict explanations, saves, and sequential unlocking.
Hints do not consult the stored answer. Every underlying full board has exactly
one solution with connected regions.

Level 8 remains 5×5; the other current boards are 4×4. Its distant diagonal
solution pair remains legal but is no longer accompanied by guided explanations
or prefilled queens. See [ad behavior](Ads.md): ads start at Level 5, with free
hints on Levels 1–4 and rewarded hint credits thereafter.

## Current campaign

| Level | Name | Board | Mode | Fixed queens |
| --- | --- | --- | --- | --- |
| 01 | Two Crowns to Place | 4×4 | Tutorial | 2 |
| 02 | Three Crowns to Place | 4×4 | Tutorial | 1 |
| 03 | Quiet Grove | 4×4 | Normal puzzle | 0 |
| 04 | Open Rows | 4×4 | Normal puzzle | 0 |
| 05 | Color Corners | 4×4 | Normal puzzle | 0 |
| 06 | Soft Borders | 4×4 | Normal puzzle | 0 |
| 07 | Corner Balance | 4×4 | Normal puzzle | 0 |
| 08 | Distant Crowns | 5×5 | Normal puzzle | 0 |
| 09 | Mint Paths | 4×4 | Normal puzzle | 0 |
| 10 | First Kingdom | 4×4 | Normal puzzle | 0 |

## Exact partitions and solutions

Coordinates below are one-based from the upper-left. Solution coordinates are authoring notes, not displayed answers.

### Level 01 — Two Crowns to Place

```text
C A B B
C C B B
C C D B
C C D B
```

Fixed queens: R2C4, R4C3.
Unique solution: R1C2, R2C4, R3C1, R4C3.

Tutorial prompts:

- Two queens are already placed. Lavender A has one square: tap it twice to place a queen.
- Lavender is filled. R3 C1 is the only place left for the mint queen.

### Level 02 — Three Crowns to Place

```text
C C C C
C C C A
D D B B
B B B B
```

Fixed queens: R3C1.
Unique solution: R1C2, R2C4, R3C1, R4C3.

Tutorial prompts:

- One queen is already placed. Find the one-square lavender region; tap twice to place its queen.
- Lavender is filled. Look for the only available square in mint C.
- Two columns are now taken. Find the last available square in coral B.

### Level 03 — Quiet Grove

```text
C A C B
C C C B
C C C B
C D D D
```

Fixed queens: none.
Unique solution: R1C2, R2C4, R3C1, R4C3.

No starting targets or scripted move order. Hints are optional.

### Level 04 — Open Rows

```text
C A A A
C A B B
C C D B
C C D D
```

Fixed queens: none.
Unique solution: R1C2, R2C4, R3C1, R4C3.

No starting targets or scripted move order. Hints are optional.

### Level 05 — Color Corners

```text
A A A B
A D B B
C D D D
D D D D
```

Fixed queens: none.
Unique solution: R1C2, R2C4, R3C1, R4C3.

No starting targets or scripted move order. Hints are optional.

### Level 06 — Soft Borders

```text
C A B B
C C B B
C C B D
D D D D
```

Fixed queens: none.
Unique solution: R1C2, R2C4, R3C1, R4C3.

No starting targets or scripted move order. Hints are optional.

### Level 07 — Corner Balance

```text
A A A B
C B B B
C C C D
D D D D
```

Fixed queens: none.
Unique solution: R1C2, R2C4, R3C1, R4C3.

No starting targets or scripted move order. Hints are optional.

### Level 08 — Distant Crowns

```text
C A B B B
C A B B B
C C B B B
C C D D D
C C E D D
```

Fixed queens: none.
Unique solution: R1C2, R2C4, R3C1, R4C5, R5C3.

No starting targets or scripted move order. Hints are optional.

### Level 09 — Mint Paths

```text
C A B B
C C B B
C C C B
C D D D
```

Fixed queens: none.
Unique solution: R1C2, R2C4, R3C1, R4C3.

No starting targets or scripted move order. Hints are optional.

### Level 10 — First Kingdom

```text
C A B B
C C B B
C C D D
C C D D
```

Fixed queens: none.
Unique solution: R1C2, R2C4, R3C1, R4C3.

No starting targets or scripted move order. Hints are optional.

## Saves and checks

Levels 3–10 have increased data revisions, so old prefilled tutorial boards cannot
restore into normal gameplay. Completed levels always reopen without player queens or marks; tutorial givens
remain. Unfinished levels still resume their saved board. Prior completion/unlock
progress is retained under
`Queens.v2.*`. Hint credits use a separate persistent key. Rendering and ad checks
restore the original player progress and credit balance after testing.

The validation reports cover exact uniqueness, connected regions, hints solving
without guessing, fixed tutorial queens, free normal board interaction,
Undo/Clear, changed-save rejection, progress/unlocking, and test-ad policy.
Native device ad delivery remains to be tested.
