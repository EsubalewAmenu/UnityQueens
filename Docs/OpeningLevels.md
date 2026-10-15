# Queens: implemented tutorial Levels 1–10
The first ten ideas from [the 500-level catalog](Queens500LevelIdeas.md) are now playable.
The tutorial tap cycle remains **empty → X → queen → empty**. Given queens are labeled **FIXED**, count toward every rule, and cannot be removed. Clear resets only player moves and the current exercise; Clear itself is undoable.
## Implementation adjustment for Level 8
No valid full 4×4 solution contains a distant diagonal queen pair. Level 8 therefore uses a 5×5 board with **two fixed queens and three player placements**, preserving the planned action count and teaching a real two-row/two-column diagonal separation. R3C1 and R5C3 are both part of its unique solution. The other nine tutorials use 4×4.
## Lessons
| Level | Lesson | Board | Fixed queens | Player queens |
| --- | --- | --- | --- | --- |
| 01 | Two Crowns to Place | 4×4 | 2 | 2 |
| 02 | Three Crowns to Place | 4×4 | 1 | 3 |
| 03 | Your First Full Board | 4×4 | 0 | 4 |
| 04 | One in Each Row | 4×4 | 2 | 2 |
| 05 | One in Each Column | 4×4 | 2 | 2 |
| 06 | Every Color Counts | 4×4 | 2 | 2 |
| 07 | Give Queens Space | 4×4 | 2 | 2 |
| 08 | Far Diagonals Are Fine | 5×5 | 2 | 3 |
| 09 | Make Your First X | 4×4 | 1 | 3 |
| 10 | Undo and Try Again | 4×4 | 1 | 3 |

## Exact boards and tutorial paths

### Level 01 — Two Crowns to Place

```text
C A B B
C C B B
C C D B
C C D B
```

Fixed: R2C4, R4C3.  
Player placement sequence: R1C2, R3C1.

- Two queens are already placed. Lavender A has one square: tap it twice to place a queen.
- Lavender is filled. R3 C1 is the only place left for the mint queen.

Hint deductions are recorded in `level-1-deductions.txt` after validation.

### Level 02 — Three Crowns to Place

```text
C C C C
C C C A
D D B B
B B B B
```

Fixed: R3C1.  
Player placement sequence: R2C4, R1C2, R4C3.

- One queen is already placed. Find the one-square lavender region; tap twice to place its queen.
- Lavender is filled. Look for the only available square in mint C.
- Two columns are now taken. Find the last available square in coral B.

Hint deductions are recorded in `level-2-deductions.txt` after validation.

### Level 03 — Your First Full Board

```text
C A C B
C C C B
C C C B
C D D D
```

Fixed: none.  
Player placement sequence: R1C2, R2C4, R3C1, R4C3.

- Your first empty board! Start with the one-square region.
- Now check row 2. Only one square remains without a conflict.
- Check column 1. Only one square remains for its queen.
- Finish the last color using the remaining row and column.

Hint deductions are recorded in `level-3-deductions.txt` after validation.

### Level 04 — One in Each Row

```text
C A A A
C A B B
C C D B
C C D D
```

Fixed: R1C2, R3C1.  
Player placement sequence: R2C4, R4C3.

- Each row needs one queen. Find the only available square in row 2.
- Row 2 is filled. Finish the remaining row without sharing a column.

Hint deductions are recorded in `level-4-deductions.txt` after validation.

### Level 05 — One in Each Column

```text
A A A B
A D B B
C D D D
D D D D
```

Fixed: R2C4, R4C3.  
Player placement sequence: R1C2, R3C1.

- Each column needs one queen. Find the only available square in column 2.
- Column 2 is filled. Find the queen for the remaining column.

Hint deductions are recorded in `level-5-deductions.txt` after validation.

### Level 06 — Every Color Counts

```text
C A B B
C C B B
C C B D
D D D D
```

Fixed: R1C2, R4C3.  
Player placement sequence: R2C4, R3C1.

- A queen fills its entire color, even across different rows. Finish the next unfilled region.
- That whole color is filled. Complete the final unfilled region.

Hint deductions are recorded in `level-6-deductions.txt` after validation.

### Level 07 — Give Queens Space

```text
A A A B
C B B B
C C C D
D D D D
```

Fixed: R2C4, R4C3.  
Player placement sequence: R1C2, R3C1.

- Queens cannot touch at a corner. The pale squares show the neighbors of a fixed queen.
- R3 C3 touches the fixed queen at R2 C4. Use the safe square for this color.

Hint deductions are recorded in `level-7-deductions.txt` after validation.

### Level 08 — Far Diagonals Are Fine

```text
C A B B B
C A B B B
C C B B B
C C D D D
C C E D D
```

Fixed: R3C1, R2C4.  
Player placement sequence: R5C3, R1C2, R4C5.

- Only neighboring diagonals are forbidden. R5 C3 is two rows and columns from the fixed R3 C1 queen: it is safe.
- That distant diagonal is legal. Complete the next color without touching any queen.
- Finish the final row and color. Remember: distant diagonals are allowed.

Hint deductions are recorded in `level-8-deductions.txt` after validation.

### Level 09 — Make Your First X

```text
C A B B
C C B B
C C C B
C D D D
```

Fixed: R2C4.  
Player placement sequence: R1C2, R3C1, R4C3.

- First, tap R1 C4 once to mark X. Its column already contains a queen.
- X is just your note. Find the only square in the starting region and tap twice for its queen.
- Use the taken rows and columns to find the next queen.
- Complete the final color.

Hint deductions are recorded in `level-9-deductions.txt` after validation.

### Level 10 — Undo and Try Again

```text
C A B B
C C B B
C C D D
C C D D
```

Fixed: R4C3.  
Player placement sequence: R1C2, R2C4, R3C1.

- Practice only: tap the highlighted legal square once to make an X. This is a note we will undo, not a deduction.
- Notes can be revised. Press Undo to remove the practice X.
- The note is gone. Tap twice to place the queen on that legal square.
- Now use the next row single to place its queen.
- Finish the last unfilled row and color.

Hint deductions are recorded in `level-10-deductions.txt` after validation.

## Saves and validation

The revised tutorial campaign uses `Queens.v2.*` preferences. Old `Queens.v1.*` progress is retained but does not skip the redesigned lessons. Saved boards carry a level revision and include exercise flags. A resumed Undo lesson reconstructs the pending practice note’s undo action.

Each full partition is verified for connected regions and exactly one solution without givens. Both the planned placement order and the rule-hint route must solve by direct deductions. UI checks complete all ten lessons, verify next-level unlocking and button labels, and render their initial/completed states.
