# Queens: the first two levels

These are original boards using the rules described in
[LinkedIn's Queens help](https://www.linkedin.com/help/linkedin/answer/a6269510).
Exactly one queen belongs in each row, column, and colored region. Queens cannot
occupy neighboring squares, including corner neighbors. There is no restriction
on distant diagonals. Both opening puzzles have one solution and admit a sequence
of deductions using the visible rules, without guessing.

The visual direction is warm ivory, plum typography and vector crowns, with
lavender, coral, mint, sky blue, and gold regions. Each cell shows its region letter
as well as its color, and thick borders separate regions. Row and column
coordinates below are one-based, counted from the top left.

## Level 1 — First Crown

**4 × 4 / 4 queens / beginner.** Intended play time is around 30–90 seconds;
this is a design target awaiting player testing. The first puzzle teaches all four
rules with a single-square starting region, then lets the player complete a short
chain of deductions. The board starts empty, with no prefilled queens.

| Row | C1 | C2 | C3 | C4 |
| --- | --- | --- | --- | --- |
| R1 | C | A | B | B |
| R2 | C | C | B | B |
| R3 | C | C | D | B |
| R4 | C | C | D | B |

A = lavender (1 square), B = coral (6), C = mint (7), D = sky blue (2).
All regions are connected.

Opening instruction: **“Start with the tiny lavender region. Every color needs
one queen.”**

Intended deduction path:

1. A has only R1C2, so place its queen there.
2. Row 2 loses C1 and C3 because they touch that queen, and C2 is its column.
   The only remaining square is R2C4, which also fills coral B.
3. Row 3 cannot use C2 or C4 because those columns are taken. R3C3 touches
   R2C4. Place its queen at R3C1 in mint C.
4. Row 4 has only C3 remaining. It is also the last available square in D.

**Unique solution:** R1C2, R2C4, R3C1, R4C3.

Learning outcome: small regions force queens; each queen constrains a row, column,
color, and neighboring squares. Victory unlocks Level 2. The initial hint identifies
A's only square rather than handing the player a completed board.

## Level 2 — Color Logic

**5 × 5 / 5 queens / easy deduction.** Intended play time is around 1–3 minutes,
also awaiting player testing. This introduces column reservation and elimination
without a singleton region or a prefilled queen. Every region has at least two
squares; the player must use X marks to uncover the first forced queen.

| Row | C1 | C2 | C3 | C4 | C5 |
| --- | --- | --- | --- | --- | --- |
| R1 | C | C | A | A | B |
| R2 | C | C | A | A | B |
| R3 | C | C | C | D | B |
| R4 | E | C | C | D | D |
| R5 | E | C | C | C | D |

A = lavender (4 squares), B = coral (3), C = mint (12), D = sky blue (4),
E = gold (2). All regions are connected.

Opening instruction: **“Two colors each occupy a single column. Reserve those
columns first.”**

Intended deduction path:

1. Column 1 contains only mint C (R1–R3) and gold E (R4–R5). A queen at
   R4C2 would either share mint with a queen above or touch either gold option.
   R5C2 has the same problem. Mark both squares X.
2. Column 2 now contains only mint C in R1–R3. Mint's queen must occupy
   that column, so eliminate every other mint square in the board.
3. R2C3 touches or shares a row with every possible queen in column 2
   (R1C2, R2C2, R3C2). Mark R2C3 X as well.
4. Column 3 has only R1C3 remaining. Place lavender A's queen there.
5. Row 2 loses C2 and C4 to touching, C3 to the occupied column, and C1
   to mint's reserved column. Place coral B at R2C5.
6. Row 3 loses C1 and C3 to mint/columns, C4 and C5 to the coral queen.
   Place mint C at R3C2.
7. Row 4's mint squares are excluded, C1 touches the mint queen, and C5
   is occupied. Place sky blue D at R4C4.
8. Row 5 loses C2, C4, C5 to used columns and C3 to mint's filled region.
   Place gold E at R5C1.

**Unique solution:** R1C3, R2C5, R3C2, R4C4, R5C1.

The shipped hint system may choose a different ordering of the same deductions.
The generated `level-2-deductions.txt` records its actual walkthrough. Hints use
single candidates and the general rule “if every possible queen in a unit conflicts
with this square, eliminate this square.” They explain the relevant row, column,
or region instead of revealing the answer array.

## Campaign direction: 500 levels

Only these two levels are implemented. Future authored boards should be admitted
only after verifying connected regions, exactly one solution, and a logical solving
trace; difficulty should be based on the hardest deduction needed and tested with
players, rather than board size alone.

| Planned levels | Design focus |
| --- | --- |
| 1–25 | 4×4 / 5×5: small regions, basic elimination, reserved rows and columns |
| 26–100 | 5×5 / 6×6: region interactions, longer forced sequences |
| 101–250 | 6×6 / 7×7: paired row/region reasoning and tighter candidate sets |
| 251–400 | 7×7 / 8×8: multi-region interactions and deeper deduction chains |
| 401–500 | 8×8 and larger: advanced deductions, carefully tested finales |

Avoid repetitive region layouts, excessive tiny regions after the tutorial, and
puzzles requiring unexplained trial and error. Uniqueness alone does not establish
fair difficulty: later puzzles need stronger logical validation and playtesting.
