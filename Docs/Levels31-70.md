# Queens: Color Kingdoms — Levels 31–70

Forty normal puzzles, starting empty. Titles and dimensions follow the design catalog: Level 35 is a 4×4 recovery; the other new boards are 5×5. Levels 41–60 develop row reservations and Levels 61–70 introduce column reservations. All layouts are unique under color relabeling and square symmetries relative to the earlier campaign.

Each trace below follows the runtime hint priority: singles, explicit region-to-line reservations, then all-candidate exclusions. No stored solution or guessed branch is used to find a move. The geometry briefs are adapted into connected playable partitions; the maps are the authoritative implemented designs.

## Level 31 — Little Gardens — Distant Partners

5×5 · 5 queens · no fixed queens.

```text
C A A A A
C C B A A
C C D D D
C E D D D
E E D D D
```

**Solution:** R1C5, R2C3, R3C1, R4C4, R5C2.

**Deduction trace:**
- queen at R2C3: only candidate in region B.
- queen at R1C5: only candidate in region A.
- queen at R3C1: only candidate in row 3.
- queen at R4C4: only candidate in row 4.
- queen at R5C2: only candidate in row 5.

## Level 32 — Little Gardens — Turned Key

5×5 · 5 queens · no fixed queens.

```text
C C A B B
C C C B B
C C C B B
C C C D B
E C C C B
```

**Solution:** R1C3, R2C5, R3C2, R4C4, R5C1.

**Deduction trace:**
- queen at R1C3: only candidate in region A.
- queen at R4C4: only candidate in region D.
- queen at R2C5: only candidate in column 5.
- queen at R5C1: only candidate in region E.
- queen at R3C2: only candidate in row 3.

## Level 33 — Little Gardens — Three Corners

5×5 · 5 queens · no fixed queens.

```text
C C A A B
C C B A B
C C B B B
C E B D B
C E E B B
```

**Solution:** R1C3, R2C5, R3C1, R4C4, R5C2.

**Deduction trace:**
- queen at R4C4: only candidate in region D.
- queen at R1C3: only candidate in region A.
- queen at R2C5: only candidate in column 5.
- queen at R5C2: only candidate in region E.
- queen at R3C1: only candidate in row 3.

## Level 34 — Little Gardens — Narrow Waist

5×5 · 5 queens · no fixed queens.

```text
C A A B B
C C C B B
C C C C C
D C C E E
C C C E E
```

**Solution:** R1C2, R2C5, R3C3, R4C1, R5C4.

**Deduction trace:**
- queen at R4C1: only candidate in region D.
- X at R1C4: region A reserves row 1 with 2 candidates.
- X at R1C5: region A reserves row 1 with 2 candidates.
- X at R2C2: region B reserves row 2 with 2 candidates.
- queen at R1C2: only candidate in column 2.
- X at R5C3: region E reserves row 5 with 2 candidates.
- queen at R3C3: only candidate in column 3.
- queen at R2C5: only candidate in row 2.
- queen at R5C4: only candidate in row 5.

## Level 35 — Little Gardens — Soft Landing

4×4 · 4 queens · no fixed queens.

```text
B A A A
B C A A
B C C C
B D C C
```

**Solution:** R1C3, R2C1, R3C4, R4C2.

**Deduction trace:**
- queen at R4C2: only candidate in region D.
- queen at R3C4: only candidate in row 3.
- queen at R2C1: only candidate in row 2.
- queen at R1C3: only candidate in row 1.

## Level 36 — Little Gardens — Nested Elbows

5×5 · 5 queens · no fixed queens.

```text
A A A A A
A A B A C
A D E C C
D D E E E
E E E E E
```

**Solution:** R1C1, R2C3, R3C5, R4C2, R5C4.

**Deduction trace:**
- queen at R2C3: only candidate in region B.
- queen at R3C5: only candidate in region C.
- queen at R1C1: only candidate in row 1.
- queen at R4C2: only candidate in row 4.
- queen at R5C4: only candidate in row 5.

## Level 37 — Little Gardens — Broken Balance

5×5 · 5 queens · no fixed queens.

```text
A A A A A
B A A C A
D D A C A
D D D D D
D D D D E
```

**Solution:** R1C3, R2C1, R3C4, R4C2, R5C5.

**Deduction trace:**
- queen at R2C1: only candidate in region B.
- queen at R3C4: only candidate in region C.
- queen at R4C2: only candidate in row 4.
- queen at R5C5: only candidate in row 5.
- queen at R1C3: only candidate in row 1.

## Level 38 — Little Gardens — Many Borders

5×5 · 5 queens · no fixed queens.

```text
D A C B B
D C C B B
D C C B B
D D E E B
D D E E B
```

**Solution:** R1C2, R2C5, R3C3, R4C1, R5C4.

**Deduction trace:**
- queen at R1C2: only candidate in region A.
- queen at R3C3: only candidate in region C.
- queen at R2C5: only candidate in row 2.
- queen at R4C1: only candidate in row 4.
- queen at R5C4: only candidate in row 5.

## Level 39 — Little Gardens — Long Return

5×5 · 5 queens · no fixed queens.

```text
A A A A C
A B A A C
D D A C C
D D D E C
D D E E E
```

**Solution:** R1C4, R2C2, R3C5, R4C1, R5C3.

**Deduction trace:**
- queen at R2C2: only candidate in region B.
- queen at R1C4: only candidate in region A.
- queen at R3C5: only candidate in row 3.
- queen at R5C3: only candidate in region E.
- queen at R4C1: only candidate in row 4.

## Level 40 — Little Gardens — Chapter Crown

5×5 · 5 queens · no fixed queens.

```text
D A A B B
D D B B B
D D C E B
D D E E E
D E E E E
```

**Solution:** R1C2, R2C5, R3C3, R4C1, R5C4.

**Deduction trace:**
- queen at R3C3: only candidate in region C.
- queen at R1C2: only candidate in region A.
- queen at R2C5: only candidate in row 2.
- queen at R4C1: only candidate in row 4.
- queen at R5C4: only candidate in row 5.

## Level 41 — Row Stories — Corner Seed

5×5 · 5 queens · no fixed queens.

```text
A A B B C
B B B C C
B B B C C
B D B B C
B D E E E
```

**Solution:** R1C1, R2C3, R3C5, R4C2, R5C4.

**Deduction trace:**
- X at R1C3: region A reserves row 1 with 2 candidates.
- X at R1C4: region A reserves row 1 with 2 candidates.
- X at R1C5: region A reserves row 1 with 2 candidates.
- X at R1C2: region D reserves column 2 with 2 candidates.
- queen at R1C1: only candidate in row 1.
- X at R3C2: region D reserves column 2 with 2 candidates.
- X at R5C2: region E reserves row 5 with 3 candidates.
- queen at R4C2: only candidate in column 2.
- queen at R2C3: only candidate in column 3.
- queen at R3C5: only candidate in row 3.
- queen at R5C4: only candidate in row 5.

## Level 42 — Row Stories — Bottom Anchor

5×5 · 5 queens · no fixed queens.

```text
A A A A A
B A A A A
D A A A C
D D D A A
D D E E A
```

**Solution:** R1C3, R2C1, R3C5, R4C2, R5C4.

**Deduction trace:**
- queen at R2C1: only candidate in region B.
- queen at R3C5: only candidate in region C.
- X at R5C2: region E reserves row 5 with 2 candidates.
- queen at R4C2: only candidate in column 2.
- queen at R5C4: only candidate in row 5.
- queen at R1C3: only candidate in row 1.

## Level 43 — Row Stories — Left Gate

5×5 · 5 queens · no fixed queens.

```text
B B B A A
B B B B D
C B B D D
E E E D D
E E E D D
```

**Solution:** R1C5, R2C3, R3C1, R4C4, R5C2.

**Deduction trace:**
- queen at R3C1: only candidate in region C.
- X at R1C2: region A reserves row 1 with 2 candidates.
- queen at R5C2: only candidate in column 2.
- X at R1C3: region A reserves row 1 with 2 candidates.
- queen at R2C3: only candidate in column 3.
- queen at R1C5: only candidate in row 1.
- queen at R4C4: only candidate in row 4.

## Level 44 — Row Stories — Right Gate

5×5 · 5 queens · no fixed queens.

```text
B B B C A
B B C C C
C C C C C
D D E C C
E E E C C
```

**Solution:** R1C5, R2C2, R3C4, R4C1, R5C3.

**Deduction trace:**
- queen at R1C5: only candidate in region A.
- X at R2C3: region B reserves row 2 with 2 candidates.
- X at R4C3: region D reserves row 4 with 2 candidates.
- X at R4C4: region D reserves row 4 with 2 candidates.
- X at R5C4: region E reserves row 5 with 3 candidates.
- queen at R3C4: only candidate in column 4.
- queen at R5C3: only candidate in column 3.
- queen at R4C1: only candidate in row 4.
- queen at R2C2: only candidate in row 2.

## Level 45 — Row Stories — Clear Skyline

5×5 · 5 queens · no fixed queens.

```text
B B A A C
B B B A C
B B B A C
E D D C C
E C C C C
```

**Solution:** R1C4, R2C2, R3C5, R4C3, R5C1.

**Deduction trace:**
- X at R4C1: region D reserves row 4 with 2 candidates.
- queen at R5C1: only candidate in region E.
- queen at R4C3: only candidate in region D.
- queen at R3C5: only candidate in row 3.
- queen at R2C2: only candidate in row 2.
- queen at R1C4: only candidate in row 1.

## Level 46 — Row Stories — Offset Steps

5×5 · 5 queens · no fixed queens.

```text
A A C C B
A E C B B
E E C C B
D E E E E
E E E E E
```

**Solution:** R1C2, R2C5, R3C3, R4C1, R5C4.

**Deduction trace:**
- queen at R4C1: only candidate in region D.
- queen at R1C2: only candidate in region A.
- X at R3C5: region C reserves row 3 with 2 candidates.
- X at R3C4: every candidate in row 2 conflicts with this square.
- queen at R3C3: only candidate in row 3.
- queen at R2C5: only candidate in row 2.
- queen at R5C4: only candidate in row 5.

## Level 47 — Row Stories — Bent Ribbon

5×5 · 5 queens · no fixed queens.

```text
B B E A C
B B E C C
D B E E C
D D E E E
E E E E E
```

**Solution:** R1C4, R2C2, R3C5, R4C1, R5C3.

**Deduction trace:**
- queen at R1C4: only candidate in region A.
- queen at R3C5: only candidate in region C.
- X at R4C3: region D reserves row 4 with 2 candidates.
- queen at R5C3: only candidate in column 3.
- queen at R4C1: only candidate in row 4.
- queen at R2C2: only candidate in row 2.

## Level 48 — Row Stories — Central Window

5×5 · 5 queens · no fixed queens.

```text
A A A A A
A C C B B
C C C D D
C C D D D
E C D D D
```

**Solution:** R1C3, R2C5, R3C2, R4C4, R5C1.

**Deduction trace:**
- queen at R5C1: only candidate in region E.
- X at R2C2: region B reserves row 2 with 2 candidates.
- X at R2C3: region B reserves row 2 with 2 candidates.
- X at R3C4: region C reserves row 3 with 2 candidates.
- X at R3C5: region C reserves row 3 with 2 candidates.
- X at R1C4: every candidate in row 2 conflicts with this square.
- X at R1C5: every candidate in row 2 conflicts with this square.
- X at R4C3: every candidate in row 3 conflicts with this square.
- X at R2C4: every candidate in column 3 conflicts with this square.
- queen at R2C5: only candidate in row 2.
- queen at R4C4: only candidate in row 4.
- queen at R3C2: only candidate in row 3.
- queen at R1C3: only candidate in row 1.

## Level 49 — Row Stories — Uneven Shores

5×5 · 5 queens · no fixed queens.

```text
A A B B B
C B B B B
C D B B B
D D D D B
D D D E E
```

**Solution:** R1C2, R2C4, R3C1, R4C3, R5C5.

**Deduction trace:**
- X at R1C3: region A reserves row 1 with 2 candidates.
- X at R1C4: region A reserves row 1 with 2 candidates.
- X at R1C5: region A reserves row 1 with 2 candidates.
- X at R1C1: region C reserves column 1 with 2 candidates.
- queen at R1C2: only candidate in row 1.
- queen at R3C1: only candidate in region C.
- X at R5C3: region E reserves row 5 with 2 candidates.
- queen at R4C3: only candidate in column 3.
- queen at R5C5: only candidate in row 5.
- queen at R2C4: only candidate in row 2.

## Level 50 — Row Stories — Open Courtyard

5×5 · 5 queens · no fixed queens.

```text
A A A B B
B B B B B
C B B B B
C D D E E
C C E E E
```

**Solution:** R1C2, R2C4, R3C1, R4C3, R5C5.

**Deduction trace:**
- X at R1C4: region A reserves row 1 with 3 candidates.
- X at R1C5: region A reserves row 1 with 3 candidates.
- X at R4C1: region D reserves row 4 with 2 candidates.
- X at R4C4: region D reserves row 4 with 2 candidates.
- X at R4C5: region D reserves row 4 with 2 candidates.
- X at R5C1: region E reserves row 5 with 3 candidates.
- X at R5C2: region E reserves row 5 with 3 candidates.
- queen at R3C1: only candidate in region C.
- queen at R4C3: only candidate in row 4.
- queen at R1C2: only candidate in row 1.
- queen at R5C5: only candidate in row 5.
- queen at R2C4: only candidate in row 2.

## Level 51 — Row Stories — Distant Partners

5×5 · 5 queens · no fixed queens.

```text
B C A A D
B C C D D
E C C D D
E C C D D
E E E D D
```

**Solution:** R1C4, R2C1, R3C3, R4C5, R5C2.

**Deduction trace:**
- X at R1C1: region A reserves row 1 with 2 candidates.
- queen at R2C1: only candidate in region B.
- X at R1C5: region A reserves row 1 with 2 candidates.
- X at R5C4: region E reserves row 5 with 2 candidates.
- X at R5C5: region E reserves row 5 with 2 candidates.
- X at R4C4: every candidate in row 3 conflicts with this square.
- X at R4C2: every candidate in row 5 conflicts with this square.
- queen at R5C2: only candidate in column 2.
- queen at R4C5: only candidate in row 4.
- queen at R3C3: only candidate in row 3.
- queen at R1C4: only candidate in row 1.

## Level 52 — Row Stories — Turned Key

5×5 · 5 queens · no fixed queens.

```text
A A A A A
B B B B A
C B B B B
C B D D D
E E D D D
```

**Solution:** R1C5, R2C3, R3C1, R4C4, R5C2.

**Deduction trace:**
- X at R1C1: region C reserves column 1 with 2 candidates.
- X at R2C1: region C reserves column 1 with 2 candidates.
- X at R5C1: region C reserves column 1 with 2 candidates.
- queen at R5C2: only candidate in region E.
- queen at R3C1: only candidate in column 1.
- X at R2C5: region B reserves row 2 with 2 candidates.
- X at R2C4: every candidate in row 1 conflicts with this square.
- queen at R2C3: only candidate in row 2.
- queen at R1C5: only candidate in row 1.
- queen at R4C4: only candidate in row 4.

## Level 53 — Row Stories — Three Corners

5×5 · 5 queens · no fixed queens.

```text
A A A A A
A A C B B
D D C E E
D D E E E
D D E E E
```

**Solution:** R1C2, R2C5, R3C3, R4C1, R5C4.

**Deduction trace:**
- X at R2C1: region B reserves row 2 with 2 candidates.
- X at R2C2: region B reserves row 2 with 2 candidates.
- X at R2C3: region B reserves row 2 with 2 candidates.
- queen at R3C3: only candidate in region C.
- queen at R2C5: only candidate in row 2.
- queen at R4C1: only candidate in row 4.
- queen at R1C2: only candidate in row 1.
- queen at R5C4: only candidate in row 5.

## Level 54 — Row Stories — Narrow Waist

5×5 · 5 queens · no fixed queens.

```text
A A C C C
D B B C C
D D D D C
E D D D D
E E E E D
```

**Solution:** R1C1, R2C3, R3C5, R4C2, R5C4.

**Deduction trace:**
- X at R1C3: region A reserves row 1 with 2 candidates.
- X at R1C4: region A reserves row 1 with 2 candidates.
- X at R1C5: region A reserves row 1 with 2 candidates.
- X at R2C1: region B reserves row 2 with 2 candidates.
- X at R2C4: region B reserves row 2 with 2 candidates.
- X at R2C5: region B reserves row 2 with 2 candidates.
- queen at R3C5: only candidate in region C.
- queen at R5C4: only candidate in column 4.
- queen at R4C2: only candidate in row 4.
- queen at R1C1: only candidate in row 1.
- queen at R2C3: only candidate in row 2.

## Level 55 — Row Stories — Soft Landing

5×5 · 5 queens · no fixed queens.

```text
A A A A A
C A A B B
C E E D D
E E E D E
E E E E E
```

**Solution:** R1C3, R2C5, R3C1, R4C4, R5C2.

**Deduction trace:**
- X at R2C1: region B reserves row 2 with 2 candidates.
- queen at R3C1: only candidate in region C.
- queen at R4C4: only candidate in region D.
- queen at R5C2: only candidate in row 5.
- queen at R2C5: only candidate in region B.
- queen at R1C3: only candidate in row 1.

## Level 56 — Row Stories — Nested Elbows

5×5 · 5 queens · no fixed queens.

```text
A A A B B
A A A B B
C A B B B
C D D B E
C C C E E
```

**Solution:** R1C2, R2C4, R3C1, R4C3, R5C5.

**Deduction trace:**
- X at R4C1: region D reserves row 4 with 2 candidates.
- X at R4C4: region D reserves row 4 with 2 candidates.
- X at R4C5: region D reserves row 4 with 2 candidates.
- X at R5C1: region E reserves row 5 with 2 candidates.
- X at R5C2: region E reserves row 5 with 2 candidates.
- X at R5C3: region E reserves row 5 with 2 candidates.
- queen at R3C1: only candidate in region C.
- queen at R4C3: only candidate in row 4.
- queen at R5C5: only candidate in row 5.
- queen at R2C4: only candidate in row 2.
- queen at R1C2: only candidate in row 1.

## Level 57 — Row Stories — Broken Balance

5×5 · 5 queens · no fixed queens.

```text
C A A A A
C C C C B
D C C C C
D D C E C
E E E E C
```

**Solution:** R1C2, R2C5, R3C3, R4C1, R5C4.

**Deduction trace:**
- queen at R2C5: only candidate in region B.
- X at R1C1: region A reserves row 1 with 2 candidates.
- X at R4C2: every candidate in row 3 conflicts with this square.
- X at R5C1: region D reserves column 1 with 2 candidates.
- X at R5C2: every candidate in row 4 conflicts with this square.
- X at R4C3: every candidate in row 5 conflicts with this square.
- X at R3C1: region C reserves row 3 with 2 candidates.
- queen at R4C1: only candidate in column 1.
- queen at R3C3: only candidate in row 3.
- queen at R1C2: only candidate in row 1.
- queen at R5C4: only candidate in row 5.

## Level 58 — Row Stories — Many Borders

5×5 · 5 queens · no fixed queens.

```text
A A A A E
C A B B E
C A A E E
D D D E E
D D E E E
```

**Solution:** R1C2, R2C4, R3C1, R4C3, R5C5.

**Deduction trace:**
- X at R2C1: region B reserves row 2 with 2 candidates.
- queen at R3C1: only candidate in region C.
- X at R1C5: region A reserves row 1 with 3 candidates.
- X at R2C5: region B reserves row 2 with 2 candidates.
- X at R2C3: every candidate in row 1 conflicts with this square.
- queen at R2C4: only candidate in row 2.
- queen at R1C2: only candidate in row 1.
- queen at R4C3: only candidate in region D.
- queen at R5C5: only candidate in row 5.

## Level 59 — Row Stories — Long Return

5×5 · 5 queens · no fixed queens.

```text
A B B B B
C C B B B
C C C C B
C C E D D
C C E E E
```

**Solution:** R1C1, R2C4, R3C2, R4C5, R5C3.

**Deduction trace:**
- queen at R1C1: only candidate in region A.
- X at R4C2: region D reserves row 4 with 2 candidates.
- X at R4C3: region D reserves row 4 with 2 candidates.
- X at R5C2: region E reserves row 5 with 3 candidates.
- queen at R3C2: only candidate in column 2.
- queen at R5C3: only candidate in column 3.
- queen at R4C5: only candidate in row 4.
- queen at R2C4: only candidate in row 2.

## Level 60 — Row Stories — Chapter Crown

5×5 · 5 queens · no fixed queens.

```text
B B A A C
B B B C C
B B B B C
D B B C C
D B E E C
```

**Solution:** R1C4, R2C2, R3C5, R4C1, R5C3.

**Deduction trace:**
- X at R1C1: region A reserves row 1 with 2 candidates.
- X at R1C2: region A reserves row 1 with 2 candidates.
- X at R1C5: region A reserves row 1 with 2 candidates.
- X at R2C1: region D reserves column 1 with 2 candidates.
- X at R3C1: region D reserves column 1 with 2 candidates.
- X at R5C1: region E reserves row 5 with 2 candidates.
- queen at R4C1: only candidate in column 1.
- queen at R2C2: only candidate in column 2.
- queen at R1C4: only candidate in row 1.
- queen at R3C5: only candidate in row 3.
- queen at R5C3: only candidate in row 5.

## Level 61 — Column Stories — Corner Seed

5×5 · 5 queens · no fixed queens.

```text
B B B A A
C B B B B
C B B B B
E D D D B
E E D D B
```

**Solution:** R1C5, R2C3, R3C1, R4C4, R5C2.

**Deduction trace:**
- X at R1C1: region A reserves row 1 with 2 candidates.
- X at R1C2: region A reserves row 1 with 2 candidates.
- X at R1C3: region A reserves row 1 with 2 candidates.
- X at R4C1: region C reserves column 1 with 2 candidates.
- X at R5C1: region C reserves column 1 with 2 candidates.
- queen at R5C2: only candidate in region E.
- queen at R4C4: only candidate in region D.
- queen at R1C5: only candidate in row 1.
- queen at R3C1: only candidate in row 3.
- queen at R2C3: only candidate in row 2.

## Level 62 — Column Stories — Bottom Anchor

5×5 · 5 queens · no fixed queens.

```text
A B B B B
C C B B B
C C B B B
C C E D D
C C E D D
```

**Solution:** R1C1, R2C4, R3C2, R4C5, R5C3.

**Deduction trace:**
- queen at R1C1: only candidate in region A.
- X at R2C3: region E reserves column 3 with 2 candidates.
- X at R3C3: region E reserves column 3 with 2 candidates.
- X at R3C4: every candidate in row 2 conflicts with this square.
- X at R3C5: every candidate in row 2 conflicts with this square.
- queen at R3C2: only candidate in row 3.
- queen at R5C3: only candidate in column 3.
- queen at R4C5: only candidate in row 4.
- queen at R2C4: only candidate in row 2.

## Level 63 — Column Stories — Left Gate

5×5 · 5 queens · no fixed queens.

```text
A B B B D
A B B B D
C C E B D
E E E D D
E E E E D
```

**Solution:** R1C1, R2C4, R3C2, R4C5, R5C3.

**Deduction trace:**
- X at R3C1: region A reserves column 1 with 2 candidates.
- queen at R3C2: only candidate in region C.
- queen at R1C1: only candidate in region A.
- queen at R5C3: only candidate in column 3.
- queen at R4C5: only candidate in row 4.
- queen at R2C4: only candidate in row 2.

## Level 64 — Column Stories — Right Gate

5×5 · 5 queens · no fixed queens.

```text
B B B A A
B B B A C
B B B D C
B D D D D
E D D D D
```

**Solution:** R1C4, R2C2, R3C5, R4C3, R5C1.

**Deduction trace:**
- queen at R5C1: only candidate in region E.
- X at R1C5: region C reserves column 5 with 2 candidates.
- X at R3C4: region A reserves column 4 with 2 candidates.
- X at R4C4: region A reserves column 4 with 2 candidates.
- X at R4C5: region C reserves column 5 with 2 candidates.
- queen at R4C3: only candidate in row 4.
- queen at R3C5: only candidate in row 3.
- queen at R2C2: only candidate in row 2.
- queen at R1C4: only candidate in row 1.

## Level 65 — Column Stories — Clear Skyline

5×5 · 5 queens · no fixed queens.

```text
B B B B A
B B B B A
D B B C C
D E E E E
E E E E E
```

**Solution:** R1C5, R2C2, R3C4, R4C1, R5C3.

**Deduction trace:**
- X at R3C5: region A reserves column 5 with 2 candidates.
- queen at R3C4: only candidate in region C.
- queen at R1C5: only candidate in region A.
- queen at R5C3: only candidate in column 3.
- queen at R4C1: only candidate in row 4.
- queen at R2C2: only candidate in row 2.

## Level 66 — Column Stories — Offset Steps

5×5 · 5 queens · no fixed queens.

```text
A A A A A
A A B A A
C C D D D
C E D D D
E E D D D
```

**Solution:** R1C5, R2C3, R3C1, R4C4, R5C2.

**Deduction trace:**
- queen at R2C3: only candidate in region B.
- X at R1C1: region C reserves column 1 with 2 candidates.
- queen at R1C5: only candidate in row 1.
- queen at R3C1: only candidate in row 3.
- queen at R4C4: only candidate in row 4.
- queen at R5C2: only candidate in row 5.

## Level 67 — Column Stories — Bent Ribbon

5×5 · 5 queens · no fixed queens.

```text
A A A A D
A A A B D
A C C D D
E C E D D
E E E E D
```

**Solution:** R1C1, R2C4, R3C2, R4C5, R5C3.

**Deduction trace:**
- queen at R2C4: only candidate in region B.
- X at R1C2: region C reserves column 2 with 2 candidates.
- queen at R1C1: only candidate in row 1.
- queen at R3C2: only candidate in row 3.
- queen at R4C5: only candidate in row 4.
- queen at R5C3: only candidate in row 5.

## Level 68 — Column Stories — Central Window

5×5 · 5 queens · no fixed queens.

```text
A A A A A
B B C C C
B B D C C
B B D C C
E B B C C
```

**Solution:** R1C4, R2C2, R3C5, R4C3, R5C1.

**Deduction trace:**
- queen at R5C1: only candidate in region E.
- X at R1C2: region B reserves column 2 with 2 candidates.
- X at R1C3: region D reserves column 3 with 2 candidates.
- X at R2C3: region D reserves column 3 with 2 candidates.
- X at R2C4: every candidate in row 1 conflicts with this square.
- X at R2C5: every candidate in row 1 conflicts with this square.
- queen at R2C2: only candidate in row 2.
- queen at R4C3: only candidate in column 3.
- queen at R3C5: only candidate in row 3.
- queen at R1C4: only candidate in row 1.

## Level 69 — Column Stories — Uneven Shores

5×5 · 5 queens · no fixed queens.

```text
C C C A A
B C C C A
B C C C D
E E E E D
E E E E E
```

**Solution:** R1C4, R2C1, R3C3, R4C5, R5C2.

**Deduction trace:**
- X at R1C1: region B reserves column 1 with 2 candidates.
- X at R4C1: region B reserves column 1 with 2 candidates.
- X at R5C1: region B reserves column 1 with 2 candidates.
- X at R1C5: region D reserves column 5 with 2 candidates.
- X at R2C5: region D reserves column 5 with 2 candidates.
- queen at R1C4: only candidate in region A.
- X at R5C5: region D reserves column 5 with 2 candidates.
- X at R3C1: every candidate in row 2 conflicts with this square.
- queen at R2C1: only candidate in column 1.
- queen at R3C3: only candidate in region C.
- queen at R4C5: only candidate in row 4.
- queen at R5C2: only candidate in row 5.

## Level 70 — Column Stories — Open Courtyard

5×5 · 5 queens · no fixed queens.

```text
B B C A A
B B C C C
B B C C C
E D D C C
E D C C C
```

**Solution:** R1C4, R2C2, R3C5, R4C3, R5C1.

**Deduction trace:**
- X at R1C1: region A reserves row 1 with 2 candidates.
- X at R1C2: region A reserves row 1 with 2 candidates.
- X at R1C3: region A reserves row 1 with 2 candidates.
- X at R2C1: region E reserves column 1 with 2 candidates.
- X at R3C1: region E reserves column 1 with 2 candidates.
- X at R4C2: region B reserves column 2 with 2 candidates.
- X at R5C2: region B reserves column 2 with 2 candidates.
- queen at R4C3: only candidate in region D.
- queen at R3C5: only candidate in row 3.
- queen at R1C4: only candidate in row 1.
- queen at R2C2: only candidate in row 2.
- queen at R5C1: only candidate in row 5.
