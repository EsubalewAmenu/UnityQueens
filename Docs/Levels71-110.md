# Queens: Color Kingdoms — Levels 71–110

Forty normal puzzles, with no fixed queens or forced tutorial actions. Board sizes and titles follow the design catalog. Levels 71–80 finish column reservations; 81–100 introduce shared-neighbor and mixed all-candidate exclusions; 101–110 introduce line-to-color reservations.

Exact geometry briefs are refined into the connected maps below. All layouts are unique under relabeling, rotation, and reflection relative to earlier levels. Traces use the runtime hint order; every move is justified without a guessed branch or consulting the stored solution.

## Level 71 — Column Stories — Distant Partners

5×5 · 5 queens · normal gameplay.

```text
A C B B B
C C B B B
C C C B D
C C E B D
C C E B B
```

**Solution:** R1C1, R2C4, R3C2, R4C5, R5C3.

**Deduction trace:**
- queen at R1C1: only candidate in region A.
- X at R2C5: region D reserves column 5 with 2 candidates.
- X at R5C5: region D reserves column 5 with 2 candidates.
- X at R2C3: region E reserves column 3 with 2 candidates.
- queen at R2C4: only candidate in row 2.
- queen at R3C2: only candidate in row 3.
- queen at R4C5: only candidate in row 4.
- queen at R5C3: only candidate in row 5.

## Level 72 — Column Stories — Turned Key

5×5 · 5 queens · normal gameplay.

```text
D A B B B
D A A C B
D C C C C
D C C C C
D C C E C
```

**Solution:** R1C2, R2C5, R3C3, R4C1, R5C4.

**Deduction trace:**
- queen at R5C4: only candidate in region E.
- X at R4C2: every candidate in row 3 conflicts here (same column, same color, touching).
- queen at R4C1: only candidate in row 4.
- X at R1C3: every candidate in row 2 conflicts here (same column, same color, touching).
- X at R3C5: region B reserves column 5 with 2 candidates.
- queen at R3C3: only candidate in row 3.
- queen at R2C5: only candidate in row 2.
- queen at R1C2: only candidate in row 1.

## Level 73 — Column Stories — Three Corners

5×5 · 5 queens · normal gameplay.

```text
B B A A B
B B B B B
B B B B C
D D D E C
D D D E C
```

**Solution:** R1C3, R2C1, R3C5, R4C2, R5C4.

**Deduction trace:**
- X at R1C1: region A reserves row 1 with 2 candidates.
- X at R1C2: region A reserves row 1 with 2 candidates.
- X at R1C5: region A reserves row 1 with 2 candidates.
- X at R2C5: region C reserves column 5 with 3 candidates.
- X at R1C4: region E reserves column 4 with 2 candidates.
- queen at R1C3: only candidate in row 1.
- queen at R2C1: only candidate in row 2.
- queen at R3C5: only candidate in row 3.
- queen at R4C2: only candidate in row 4.
- queen at R5C4: only candidate in row 5.

## Level 74 — Column Stories — Narrow Waist

5×5 · 5 queens · normal gameplay.

```text
A A B B B
D A C B B
D D C B B
D C C C B
D C C E B
```

**Solution:** R1C2, R2C5, R3C3, R4C1, R5C4.

**Deduction trace:**
- queen at R5C4: only candidate in region E.
- X at R3C1: every candidate in row 4 touches this square.
- X at R3C2: every candidate in row 4 touches this square.
- X at R1C1: region D reserves column 1 with 2 candidates.
- X at R4C2: region A reserves column 2 with 2 candidates.
- queen at R4C1: only candidate in row 4.
- X at R1C3: region C reserves column 3 with 2 candidates.
- X at R2C3: every candidate in column 2 touches this square.
- queen at R3C3: only candidate in column 3.
- queen at R2C5: only candidate in row 2.
- queen at R1C2: only candidate in row 1.

## Level 75 — Column Stories — Soft Landing

5×5 · 5 queens · normal gameplay.

```text
B B A B B
B B B B B
C B D B B
C E D D B
C E D D D
```

**Solution:** R1C3, R2C5, R3C1, R4C4, R5C2.

**Deduction trace:**
- queen at R1C3: only candidate in region A.
- X at R2C1: region C reserves column 1 with 3 candidates.
- queen at R2C5: only candidate in row 2.
- queen at R3C1: only candidate in row 3.
- queen at R4C4: only candidate in row 4.
- queen at R5C2: only candidate in row 5.

## Level 76 — Column Stories — Nested Elbows

5×5 · 5 queens · normal gameplay.

```text
A A A B B
A B B B B
A D B B C
A D E E C
A D D E C
```

**Solution:** R1C1, R2C3, R3C5, R4C2, R5C4.

**Deduction trace:**
- X at R1C5: region C reserves column 5 with 3 candidates.
- X at R2C5: region C reserves column 5 with 3 candidates.
- X at R2C2: every candidate in row 1 conflicts here (same column, same color, touching).
- X at R1C3: every candidate in row 2 conflicts here (same column, same color, touching).
- X at R1C2: column 1 reserves region A.
- X at R4C1: every candidate in column 2 touches this square.
- X at R4C3: every candidate in column 2 touches this square.
- X at R1C4: region E reserves column 4 with 2 candidates.
- queen at R1C1: only candidate in row 1.
- X at R2C4: region E reserves column 4 with 2 candidates.
- queen at R2C3: only candidate in row 2.
- queen at R3C5: only candidate in row 3.
- queen at R4C2: only candidate in row 4.
- queen at R5C4: only candidate in row 5.

## Level 77 — Column Stories — Broken Balance

5×5 · 5 queens · normal gameplay.

```text
A A A A A
C A A B B
C C D B B
C C D B B
C C D B E
```

**Solution:** R1C2, R2C4, R3C1, R4C3, R5C5.

**Deduction trace:**
- queen at R5C5: only candidate in region E.
- X at R1C4: region B reserves column 4 with 2 candidates.
- X at R1C3: region D reserves column 3 with 2 candidates.
- X at R2C3: region D reserves column 3 with 2 candidates.
- X at R2C1: every candidate in row 1 touches this square.
- X at R2C2: row 1 reserves region A.
- queen at R2C4: only candidate in row 2.
- queen at R4C3: only candidate in column 3.
- queen at R3C1: only candidate in row 3.
- queen at R1C2: only candidate in row 1.

## Level 78 — Column Stories — Many Borders

5×5 · 5 queens · normal gameplay.

```text
A A A A A
A A B C C
A A B E C
A D D E C
E E E E E
```

**Solution:** R1C1, R2C3, R3C5, R4C2, R5C4.

**Deduction trace:**
- X at R1C3: region B reserves column 3 with 2 candidates.
- X at R4C3: region B reserves column 3 with 2 candidates.
- queen at R4C2: only candidate in region D.
- queen at R2C3: only candidate in column 3.
- queen at R3C5: only candidate in row 3.
- queen at R1C1: only candidate in row 1.
- queen at R5C4: only candidate in row 5.

## Level 79 — Column Stories — Long Return

5×5 · 5 queens · normal gameplay.

```text
C A B B B
C A B B B
C B B B B
C B B D D
B B E D D
```

**Solution:** R1C2, R2C4, R3C1, R4C5, R5C3.

**Deduction trace:**
- queen at R5C3: only candidate in region E.
- queen at R4C5: only candidate in region D.
- X at R3C2: region A reserves column 2 with 2 candidates.
- queen at R3C1: only candidate in row 3.
- queen at R2C4: only candidate in row 2.
- queen at R1C2: only candidate in row 1.

## Level 80 — Column Stories — Chapter Crown

5×5 · 5 queens · normal gameplay.

```text
A A A A B
A A A A B
C C A A A
E C C D A
E C C D A
```

**Solution:** R1C3, R2C5, R3C2, R4C4, R5C1.

**Deduction trace:**
- X at R3C5: region B reserves column 5 with 2 candidates.
- X at R4C5: region B reserves column 5 with 2 candidates.
- X at R5C5: region B reserves column 5 with 2 candidates.
- X at R1C4: region D reserves column 4 with 2 candidates.
- X at R2C4: region D reserves column 4 with 2 candidates.
- X at R3C4: region D reserves column 4 with 2 candidates.
- X at R1C1: region E reserves column 1 with 2 candidates.
- X at R2C1: region E reserves column 1 with 2 candidates.
- X at R3C1: region E reserves column 1 with 2 candidates.
- X at R1C2: every candidate in row 3 conflicts here (same column, same color).
- X at R2C2: every candidate in row 3 touches this square.
- X at R4C3: region A reserves column 3 with 3 candidates.
- X at R5C3: region A reserves column 3 with 3 candidates.
- X at R2C3: every candidate in row 3 touches this square.
- queen at R2C5: only candidate in row 2.
- queen at R1C3: only candidate in row 1.
- queen at R3C2: only candidate in row 3.
- queen at R4C4: only candidate in row 4.
- queen at R5C1: only candidate in row 5.

## Level 81 — Personal Space — Corner Seed

5×5 · 5 queens · normal gameplay.

```text
B B A A C
B B B B C
C C C C C
D E C E C
D E E E C
```

**Solution:** R1C4, R2C2, R3C5, R4C1, R5C3.

**Deduction trace:**
- X at R1C1: region A reserves row 1 with 2 candidates.
- X at R1C2: region A reserves row 1 with 2 candidates.
- X at R1C5: region A reserves row 1 with 2 candidates.
- X at R2C5: region B reserves row 2 with 4 candidates.
- X at R2C1: region D reserves column 1 with 2 candidates.
- X at R3C1: region D reserves column 1 with 2 candidates.
- X at R2C3: every candidate in row 1 touches this square.
- X at R2C4: every candidate in row 1 touches this square.
- queen at R2C2: only candidate in row 2.
- queen at R1C4: only candidate in row 1.
- queen at R3C5: only candidate in row 3.
- queen at R4C1: only candidate in row 4.
- queen at R5C3: only candidate in row 5.

## Level 82 — Personal Space — Bottom Anchor

5×5 · 5 queens · normal gameplay.

```text
C C A B B
C C B B B
C D D B B
C D D D D
E E D D D
```

**Solution:** R1C3, R2C5, R3C1, R4C4, R5C2.

**Deduction trace:**
- queen at R1C3: only candidate in region A.
- X at R5C1: region C reserves column 1 with 3 candidates.
- queen at R5C2: only candidate in region E.
- X at R3C4: every candidate in row 4 touches this square.
- queen at R4C4: only candidate in column 4.
- queen at R3C1: only candidate in row 3.
- queen at R2C5: only candidate in row 2.

## Level 83 — Personal Space — Left Gate

5×5 · 5 queens · normal gameplay.

```text
A A A A A
A A A A B
D A C E E
D E C E E
D E E E E
```

**Solution:** R1C2, R2C5, R3C3, R4C1, R5C4.

**Deduction trace:**
- queen at R2C5: only candidate in region B.
- X at R1C3: region C reserves column 3 with 2 candidates.
- X at R5C3: region C reserves column 3 with 2 candidates.
- X at R1C1: region D reserves column 1 with 3 candidates.
- queen at R1C2: only candidate in row 1.
- X at R4C4: every candidate in column 3 touches this square.
- queen at R5C4: only candidate in column 4.
- queen at R4C1: only candidate in row 4.
- queen at R3C3: only candidate in row 3.

## Level 84 — Personal Space — Right Gate

6×6 · 6 queens · normal gameplay.

```text
B B B A C C
B B B A C C
B B D C C C
D D D C C C
E D D C C C
D D D C C F
```

**Solution:** R1C4, R2C2, R3C5, R4C3, R5C1, R6C6.

**Deduction trace:**
- queen at R5C1: only candidate in region E.
- queen at R6C6: only candidate in region F.
- X at R3C4: region A reserves column 4 with 2 candidates.
- X at R4C4: region A reserves column 4 with 2 candidates.
- X at R1C3: region D reserves column 3 with 2 candidates.
- X at R2C3: region D reserves column 3 with 2 candidates.
- X at R3C2: every candidate in column 3 touches this square.
- X at R2C4: every candidate in row 3 touches this square.
- queen at R1C4: only candidate in column 4.
- queen at R2C2: only candidate in row 2.
- queen at R3C5: only candidate in row 3.
- queen at R4C3: only candidate in row 4.

## Level 85 — Personal Space — Clear Skyline

5×5 · 5 queens · normal gameplay.

```text
C C C A A
B C C A A
C C C C A
C C C D D
E E C C C
```

**Solution:** R1C4, R2C1, R3C3, R4C5, R5C2.

**Deduction trace:**
- queen at R2C1: only candidate in region B.
- queen at R5C2: only candidate in region E.
- X at R4C4: every candidate in row 3 touches this square.
- queen at R4C5: only candidate in row 4.
- queen at R3C3: only candidate in row 3.
- queen at R1C4: only candidate in row 1.

## Level 86 — Personal Space — Offset Steps

6×6 · 6 queens · normal gameplay.

```text
B B B B A E
B B C E E E
D B C C E E
D E E E E E
D E E E E E
D E E F F F
```

**Solution:** R1C5, R2C2, R3C4, R4C1, R5C3, R6C6.

**Deduction trace:**
- queen at R1C5: only candidate in region A.
- X at R2C1: region D reserves column 1 with 4 candidates.
- X at R4C2: region B reserves column 2 with 2 candidates.
- X at R5C2: region B reserves column 2 with 2 candidates.
- X at R6C2: region B reserves column 2 with 2 candidates.
- X at R6C1: region F reserves row 6 with 2 candidates.
- X at R6C3: region F reserves row 6 with 2 candidates.
- X at R3C2: every candidate in row 2 touches this square.
- queen at R2C2: only candidate in column 2.
- queen at R3C4: only candidate in region C.
- queen at R6C6: only candidate in row 6.
- queen at R4C1: only candidate in row 4.
- queen at R5C3: only candidate in row 5.

## Level 87 — Personal Space — Bent Ribbon

6×6 · 6 queens · normal gameplay.

```text
B B A A D D
B A A A D D
E A A C D D
E E A D D D
E E E F F D
E E F F F D
```

**Solution:** R1C3, R2C1, R3C4, R4C6, R5C2, R6C5.

**Deduction trace:**
- queen at R3C4: only candidate in region C.
- X at R5C6: every candidate in column 5 conflicts here (same row, same color, touching).
- X at R6C6: every candidate in column 5 conflicts here (same row, same color, touching).
- X at R1C5: column 6 reserves region D.
- X at R6C3: column 5 reserves region F.
- X at R1C1: every candidate in region A conflicts here (same row, touching).
- X at R1C2: every candidate in region A touches this square.
- queen at R2C1: only candidate in region B.
- queen at R1C3: only candidate in region A.
- queen at R4C6: only candidate in column 6.
- queen at R5C2: only candidate in row 5.
- queen at R6C5: only candidate in row 6.

## Level 88 — Personal Space — Central Window

6×6 · 6 queens · normal gameplay.

```text
C A A A B B
C C C A B B
C C C A A B
C C D D D E
C C C C C E
C F C C C E
```

**Solution:** R1C3, R2C5, R3C1, R4C4, R5C6, R6C2.

**Deduction trace:**
- queen at R6C2: only candidate in region F.
- X at R4C1: region D reserves row 4 with 3 candidates.
- X at R4C6: region D reserves row 4 with 3 candidates.
- queen at R5C6: only candidate in region E.
- X at R3C5: region B reserves column 5 with 2 candidates.
- X at R2C3: every candidate in row 3 conflicts here (same column, same color, touching).
- X at R3C3: every candidate in row 4 touches this square.
- X at R3C4: every candidate in row 4 touches this square.
- queen at R3C1: only candidate in row 3.
- X at R2C4: every candidate in row 1 touches this square.
- queen at R2C5: only candidate in row 2.
- queen at R1C3: only candidate in row 1.
- queen at R4C4: only candidate in row 4.

## Level 89 — Personal Space — Uneven Shores

6×6 · 6 queens · normal gameplay.

```text
C C C C A A
B C C C A A
C C C C D D
F F C C D D
F F E E D D
F F F F D D
```

**Solution:** R1C5, R2C1, R3C3, R4C6, R5C4, R6C2.

**Deduction trace:**
- queen at R2C1: only candidate in region B.
- X at R1C3: region A reserves row 1 with 2 candidates.
- X at R1C4: region A reserves row 1 with 2 candidates.
- X at R5C2: region E reserves row 5 with 2 candidates.
- X at R5C5: region E reserves row 5 with 2 candidates.
- X at R5C6: region E reserves row 5 with 2 candidates.
- X at R4C3: every candidate in row 5 touches this square.
- X at R4C4: every candidate in row 5 touches this square.
- X at R3C5: region C reserves row 3 with 2 candidates.
- X at R3C6: region C reserves row 3 with 2 candidates.
- X at R6C3: every candidate in row 5 touches this square.
- X at R6C4: every candidate in row 5 touches this square.
- X at R5C3: every candidate in column 2 touches this square.
- queen at R5C4: only candidate in row 5.
- queen at R3C3: only candidate in row 3.
- queen at R4C6: only candidate in row 4.
- queen at R1C5: only candidate in row 1.
- queen at R6C2: only candidate in row 6.

## Level 90 — Personal Space — Open Courtyard

5×5 · 5 queens · normal gameplay.

```text
B B A A C
B B C C C
B B C C C
D C C C E
D E E E E
```

**Solution:** R1C4, R2C2, R3C5, R4C1, R5C3.

**Deduction trace:**
- X at R1C1: region A reserves row 1 with 2 candidates.
- X at R1C2: region A reserves row 1 with 2 candidates.
- X at R1C5: region A reserves row 1 with 2 candidates.
- X at R2C1: region D reserves column 1 with 2 candidates.
- X at R3C1: region D reserves column 1 with 2 candidates.
- X at R4C2: region B reserves column 2 with 2 candidates.
- X at R5C2: region B reserves column 2 with 2 candidates.
- X at R2C3: every candidate in row 1 touches this square.
- X at R2C4: every candidate in row 1 touches this square.
- X at R3C3: every candidate in row 2 conflicts here (same color, touching).
- X at R4C3: every candidate in row 3 conflicts here (same color, touching).
- X at R4C4: every candidate in column 5 conflicts here (same row, same color, touching).
- X at R4C5: every candidate in region C conflicts here (same column, touching).
- queen at R4C1: only candidate in row 4.
- queen at R2C2: only candidate in column 2.
- queen at R1C4: only candidate in row 1.
- queen at R3C5: only candidate in row 3.
- queen at R5C3: only candidate in row 5.

## Level 91 — Personal Space — Distant Partners

6×6 · 6 queens · normal gameplay.

```text
D D B A A A
D D B B A A
C D D B B A
D D D E E E
F F E E E E
F F F F E E
```

**Solution:** R1C6, R2C4, R3C1, R4C3, R5C5, R6C2.

**Deduction trace:**
- queen at R3C1: only candidate in region C.
- X at R1C4: every candidate in row 2 conflicts here (same column, same color, touching).
- X at R5C3: every candidate in row 4 conflicts here (same column, same color, touching).
- X at R5C4: every candidate in row 4 conflicts here (same column, same color, touching).
- X at R1C3: every candidate in region D conflicts here (same row, same column, touching).
- X at R2C5: region B reserves row 2 with 2 candidates.
- X at R2C6: region B reserves row 2 with 2 candidates.
- X at R1C2: region A reserves row 1 with 2 candidates.
- queen at R4C3: only candidate in region D.
- queen at R2C4: only candidate in row 2.
- queen at R1C6: only candidate in row 1.
- queen at R5C5: only candidate in row 5.
- queen at R6C2: only candidate in row 6.

## Level 92 — Personal Space — Turned Key

6×6 · 6 queens · normal gameplay.

```text
A A B B B B
A C B B B B
E C E B B B
E E E E E D
E E E E E F
F F F F F F
```

**Solution:** R1C1, R2C4, R3C2, R4C6, R5C3, R6C5.

**Deduction trace:**
- queen at R4C6: only candidate in region D.
- X at R1C2: region C reserves column 2 with 2 candidates.
- X at R3C1: region A reserves column 1 with 2 candidates.
- X at R5C1: region A reserves column 1 with 2 candidates.
- X at R6C1: region A reserves column 1 with 2 candidates.
- X at R5C2: region C reserves column 2 with 2 candidates.
- X at R6C2: region C reserves column 2 with 2 candidates.
- X at R2C3: every candidate in row 3 touches this square.
- X at R3C3: row 5 reserves region E.
- X at R6C3: every candidate in row 5 touches this square.
- X at R6C4: every candidate in row 5 touches this square.
- queen at R6C5: only candidate in row 6.
- queen at R5C3: only candidate in row 5.
- X at R2C2: every candidate in column 1 touches this square.
- queen at R3C2: only candidate in column 2.
- queen at R2C4: only candidate in row 2.
- queen at R1C1: only candidate in row 1.

## Level 93 — Personal Space — Three Corners

6×6 · 6 queens · normal gameplay.

```text
A B B C C C
A B B B C C
D D D D C C
D D D D D C
D D D E E E
F F D E E E
```

**Solution:** R1C1, R2C4, R3C6, R4C3, R5C5, R6C2.

**Deduction trace:**
- X at R3C1: region A reserves column 1 with 2 candidates.
- X at R4C1: region A reserves column 1 with 2 candidates.
- X at R5C1: region A reserves column 1 with 2 candidates.
- X at R6C1: region A reserves column 1 with 2 candidates.
- queen at R6C2: only candidate in region F.
- X at R4C5: every candidate in row 3 conflicts here (same column, same color, touching).
- X at R4C6: every candidate in column 5 conflicts here (same color, touching).
- X at R3C3: row 4 reserves region D.
- X at R1C4: every candidate in row 3 conflicts here (same column, same color).
- X at R2C5: every candidate in row 3 touches this square.
- X at R3C4: row 4 reserves region D.
- X at R1C5: row 3 reserves region C.
- X at R1C6: row 3 reserves region C.
- X at R2C6: row 3 reserves region C.
- X at R5C4: every candidate in row 4 touches this square.
- X at R3C5: every candidate in column 4 touches this square.
- queen at R3C6: only candidate in row 3.
- queen at R5C5: only candidate in row 5.
- queen at R4C3: only candidate in row 4.
- queen at R1C1: only candidate in row 1.
- queen at R2C4: only candidate in row 2.

## Level 94 — Personal Space — Narrow Waist

6×6 · 6 queens · normal gameplay.

```text
B B D A A C
B B D D D C
B B D D D C
D D D D C C
D D D D E E
F D D D E E
```

**Solution:** R1C4, R2C2, R3C6, R4C3, R5C5, R6C1.

**Deduction trace:**
- queen at R6C1: only candidate in region F.
- X at R1C2: region A reserves row 1 with 2 candidates.
- X at R1C3: region A reserves row 1 with 2 candidates.
- X at R1C6: region A reserves row 1 with 2 candidates.
- X at R4C2: region B reserves column 2 with 2 candidates.
- X at R5C3: region E reserves row 5 with 2 candidates.
- X at R5C4: region E reserves row 5 with 2 candidates.
- X at R2C4: every candidate in row 1 touches this square.
- X at R2C5: every candidate in row 1 touches this square.
- X at R3C5: every candidate in row 4 conflicts here (same column, same color, touching).
- X at R4C5: every candidate in row 5 touches this square.
- X at R5C6: region C reserves column 6 with 3 candidates.
- queen at R5C5: only candidate in row 5.
- queen at R1C4: only candidate in row 1.
- queen at R4C3: only candidate in row 4.
- queen at R3C6: only candidate in row 3.
- queen at R2C2: only candidate in row 2.

## Level 95 — Personal Space — Soft Landing

5×5 · 5 queens · normal gameplay.

```text
C A A B D
C C B B D
C B B B D
C B B B D
C B E B D
```

**Solution:** R1C2, R2C4, R3C1, R4C5, R5C3.

**Deduction trace:**
- queen at R5C3: only candidate in region E.
- queen at R1C2: only candidate in region A.
- X at R3C4: every candidate in row 2 touches this square.
- queen at R2C4: only candidate in column 4.
- queen at R3C1: only candidate in row 3.
- queen at R4C5: only candidate in row 4.

## Level 96 — Personal Space — Nested Elbows

6×6 · 6 queens · normal gameplay.

```text
A A A A C C
B A A C C C
D D D C C C
D D D C E F
D D D E E F
D D D D D F
```

**Solution:** R1C3, R2C1, R3C5, R4C2, R5C4, R6C6.

**Deduction trace:**
- queen at R2C1: only candidate in region B.
- X at R1C5: region A reserves row 1 with 2 candidates.
- X at R1C6: region A reserves row 1 with 2 candidates.
- X at R3C6: region F reserves column 6 with 3 candidates.
- X at R4C4: every candidate in row 3 touches this square.
- X at R3C3: region C reserves row 3 with 2 candidates.
- X at R4C5: every candidate in row 3 touches this square.
- X at R5C2: region E reserves row 5 with 2 candidates.
- X at R5C3: region E reserves row 5 with 2 candidates.
- X at R5C6: region E reserves row 5 with 2 candidates.
- X at R6C4: every candidate in row 5 touches this square.
- X at R6C5: every candidate in row 5 touches this square.
- X at R4C3: column 2 reserves region D.
- X at R6C3: column 2 reserves region D.
- queen at R1C3: only candidate in column 3.
- X at R4C6: every candidate in column 5 touches this square.
- queen at R4C2: only candidate in row 4.
- queen at R6C6: only candidate in row 6.
- queen at R5C4: only candidate in row 5.
- queen at R3C5: only candidate in row 3.

## Level 97 — Personal Space — Broken Balance

6×6 · 6 queens · normal gameplay.

```text
D A C C C C
D A C C C B
D A C C C C
D D E E C C
E E E F F F
E E F F F F
```

**Solution:** R1C2, R2C6, R3C4, R4C1, R5C3, R6C5.

**Deduction trace:**
- queen at R2C6: only candidate in region B.
- X at R4C2: region A reserves column 2 with 2 candidates.
- X at R5C2: region A reserves column 2 with 2 candidates.
- X at R6C2: region A reserves column 2 with 2 candidates.
- X at R5C1: region D reserves column 1 with 3 candidates.
- X at R6C1: region D reserves column 1 with 3 candidates.
- X at R4C4: every candidate in row 5 touches this square.
- X at R1C3: region E reserves column 3 with 2 candidates.
- X at R3C3: region E reserves column 3 with 2 candidates.
- X at R6C3: region E reserves column 3 with 2 candidates.
- X at R6C4: every candidate in row 5 touches this square.
- queen at R6C5: only candidate in row 6.
- queen at R5C3: only candidate in row 5.
- queen at R4C1: only candidate in row 4.
- queen at R3C4: only candidate in row 3.
- queen at R1C2: only candidate in row 1.

## Level 98 — Personal Space — Many Borders

6×6 · 6 queens · normal gameplay.

```text
C C C B A A
C C B B B B
C C C B B B
C C C B D B
E F C B B B
E F F B B B
```

**Solution:** R1C6, R2C4, R3C2, R4C5, R5C1, R6C3.

**Deduction trace:**
- queen at R4C5: only candidate in region D.
- queen at R1C6: only candidate in region A.
- X at R2C1: region E reserves column 1 with 2 candidates.
- X at R3C1: region E reserves column 1 with 2 candidates.
- X at R3C3: every candidate in row 2 touches this square.
- queen at R3C2: only candidate in row 3.
- queen at R2C4: only candidate in row 2.
- queen at R5C1: only candidate in row 5.
- queen at R6C3: only candidate in row 6.

## Level 99 — Personal Space — Long Return

6×6 · 6 queens · normal gameplay.

```text
B B C C A A
B B C C A D
E E C C D D
E E E E D F
E E E E F F
E E E F F F
```

**Solution:** R1C6, R2C1, R3C3, R4C5, R5C2, R6C4.

**Deduction trace:**
- X at R1C4: every candidate in region A conflicts here (same row, touching).
- X at R2C6: every candidate in region A touches this square.
- X at R2C5: every candidate in region D conflicts here (same column, touching).
- X at R1C1: region A reserves row 1 with 2 candidates.
- X at R1C2: region A reserves row 1 with 2 candidates.
- X at R1C3: region A reserves row 1 with 2 candidates.
- X at R2C3: region B reserves row 2 with 2 candidates.
- X at R2C4: region B reserves row 2 with 2 candidates.
- X at R3C1: region C reserves row 3 with 2 candidates.
- X at R3C2: region C reserves row 3 with 2 candidates.
- X at R3C5: region C reserves row 3 with 2 candidates.
- X at R3C6: region C reserves row 3 with 2 candidates.
- queen at R4C5: only candidate in region D.
- queen at R1C6: only candidate in row 1.
- queen at R3C3: only candidate in row 3.
- queen at R2C1: only candidate in row 2.
- queen at R5C2: only candidate in row 5.
- queen at R6C4: only candidate in row 6.

## Level 100 — Personal Space — Chapter Crown

6×6 · 6 queens · normal gameplay.

```text
B B A D E E
B D D D E E
B D D C C E
B D D D D E
E E E E E E
E E E E E F
```

**Solution:** R1C3, R2C1, R3C5, R4C2, R5C4, R6C6.

**Deduction trace:**
- queen at R1C3: only candidate in region A.
- queen at R6C6: only candidate in region F.
- X at R5C1: region B reserves column 1 with 3 candidates.
- X at R3C1: region C reserves row 3 with 2 candidates.
- X at R3C2: region C reserves row 3 with 2 candidates.
- X at R4C1: region D reserves row 4 with 3 candidates.
- queen at R2C1: only candidate in column 1.
- X at R4C4: every candidate in row 3 touches this square.
- X at R4C5: every candidate in row 3 touches this square.
- queen at R4C2: only candidate in row 4.
- queen at R5C4: only candidate in row 5.
- queen at R3C5: only candidate in row 3.

## Level 101 — Color Reservations — Corner Seed

5×5 · 5 queens · normal gameplay.

```text
A A A A A
A B B B B
C B B D D
C D D D D
C D D D E
```

**Solution:** R1C2, R2C4, R3C1, R4C3, R5C5.

**Deduction trace:**
- queen at R5C5: only candidate in region E.
- X at R1C1: region C reserves column 1 with 2 candidates.
- X at R2C1: region C reserves column 1 with 2 candidates.
- X at R2C3: every candidate in row 1 touches this square.
- X at R1C3: every candidate in row 2 touches this square.
- X at R3C2: row 2 reserves region B.
- X at R3C3: row 2 reserves region B.
- queen at R4C3: only candidate in column 3.
- queen at R3C1: only candidate in row 3.
- queen at R2C4: only candidate in row 2.
- queen at R1C2: only candidate in row 1.

## Level 102 — Color Reservations — Bottom Anchor

5×5 · 5 queens · normal gameplay.

```text
C C A B B
C C B B B
C B B B D
C E D D D
E E E E E
```

**Solution:** R1C3, R2C5, R3C1, R4C4, R5C2.

**Deduction trace:**
- queen at R1C3: only candidate in region A.
- X at R5C1: region C reserves column 1 with 3 candidates.
- X at R3C2: every candidate in row 2 conflicts here (same color, touching).
- X at R4C2: row 5 reserves region E.
- queen at R5C2: only candidate in column 2.
- X at R3C4: every candidate in row 4 touches this square.
- queen at R4C4: only candidate in column 4.
- queen at R3C1: only candidate in row 3.
- queen at R2C5: only candidate in row 2.

## Level 103 — Color Reservations — Left Gate

5×5 · 5 queens · normal gameplay.

```text
C B B B A
C C B B B
C B B B B
C E D D D
C E E D D
```

**Solution:** R1C5, R2C3, R3C1, R4C4, R5C2.

**Deduction trace:**
- queen at R1C5: only candidate in region A.
- X at R3C2: every candidate in row 2 touches this square.
- X at R2C2: column 1 reserves region C.
- X at R4C1: every candidate in column 2 touches this square.
- X at R3C3: every candidate in row 4 touches this square.
- X at R5C3: every candidate in row 4 touches this square.
- X at R4C3: every candidate in column 2 touches this square.
- queen at R2C3: only candidate in column 3.
- queen at R3C1: only candidate in row 3.
- queen at R4C4: only candidate in row 4.
- queen at R5C2: only candidate in row 5.

## Level 104 — Color Reservations — Right Gate

6×6 · 6 queens · normal gameplay.

```text
A C C B B D
C C C B B D
C C C C C D
C E E C C D
C E F F D D
C F F F F D
```

**Solution:** R1C1, R2C5, R3C3, R4C6, R5C2, R6C4.

**Deduction trace:**
- queen at R1C1: only candidate in region A.
- X at R2C3: region B reserves row 2 with 2 candidates.
- X at R2C6: region B reserves row 2 with 2 candidates.
- X at R3C4: every candidate in row 2 touches this square.
- X at R3C5: every candidate in row 2 touches this square.
- X at R4C5: every candidate in row 3 conflicts here (same color, touching).
- X at R5C5: column 6 reserves region D.
- X at R4C2: every candidate in region C conflicts here (same row, same column, touching).
- X at R4C3: every candidate in region C touches this square.
- queen at R5C2: only candidate in region E.
- queen at R3C3: only candidate in column 3.
- queen at R2C5: only candidate in row 2.
- queen at R4C6: only candidate in row 4.
- queen at R6C4: only candidate in row 6.

## Level 105 — Color Reservations — Clear Skyline

5×5 · 5 queens · normal gameplay.

```text
A A A A D
A C A B D
A C E D D
C C E D D
E E E D D
```

**Solution:** R1C1, R2C4, R3C2, R4C5, R5C3.

**Deduction trace:**
- queen at R2C4: only candidate in region B.
- X at R3C1: row 1 reserves region A.
- queen at R3C2: only candidate in row 3.
- queen at R1C1: only candidate in row 1.
- queen at R4C5: only candidate in row 4.
- queen at R5C3: only candidate in row 5.

## Level 106 — Color Reservations — Offset Steps

6×6 · 6 queens · normal gameplay.

```text
C C A B B B
C C C B B B
C C C B B D
C C C D D D
C E E E E D
F E E E D D
```

**Solution:** R1C3, R2C5, R3C2, R4C6, R5C4, R6C1.

**Deduction trace:**
- queen at R1C3: only candidate in region A.
- queen at R6C1: only candidate in region F.
- X at R5C6: region E reserves row 5 with 2 candidates.
- X at R3C4: row 2 reserves region B.
- X at R3C5: row 2 reserves region B.
- X at R3C6: every candidate in row 2 touches this square.
- queen at R3C2: only candidate in row 3.
- X at R5C5: every candidate in row 4 touches this square.
- queen at R5C4: only candidate in row 5.
- queen at R4C6: only candidate in row 4.
- queen at R2C5: only candidate in row 2.

## Level 107 — Color Reservations — Bent Ribbon

6×6 · 6 queens · normal gameplay.

```text
A D B B C C
D D B B C C
D D C C C C
D D D C C E
D D D F E E
D D D F F F
```

**Solution:** R1C1, R2C3, R3C5, R4C2, R5C6, R6C4.

**Deduction trace:**
- queen at R1C1: only candidate in region A.
- X at R2C5: region B reserves row 2 with 2 candidates.
- X at R2C6: region B reserves row 2 with 2 candidates.
- X at R3C3: every candidate in row 2 touches this square.
- X at R3C4: every candidate in row 2 touches this square.
- X at R4C3: column 2 reserves region D.
- X at R5C3: column 2 reserves region D.
- X at R6C3: column 2 reserves region D.
- queen at R2C3: only candidate in column 3.
- X at R4C4: row 3 reserves region C.
- X at R4C5: row 3 reserves region C.
- X at R4C6: every candidate in row 3 touches this square.
- queen at R4C2: only candidate in row 4.
- X at R5C4: region E reserves row 5 with 2 candidates.
- queen at R6C4: only candidate in column 4.
- queen at R5C6: only candidate in row 5.
- queen at R3C5: only candidate in row 3.

## Level 108 — Color Reservations — Central Window

6×6 · 6 queens · normal gameplay.

```text
B A B B B B
B B B B B B
B D D B B C
B D D D C C
B D F D E E
F F F F F F
```

**Solution:** R1C2, R2C4, R3C6, R4C3, R5C5, R6C1.

**Deduction trace:**
- queen at R1C2: only candidate in region A.
- X at R5C1: region E reserves row 5 with 2 candidates.
- X at R5C3: region E reserves row 5 with 2 candidates.
- X at R5C4: region E reserves row 5 with 2 candidates.
- X at R3C1: row 2 reserves region B.
- X at R3C4: row 2 reserves region B.
- X at R3C5: row 2 reserves region B.
- X at R4C1: row 2 reserves region B.
- queen at R6C1: only candidate in column 1.
- X at R4C5: every candidate in row 5 touches this square.
- X at R2C6: region C reserves column 6 with 2 candidates.
- X at R5C6: region C reserves column 6 with 2 candidates.
- queen at R5C5: only candidate in row 5.
- queen at R2C4: only candidate in row 2.
- queen at R3C6: only candidate in row 3.
- queen at R4C3: only candidate in row 4.

## Level 109 — Color Reservations — Uneven Shores

6×6 · 6 queens · normal gameplay.

```text
B B A A F F
B C A A A F
C C C A A F
E C C C D F
E E C C C F
E E C C C F
```

**Solution:** R1C4, R2C1, R3C3, R4C5, R5C2, R6C6.

**Deduction trace:**
- queen at R4C5: only candidate in region D.
- X at R2C2: row 3 reserves region C.
- X at R5C3: row 3 reserves region C.
- X at R6C3: row 3 reserves region C.
- X at R6C4: row 3 reserves region C.
- X at R6C1: row 5 reserves region E.
- X at R6C2: row 5 reserves region E.
- queen at R6C6: only candidate in row 6.
- X at R2C4: every candidate in column 3 touches this square.
- queen at R1C4: only candidate in column 4.
- queen at R2C1: only candidate in row 2.
- queen at R3C3: only candidate in row 3.
- queen at R5C2: only candidate in row 5.

## Level 110 — Color Reservations — Open Courtyard

5×5 · 5 queens · normal gameplay.

```text
A A A A A
C A D D B
C D D D B
C C D D D
C E E D D
```

**Solution:** R1C3, R2C5, R3C1, R4C4, R5C2.

**Deduction trace:**
- X at R1C5: region B reserves column 5 with 2 candidates.
- X at R4C5: region B reserves column 5 with 2 candidates.
- X at R5C5: region B reserves column 5 with 2 candidates.
- X at R5C1: region E reserves row 5 with 2 candidates.
- X at R5C4: region E reserves row 5 with 2 candidates.
- X at R2C2: row 1 reserves region A.
- X at R3C2: every candidate in row 4 conflicts here (same column, same color, touching).
- X at R4C2: every candidate in row 5 touches this square.
- X at R1C1: region C reserves column 1 with 3 candidates.
- X at R2C3: every candidate in row 1 touches this square.
- X at R4C3: every candidate in row 5 touches this square.
- X at R2C4: every candidate in column 5 touches this square.
- X at R3C4: every candidate in column 5 touches this square.
- X at R3C5: every candidate in region D conflicts here (same row, touching).
- queen at R2C5: only candidate in column 5.
- queen at R4C4: only candidate in column 4.
- queen at R3C1: only candidate in row 3.
- queen at R5C2: only candidate in row 5.
- queen at R1C3: only candidate in row 1.
