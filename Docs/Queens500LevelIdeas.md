# Queens — 500 level ideas

**Current implementation policy:** Only Levels 1–2 are tutorials. Level 3 onward
is normal gameplay without fixed queens or required exercises; this overrides
the earlier extended-onboarding proposals below. See [current Levels 1–10](OpeningLevels.md) and [implemented Levels 11–30](Levels11-30.md).
Levels 1–470 are now playable; Levels 471–500 remain design briefs. See [implemented Levels 31–70](Levels31-70.md), [Levels 71–110](Levels71-110.md), [Levels 111–150](Levels111-150.md), [Levels 151–190](Levels151-190.md), [Levels 191–230](Levels191-230.md), [Levels 231–270](Levels231-270.md), [Levels 271–310](Levels271-310.md), [Levels 311–350](Levels311-350.md), [Levels 351–390](Levels351-390.md), [Levels 391–430](Levels391-430.md), and [Levels 431–470](Levels431-470.md).

**Design catalog only · 15 October 2026.** This document proposes all 500 levels.
It does not add or modify playable boards, source code, scenes, or the current two
levels. The planned tutorial ideas below supersede the opening difficulty targets
for a future implementation; the existing playable levels remain unchanged.

## The gentler opening

A complete 2×2 board cannot contain two legal queens: its row/column-respecting
placements touch diagonally. A 3×3 board also has no full legal arrangement.
The smallest full square board under these rules is 4×4. Therefore the proposed
Level 1 has **two queens for the player to place**, with two legal queens already
placed; Level 2 has three for the player to place and one already placed. Both
retain the same rules as the rest of the game. Locked queens count toward their
rows, columns, and colors. Prefilled assistance is deliberately tapered, with a
few focused practice exercises before fully independent play.

Core rules throughout: exactly one queen per row, column, and connected colored
region; no queens in neighboring cells, including corner neighbors. Distant
diagonals are legal. An N×N complete board has N regions and N total queens.
No level introduces chess diagonal attacks, disconnected colors, hidden rules,
blocked squares, timers required for victory, or mandatory guessing.

## How to read these ideas

Each entry gives a title, board/queen target, geometric layout concept, intended
deduction, and fairness/teaching guidance. Layouts are **authoring briefs**, not
cell-by-cell partitions or verified playable puzzles. Other than the concrete
proposed tutorial boards at Levels 1 and 2, exact cells and solutions are intentionally
left for implementation. A requested combination may need adjustment during
board authoring. No claim of uniqueness or solvability is made for those future
partitions until they are built and checked.

The ideas are separated into 25 chapters of 20 levels. Difficulty rises through
logic relationships, with deliberate easier levels at chapter positions 5 and 15.
A new technique starts with a readable example, develops through variations,
and finishes with a mixed checkpoint. Larger boards receive an easier introduction.
Chapter themes name geometry and learning goals; they do not require new gameplay
systems or artwork. Titles and level order are provisional.

Every full board after the prefilled tutorial practice starts empty. Colors retain
letter labels and visible boundaries. Except for the deliberately familiar onboarding pair at Levels 1 and 2,
rotating or reflecting an existing verified board is not sufficient for a new
campaign level; every final region partition must be authored and checked as its
own puzzle.

## Difficulty and implementation gates

The difficulty names below are design targets, not measured ratings. Before an
idea becomes a shipped level:

1. Construct exactly N connected regions covering an N×N board, with no missing cells.
2. Enumerate solutions and require exactly one; confirm that any tutorial givens
   are legal and belong to that solution. For Levels 1 and 2, also require the
   underlying full board to be unique without givens.
3. Produce a deduction trace using the intended techniques. Reject a board that
   needs a guessed branch or an unexplained contradiction search to make progress.
4. Provide an explanatory hint for each required advanced deduction. The current
   hint engine supports singles, all-candidate conflicts, single-color locks, and
   two-color row/column pairs, and two-row/two-column line pairs. Triple and other mixed subset reservations still
   require explanatory hints before those designs can ship.
5. Check candidate visibility, region labels, borders, and touch targets on mobile.
   Keep nine-by-nine legible; do not enlarge a board merely to raise difficulty.
6. Test the intended player experience and adjust the rating/order from observed
   solving behavior. Recovery levels must actually be easier than their neighbors.
7. Compare final layouts and solving traces against earlier campaign levels to
   avoid repetitive maps and repeated logic disguised by new colors.

A **lock/reservation** removes possibilities without necessarily placing a queen.
A **pair** reserves two lines for two required queens. A **triple** does the same
for three. Such subset deductions apply only when the relevant candidate-line
union has exactly the required size; a visually similar shape alone is not proof.
An **all-candidate exclusion** rules out a square that conflicts with every possible
position of a required queen, even when the conflict reasons differ.

## Chapter plan

| Chapter | Levels | Board targets | Difficulty target | Main focus |
| --- | --- | --- | --- | --- |
| 01 · First Crowns | 001–020 | 4×4 | Tutorial | single candidates |
| 02 · Little Gardens | 021–040 | 4×4 / 5×5 | Very easy | region singles |
| 03 · Row Stories | 041–060 | 5×5 | Easy | region-to-row locks |
| 04 · Column Stories | 061–080 | 5×5 | Easy | region-to-column locks |
| 05 · Personal Space | 081–100 | 5×5 / 6×6 | Easy | all-candidate neighbor exclusion |
| 06 · Color Reservations | 101–120 | 5×5 / 6×6 | Easy / medium | line-to-region locks |
| 07 · Openings in Color | 121–140 | 6×6 | Medium | region completion |
| 08 · Small Chain Reactions | 141–160 | 6×6 | Medium | two-step propagation |
| 09 · Along the Edges | 161–180 | 6×6 | Medium | edge interaction |
| 10 · The Quiet Center | 181–200 | 6×6 / 7×7 | Medium | central interaction |
| 11 · Two Colors, Two Rows | 201–220 | 6×6 / 7×7 | Medium | region-row pairs |
| 12 · Two Colors, Two Columns | 221–240 | 7×7 | Medium | region-column pairs |
| 13 · Two Lines, Two Columns | 241–260 | 7×7 | Medium / hard | row-column pairs |
| 14 · Across the Boundaries | 261–280 | 7×7 | Medium / hard | boundary interaction |
| 15 · Almost a Mirror | 281–300 | 7×7 | Medium / hard | asymmetric deductions |
| 16 · No Tiny Shortcuts | 301–320 | 7×7 / 8×8 | Hard | deductions without singleton regions |
| 17 · Three Colors, Three Rows | 321–340 | 7×7 / 8×8 | Hard | region-row triples |
| 18 · Three Colors, Three Columns | 341–360 | 8×8 | Hard | region-column triples |
| 19 · Crossroads | 361–380 | 8×8 | Hard | mixed subset reservations |
| 20 · Long, Fair Chains | 381–400 | 8×8 | Hard | extended propagation |
| 21 · Small Board, Big Logic | 401–420 | 7×7 / 8×8 | Hard | compact synthesis |
| 22 · Wide Open Kingdoms | 421–440 | 8×8 / 9×9 | Medium / hard | large-board consolidation |
| 23 · Royal Reasoning | 441–460 | 8×8 / 9×9 | Expert | advanced subset synthesis |
| 24 · The Grand Review | 461–480 | 8×8 / 9×9 | Hard / expert | mixed mastery |
| 25 · The Final Kingdom | 481–500 | 8×8 / 9×9 | Expert finale | complete synthesis |

## All 500 level briefs

## Chapter 01 — First Crowns

Learn the rules through guided queen placements. Begin with obvious forced squares and remove assistance one step at a time.

### Level 001 — Two Crowns to Place

- **Board / queens:** 4×4; 4 total queens, 2 prefilled, 2 player placements.
- **Difficulty target:** Guided tutorial.
- **Layout idea:** Two locked queens leave two visibly forced choices.
- **Intended solve:** Prefill R2C4 and R4C3. Highlight the single-square lavender region at R1C2; then explain why R3C1 is the remaining mint queen.
- **Teaching / fairness:** Show one instruction at a time, point to the first square, and explain each placement immediately.

Concrete proposed region map (rows top to bottom; columns left to right):

```text
C A B B
C C B B
C C D B
C C D B
```

A lavender, B coral, C mint, D sky blue. Locked queens: **R2C4, R4C3**.
Player places **R1C2, R3C1**. Complete solution: R1C2, R2C4, R3C1, R4C3.
The tutorial should focus on those two player actions; it is not a two-by-two
full puzzle. This uses the already verified first board as a planning reference,
with a different future guided starting state. Nothing has been changed in its
runtime asset.

### Level 002 — Three Crowns to Place

- **Board / queens:** 4×4; 4 total queens, 1 prefilled, 3 player placements.
- **Difficulty target:** Guided tutorial.
- **Layout idea:** A rotated, familiar-looking board removes one piece of assistance.
- **Intended solve:** Prefill R3C1. Let the player find the one-cell lavender region at R2C4, then R1C2 and R4C3.
- **Teaching / fairness:** Show region and line explanations after a move; reveal a target only when the player requests help.

Concrete proposed region map:

```text
C C C C
C C C A
D D B B
B B B B
```

A lavender, B coral, C mint, D sky blue. Locked queen: **R3C1**.
Player places **R2C4, R1C2, R4C3**, in that instructional order. Complete solution:
R1C2, R2C4, R3C1, R4C3. This is a rotated version of the first tutorial partition
for deliberate rule recognition during onboarding only; that repetition is an
explicit tutorial exception, not a model for the later campaign. The singleton
A supplies the first move. Its queen and the given D queen leave C only R1C2;
then B is forced at R4C3. This is a proposed replacement idea for Level 2, not a
change to the currently playable 5×5 asset.

### Level 003 — Your First Full Board

- **Board / queens:** 4×4; 4 total queens, no prefilled queens.
- **Difficulty target:** Guided tutorial.
- **Layout idea:** Complete a whole board using an obvious single-square opening.
- **Intended solve:** One color has only one square. Its queen opens a row single, then a column single, then the last region.
- **Teaching / fairness:** Keep a persistent rules card and offer a highlighted starting region.

### Level 004 — One in Each Row

- **Board / queens:** 4×4; 4 total queens, 2 prefilled, 2 player placements.
- **Difficulty target:** Guided tutorial.
- **Layout idea:** Practice the row rule with the other constraints already made clear.
- **Intended solve:** Use the locked queens to leave one conspicuous candidate in each unfinished row; explain why a second queen cannot share that row.
- **Teaching / fairness:** Highlight the row of a placed queen and guide the player to the next unfinished row.

### Level 005 — One in Each Column

- **Board / queens:** 4×4; 4 total queens, 2 prefilled, 2 player placements.
- **Difficulty target:** Guided tutorial.
- **Layout idea:** Practice the column rule independently of extra complexity.
- **Intended solve:** Rotate the row tutorial’s logic: a locked queen removes a column, leaving the two unfinished columns easy to complete.
- **Teaching / fairness:** Highlight the used column after placement, without adding an advanced deduction.

### Level 006 — Every Color Counts

- **Board / queens:** 4×4; 4 total queens, 2 prefilled, 2 player placements.
- **Difficulty target:** Guided tutorial.
- **Layout idea:** Practice the color rule through clearly outlined small regions.
- **Intended solve:** A queen fills its entire color even when that color crosses more than one row. Complete two unfilled colors through direct singles.
- **Teaching / fairness:** Emphasize region letters and borders; explain that connected color membership determines the region.

### Level 007 — Give Queens Space

- **Board / queens:** 4×4; 4 total queens, 2 prefilled, 2 player placements.
- **Difficulty target:** Guided tutorial.
- **Layout idea:** Teach immediate corner touching.
- **Intended solve:** A visibly tempting candidate sits diagonally adjacent to a locked queen; the alternative is clearly legal and completes the color.
- **Teaching / fairness:** Show the neighboring-cell rule visually; allow a reversible error with a specific explanation.

### Level 008 — Far Diagonals Are Fine

- **Board / queens:** 4×4; 4 total queens, 1 prefilled, 3 player placements.
- **Difficulty target:** Guided tutorial.
- **Layout idea:** Prevent confusion with standard chess queens.
- **Intended solve:** Include a required legal queen two rows and two columns from a given queen, while every immediate diagonal conflict remains excluded.
- **Teaching / fairness:** Explain explicitly that only neighboring diagonals are prohibited.

### Level 009 — Make Your First X

- **Board / queens:** 4×4; 4 total queens, 1 prefilled, 3 player placements.
- **Difficulty target:** Guided tutorial.
- **Layout idea:** Introduce the elimination mark without making it necessary to guess.
- **Intended solve:** Ask the player to mark a square in a taken column, then place a queen in the only surviving square of a region.
- **Teaching / fairness:** Demonstrate the current tap cycle in the future tutorial; explain that X is a player note, not a queen.

### Level 010 — Undo and Try Again

- **Board / queens:** 4×4; 4 total queens, 1 prefilled, 3 player placements.
- **Difficulty target:** Guided tutorial.
- **Layout idea:** Practice Undo using one guided reversible mark.
- **Intended solve:** Prompt a harmless X on a legal square, explain that notes can be revised, ask for Undo, then finish the board with direct singles.
- **Teaching / fairness:** The exercise is explicit; never pretend the suggested wrong note was a deduction.

### Level 011 — Tiny Region First

- **Board / queens:** 4×4; 4 total queens, no prefilled queens.
- **Difficulty target:** Very easy.
- **Layout idea:** Find the easiest starting color without a square-level pointer.
- **Intended solve:** Put a singleton away from the center and let its queen unlock two direct line singles.
- **Teaching / fairness:** Offer a region highlight only on request.

### Level 012 — Read the Whole Color

- **Board / queens:** 4×4; 4 total queens, no prefilled queens.
- **Difficulty target:** Very easy.
- **Layout idea:** Understand that one color can bend across rows.
- **Intended solve:** An L-shaped connected region becomes solved after its neighboring small color is filled.
- **Teaching / fairness:** Show a plain explanation of color membership if the player taps Hint.

### Level 013 — Find the Open Row

- **Board / queens:** 4×4; 4 total queens, no prefilled queens.
- **Difficulty target:** Very easy.
- **Layout idea:** Spot a row single after one queen.
- **Intended solve:** An obvious starter removes all but one candidate from the next row through occupied column and touching constraints.
- **Teaching / fairness:** No forced tutorial action; preserve the rules card.

### Level 014 — Find the Open Column

- **Board / queens:** 4×4; 4 total queens, no prefilled queens.
- **Difficulty target:** Very easy.
- **Layout idea:** Spot the vertical counterpart of a row single.
- **Intended solve:** An obvious starter leaves one column with a single legal square, which opens the remaining regions.
- **Teaching / fairness:** Use a contextual hint explaining the column, rather than revealing the stored solution.

### Level 015 — A Gentle Repeat

- **Board / queens:** 4×4; 4 total queens, no prefilled queens.
- **Difficulty target:** Very easy.
- **Layout idea:** Consolidate the basics with a short, comfortable puzzle.
- **Intended solve:** Two obvious starting regions allow either move order and lead to the same forced finish.
- **Teaching / fairness:** Keep the board empty; provide no unsolicited target highlight.

### Level 016 — Color Before Size

- **Board / queens:** 4×4; 4 total queens, no prefilled queens.
- **Difficulty target:** Very easy.
- **Layout idea:** Choose the useful color rather than the largest-looking shape.
- **Intended solve:** A small edge color supplies the starter while a broad connected color fills later.
- **Teaching / fairness:** Hint names the relevant region and its candidate count.

### Level 017 — No Corners Touch

- **Board / queens:** 4×4; 4 total queens, no prefilled queens.
- **Difficulty target:** Very easy.
- **Layout idea:** Apply local diagonal exclusion independently.
- **Intended solve:** An obvious queen leaves a second region with two apparent candidates, one of which touches it diagonally.
- **Teaching / fairness:** If the player makes the conflict, identify the exact touching pair.

### Level 018 — Notes into Crowns

- **Board / queens:** 4×4; 4 total queens, no prefilled queens.
- **Difficulty target:** Very easy.
- **Layout idea:** Use X notes to make a direct single visible.
- **Intended solve:** The starter creates a color with two clearly invalid squares and one legal square; mark those exclusions before placing its queen.
- **Teaching / fairness:** X notes are helpful but optional; accept a correct queen without requiring every note.

### Level 019 — Your Own Order

- **Board / queens:** 4×4; 4 total queens, no prefilled queens.
- **Difficulty target:** Very easy.
- **Layout idea:** Discover that different deduction orders can be valid.
- **Intended solve:** Provide two independent forced starts whose consequences merge into the same final two queens.
- **Teaching / fairness:** Do not require a scripted order once the guided tutorial is over.

### Level 020 — First Kingdom Complete

- **Board / queens:** 4×4; 4 total queens, no prefilled queens.
- **Difficulty target:** Very easy.
- **Layout idea:** Review all basic rules without advanced inference.
- **Intended solve:** An obvious region single starts a short sequence containing one row single, one column single, and one touching exclusion.
- **Teaching / fairness:** Use celebratory completion copy and explain that the next chapter adds a fifth queen gradually.

## Chapter 02 — Little Gardens

Find the only available square in a color. A small starter region opens a short, visible chain.

### Level 021 — Little Gardens — Corner Seed

- **Board / queens:** 4×4; 4 total queens, no prefilled queens.
- **Difficulty target:** Very easy · introduction.
- **Layout idea:** Author a fresh connected-region partition: place the key region in the upper-left corner, with a short connected arm along one edge. Focus attention on the upper-left neighborhood.
- **Intended solve:** Start from one single-square region; let its row and column leave the next queen obvious.
- **Teaching / fairness:** Introduce this chapter’s technique with a clear candidate set; an optional hint names the key region or line.

### Level 022 — Little Gardens — Bottom Anchor

- **Board / queens:** 4×4; 4 total queens, no prefilled queens.
- **Difficulty target:** Very easy · introduction.
- **Layout idea:** Author a fresh connected-region partition: put the key shape against the bottom edge and leave an open-looking region above it. Focus attention on the bottom two rows.
- **Intended solve:** Start from a two-square region reduced by an already deduced queen; then complete one neighboring color.
- **Teaching / fairness:** Repeat the technique in a different location; keep the consequence close to the clue.

### Level 023 — Little Gardens — Left Gate

- **Board / queens:** 4×4; 4 total queens, no prefilled queens.
- **Difficulty target:** Very easy · introduction.
- **Layout idea:** Author a fresh connected-region partition: use a narrow left-edge region beside a larger region extending inward. Focus attention on the leftmost columns.
- **Intended solve:** Use a single-square corner-region opening followed by a forced queen on the opposite edge.
- **Teaching / fairness:** Use a clean vertical arrangement; include one direct deduction after the main step.

### Level 024 — Little Gardens — Right Gate

- **Board / queens:** 5×5; 5 total queens, no prefilled queens.
- **Difficulty target:** Very easy · introduction.
- **Layout idea:** Author a fresh connected-region partition: use a stepped right-edge region with one inward extension. Focus attention on the rightmost columns.
- **Intended solve:** Use a singleton away from the corner; teach that the best starting clue can be in the interior.
- **Teaching / fairness:** Use an unequal counterpart rather than a simple reflected duplicate of an earlier board.

### Level 025 — Little Gardens — Clear Skyline

- **Board / queens:** 4×4; 4 total queens, no prefilled queens.
- **Difficulty target:** Recovery · easier than nearby levels.
- **Layout idea:** Author a fresh connected-region partition: use broad, clean bands with one small bend; keep the opening clue visually prominent. Focus attention on the top half of the board.
- **Intended solve:** Offer two obvious starting regions so either deduction order leads to the same finish.
- **Teaching / fairness:** Recovery level: simplify the opening and shorten the deduction chain.

### Level 026 — Little Gardens — Offset Steps

- **Board / queens:** 5×5; 5 total queens, no prefilled queens.
- **Difficulty target:** Very easy · practice.
- **Layout idea:** Author a fresh connected-region partition: arrange connected staircase boundaries with unequal step lengths. Focus attention on the staircase’s first inward turn.
- **Intended solve:** Make the first queen eliminate a same-color square in a different row.
- **Teaching / fairness:** Add one preparatory exclusion before the chapter’s main technique.

### Level 027 — Little Gardens — Bent Ribbon

- **Board / queens:** 5×5; 5 total queens, no prefilled queens.
- **Difficulty target:** Very easy · practice.
- **Layout idea:** Author a fresh connected-region partition: give one region a short connected L-shaped ribbon and its neighbor a complementary bend. Focus attention on the elbow of the ribbon.
- **Intended solve:** Make the first queen eliminate a same-column square in a different color.
- **Teaching / fairness:** Keep connected bends readable; the hint explains candidate sets rather than color area.

### Level 028 — Little Gardens — Central Window

- **Board / queens:** 5×5; 5 total queens, no prefilled queens.
- **Difficulty target:** Very easy · practice.
- **Layout idea:** Author a fresh connected-region partition: put a compact region near the center with connected neighbors on different sides. Focus attention on the central boundary.
- **Intended solve:** Give a compact three-square region only one surviving candidate after the first queen.
- **Teaching / fairness:** Move the reasoning to the interior while retaining a recognizable opening.

### Level 029 — Little Gardens — Uneven Shores

- **Board / queens:** 5×5; 5 total queens, no prefilled queens.
- **Difficulty target:** Very easy · practice.
- **Layout idea:** Author a fresh connected-region partition: use two opposing edge regions with deliberately different depths. Focus attention on the deeper edge region.
- **Intended solve:** Put the second forced queen far from the first to encourage scanning the whole board.
- **Teaching / fairness:** Compare clues on opposite sides; either valid deduction order is acceptable.

### Level 030 — Little Gardens — Open Courtyard

- **Board / queens:** 4×4; 4 total queens, no prefilled queens.
- **Difficulty target:** Very easy · practice.
- **Layout idea:** Author a fresh connected-region partition: place a broad connected region around two clearly separated compact neighbors. Focus attention on the space between the compact regions.
- **Intended solve:** Use only singles and direct exclusions for a gentle chapter checkpoint.
- **Teaching / fairness:** Checkpoint: confirm the skill without introducing a new rule.

### Level 031 — Little Gardens — Distant Partners

- **Board / queens:** 5×5; 5 total queens, no prefilled queens.
- **Difficulty target:** Very easy · integration.
- **Layout idea:** Author a fresh connected-region partition: separate the two important shapes across the board while their candidate lines overlap. Focus attention on the shared candidate lines.
- **Intended solve:** Let a broad region become the next single once a tiny region is filled.
- **Teaching / fairness:** Increase scanning distance while keeping the logical relationship explicit.

### Level 032 — Little Gardens — Turned Key

- **Board / queens:** 5×5; 5 total queens, no prefilled queens.
- **Difficulty target:** Very easy · integration.
- **Layout idea:** Author a fresh connected-region partition: orient the key clue horizontally while the surrounding useful deduction is vertical. Focus attention on the perpendicular line.
- **Intended solve:** Turn a familiar horizontal starting shape vertically; keep its logic unchanged.
- **Teaching / fairness:** Change axis and clue orientation; use an independently authored partition.

### Level 033 — Little Gardens — Three Corners

- **Board / queens:** 5×5; 5 total queens, no prefilled queens.
- **Difficulty target:** Very easy · integration.
- **Layout idea:** Author a fresh connected-region partition: use compact regions near three corners and a connected middle region. Focus attention on the corner with the fewest candidates.
- **Intended solve:** Use two small regions that successively simplify a large central region.
- **Teaching / fairness:** Offer several plausible-looking shapes, but keep the decisive candidate relationship explainable.

### Level 034 — Little Gardens — Narrow Waist

- **Board / queens:** 5×5; 5 total queens, no prefilled queens.
- **Difficulty target:** Very easy · integration.
- **Layout idea:** Author a fresh connected-region partition: create a connected region with a one-cell-wide neck joining two wider parts. Focus attention on the candidates on either side of the neck.
- **Intended solve:** Make an X in a compact region useful before its queen is forced.
- **Teaching / fairness:** Distinguish connected region shape from live candidate positions; never treat eliminated cells as walls.

### Level 035 — Little Gardens — Soft Landing

- **Board / queens:** 4×4; 4 total queens, no prefilled queens.
- **Difficulty target:** Recovery · easier than nearby levels.
- **Layout idea:** Author a fresh connected-region partition: use uncomplicated rectangular pieces with one offset boundary and an obvious entry clue. Focus attention on the clean entry clue.
- **Intended solve:** Return to a visibly obvious starter and a short chain as a relief puzzle.
- **Teaching / fairness:** Recovery level: one obvious opening and a shorter finish.

### Level 036 — Little Gardens — Nested Elbows

- **Board / queens:** 5×5; 5 total queens, no prefilled queens.
- **Difficulty target:** Very easy · integration.
- **Layout idea:** Author a fresh connected-region partition: use two interlocking connected L-shaped regions with a third region outside them. Focus attention on the inner elbow.
- **Intended solve:** Make a row single open a color single, then a column single.
- **Teaching / fairness:** Combine the chapter technique with one previously learned deduction.

### Level 037 — Little Gardens — Broken Balance

- **Board / queens:** 5×5; 5 total queens, no prefilled queens.
- **Difficulty target:** Very easy · integration.
- **Layout idea:** Author a fresh connected-region partition: make two sides nearly balanced but add one deliberate region-boundary offset. Focus attention on the asymmetric offset.
- **Intended solve:** Show that the last available square can lie on an edge despite a large region.
- **Teaching / fairness:** Use a visible asymmetry; avoid color similarity as the source of difficulty.

### Level 038 — Little Gardens — Many Borders

- **Board / queens:** 5×5; 5 total queens, no prefilled queens.
- **Difficulty target:** Very easy · integration.
- **Layout idea:** Author a fresh connected-region partition: let several regions meet near one useful candidate, keeping their outlines readable. Focus attention on the meeting of boundaries.
- **Intended solve:** Use one misleadingly large region that solves naturally from its neighbors.
- **Teaching / fairness:** Add an extra interaction, but preserve thick readable region boundaries.

### Level 039 — Little Gardens — Long Return

- **Board / queens:** 5×5; 5 total queens, no prefilled queens.
- **Difficulty target:** Very easy · integration.
- **Layout idea:** Author a fresh connected-region partition: extend the important region from an edge into the interior and back along a different row. Focus attention on the region’s interior endpoint.
- **Intended solve:** Require four consecutive direct deductions with no advanced technique.
- **Teaching / fairness:** Rehearsal: combine two established techniques with clear intermediate progress.

### Level 040 — Little Gardens — Chapter Crown

- **Board / queens:** 5×5; 5 total queens, no prefilled queens.
- **Difficulty target:** Very easy · chapter finale.
- **Layout idea:** Author a fresh connected-region partition: combine an edge clue, an interior interaction, and a clear final region. Focus attention on the link between edge and interior.
- **Intended solve:** Finish with the largest board of this chapter using only learned singles.
- **Teaching / fairness:** Chapter finale: demonstrate mastery, then finish through rewarding forced placements.

## Chapter 03 — Row Stories

A color confined to one row reserves that row. Read the colored shape before counting individual squares.

### Level 041 — Row Stories — Corner Seed

- **Board / queens:** 5×5; 5 total queens, no prefilled queens.
- **Difficulty target:** Easy · introduction.
- **Layout idea:** Author a fresh connected-region partition: place the key region in the upper-left corner, with a short connected arm along one edge. Focus attention on the upper-left neighborhood.
- **Intended solve:** Confine one color to a single row and eliminate all other colors from that row.
- **Teaching / fairness:** Introduce this chapter’s technique with a clear candidate set; an optional hint names the key region or line.

### Level 042 — Row Stories — Bottom Anchor

- **Board / queens:** 5×5; 5 total queens, no prefilled queens.
- **Difficulty target:** Easy · introduction.
- **Layout idea:** Author a fresh connected-region partition: put the key shape against the bottom edge and leave an open-looking region above it. Focus attention on the bottom two rows.
- **Intended solve:** Use a row-confined two-cell color to simplify a region touching the bottom edge.
- **Teaching / fairness:** Repeat the technique in a different location; keep the consequence close to the clue.

### Level 043 — Row Stories — Left Gate

- **Board / queens:** 5×5; 5 total queens, no prefilled queens.
- **Difficulty target:** Easy · introduction.
- **Layout idea:** Author a fresh connected-region partition: use a narrow left-edge region beside a larger region extending inward. Focus attention on the leftmost columns.
- **Intended solve:** Reserve a row near the top, revealing a queen in the leftmost column.
- **Teaching / fairness:** Use a clean vertical arrangement; include one direct deduction after the main step.

### Level 044 — Row Stories — Right Gate

- **Board / queens:** 5×5; 5 total queens, no prefilled queens.
- **Difficulty target:** Easy · introduction.
- **Layout idea:** Author a fresh connected-region partition: use a stepped right-edge region with one inward extension. Focus attention on the rightmost columns.
- **Intended solve:** Reserve a lower row, revealing a queen near the right edge.
- **Teaching / fairness:** Use an unequal counterpart rather than a simple reflected duplicate of an earlier board.

### Level 045 — Row Stories — Clear Skyline

- **Board / queens:** 5×5; 5 total queens, no prefilled queens.
- **Difficulty target:** Recovery · easier than nearby levels.
- **Layout idea:** Author a fresh connected-region partition: use broad, clean bands with one small bend; keep the opening clue visually prominent. Focus attention on the top half of the board.
- **Intended solve:** Use one clearly visible row lock followed immediately by singles.
- **Teaching / fairness:** Recovery level: simplify the opening and shorten the deduction chain.

### Level 046 — Row Stories — Offset Steps

- **Board / queens:** 5×5; 5 total queens, no prefilled queens.
- **Difficulty target:** Easy · practice.
- **Layout idea:** Author a fresh connected-region partition: arrange connected staircase boundaries with unequal step lengths. Focus attention on the staircase’s first inward turn.
- **Intended solve:** A stepped region becomes row-confined only after one direct exclusion.
- **Teaching / fairness:** Add one preparatory exclusion before the chapter’s main technique.

### Level 047 — Row Stories — Bent Ribbon

- **Board / queens:** 5×5; 5 total queens, no prefilled queens.
- **Difficulty target:** Easy · practice.
- **Layout idea:** Author a fresh connected-region partition: give one region a short connected L-shaped ribbon and its neighbor a complementary bend. Focus attention on the elbow of the ribbon.
- **Intended solve:** An L-shaped region loses its vertical arm, leaving a horizontal reservation.
- **Teaching / fairness:** Keep connected bends readable; the hint explains candidate sets rather than color area.

### Level 048 — Row Stories — Central Window

- **Board / queens:** 5×5; 5 total queens, no prefilled queens.
- **Difficulty target:** Easy · practice.
- **Layout idea:** Author a fresh connected-region partition: put a compact region near the center with connected neighbors on different sides. Focus attention on the central boundary.
- **Intended solve:** A central row lock opens an edge-region single.
- **Teaching / fairness:** Move the reasoning to the interior while retaining a recognizable opening.

### Level 049 — Row Stories — Uneven Shores

- **Board / queens:** 5×5; 5 total queens, no prefilled queens.
- **Difficulty target:** Easy · practice.
- **Layout idea:** Author a fresh connected-region partition: use two opposing edge regions with deliberately different depths. Focus attention on the deeper edge region.
- **Intended solve:** Two separate colors each reserve a different row; apply them in either order.
- **Teaching / fairness:** Compare clues on opposite sides; either valid deduction order is acceptable.

### Level 050 — Row Stories — Open Courtyard

- **Board / queens:** 5×5; 5 total queens, no prefilled queens.
- **Difficulty target:** Easy · practice.
- **Layout idea:** Author a fresh connected-region partition: place a broad connected region around two clearly separated compact neighbors. Focus attention on the space between the compact regions.
- **Intended solve:** Use one row reservation and a simple local-touch exclusion for the checkpoint.
- **Teaching / fairness:** Checkpoint: confirm the skill without introducing a new rule.

### Level 051 — Row Stories — Distant Partners

- **Board / queens:** 5×5; 5 total queens, no prefilled queens.
- **Difficulty target:** Easy · integration.
- **Layout idea:** Author a fresh connected-region partition: separate the two important shapes across the board while their candidate lines overlap. Focus attention on the shared candidate lines.
- **Intended solve:** Place the row-confined color away from the square it ultimately forces.
- **Teaching / fairness:** Increase scanning distance while keeping the logical relationship explicit.

### Level 052 — Row Stories — Turned Key

- **Board / queens:** 5×5; 5 total queens, no prefilled queens.
- **Difficulty target:** Easy · integration.
- **Layout idea:** Author a fresh connected-region partition: orient the key clue horizontally while the surrounding useful deduction is vertical. Focus attention on the perpendicular line.
- **Intended solve:** Use a column single first, then reveal the important row lock.
- **Teaching / fairness:** Change axis and clue orientation; use an independently authored partition.

### Level 053 — Row Stories — Three Corners

- **Board / queens:** 5×5; 5 total queens, no prefilled queens.
- **Difficulty target:** Easy · integration.
- **Layout idea:** Author a fresh connected-region partition: use compact regions near three corners and a connected middle region. Focus attention on the corner with the fewest candidates.
- **Intended solve:** Reserve a row that breaks a tie in one corner and then another.
- **Teaching / fairness:** Offer several plausible-looking shapes, but keep the decisive candidate relationship explainable.

### Level 054 — Row Stories — Narrow Waist

- **Board / queens:** 5×5; 5 total queens, no prefilled queens.
- **Difficulty target:** Easy · integration.
- **Layout idea:** Author a fresh connected-region partition: create a connected region with a one-cell-wide neck joining two wider parts. Focus attention on the candidates on either side of the neck.
- **Intended solve:** Keep two candidates in the locked color so reservation is distinguished from placement.
- **Teaching / fairness:** Distinguish connected region shape from live candidate positions; never treat eliminated cells as walls.

### Level 055 — Row Stories — Soft Landing

- **Board / queens:** 5×5; 5 total queens, no prefilled queens.
- **Difficulty target:** Recovery · easier than nearby levels.
- **Layout idea:** Author a fresh connected-region partition: use uncomplicated rectangular pieces with one offset boundary and an obvious entry clue. Focus attention on the clean entry clue.
- **Intended solve:** Provide an obvious row lock and a short finish as a recovery puzzle.
- **Teaching / fairness:** Recovery level: one obvious opening and a shorter finish.

### Level 056 — Row Stories — Nested Elbows

- **Board / queens:** 5×5; 5 total queens, no prefilled queens.
- **Difficulty target:** Easy · integration.
- **Layout idea:** Author a fresh connected-region partition: use two interlocking connected L-shaped regions with a third region outside them. Focus attention on the inner elbow.
- **Intended solve:** Chain one row lock into a second row lock.
- **Teaching / fairness:** Combine the chapter technique with one previously learned deduction.

### Level 057 — Row Stories — Broken Balance

- **Board / queens:** 5×5; 5 total queens, no prefilled queens.
- **Difficulty target:** Easy · integration.
- **Layout idea:** Author a fresh connected-region partition: make two sides nearly balanced but add one deliberate region-boundary offset. Focus attention on the asymmetric offset.
- **Intended solve:** Use an off-center boundary to confine the key color to a row.
- **Teaching / fairness:** Use a visible asymmetry; avoid color similarity as the source of difficulty.

### Level 058 — Row Stories — Many Borders

- **Board / queens:** 5×5; 5 total queens, no prefilled queens.
- **Difficulty target:** Easy · integration.
- **Layout idea:** Author a fresh connected-region partition: let several regions meet near one useful candidate, keeping their outlines readable. Focus attention on the meeting of boundaries.
- **Intended solve:** Make a row lock eliminate options from three different neighboring colors.
- **Teaching / fairness:** Add an extra interaction, but preserve thick readable region boundaries.

### Level 059 — Row Stories — Long Return

- **Board / queens:** 5×5; 5 total queens, no prefilled queens.
- **Difficulty target:** Easy · integration.
- **Layout idea:** Author a fresh connected-region partition: extend the important region from an edge into the interior and back along a different row. Focus attention on the region’s interior endpoint.
- **Intended solve:** Combine one row reservation with two direct singles in different regions.
- **Teaching / fairness:** Rehearsal: combine two established techniques with clear intermediate progress.

### Level 060 — Row Stories — Chapter Crown

- **Board / queens:** 5×5; 5 total queens, no prefilled queens.
- **Difficulty target:** Easy · chapter finale.
- **Layout idea:** Author a fresh connected-region partition: combine an edge clue, an interior interaction, and a clear final region. Focus attention on the link between edge and interior.
- **Intended solve:** Finish with two row locks and a full singles cascade.
- **Teaching / fairness:** Chapter finale: demonstrate mastery, then finish through rewarding forced placements.

## Chapter 04 — Column Stories

A color confined to one column reserves that column. Use a vertical reservation to simplify a nearby region.

### Level 061 — Column Stories — Corner Seed

- **Board / queens:** 5×5; 5 total queens, no prefilled queens.
- **Difficulty target:** Easy · introduction.
- **Layout idea:** Author a fresh connected-region partition: place the key region in the upper-left corner, with a short connected arm along one edge. Focus attention on the upper-left neighborhood.
- **Intended solve:** Confine one color to a column and exclude every other color from that column.
- **Teaching / fairness:** Introduce this chapter’s technique with a clear candidate set; an optional hint names the key region or line.

### Level 062 — Column Stories — Bottom Anchor

- **Board / queens:** 5×5; 5 total queens, no prefilled queens.
- **Difficulty target:** Easy · introduction.
- **Layout idea:** Author a fresh connected-region partition: put the key shape against the bottom edge and leave an open-looking region above it. Focus attention on the bottom two rows.
- **Intended solve:** Use a bottom-edge vertical color to reveal a queen above it.
- **Teaching / fairness:** Repeat the technique in a different location; keep the consequence close to the clue.

### Level 063 — Column Stories — Left Gate

- **Board / queens:** 5×5; 5 total queens, no prefilled queens.
- **Difficulty target:** Easy · introduction.
- **Layout idea:** Author a fresh connected-region partition: use a narrow left-edge region beside a larger region extending inward. Focus attention on the leftmost columns.
- **Intended solve:** Reserve the leftmost column and force a queen in a neighboring row.
- **Teaching / fairness:** Use a clean vertical arrangement; include one direct deduction after the main step.

### Level 064 — Column Stories — Right Gate

- **Board / queens:** 5×5; 5 total queens, no prefilled queens.
- **Difficulty target:** Easy · introduction.
- **Layout idea:** Author a fresh connected-region partition: use a stepped right-edge region with one inward extension. Focus attention on the rightmost columns.
- **Intended solve:** Reserve the rightmost column and simplify an interior color.
- **Teaching / fairness:** Use an unequal counterpart rather than a simple reflected duplicate of an earlier board.

### Level 065 — Column Stories — Clear Skyline

- **Board / queens:** 5×5; 5 total queens, no prefilled queens.
- **Difficulty target:** Recovery · easier than nearby levels.
- **Layout idea:** Author a fresh connected-region partition: use broad, clean bands with one small bend; keep the opening clue visually prominent. Focus attention on the top half of the board.
- **Intended solve:** Use a prominent column lock followed by a short singles finish.
- **Teaching / fairness:** Recovery level: simplify the opening and shorten the deduction chain.

### Level 066 — Column Stories — Offset Steps

- **Board / queens:** 5×5; 5 total queens, no prefilled queens.
- **Difficulty target:** Easy · practice.
- **Layout idea:** Author a fresh connected-region partition: arrange connected staircase boundaries with unequal step lengths. Focus attention on the staircase’s first inward turn.
- **Intended solve:** A stepped color becomes column-confined after its short horizontal arm is excluded.
- **Teaching / fairness:** Add one preparatory exclusion before the chapter’s main technique.

### Level 067 — Column Stories — Bent Ribbon

- **Board / queens:** 5×5; 5 total queens, no prefilled queens.
- **Difficulty target:** Easy · practice.
- **Layout idea:** Author a fresh connected-region partition: give one region a short connected L-shaped ribbon and its neighbor a complementary bend. Focus attention on the elbow of the ribbon.
- **Intended solve:** An elbow loses its side arm and reserves the remaining vertical line.
- **Teaching / fairness:** Keep connected bends readable; the hint explains candidate sets rather than color area.

### Level 068 — Column Stories — Central Window

- **Board / queens:** 5×5; 5 total queens, no prefilled queens.
- **Difficulty target:** Easy · practice.
- **Layout idea:** Author a fresh connected-region partition: put a compact region near the center with connected neighbors on different sides. Focus attention on the central boundary.
- **Intended solve:** Use a central column reservation to simplify both upper and lower regions.
- **Teaching / fairness:** Move the reasoning to the interior while retaining a recognizable opening.

### Level 069 — Column Stories — Uneven Shores

- **Board / queens:** 5×5; 5 total queens, no prefilled queens.
- **Difficulty target:** Easy · practice.
- **Layout idea:** Author a fresh connected-region partition: use two opposing edge regions with deliberately different depths. Focus attention on the deeper edge region.
- **Intended solve:** Two colors reserve opposite columns; resolve the middle afterward.
- **Teaching / fairness:** Compare clues on opposite sides; either valid deduction order is acceptable.

### Level 070 — Column Stories — Open Courtyard

- **Board / queens:** 5×5; 5 total queens, no prefilled queens.
- **Difficulty target:** Easy · practice.
- **Layout idea:** Author a fresh connected-region partition: place a broad connected region around two clearly separated compact neighbors. Focus attention on the space between the compact regions.
- **Intended solve:** Use a column lock and one local-touch elimination for the checkpoint.
- **Teaching / fairness:** Checkpoint: confirm the skill without introducing a new rule.

### Level 071 — Column Stories — Distant Partners

- **Board / queens:** 5×5; 5 total queens, no prefilled queens.
- **Difficulty target:** Easy · integration.
- **Layout idea:** Author a fresh connected-region partition: separate the two important shapes across the board while their candidate lines overlap. Focus attention on the shared candidate lines.
- **Intended solve:** Make the forced square lie far from the column-reserving region.
- **Teaching / fairness:** Increase scanning distance while keeping the logical relationship explicit.

### Level 072 — Column Stories — Turned Key

- **Board / queens:** 5×5; 5 total queens, no prefilled queens.
- **Difficulty target:** Easy · integration.
- **Layout idea:** Author a fresh connected-region partition: orient the key clue horizontally while the surrounding useful deduction is vertical. Focus attention on the perpendicular line.
- **Intended solve:** Start with a row single, then discover the vertical reservation.
- **Teaching / fairness:** Change axis and clue orientation; use an independently authored partition.

### Level 073 — Column Stories — Three Corners

- **Board / queens:** 5×5; 5 total queens, no prefilled queens.
- **Difficulty target:** Easy · integration.
- **Layout idea:** Author a fresh connected-region partition: use compact regions near three corners and a connected middle region. Focus attention on the corner with the fewest candidates.
- **Intended solve:** Two corner colors are narrowed by the same reserved column.
- **Teaching / fairness:** Offer several plausible-looking shapes, but keep the decisive candidate relationship explainable.

### Level 074 — Column Stories — Narrow Waist

- **Board / queens:** 5×5; 5 total queens, no prefilled queens.
- **Difficulty target:** Easy · integration.
- **Layout idea:** Author a fresh connected-region partition: create a connected region with a one-cell-wide neck joining two wider parts. Focus attention on the candidates on either side of the neck.
- **Intended solve:** Leave two separated candidates in the reserved color; do not force its queen prematurely.
- **Teaching / fairness:** Distinguish connected region shape from live candidate positions; never treat eliminated cells as walls.

### Level 075 — Column Stories — Soft Landing

- **Board / queens:** 5×5; 5 total queens, no prefilled queens.
- **Difficulty target:** Recovery · easier than nearby levels.
- **Layout idea:** Author a fresh connected-region partition: use uncomplicated rectangular pieces with one offset boundary and an obvious entry clue. Focus attention on the clean entry clue.
- **Intended solve:** Return to a short, visibly readable column lock as a relief puzzle.
- **Teaching / fairness:** Recovery level: one obvious opening and a shorter finish.

### Level 076 — Column Stories — Nested Elbows

- **Board / queens:** 5×5; 5 total queens, no prefilled queens.
- **Difficulty target:** Easy · integration.
- **Layout idea:** Author a fresh connected-region partition: use two interlocking connected L-shaped regions with a third region outside them. Focus attention on the inner elbow.
- **Intended solve:** Chain a column reservation into a row single and another column reservation.
- **Teaching / fairness:** Combine the chapter technique with one previously learned deduction.

### Level 077 — Column Stories — Broken Balance

- **Board / queens:** 5×5; 5 total queens, no prefilled queens.
- **Difficulty target:** Easy · integration.
- **Layout idea:** Author a fresh connected-region partition: make two sides nearly balanced but add one deliberate region-boundary offset. Focus attention on the asymmetric offset.
- **Intended solve:** Use a small boundary offset to reveal a column confinement.
- **Teaching / fairness:** Use a visible asymmetry; avoid color similarity as the source of difficulty.

### Level 078 — Column Stories — Many Borders

- **Board / queens:** 5×5; 5 total queens, no prefilled queens.
- **Difficulty target:** Easy · integration.
- **Layout idea:** Author a fresh connected-region partition: let several regions meet near one useful candidate, keeping their outlines readable. Focus attention on the meeting of boundaries.
- **Intended solve:** Reserve a column that trims three distinct regions.
- **Teaching / fairness:** Add an extra interaction, but preserve thick readable region boundaries.

### Level 079 — Column Stories — Long Return

- **Board / queens:** 5×5; 5 total queens, no prefilled queens.
- **Difficulty target:** Easy · integration.
- **Layout idea:** Author a fresh connected-region partition: extend the important region from an edge into the interior and back along a different row. Focus attention on the region’s interior endpoint.
- **Intended solve:** Mix a column lock, a region single, and a row single.
- **Teaching / fairness:** Rehearsal: combine two established techniques with clear intermediate progress.

### Level 080 — Column Stories — Chapter Crown

- **Board / queens:** 5×5; 5 total queens, no prefilled queens.
- **Difficulty target:** Easy · chapter finale.
- **Layout idea:** Author a fresh connected-region partition: combine an edge clue, an interior interaction, and a clear final region. Focus attention on the link between edge and interior.
- **Intended solve:** Combine two column locks with a clean final cascade.
- **Teaching / fairness:** Chapter finale: demonstrate mastery, then finish through rewarding forced placements.

## Chapter 05 — Personal Space

A square touching every candidate of a required queen cannot contain another queen. Use only local adjacency; distant diagonal queens remain legal.

### Level 081 — Personal Space — Corner Seed

- **Board / queens:** 5×5; 5 total queens, no prefilled queens.
- **Difficulty target:** Easy · introduction.
- **Layout idea:** Author a fresh connected-region partition: place the key region in the upper-left corner, with a short connected arm along one edge. Focus attention on the upper-left neighborhood.
- **Intended solve:** A two-square region makes one adjacent square impossible regardless of its queen’s position.
- **Teaching / fairness:** Introduce this chapter’s technique with a clear candidate set; an optional hint names the key region or line.

### Level 082 — Personal Space — Bottom Anchor

- **Board / queens:** 5×5; 5 total queens, no prefilled queens.
- **Difficulty target:** Easy · introduction.
- **Layout idea:** Author a fresh connected-region partition: put the key shape against the bottom edge and leave an open-looking region above it. Focus attention on the bottom two rows.
- **Intended solve:** A horizontal two-candidate color excludes the square centered immediately above it.
- **Teaching / fairness:** Repeat the technique in a different location; keep the consequence close to the clue.

### Level 083 — Personal Space — Left Gate

- **Board / queens:** 5×5; 5 total queens, no prefilled queens.
- **Difficulty target:** Easy · introduction.
- **Layout idea:** Author a fresh connected-region partition: use a narrow left-edge region beside a larger region extending inward. Focus attention on the leftmost columns.
- **Intended solve:** A vertical two-candidate color excludes a square immediately to its right.
- **Teaching / fairness:** Use a clean vertical arrangement; include one direct deduction after the main step.

### Level 084 — Personal Space — Right Gate

- **Board / queens:** 6×6; 6 total queens, no prefilled queens.
- **Difficulty target:** Easy · introduction.
- **Layout idea:** Author a fresh connected-region partition: use a stepped right-edge region with one inward extension. Focus attention on the rightmost columns.
- **Intended solve:** A vertical pair excludes a square immediately to its left.
- **Teaching / fairness:** Use an unequal counterpart rather than a simple reflected duplicate of an earlier board.

### Level 085 — Personal Space — Clear Skyline

- **Board / queens:** 5×5; 5 total queens, no prefilled queens.
- **Difficulty target:** Recovery · easier than nearby levels.
- **Layout idea:** Author a fresh connected-region partition: use broad, clean bands with one small bend; keep the opening clue visually prominent. Focus attention on the top half of the board.
- **Intended solve:** Use one clearly shown all-candidate touch exclusion, then finish through singles.
- **Teaching / fairness:** Recovery level: simplify the opening and shorten the deduction chain.

### Level 086 — Personal Space — Offset Steps

- **Board / queens:** 6×6; 6 total queens, no prefilled queens.
- **Difficulty target:** Easy · practice.
- **Layout idea:** Author a fresh connected-region partition: arrange connected staircase boundaries with unequal step lengths. Focus attention on the staircase’s first inward turn.
- **Intended solve:** A stepped region is reduced to a neighboring pair before its shared-touch square is eliminated.
- **Teaching / fairness:** Add one preparatory exclusion before the chapter’s main technique.

### Level 087 — Personal Space — Bent Ribbon

- **Board / queens:** 6×6; 6 total queens, no prefilled queens.
- **Difficulty target:** Easy · practice.
- **Layout idea:** Author a fresh connected-region partition: give one region a short connected L-shaped ribbon and its neighbor a complementary bend. Focus attention on the elbow of the ribbon.
- **Intended solve:** Two candidate squares around an elbow both conflict with one outside square.
- **Teaching / fairness:** Keep connected bends readable; the hint explains candidate sets rather than color area.

### Level 088 — Personal Space — Central Window

- **Board / queens:** 6×6; 6 total queens, no prefilled queens.
- **Difficulty target:** Easy · practice.
- **Layout idea:** Author a fresh connected-region partition: put a compact region near the center with connected neighbors on different sides. Focus attention on the central boundary.
- **Intended solve:** A three-cell straight candidate run rules out the neighboring square at its middle.
- **Teaching / fairness:** Move the reasoning to the interior while retaining a recognizable opening.

### Level 089 — Personal Space — Uneven Shores

- **Board / queens:** 6×6; 6 total queens, no prefilled queens.
- **Difficulty target:** Easy · practice.
- **Layout idea:** Author a fresh connected-region partition: use two opposing edge regions with deliberately different depths. Focus attention on the deeper edge region.
- **Intended solve:** Use a required queen near an edge to exclude a candidate one row inward.
- **Teaching / fairness:** Compare clues on opposite sides; either valid deduction order is acceptable.

### Level 090 — Personal Space — Open Courtyard

- **Board / queens:** 5×5; 5 total queens, no prefilled queens.
- **Difficulty target:** Easy · practice.
- **Layout idea:** Author a fresh connected-region partition: place a broad connected region around two clearly separated compact neighbors. Focus attention on the space between the compact regions.
- **Intended solve:** Combine a row reservation with one explained neighborhood exclusion.
- **Teaching / fairness:** Checkpoint: confirm the skill without introducing a new rule.

### Level 091 — Personal Space — Distant Partners

- **Board / queens:** 6×6; 6 total queens, no prefilled queens.
- **Difficulty target:** Easy · integration.
- **Layout idea:** Author a fresh connected-region partition: separate the two important shapes across the board while their candidate lines overlap. Focus attention on the shared candidate lines.
- **Intended solve:** Two widely separated candidates exclude a square through a mixture of row and column conflict.
- **Teaching / fairness:** Increase scanning distance while keeping the logical relationship explicit.

### Level 092 — Personal Space — Turned Key

- **Board / queens:** 6×6; 6 total queens, no prefilled queens.
- **Difficulty target:** Easy · integration.
- **Layout idea:** Author a fresh connected-region partition: orient the key clue horizontally while the surrounding useful deduction is vertical. Focus attention on the perpendicular line.
- **Intended solve:** Use the vertical counterpart of a shared-touch deduction.
- **Teaching / fairness:** Change axis and clue orientation; use an independently authored partition.

### Level 093 — Personal Space — Three Corners

- **Board / queens:** 6×6; 6 total queens, no prefilled queens.
- **Difficulty target:** Easy · integration.
- **Layout idea:** Author a fresh connected-region partition: use compact regions near three corners and a connected middle region. Focus attention on the corner with the fewest candidates.
- **Intended solve:** Two compact colors independently eliminate different candidates of a third.
- **Teaching / fairness:** Offer several plausible-looking shapes, but keep the decisive candidate relationship explainable.

### Level 094 — Personal Space — Narrow Waist

- **Board / queens:** 6×6; 6 total queens, no prefilled queens.
- **Difficulty target:** Easy · integration.
- **Layout idea:** Author a fresh connected-region partition: create a connected region with a one-cell-wide neck joining two wider parts. Focus attention on the candidates on either side of the neck.
- **Intended solve:** Every candidate conflicts with the target, but for different reasons: row, color, or touching.
- **Teaching / fairness:** Distinguish connected region shape from live candidate positions; never treat eliminated cells as walls.

### Level 095 — Personal Space — Soft Landing

- **Board / queens:** 5×5; 5 total queens, no prefilled queens.
- **Difficulty target:** Recovery · easier than nearby levels.
- **Layout idea:** Author a fresh connected-region partition: use uncomplicated rectangular pieces with one offset boundary and an obvious entry clue. Focus attention on the clean entry clue.
- **Intended solve:** Offer a short two-candidate touching example as a recovery puzzle.
- **Teaching / fairness:** Recovery level: one obvious opening and a shorter finish.

### Level 096 — Personal Space — Nested Elbows

- **Board / queens:** 6×6; 6 total queens, no prefilled queens.
- **Difficulty target:** Easy · integration.
- **Layout idea:** Author a fresh connected-region partition: use two interlocking connected L-shaped regions with a third region outside them. Focus attention on the inner elbow.
- **Intended solve:** An all-candidate exclusion reveals a single that enables a second shared-touch exclusion.
- **Teaching / fairness:** Combine the chapter technique with one previously learned deduction.

### Level 097 — Personal Space — Broken Balance

- **Board / queens:** 6×6; 6 total queens, no prefilled queens.
- **Difficulty target:** Easy · integration.
- **Layout idea:** Author a fresh connected-region partition: make two sides nearly balanced but add one deliberate region-boundary offset. Focus attention on the asymmetric offset.
- **Intended solve:** Use an asymmetric candidate pair to distinguish touching from a distant diagonal.
- **Teaching / fairness:** Use a visible asymmetry; avoid color similarity as the source of difficulty.

### Level 098 — Personal Space — Many Borders

- **Board / queens:** 6×6; 6 total queens, no prefilled queens.
- **Difficulty target:** Easy · integration.
- **Layout idea:** Author a fresh connected-region partition: let several regions meet near one useful candidate, keeping their outlines readable. Focus attention on the meeting of boundaries.
- **Intended solve:** Several boundaries meet, but only one outside square conflicts with every candidate.
- **Teaching / fairness:** Add an extra interaction, but preserve thick readable region boundaries.

### Level 099 — Personal Space — Long Return

- **Board / queens:** 6×6; 6 total queens, no prefilled queens.
- **Difficulty target:** Easy · integration.
- **Layout idea:** Author a fresh connected-region partition: extend the important region from an edge into the interior and back along a different row. Focus attention on the region’s interior endpoint.
- **Intended solve:** Require two consecutive all-candidate exclusions before the first queen appears.
- **Teaching / fairness:** Rehearsal: combine two established techniques with clear intermediate progress.

### Level 100 — Personal Space — Chapter Crown

- **Board / queens:** 6×6; 6 total queens, no prefilled queens.
- **Difficulty target:** Easy · chapter finale.
- **Layout idea:** Author a fresh connected-region partition: combine an edge clue, an interior interaction, and a clear final region. Focus attention on the link between edge and interior.
- **Intended solve:** Finish with row and column reservations plus two local-touch deductions.
- **Teaching / fairness:** Chapter finale: demonstrate mastery, then finish through rewarding forced placements.

## Chapter 06 — Color Reservations

If all candidates of a row or column lie in one region, that region is reserved for that line. Reverse the earlier color-to-line reasoning.

### Level 101 — Color Reservations — Corner Seed

- **Board / queens:** 5×5; 5 total queens, no prefilled queens.
- **Difficulty target:** Easy / medium · introduction.
- **Layout idea:** Author a fresh connected-region partition: place the key region in the upper-left corner, with a short connected arm along one edge. Focus attention on the upper-left neighborhood.
- **Intended solve:** Every available square in one row belongs to one color; eliminate that color in other rows.
- **Teaching / fairness:** Introduce this chapter’s technique with a clear candidate set; an optional hint names the key region or line.

### Level 102 — Color Reservations — Bottom Anchor

- **Board / queens:** 5×5; 5 total queens, no prefilled queens.
- **Difficulty target:** Easy / medium · introduction.
- **Layout idea:** Author a fresh connected-region partition: put the key shape against the bottom edge and leave an open-looking region above it. Focus attention on the bottom two rows.
- **Intended solve:** A bottom-row color reservation forces a queen in an upper section of the board.
- **Teaching / fairness:** Repeat the technique in a different location; keep the consequence close to the clue.

### Level 103 — Color Reservations — Left Gate

- **Board / queens:** 5×5; 5 total queens, no prefilled queens.
- **Difficulty target:** Easy / medium · introduction.
- **Layout idea:** Author a fresh connected-region partition: use a narrow left-edge region beside a larger region extending inward. Focus attention on the leftmost columns.
- **Intended solve:** Every available square in a column belongs to one color; eliminate that color elsewhere.
- **Teaching / fairness:** Use a clean vertical arrangement; include one direct deduction after the main step.

### Level 104 — Color Reservations — Right Gate

- **Board / queens:** 6×6; 6 total queens, no prefilled queens.
- **Difficulty target:** Easy / medium · introduction.
- **Layout idea:** Author a fresh connected-region partition: use a stepped right-edge region with one inward extension. Focus attention on the rightmost columns.
- **Intended solve:** Use a right-column color reservation to simplify the left half.
- **Teaching / fairness:** Use an unequal counterpart rather than a simple reflected duplicate of an earlier board.

### Level 105 — Color Reservations — Clear Skyline

- **Board / queens:** 5×5; 5 total queens, no prefilled queens.
- **Difficulty target:** Recovery · easier than nearby levels.
- **Layout idea:** Author a fresh connected-region partition: use broad, clean bands with one small bend; keep the opening clue visually prominent. Focus attention on the top half of the board.
- **Intended solve:** Show one prominent line-to-color lock and a short finish.
- **Teaching / fairness:** Recovery level: simplify the opening and shorten the deduction chain.

### Level 106 — Color Reservations — Offset Steps

- **Board / queens:** 6×6; 6 total queens, no prefilled queens.
- **Difficulty target:** Easy / medium · practice.
- **Layout idea:** Author a fresh connected-region partition: arrange connected staircase boundaries with unequal step lengths. Focus attention on the staircase’s first inward turn.
- **Intended solve:** Direct exclusions reduce a stepped row to candidates from only one color.
- **Teaching / fairness:** Add one preparatory exclusion before the chapter’s main technique.

### Level 107 — Color Reservations — Bent Ribbon

- **Board / queens:** 6×6; 6 total queens, no prefilled queens.
- **Difficulty target:** Easy / medium · practice.
- **Layout idea:** Author a fresh connected-region partition: give one region a short connected L-shaped ribbon and its neighbor a complementary bend. Focus attention on the elbow of the ribbon.
- **Intended solve:** An elbow contains all the candidates of a column, reserving its color for that column.
- **Teaching / fairness:** Keep connected bends readable; the hint explains candidate sets rather than color area.

### Level 108 — Color Reservations — Central Window

- **Board / queens:** 6×6; 6 total queens, no prefilled queens.
- **Difficulty target:** Easy / medium · practice.
- **Layout idea:** Author a fresh connected-region partition: put a compact region near the center with connected neighbors on different sides. Focus attention on the central boundary.
- **Intended solve:** A central line reservation removes outer candidates of a large color.
- **Teaching / fairness:** Move the reasoning to the interior while retaining a recognizable opening.

### Level 109 — Color Reservations — Uneven Shores

- **Board / queens:** 6×6; 6 total queens, no prefilled queens.
- **Difficulty target:** Easy / medium · practice.
- **Layout idea:** Author a fresh connected-region partition: use two opposing edge regions with deliberately different depths. Focus attention on the deeper edge region.
- **Intended solve:** Opposing line-to-color locks simplify the interior independently.
- **Teaching / fairness:** Compare clues on opposite sides; either valid deduction order is acceptable.

### Level 110 — Color Reservations — Open Courtyard

- **Board / queens:** 5×5; 5 total queens, no prefilled queens.
- **Difficulty target:** Easy / medium · practice.
- **Layout idea:** Author a fresh connected-region partition: place a broad connected region around two clearly separated compact neighbors. Focus attention on the space between the compact regions.
- **Intended solve:** Compare a color-to-line lock with a line-to-color lock in the same board.
- **Teaching / fairness:** Checkpoint: confirm the skill without introducing a new rule.

### Level 111 — Color Reservations — Distant Partners

- **Board / queens:** 6×6; 6 total queens, no prefilled queens.
- **Difficulty target:** Easy / medium · integration.
- **Layout idea:** Author a fresh connected-region partition: separate the two important shapes across the board while their candidate lines overlap. Focus attention on the shared candidate lines.
- **Intended solve:** A line confined to a distant part of a color removes options near the opposite edge.
- **Teaching / fairness:** Increase scanning distance while keeping the logical relationship explicit.

### Level 112 — Color Reservations — Turned Key

- **Board / queens:** 6×6; 6 total queens, no prefilled queens.
- **Difficulty target:** Easy / medium · integration.
- **Layout idea:** Author a fresh connected-region partition: orient the key clue horizontally while the surrounding useful deduction is vertical. Focus attention on the perpendicular line.
- **Intended solve:** Use a horizontal line-to-color lock after a vertical color-to-line lock.
- **Teaching / fairness:** Change axis and clue orientation; use an independently authored partition.

### Level 113 — Color Reservations — Three Corners

- **Board / queens:** 6×6; 6 total queens, no prefilled queens.
- **Difficulty target:** Easy / medium · integration.
- **Layout idea:** Author a fresh connected-region partition: use compact regions near three corners and a connected middle region. Focus attention on the corner with the fewest candidates.
- **Intended solve:** Two different lines each reserve a different color.
- **Teaching / fairness:** Offer several plausible-looking shapes, but keep the decisive candidate relationship explainable.

### Level 114 — Color Reservations — Narrow Waist

- **Board / queens:** 6×6; 6 total queens, no prefilled queens.
- **Difficulty target:** Easy / medium · integration.
- **Layout idea:** Author a fresh connected-region partition: create a connected region with a one-cell-wide neck joining two wider parts. Focus attention on the candidates on either side of the neck.
- **Intended solve:** Keep the reserved color connected through eliminated cells so shape and candidate set differ.
- **Teaching / fairness:** Distinguish connected region shape from live candidate positions; never treat eliminated cells as walls.

### Level 115 — Color Reservations — Soft Landing

- **Board / queens:** 5×5; 5 total queens, no prefilled queens.
- **Difficulty target:** Recovery · easier than nearby levels.
- **Layout idea:** Author a fresh connected-region partition: use uncomplicated rectangular pieces with one offset boundary and an obvious entry clue. Focus attention on the clean entry clue.
- **Intended solve:** Return to one obvious line-to-color reservation as a relief puzzle.
- **Teaching / fairness:** Recovery level: one obvious opening and a shorter finish.

### Level 116 — Color Reservations — Nested Elbows

- **Board / queens:** 6×6; 6 total queens, no prefilled queens.
- **Difficulty target:** Easy / medium · integration.
- **Layout idea:** Author a fresh connected-region partition: use two interlocking connected L-shaped regions with a third region outside them. Focus attention on the inner elbow.
- **Intended solve:** Chain line-to-color, then color-to-line, then a region single.
- **Teaching / fairness:** Combine the chapter technique with one previously learned deduction.

### Level 117 — Color Reservations — Broken Balance

- **Board / queens:** 6×6; 6 total queens, no prefilled queens.
- **Difficulty target:** Easy / medium · integration.
- **Layout idea:** Author a fresh connected-region partition: make two sides nearly balanced but add one deliberate region-boundary offset. Focus attention on the asymmetric offset.
- **Intended solve:** An off-center notch makes one line belong entirely to a single color.
- **Teaching / fairness:** Use a visible asymmetry; avoid color similarity as the source of difficulty.

### Level 118 — Color Reservations — Many Borders

- **Board / queens:** 6×6; 6 total queens, no prefilled queens.
- **Difficulty target:** Easy / medium · integration.
- **Layout idea:** Author a fresh connected-region partition: let several regions meet near one useful candidate, keeping their outlines readable. Focus attention on the meeting of boundaries.
- **Intended solve:** Use two line reservations to reduce a color near a multi-region intersection.
- **Teaching / fairness:** Add an extra interaction, but preserve thick readable region boundaries.

### Level 119 — Color Reservations — Long Return

- **Board / queens:** 6×6; 6 total queens, no prefilled queens.
- **Difficulty target:** Easy / medium · integration.
- **Layout idea:** Author a fresh connected-region partition: extend the important region from an edge into the interior and back along a different row. Focus attention on the region’s interior endpoint.
- **Intended solve:** Combine a line-to-color lock with a shared-touch elimination.
- **Teaching / fairness:** Rehearsal: combine two established techniques with clear intermediate progress.

### Level 120 — Color Reservations — Chapter Crown

- **Board / queens:** 6×6; 6 total queens, no prefilled queens.
- **Difficulty target:** Easy / medium · chapter finale.
- **Layout idea:** Author a fresh connected-region partition: combine an edge clue, an interior interaction, and a clear final region. Focus attention on the link between edge and interior.
- **Intended solve:** Finish with both directions of reservation and a final singles sequence.
- **Teaching / fairness:** Chapter finale: demonstrate mastery, then finish through rewarding forced placements.

## Chapter 07 — Openings in Color

Track the remaining candidates in an irregular region after several different exclusions. Combine occupied lines with local touching and region membership.

### Level 121 — Openings in Color — Corner Seed

- **Board / queens:** 6×6; 6 total queens, no prefilled queens.
- **Difficulty target:** Medium · introduction.
- **Layout idea:** Author a fresh connected-region partition: place the key region in the upper-left corner, with a short connected arm along one edge. Focus attention on the upper-left neighborhood.
- **Intended solve:** A large region has only one square left after occupied rows and columns are removed.
- **Teaching / fairness:** Introduce this chapter’s technique with a clear candidate set; an optional hint names the key region or line.

### Level 122 — Openings in Color — Bottom Anchor

- **Board / queens:** 6×6; 6 total queens, no prefilled queens.
- **Difficulty target:** Medium · introduction.
- **Layout idea:** Author a fresh connected-region partition: put the key shape against the bottom edge and leave an open-looking region above it. Focus attention on the bottom two rows.
- **Intended solve:** A lower region loses candidates to two queens above it; its survivor is on the edge.
- **Teaching / fairness:** Repeat the technique in a different location; keep the consequence close to the clue.

### Level 123 — Openings in Color — Left Gate

- **Board / queens:** 6×6; 6 total queens, no prefilled queens.
- **Difficulty target:** Medium · introduction.
- **Layout idea:** Author a fresh connected-region partition: use a narrow left-edge region beside a larger region extending inward. Focus attention on the leftmost columns.
- **Intended solve:** A left region loses its candidates through a column lock and an adjacent queen.
- **Teaching / fairness:** Use a clean vertical arrangement; include one direct deduction after the main step.

### Level 124 — Openings in Color — Right Gate

- **Board / queens:** 6×6; 6 total queens, no prefilled queens.
- **Difficulty target:** Medium · introduction.
- **Layout idea:** Author a fresh connected-region partition: use a stepped right-edge region with one inward extension. Focus attention on the rightmost columns.
- **Intended solve:** A right region combines a taken row, taken column, and local touch to leave one square.
- **Teaching / fairness:** Use an unequal counterpart rather than a simple reflected duplicate of an earlier board.

### Level 125 — Openings in Color — Clear Skyline

- **Board / queens:** 6×6; 6 total queens, no prefilled queens.
- **Difficulty target:** Recovery · easier than nearby levels.
- **Layout idea:** Author a fresh connected-region partition: use broad, clean bands with one small bend; keep the opening clue visually prominent. Focus attention on the top half of the board.
- **Intended solve:** Give an obvious region single after just two exclusions for a relief opening.
- **Teaching / fairness:** Recovery level: simplify the opening and shorten the deduction chain.

### Level 126 — Openings in Color — Offset Steps

- **Board / queens:** 6×6; 6 total queens, no prefilled queens.
- **Difficulty target:** Medium · practice.
- **Layout idea:** Author a fresh connected-region partition: arrange connected staircase boundaries with unequal step lengths. Focus attention on the staircase’s first inward turn.
- **Intended solve:** A stepped region has two possible pockets; rule out one using a line reservation.
- **Teaching / fairness:** Add one preparatory exclusion before the chapter’s main technique.

### Level 127 — Openings in Color — Bent Ribbon

- **Board / queens:** 6×6; 6 total queens, no prefilled queens.
- **Difficulty target:** Medium · practice.
- **Layout idea:** Author a fresh connected-region partition: give one region a short connected L-shaped ribbon and its neighbor a complementary bend. Focus attention on the elbow of the ribbon.
- **Intended solve:** An elbow’s outer arm is excluded while its inner corner remains legal.
- **Teaching / fairness:** Keep connected bends readable; the hint explains candidate sets rather than color area.

### Level 128 — Openings in Color — Central Window

- **Board / queens:** 6×6; 6 total queens, no prefilled queens.
- **Difficulty target:** Medium · practice.
- **Layout idea:** Author a fresh connected-region partition: put a compact region near the center with connected neighbors on different sides. Focus attention on the central boundary.
- **Intended solve:** A central region’s only candidate lies away from its visually largest area.
- **Teaching / fairness:** Move the reasoning to the interior while retaining a recognizable opening.

### Level 129 — Openings in Color — Uneven Shores

- **Board / queens:** 6×6; 6 total queens, no prefilled queens.
- **Difficulty target:** Medium · practice.
- **Layout idea:** Author a fresh connected-region partition: use two opposing edge regions with deliberately different depths. Focus attention on the deeper edge region.
- **Intended solve:** Two edge regions each leave one survivor and simplify a third region.
- **Teaching / fairness:** Compare clues on opposite sides; either valid deduction order is acceptable.

### Level 130 — Openings in Color — Open Courtyard

- **Board / queens:** 6×6; 6 total queens, no prefilled queens.
- **Difficulty target:** Medium · practice.
- **Layout idea:** Author a fresh connected-region partition: place a broad connected region around two clearly separated compact neighbors. Focus attention on the space between the compact regions.
- **Intended solve:** Use mixed direct exclusions to complete three colors in a short checkpoint.
- **Teaching / fairness:** Checkpoint: confirm the skill without introducing a new rule.

### Level 131 — Openings in Color — Distant Partners

- **Board / queens:** 6×6; 6 total queens, no prefilled queens.
- **Difficulty target:** Medium · integration.
- **Layout idea:** Author a fresh connected-region partition: separate the two important shapes across the board while their candidate lines overlap. Focus attention on the shared candidate lines.
- **Intended solve:** A connected long region has separated candidate pockets; compare the pockets carefully.
- **Teaching / fairness:** Increase scanning distance while keeping the logical relationship explicit.

### Level 132 — Openings in Color — Turned Key

- **Board / queens:** 6×6; 6 total queens, no prefilled queens.
- **Difficulty target:** Medium · integration.
- **Layout idea:** Author a fresh connected-region partition: orient the key clue horizontally while the surrounding useful deduction is vertical. Focus attention on the perpendicular line.
- **Intended solve:** Switch a region single into a row single and then a column single.
- **Teaching / fairness:** Change axis and clue orientation; use an independently authored partition.

### Level 133 — Openings in Color — Three Corners

- **Board / queens:** 6×6; 6 total queens, no prefilled queens.
- **Difficulty target:** Medium · integration.
- **Layout idea:** Author a fresh connected-region partition: use compact regions near three corners and a connected middle region. Focus attention on the corner with the fewest candidates.
- **Intended solve:** Resolve three compact regions before finishing a broad middle color.
- **Teaching / fairness:** Offer several plausible-looking shapes, but keep the decisive candidate relationship explainable.

### Level 134 — Openings in Color — Narrow Waist

- **Board / queens:** 6×6; 6 total queens, no prefilled queens.
- **Difficulty target:** Medium · integration.
- **Layout idea:** Author a fresh connected-region partition: create a connected region with a one-cell-wide neck joining two wider parts. Focus attention on the candidates on either side of the neck.
- **Intended solve:** Eliminate both lobes of a connected region except one square in its neck.
- **Teaching / fairness:** Distinguish connected region shape from live candidate positions; never treat eliminated cells as walls.

### Level 135 — Openings in Color — Soft Landing

- **Board / queens:** 6×6; 6 total queens, no prefilled queens.
- **Difficulty target:** Recovery · easier than nearby levels.
- **Layout idea:** Author a fresh connected-region partition: use uncomplicated rectangular pieces with one offset boundary and an obvious entry clue. Focus attention on the clean entry clue.
- **Intended solve:** Return to compact rectangular colors and direct exclusions.
- **Teaching / fairness:** Recovery level: one obvious opening and a shorter finish.

### Level 136 — Openings in Color — Nested Elbows

- **Board / queens:** 6×6; 6 total queens, no prefilled queens.
- **Difficulty target:** Medium · integration.
- **Layout idea:** Author a fresh connected-region partition: use two interlocking connected L-shaped regions with a third region outside them. Focus attention on the inner elbow.
- **Intended solve:** A region single triggers two more region singles across the board.
- **Teaching / fairness:** Combine the chapter technique with one previously learned deduction.

### Level 137 — Openings in Color — Broken Balance

- **Board / queens:** 6×6; 6 total queens, no prefilled queens.
- **Difficulty target:** Medium · integration.
- **Layout idea:** Author a fresh connected-region partition: make two sides nearly balanced but add one deliberate region-boundary offset. Focus attention on the asymmetric offset.
- **Intended solve:** The unique surviving square lies in the smaller of two asymmetric arms.
- **Teaching / fairness:** Use a visible asymmetry; avoid color similarity as the source of difficulty.

### Level 138 — Openings in Color — Many Borders

- **Board / queens:** 6×6; 6 total queens, no prefilled queens.
- **Difficulty target:** Medium · integration.
- **Layout idea:** Author a fresh connected-region partition: let several regions meet near one useful candidate, keeping their outlines readable. Focus attention on the meeting of boundaries.
- **Intended solve:** A multi-region junction offers one valid queen after neighboring colors are filled.
- **Teaching / fairness:** Add an extra interaction, but preserve thick readable region boundaries.

### Level 139 — Openings in Color — Long Return

- **Board / queens:** 6×6; 6 total queens, no prefilled queens.
- **Difficulty target:** Medium · integration.
- **Layout idea:** Author a fresh connected-region partition: extend the important region from an edge into the interior and back along a different row. Focus attention on the region’s interior endpoint.
- **Intended solve:** Fill a long returning region using exclusions made at both of its endpoints.
- **Teaching / fairness:** Rehearsal: combine two established techniques with clear intermediate progress.

### Level 140 — Openings in Color — Chapter Crown

- **Board / queens:** 6×6; 6 total queens, no prefilled queens.
- **Difficulty target:** Medium · chapter finale.
- **Layout idea:** Author a fresh connected-region partition: combine an edge clue, an interior interaction, and a clear final region. Focus attention on the link between edge and interior.
- **Intended solve:** Finish with a region single, a line single, and a shared-touch deduction.
- **Teaching / fairness:** Chapter finale: demonstrate mastery, then finish through rewarding forced placements.

## Chapter 08 — Small Chain Reactions

One justified elimination creates another forced move. Make the intermediate deduction visible rather than skipping to the answer.

### Level 141 — Small Chain Reactions — Corner Seed

- **Board / queens:** 6×6; 6 total queens, no prefilled queens.
- **Difficulty target:** Medium · introduction.
- **Layout idea:** Author a fresh connected-region partition: place the key region in the upper-left corner, with a short connected arm along one edge. Focus attention on the upper-left neighborhood.
- **Intended solve:** A region-to-row lock immediately creates a column single.
- **Teaching / fairness:** Introduce this chapter’s technique with a clear candidate set; an optional hint names the key region or line.

### Level 142 — Small Chain Reactions — Bottom Anchor

- **Board / queens:** 6×6; 6 total queens, no prefilled queens.
- **Difficulty target:** Medium · introduction.
- **Layout idea:** Author a fresh connected-region partition: put the key shape against the bottom edge and leave an open-looking region above it. Focus attention on the bottom two rows.
- **Intended solve:** A column single creates a color reservation in the next row.
- **Teaching / fairness:** Repeat the technique in a different location; keep the consequence close to the clue.

### Level 143 — Small Chain Reactions — Left Gate

- **Board / queens:** 6×6; 6 total queens, no prefilled queens.
- **Difficulty target:** Medium · introduction.
- **Layout idea:** Author a fresh connected-region partition: use a narrow left-edge region beside a larger region extending inward. Focus attention on the leftmost columns.
- **Intended solve:** A column-to-color lock creates a region single near the left edge.
- **Teaching / fairness:** Use a clean vertical arrangement; include one direct deduction after the main step.

### Level 144 — Small Chain Reactions — Right Gate

- **Board / queens:** 6×6; 6 total queens, no prefilled queens.
- **Difficulty target:** Medium · introduction.
- **Layout idea:** Author a fresh connected-region partition: use a stepped right-edge region with one inward extension. Focus attention on the rightmost columns.
- **Intended solve:** A right-edge region single creates a row lock farther inward.
- **Teaching / fairness:** Use an unequal counterpart rather than a simple reflected duplicate of an earlier board.

### Level 145 — Small Chain Reactions — Clear Skyline

- **Board / queens:** 6×6; 6 total queens, no prefilled queens.
- **Difficulty target:** Recovery · easier than nearby levels.
- **Layout idea:** Author a fresh connected-region partition: use broad, clean bands with one small bend; keep the opening clue visually prominent. Focus attention on the top half of the board.
- **Intended solve:** Use two short direct steps, followed by an easy finish.
- **Teaching / fairness:** Recovery level: simplify the opening and shorten the deduction chain.

### Level 146 — Small Chain Reactions — Offset Steps

- **Board / queens:** 6×6; 6 total queens, no prefilled queens.
- **Difficulty target:** Medium · practice.
- **Layout idea:** Author a fresh connected-region partition: arrange connected staircase boundaries with unequal step lengths. Focus attention on the staircase’s first inward turn.
- **Intended solve:** A stepped-boundary exclusion creates a row lock, which creates a queen.
- **Teaching / fairness:** Add one preparatory exclusion before the chapter’s main technique.

### Level 147 — Small Chain Reactions — Bent Ribbon

- **Board / queens:** 6×6; 6 total queens, no prefilled queens.
- **Difficulty target:** Medium · practice.
- **Layout idea:** Author a fresh connected-region partition: give one region a short connected L-shaped ribbon and its neighbor a complementary bend. Focus attention on the elbow of the ribbon.
- **Intended solve:** A shared-touch exclusion creates a line-to-region lock.
- **Teaching / fairness:** Keep connected bends readable; the hint explains candidate sets rather than color area.

### Level 148 — Small Chain Reactions — Central Window

- **Board / queens:** 6×6; 6 total queens, no prefilled queens.
- **Difficulty target:** Medium · practice.
- **Layout idea:** Author a fresh connected-region partition: put a compact region near the center with connected neighbors on different sides. Focus attention on the central boundary.
- **Intended solve:** A central region single creates a column reservation on the edge.
- **Teaching / fairness:** Move the reasoning to the interior while retaining a recognizable opening.

### Level 149 — Small Chain Reactions — Uneven Shores

- **Board / queens:** 6×6; 6 total queens, no prefilled queens.
- **Difficulty target:** Medium · practice.
- **Layout idea:** Author a fresh connected-region partition: use two opposing edge regions with deliberately different depths. Focus attention on the deeper edge region.
- **Intended solve:** Two independent openings merge into one common forced queen.
- **Teaching / fairness:** Compare clues on opposite sides; either valid deduction order is acceptable.

### Level 150 — Small Chain Reactions — Open Courtyard

- **Board / queens:** 6×6; 6 total queens, no prefilled queens.
- **Difficulty target:** Medium · practice.
- **Layout idea:** Author a fresh connected-region partition: place a broad connected region around two clearly separated compact neighbors. Focus attention on the space between the compact regions.
- **Intended solve:** Use one reservation, one all-candidate exclusion, then singles.
- **Teaching / fairness:** Checkpoint: confirm the skill without introducing a new rule.

### Level 151 — Small Chain Reactions — Distant Partners

- **Board / queens:** 6×6; 6 total queens, no prefilled queens.
- **Difficulty target:** Medium · integration.
- **Layout idea:** Author a fresh connected-region partition: separate the two important shapes across the board while their candidate lines overlap. Focus attention on the shared candidate lines.
- **Intended solve:** The second deduction lies far from the first clue.
- **Teaching / fairness:** Increase scanning distance while keeping the logical relationship explicit.

### Level 152 — Small Chain Reactions — Turned Key

- **Board / queens:** 6×6; 6 total queens, no prefilled queens.
- **Difficulty target:** Medium · integration.
- **Layout idea:** Author a fresh connected-region partition: orient the key clue horizontally while the surrounding useful deduction is vertical. Focus attention on the perpendicular line.
- **Intended solve:** Alternate vertical and horizontal deductions before placing the first queen.
- **Teaching / fairness:** Change axis and clue orientation; use an independently authored partition.

### Level 153 — Small Chain Reactions — Three Corners

- **Board / queens:** 6×6; 6 total queens, no prefilled queens.
- **Difficulty target:** Medium · integration.
- **Layout idea:** Author a fresh connected-region partition: use compact regions near three corners and a connected middle region. Focus attention on the corner with the fewest candidates.
- **Intended solve:** An edge single opens a central lock that resolves another corner.
- **Teaching / fairness:** Offer several plausible-looking shapes, but keep the decisive candidate relationship explainable.

### Level 154 — Small Chain Reactions — Narrow Waist

- **Board / queens:** 6×6; 6 total queens, no prefilled queens.
- **Difficulty target:** Medium · integration.
- **Layout idea:** Author a fresh connected-region partition: create a connected region with a one-cell-wide neck joining two wider parts. Focus attention on the candidates on either side of the neck.
- **Intended solve:** Narrow a connected region’s candidates without mistaking its outline for available squares.
- **Teaching / fairness:** Distinguish connected region shape from live candidate positions; never treat eliminated cells as walls.

### Level 155 — Small Chain Reactions — Soft Landing

- **Board / queens:** 6×6; 6 total queens, no prefilled queens.
- **Difficulty target:** Recovery · easier than nearby levels.
- **Layout idea:** Author a fresh connected-region partition: use uncomplicated rectangular pieces with one offset boundary and an obvious entry clue. Focus attention on the clean entry clue.
- **Intended solve:** Provide a two-step chain with very obvious intermediate candidates as relief.
- **Teaching / fairness:** Recovery level: one obvious opening and a shorter finish.

### Level 156 — Small Chain Reactions — Nested Elbows

- **Board / queens:** 6×6; 6 total queens, no prefilled queens.
- **Difficulty target:** Medium · integration.
- **Layout idea:** Author a fresh connected-region partition: use two interlocking connected L-shaped regions with a third region outside them. Focus attention on the inner elbow.
- **Intended solve:** Connect three short deductions before the first placement.
- **Teaching / fairness:** Combine the chapter technique with one previously learned deduction.

### Level 157 — Small Chain Reactions — Broken Balance

- **Board / queens:** 6×6; 6 total queens, no prefilled queens.
- **Difficulty target:** Medium · integration.
- **Layout idea:** Author a fresh connected-region partition: make two sides nearly balanced but add one deliberate region-boundary offset. Focus attention on the asymmetric offset.
- **Intended solve:** Use the asymmetry to select which of two apparent chains actually starts.
- **Teaching / fairness:** Use a visible asymmetry; avoid color similarity as the source of difficulty.

### Level 158 — Small Chain Reactions — Many Borders

- **Board / queens:** 6×6; 6 total queens, no prefilled queens.
- **Difficulty target:** Medium · integration.
- **Layout idea:** Author a fresh connected-region partition: let several regions meet near one useful candidate, keeping their outlines readable. Focus attention on the meeting of boundaries.
- **Intended solve:** A boundary intersection supports a line lock and then a shared-touch exclusion.
- **Teaching / fairness:** Add an extra interaction, but preserve thick readable region boundaries.

### Level 159 — Small Chain Reactions — Long Return

- **Board / queens:** 6×6; 6 total queens, no prefilled queens.
- **Difficulty target:** Medium · integration.
- **Layout idea:** Author a fresh connected-region partition: extend the important region from an edge into the interior and back along a different row. Focus attention on the region’s interior endpoint.
- **Intended solve:** A deduction at one endpoint of a returning region forces its other endpoint.
- **Teaching / fairness:** Rehearsal: combine two established techniques with clear intermediate progress.

### Level 160 — Small Chain Reactions — Chapter Crown

- **Board / queens:** 6×6; 6 total queens, no prefilled queens.
- **Difficulty target:** Medium · chapter finale.
- **Layout idea:** Author a fresh connected-region partition: combine an edge clue, an interior interaction, and a clear final region. Focus attention on the link between edge and interior.
- **Intended solve:** Finish with a chain crossing both axes and three different regions.
- **Teaching / fairness:** Chapter finale: demonstrate mastery, then finish through rewarding forced placements.

## Chapter 09 — Along the Edges

An edge region and its inward neighbor constrain each other. Borders simplify the geometry but do not grant extra rules.

### Level 161 — Along the Edges — Corner Seed

- **Board / queens:** 6×6; 6 total queens, no prefilled queens.
- **Difficulty target:** Medium · introduction.
- **Layout idea:** Author a fresh connected-region partition: place the key region in the upper-left corner, with a short connected arm along one edge. Focus attention on the upper-left neighborhood.
- **Intended solve:** A corner region reserves an edge row and simplifies the inward region.
- **Teaching / fairness:** Introduce this chapter’s technique with a clear candidate set; an optional hint names the key region or line.

### Level 162 — Along the Edges — Bottom Anchor

- **Board / queens:** 6×6; 6 total queens, no prefilled queens.
- **Difficulty target:** Medium · introduction.
- **Layout idea:** Author a fresh connected-region partition: put the key shape against the bottom edge and leave an open-looking region above it. Focus attention on the bottom two rows.
- **Intended solve:** A bottom-edge region forces an interior queen through local touching.
- **Teaching / fairness:** Repeat the technique in a different location; keep the consequence close to the clue.

### Level 163 — Along the Edges — Left Gate

- **Board / queens:** 6×6; 6 total queens, no prefilled queens.
- **Difficulty target:** Medium · introduction.
- **Layout idea:** Author a fresh connected-region partition: use a narrow left-edge region beside a larger region extending inward. Focus attention on the leftmost columns.
- **Intended solve:** A left-edge color reservation removes the inward region’s outer candidates.
- **Teaching / fairness:** Use a clean vertical arrangement; include one direct deduction after the main step.

### Level 164 — Along the Edges — Right Gate

- **Board / queens:** 6×6; 6 total queens, no prefilled queens.
- **Difficulty target:** Medium · introduction.
- **Layout idea:** Author a fresh connected-region partition: use a stepped right-edge region with one inward extension. Focus attention on the rightmost columns.
- **Intended solve:** A right-edge shared-touch deduction reveals a column single.
- **Teaching / fairness:** Use an unequal counterpart rather than a simple reflected duplicate of an earlier board.

### Level 165 — Along the Edges — Clear Skyline

- **Board / queens:** 6×6; 6 total queens, no prefilled queens.
- **Difficulty target:** Recovery · easier than nearby levels.
- **Layout idea:** Author a fresh connected-region partition: use broad, clean bands with one small bend; keep the opening clue visually prominent. Focus attention on the top half of the board.
- **Intended solve:** Use two clean edge clues with no central complication.
- **Teaching / fairness:** Recovery level: simplify the opening and shorten the deduction chain.

### Level 166 — Along the Edges — Offset Steps

- **Board / queens:** 6×6; 6 total queens, no prefilled queens.
- **Difficulty target:** Medium · practice.
- **Layout idea:** Author a fresh connected-region partition: arrange connected staircase boundaries with unequal step lengths. Focus attention on the staircase’s first inward turn.
- **Intended solve:** Follow a stair-shaped border from the outer edge to one forced inward square.
- **Teaching / fairness:** Add one preparatory exclusion before the chapter’s main technique.

### Level 167 — Along the Edges — Bent Ribbon

- **Board / queens:** 6×6; 6 total queens, no prefilled queens.
- **Difficulty target:** Medium · practice.
- **Layout idea:** Author a fresh connected-region partition: give one region a short connected L-shaped ribbon and its neighbor a complementary bend. Focus attention on the elbow of the ribbon.
- **Intended solve:** A corner elbow reserves one line, leaving the adjacent elbow’s inner square.
- **Teaching / fairness:** Keep connected bends readable; the hint explains candidate sets rather than color area.

### Level 168 — Along the Edges — Central Window

- **Board / queens:** 6×6; 6 total queens, no prefilled queens.
- **Difficulty target:** Medium · practice.
- **Layout idea:** Author a fresh connected-region partition: put a compact region near the center with connected neighbors on different sides. Focus attention on the central boundary.
- **Intended solve:** Solve an edge color first even though the central shape attracts attention.
- **Teaching / fairness:** Move the reasoning to the interior while retaining a recognizable opening.

### Level 169 — Along the Edges — Uneven Shores

- **Board / queens:** 6×6; 6 total queens, no prefilled queens.
- **Difficulty target:** Medium · practice.
- **Layout idea:** Author a fresh connected-region partition: use two opposing edge regions with deliberately different depths. Focus attention on the deeper edge region.
- **Intended solve:** Resolve unequal opposing edge regions; the shallower one starts the chain.
- **Teaching / fairness:** Compare clues on opposite sides; either valid deduction order is acceptable.

### Level 170 — Along the Edges — Open Courtyard

- **Board / queens:** 6×6; 6 total queens, no prefilled queens.
- **Difficulty target:** Medium · practice.
- **Layout idea:** Author a fresh connected-region partition: place a broad connected region around two clearly separated compact neighbors. Focus attention on the space between the compact regions.
- **Intended solve:** Use one clue on each side for a balanced checkpoint.
- **Teaching / fairness:** Checkpoint: confirm the skill without introducing a new rule.

### Level 171 — Along the Edges — Distant Partners

- **Board / queens:** 6×6; 6 total queens, no prefilled queens.
- **Difficulty target:** Medium · integration.
- **Layout idea:** Author a fresh connected-region partition: separate the two important shapes across the board while their candidate lines overlap. Focus attention on the shared candidate lines.
- **Intended solve:** A far edge reservation forces a queen near the opposite edge.
- **Teaching / fairness:** Increase scanning distance while keeping the logical relationship explicit.

### Level 172 — Along the Edges — Turned Key

- **Board / queens:** 6×6; 6 total queens, no prefilled queens.
- **Difficulty target:** Medium · integration.
- **Layout idea:** Author a fresh connected-region partition: orient the key clue horizontally while the surrounding useful deduction is vertical. Focus attention on the perpendicular line.
- **Intended solve:** Turn an edge-row interaction into an edge-column interaction.
- **Teaching / fairness:** Change axis and clue orientation; use an independently authored partition.

### Level 173 — Along the Edges — Three Corners

- **Board / queens:** 6×6; 6 total queens, no prefilled queens.
- **Difficulty target:** Medium · integration.
- **Layout idea:** Author a fresh connected-region partition: use compact regions near three corners and a connected middle region. Focus attention on the corner with the fewest candidates.
- **Intended solve:** Only one of three corner regions can provide the opening deduction.
- **Teaching / fairness:** Offer several plausible-looking shapes, but keep the decisive candidate relationship explainable.

### Level 174 — Along the Edges — Narrow Waist

- **Board / queens:** 6×6; 6 total queens, no prefilled queens.
- **Difficulty target:** Medium · integration.
- **Layout idea:** Author a fresh connected-region partition: create a connected region with a one-cell-wide neck joining two wider parts. Focus attention on the candidates on either side of the neck.
- **Intended solve:** A narrow boundary connection remains part of its color even after becoming unavailable.
- **Teaching / fairness:** Distinguish connected region shape from live candidate positions; never treat eliminated cells as walls.

### Level 175 — Along the Edges — Soft Landing

- **Board / queens:** 6×6; 6 total queens, no prefilled queens.
- **Difficulty target:** Recovery · easier than nearby levels.
- **Layout idea:** Author a fresh connected-region partition: use uncomplicated rectangular pieces with one offset boundary and an obvious entry clue. Focus attention on the clean entry clue.
- **Intended solve:** Return to one edge lock and a broad straightforward finish.
- **Teaching / fairness:** Recovery level: one obvious opening and a shorter finish.

### Level 176 — Along the Edges — Nested Elbows

- **Board / queens:** 6×6; 6 total queens, no prefilled queens.
- **Difficulty target:** Medium · integration.
- **Layout idea:** Author a fresh connected-region partition: use two interlocking connected L-shaped regions with a third region outside them. Focus attention on the inner elbow.
- **Intended solve:** Link deductions around two adjacent borders.
- **Teaching / fairness:** Combine the chapter technique with one previously learned deduction.

### Level 177 — Along the Edges — Broken Balance

- **Board / queens:** 6×6; 6 total queens, no prefilled queens.
- **Difficulty target:** Medium · integration.
- **Layout idea:** Author a fresh connected-region partition: make two sides nearly balanced but add one deliberate region-boundary offset. Focus attention on the asymmetric offset.
- **Intended solve:** Use an offset edge cell to break an apparent two-way ambiguity.
- **Teaching / fairness:** Use a visible asymmetry; avoid color similarity as the source of difficulty.

### Level 178 — Along the Edges — Many Borders

- **Board / queens:** 6×6; 6 total queens, no prefilled queens.
- **Difficulty target:** Medium · integration.
- **Layout idea:** Author a fresh connected-region partition: let several regions meet near one useful candidate, keeping their outlines readable. Focus attention on the meeting of boundaries.
- **Intended solve:** One edge deduction resolves several colors meeting just inward of the border.
- **Teaching / fairness:** Add an extra interaction, but preserve thick readable region boundaries.

### Level 179 — Along the Edges — Long Return

- **Board / queens:** 6×6; 6 total queens, no prefilled queens.
- **Difficulty target:** Medium · integration.
- **Layout idea:** Author a fresh connected-region partition: extend the important region from an edge into the interior and back along a different row. Focus attention on the region’s interior endpoint.
- **Intended solve:** Follow a region from its border section to its interior endpoint.
- **Teaching / fairness:** Rehearsal: combine two established techniques with clear intermediate progress.

### Level 180 — Along the Edges — Chapter Crown

- **Board / queens:** 6×6; 6 total queens, no prefilled queens.
- **Difficulty target:** Medium · chapter finale.
- **Layout idea:** Author a fresh connected-region partition: combine an edge clue, an interior interaction, and a clear final region. Focus attention on the link between edge and interior.
- **Intended solve:** Finish with three edge interactions and a final central queen.
- **Teaching / fairness:** Chapter finale: demonstrate mastery, then finish through rewarding forced placements.

## Chapter 10 — The Quiet Center

Several region boundaries meet around a central deduction. Find the useful intersection while ignoring decorative symmetry.

### Level 181 — The Quiet Center — Corner Seed

- **Board / queens:** 6×6; 6 total queens, no prefilled queens.
- **Difficulty target:** Medium · introduction.
- **Layout idea:** Author a fresh connected-region partition: place the key region in the upper-left corner, with a short connected arm along one edge. Focus attention on the upper-left neighborhood.
- **Intended solve:** A center-adjacent compact region reserves a row reaching the corner.
- **Teaching / fairness:** Introduce this chapter’s technique with a clear candidate set; an optional hint names the key region or line.

### Level 182 — The Quiet Center — Bottom Anchor

- **Board / queens:** 6×6; 6 total queens, no prefilled queens.
- **Difficulty target:** Medium · introduction.
- **Layout idea:** Author a fresh connected-region partition: put the key shape against the bottom edge and leave an open-looking region above it. Focus attention on the bottom two rows.
- **Intended solve:** A lower-center candidate pair excludes a queen in the upper-center region.
- **Teaching / fairness:** Repeat the technique in a different location; keep the consequence close to the clue.

### Level 183 — The Quiet Center — Left Gate

- **Board / queens:** 6×6; 6 total queens, no prefilled queens.
- **Difficulty target:** Medium · introduction.
- **Layout idea:** Author a fresh connected-region partition: use a narrow left-edge region beside a larger region extending inward. Focus attention on the leftmost columns.
- **Intended solve:** A left-to-center region is narrowed by a central column reservation.
- **Teaching / fairness:** Use a clean vertical arrangement; include one direct deduction after the main step.

### Level 184 — The Quiet Center — Right Gate

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Medium · introduction.
- **Layout idea:** Author a fresh connected-region partition: use a stepped right-edge region with one inward extension. Focus attention on the rightmost columns.
- **Intended solve:** A right-to-center region creates a shared-touch exclusion in the middle.
- **Teaching / fairness:** Use an unequal counterpart rather than a simple reflected duplicate of an earlier board.

### Level 185 — The Quiet Center — Clear Skyline

- **Board / queens:** 6×6; 6 total queens, no prefilled queens.
- **Difficulty target:** Recovery · easier than nearby levels.
- **Layout idea:** Author a fresh connected-region partition: use broad, clean bands with one small bend; keep the opening clue visually prominent. Focus attention on the top half of the board.
- **Intended solve:** Provide one central lock and several easy outer singles as relief.
- **Teaching / fairness:** Recovery level: simplify the opening and shorten the deduction chain.

### Level 186 — The Quiet Center — Offset Steps

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Medium · practice.
- **Layout idea:** Author a fresh connected-region partition: arrange connected staircase boundaries with unequal step lengths. Focus attention on the staircase’s first inward turn.
- **Intended solve:** A staircase reaches the middle; its turning candidate creates the useful lock.
- **Teaching / fairness:** Add one preparatory exclusion before the chapter’s main technique.

### Level 187 — The Quiet Center — Bent Ribbon

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Medium · practice.
- **Layout idea:** Author a fresh connected-region partition: give one region a short connected L-shaped ribbon and its neighbor a complementary bend. Focus attention on the elbow of the ribbon.
- **Intended solve:** Interlocking central elbows leave one outside region with a single candidate.
- **Teaching / fairness:** Keep connected bends readable; the hint explains candidate sets rather than color area.

### Level 188 — The Quiet Center — Central Window

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Medium · practice.
- **Layout idea:** Author a fresh connected-region partition: put a compact region near the center with connected neighbors on different sides. Focus attention on the central boundary.
- **Intended solve:** The central compact region is not the starter; a surrounding line reserves it first.
- **Teaching / fairness:** Move the reasoning to the interior while retaining a recognizable opening.

### Level 189 — The Quiet Center — Uneven Shores

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Medium · practice.
- **Layout idea:** Author a fresh connected-region partition: use two opposing edge regions with deliberately different depths. Focus attention on the deeper edge region.
- **Intended solve:** Two edge reservations meet in one central forced square.
- **Teaching / fairness:** Compare clues on opposite sides; either valid deduction order is acceptable.

### Level 190 — The Quiet Center — Open Courtyard

- **Board / queens:** 6×6; 6 total queens, no prefilled queens.
- **Difficulty target:** Medium · practice.
- **Layout idea:** Author a fresh connected-region partition: place a broad connected region around two clearly separated compact neighbors. Focus attention on the space between the compact regions.
- **Intended solve:** Use row, color, and local-touch exclusions to resolve the middle.
- **Teaching / fairness:** Checkpoint: confirm the skill without introducing a new rule.

### Level 191 — The Quiet Center — Distant Partners

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Medium · integration.
- **Layout idea:** Author a fresh connected-region partition: separate the two important shapes across the board while their candidate lines overlap. Focus attention on the shared candidate lines.
- **Intended solve:** Two distant candidate sets jointly simplify a central color.
- **Teaching / fairness:** Increase scanning distance while keeping the logical relationship explicit.

### Level 192 — The Quiet Center — Turned Key

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Medium · integration.
- **Layout idea:** Author a fresh connected-region partition: orient the key clue horizontally while the surrounding useful deduction is vertical. Focus attention on the perpendicular line.
- **Intended solve:** Apply a horizontal lock to unlock a central vertical reservation.
- **Teaching / fairness:** Change axis and clue orientation; use an independently authored partition.

### Level 193 — The Quiet Center — Three Corners

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Medium · integration.
- **Layout idea:** Author a fresh connected-region partition: use compact regions near three corners and a connected middle region. Focus attention on the corner with the fewest candidates.
- **Intended solve:** Three corner deductions converge on a broad central region.
- **Teaching / fairness:** Offer several plausible-looking shapes, but keep the decisive candidate relationship explainable.

### Level 194 — The Quiet Center — Narrow Waist

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Medium · integration.
- **Layout idea:** Author a fresh connected-region partition: create a connected region with a one-cell-wide neck joining two wider parts. Focus attention on the candidates on either side of the neck.
- **Intended solve:** A central region’s neck is not a forced queen until both lobes are ruled out.
- **Teaching / fairness:** Distinguish connected region shape from live candidate positions; never treat eliminated cells as walls.

### Level 195 — The Quiet Center — Soft Landing

- **Board / queens:** 6×6; 6 total queens, no prefilled queens.
- **Difficulty target:** Recovery · easier than nearby levels.
- **Layout idea:** Author a fresh connected-region partition: use uncomplicated rectangular pieces with one offset boundary and an obvious entry clue. Focus attention on the clean entry clue.
- **Intended solve:** Use a clean central rectangle and an obvious starter to lower intensity.
- **Teaching / fairness:** Recovery level: one obvious opening and a shorter finish.

### Level 196 — The Quiet Center — Nested Elbows

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Medium · integration.
- **Layout idea:** Author a fresh connected-region partition: use two interlocking connected L-shaped regions with a third region outside them. Focus attention on the inner elbow.
- **Intended solve:** Two central deductions force a queen on the outer border.
- **Teaching / fairness:** Combine the chapter technique with one previously learned deduction.

### Level 197 — The Quiet Center — Broken Balance

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Medium · integration.
- **Layout idea:** Author a fresh connected-region partition: make two sides nearly balanced but add one deliberate region-boundary offset. Focus attention on the asymmetric offset.
- **Intended solve:** A subtle central offset distinguishes the relevant candidate sets.
- **Teaching / fairness:** Use a visible asymmetry; avoid color similarity as the source of difficulty.

### Level 198 — The Quiet Center — Many Borders

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Medium · integration.
- **Layout idea:** Author a fresh connected-region partition: let several regions meet near one useful candidate, keeping their outlines readable. Focus attention on the meeting of boundaries.
- **Intended solve:** Several central borders meet, but only one all-candidate exclusion is valid.
- **Teaching / fairness:** Add an extra interaction, but preserve thick readable region boundaries.

### Level 199 — The Quiet Center — Long Return

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Medium · integration.
- **Layout idea:** Author a fresh connected-region partition: extend the important region from an edge into the interior and back along a different row. Focus attention on the region’s interior endpoint.
- **Intended solve:** A returning region carries a central exclusion back to its starting edge.
- **Teaching / fairness:** Rehearsal: combine two established techniques with clear intermediate progress.

### Level 200 — The Quiet Center — Chapter Crown

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Medium · chapter finale.
- **Layout idea:** Author a fresh connected-region partition: combine an edge clue, an interior interaction, and a clear final region. Focus attention on the link between edge and interior.
- **Intended solve:** Finish with a readable center-to-edge-to-center chain.
- **Teaching / fairness:** Chapter finale: demonstrate mastery, then finish through rewarding forced placements.

## Chapter 11 — Two Colors, Two Rows

Two regions whose candidates occupy only two rows reserve both rows. Exclude other regions from those rows without choosing either queen yet.

### Level 201 — Two Colors, Two Rows — Corner Seed

- **Board / queens:** 6×6; 6 total queens, no prefilled queens.
- **Difficulty target:** Medium · introduction.
- **Layout idea:** Author a fresh connected-region partition: place the key region in the upper-left corner, with a short connected arm along one edge. Focus attention on the upper-left neighborhood.
- **Intended solve:** Two colors have candidates only in two rows; exclude a third color from both rows.
- **Teaching / fairness:** Introduce this chapter’s technique with a clear candidate set; an optional hint names the key region or line.

### Level 202 — Two Colors, Two Rows — Bottom Anchor

- **Board / queens:** 6×6; 6 total queens, no prefilled queens.
- **Difficulty target:** Medium · introduction.
- **Layout idea:** Author a fresh connected-region partition: put the key shape against the bottom edge and leave an open-looking region above it. Focus attention on the bottom two rows.
- **Intended solve:** Use a pair of lower-row colors to open a queen above them.
- **Teaching / fairness:** Repeat the technique in a different location; keep the consequence close to the clue.

### Level 203 — Two Colors, Two Rows — Left Gate

- **Board / queens:** 6×6; 6 total queens, no prefilled queens.
- **Difficulty target:** Medium · introduction.
- **Layout idea:** Author a fresh connected-region partition: use a narrow left-edge region beside a larger region extending inward. Focus attention on the leftmost columns.
- **Intended solve:** Two left-side shapes reserve the same pair of rows despite different outlines.
- **Teaching / fairness:** Use a clean vertical arrangement; include one direct deduction after the main step.

### Level 204 — Two Colors, Two Rows — Right Gate

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Medium · introduction.
- **Layout idea:** Author a fresh connected-region partition: use a stepped right-edge region with one inward extension. Focus attention on the rightmost columns.
- **Intended solve:** Use an unequal pair of right-side shapes with the same row set.
- **Teaching / fairness:** Use an unequal counterpart rather than a simple reflected duplicate of an earlier board.

### Level 205 — Two Colors, Two Rows — Clear Skyline

- **Board / queens:** 6×6; 6 total queens, no prefilled queens.
- **Difficulty target:** Recovery · easier than nearby levels.
- **Layout idea:** Author a fresh connected-region partition: use broad, clean bands with one small bend; keep the opening clue visually prominent. Focus attention on the top half of the board.
- **Intended solve:** Make the two-row pair obvious and follow it with singles.
- **Teaching / fairness:** Recovery level: simplify the opening and shorten the deduction chain.

### Level 206 — Two Colors, Two Rows — Offset Steps

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Medium · practice.
- **Layout idea:** Author a fresh connected-region partition: arrange connected staircase boundaries with unequal step lengths. Focus attention on the staircase’s first inward turn.
- **Intended solve:** Direct exclusions reduce stepped colors to a shared two-row set.
- **Teaching / fairness:** Add one preparatory exclusion before the chapter’s main technique.

### Level 207 — Two Colors, Two Rows — Bent Ribbon

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Medium · practice.
- **Layout idea:** Author a fresh connected-region partition: give one region a short connected L-shaped ribbon and its neighbor a complementary bend. Focus attention on the elbow of the ribbon.
- **Intended solve:** Two elbow regions share exactly two possible rows; eliminate an outside elbow candidate.
- **Teaching / fairness:** Keep connected bends readable; the hint explains candidate sets rather than color area.

### Level 208 — Two Colors, Two Rows — Central Window

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Medium · practice.
- **Layout idea:** Author a fresh connected-region partition: put a compact region near the center with connected neighbors on different sides. Focus attention on the central boundary.
- **Intended solve:** A central pair reserves two rows and opens an edge-region single.
- **Teaching / fairness:** Move the reasoning to the interior while retaining a recognizable opening.

### Level 209 — Two Colors, Two Rows — Uneven Shores

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Medium · practice.
- **Layout idea:** Author a fresh connected-region partition: use two opposing edge regions with deliberately different depths. Focus attention on the deeper edge region.
- **Intended solve:** Distant opposite-edge regions form the relevant row pair.
- **Teaching / fairness:** Compare clues on opposite sides; either valid deduction order is acceptable.

### Level 210 — Two Colors, Two Rows — Open Courtyard

- **Board / queens:** 6×6; 6 total queens, no prefilled queens.
- **Difficulty target:** Medium · practice.
- **Layout idea:** Author a fresh connected-region partition: place a broad connected region around two clearly separated compact neighbors. Focus attention on the space between the compact regions.
- **Intended solve:** One row pair and a color lock provide a short chapter checkpoint.
- **Teaching / fairness:** Checkpoint: confirm the skill without introducing a new rule.

### Level 211 — Two Colors, Two Rows — Distant Partners

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Medium · integration.
- **Layout idea:** Author a fresh connected-region partition: separate the two important shapes across the board while their candidate lines overlap. Focus attention on the shared candidate lines.
- **Intended solve:** The paired colors have separated candidate pockets but the same two possible rows.
- **Teaching / fairness:** Increase scanning distance while keeping the logical relationship explicit.

### Level 212 — Two Colors, Two Rows — Turned Key

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Medium · integration.
- **Layout idea:** Author a fresh connected-region partition: orient the key clue horizontally while the surrounding useful deduction is vertical. Focus attention on the perpendicular line.
- **Intended solve:** Reveal the row pair using an initial column lock.
- **Teaching / fairness:** Change axis and clue orientation; use an independently authored partition.

### Level 213 — Two Colors, Two Rows — Three Corners

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Medium · integration.
- **Layout idea:** Author a fresh connected-region partition: use compact regions near three corners and a connected middle region. Focus attention on the corner with the fewest candidates.
- **Intended solve:** Three corner regions are visible, but only two form a valid pair.
- **Teaching / fairness:** Offer several plausible-looking shapes, but keep the decisive candidate relationship explainable.

### Level 214 — Two Colors, Two Rows — Narrow Waist

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Medium · integration.
- **Layout idea:** Author a fresh connected-region partition: create a connected region with a one-cell-wide neck joining two wider parts. Focus attention on the candidates on either side of the neck.
- **Intended solve:** Connected region outlines cross extra rows; only their live candidates define the pair.
- **Teaching / fairness:** Distinguish connected region shape from live candidate positions; never treat eliminated cells as walls.

### Level 215 — Two Colors, Two Rows — Soft Landing

- **Board / queens:** 6×6; 6 total queens, no prefilled queens.
- **Difficulty target:** Recovery · easier than nearby levels.
- **Layout idea:** Author a fresh connected-region partition: use uncomplicated rectangular pieces with one offset boundary and an obvious entry clue. Focus attention on the clean entry clue.
- **Intended solve:** Return to an obvious two-region/two-row reservation as relief.
- **Teaching / fairness:** Recovery level: one obvious opening and a shorter finish.

### Level 216 — Two Colors, Two Rows — Nested Elbows

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Medium · integration.
- **Layout idea:** Author a fresh connected-region partition: use two interlocking connected L-shaped regions with a third region outside them. Focus attention on the inner elbow.
- **Intended solve:** A row pair creates a line-to-color lock before the first queen.
- **Teaching / fairness:** Combine the chapter technique with one previously learned deduction.

### Level 217 — Two Colors, Two Rows — Broken Balance

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Medium · integration.
- **Layout idea:** Author a fresh connected-region partition: make two sides nearly balanced but add one deliberate region-boundary offset. Focus attention on the asymmetric offset.
- **Intended solve:** Use one asymmetric exclusion to turn a near-pair into a real pair.
- **Teaching / fairness:** Use a visible asymmetry; avoid color similarity as the source of difficulty.

### Level 218 — Two Colors, Two Rows — Many Borders

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Medium · integration.
- **Layout idea:** Author a fresh connected-region partition: let several regions meet near one useful candidate, keeping their outlines readable. Focus attention on the meeting of boundaries.
- **Intended solve:** A row pair removes candidates from three regions at a central junction.
- **Teaching / fairness:** Add an extra interaction, but preserve thick readable region boundaries.

### Level 219 — Two Colors, Two Rows — Long Return

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Medium · integration.
- **Layout idea:** Author a fresh connected-region partition: extend the important region from an edge into the interior and back along a different row. Focus attention on the region’s interior endpoint.
- **Intended solve:** Reserve two rows using regions at opposite ends of a long connected shape.
- **Teaching / fairness:** Rehearsal: combine two established techniques with clear intermediate progress.

### Level 220 — Two Colors, Two Rows — Chapter Crown

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Medium · chapter finale.
- **Layout idea:** Author a fresh connected-region partition: combine an edge clue, an interior interaction, and a clear final region. Focus attention on the link between edge and interior.
- **Intended solve:** Finish with a row pair, a shared-touch exclusion, and a final cascade.
- **Teaching / fairness:** Chapter finale: demonstrate mastery, then finish through rewarding forced placements.

## Chapter 12 — Two Colors, Two Columns

Two regions whose candidates occupy only two columns reserve both columns. Use the pair as a reservation, not as a guessed queen placement.

### Level 221 — Two Colors, Two Columns — Corner Seed

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Medium · introduction.
- **Layout idea:** Author a fresh connected-region partition: place the key region in the upper-left corner, with a short connected arm along one edge. Focus attention on the upper-left neighborhood.
- **Intended solve:** Two regions have candidates only in two columns; reserve both columns.
- **Teaching / fairness:** Introduce this chapter’s technique with a clear candidate set; an optional hint names the key region or line.

### Level 222 — Two Colors, Two Columns — Bottom Anchor

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Medium · introduction.
- **Layout idea:** Author a fresh connected-region partition: put the key shape against the bottom edge and leave an open-looking region above it. Focus attention on the bottom two rows.
- **Intended solve:** A lower pair reserves columns whose useful exclusion is near the top.
- **Teaching / fairness:** Repeat the technique in a different location; keep the consequence close to the clue.

### Level 223 — Two Colors, Two Columns — Left Gate

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Medium · introduction.
- **Layout idea:** Author a fresh connected-region partition: use a narrow left-edge region beside a larger region extending inward. Focus attention on the leftmost columns.
- **Intended solve:** Two connected left-edge shapes reserve a pair of interior columns.
- **Teaching / fairness:** Use a clean vertical arrangement; include one direct deduction after the main step.

### Level 224 — Two Colors, Two Columns — Right Gate

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Medium · introduction.
- **Layout idea:** Author a fresh connected-region partition: use a stepped right-edge region with one inward extension. Focus attention on the rightmost columns.
- **Intended solve:** A right-side pair excludes another region’s apparently attractive edge candidate.
- **Teaching / fairness:** Use an unequal counterpart rather than a simple reflected duplicate of an earlier board.

### Level 225 — Two Colors, Two Columns — Clear Skyline

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Recovery · easier than nearby levels.
- **Layout idea:** Author a fresh connected-region partition: use broad, clean bands with one small bend; keep the opening clue visually prominent. Focus attention on the top half of the board.
- **Intended solve:** Use one clearly visible column pair and a short finish.
- **Teaching / fairness:** Recovery level: simplify the opening and shorten the deduction chain.

### Level 226 — Two Colors, Two Columns — Offset Steps

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Medium · practice.
- **Layout idea:** Author a fresh connected-region partition: arrange connected staircase boundaries with unequal step lengths. Focus attention on the staircase’s first inward turn.
- **Intended solve:** Two stepped regions become a pair after a direct row exclusion.
- **Teaching / fairness:** Add one preparatory exclusion before the chapter’s main technique.

### Level 227 — Two Colors, Two Columns — Bent Ribbon

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Medium · practice.
- **Layout idea:** Author a fresh connected-region partition: give one region a short connected L-shaped ribbon and its neighbor a complementary bend. Focus attention on the elbow of the ribbon.
- **Intended solve:** Interlocking elbows each span the same two live columns.
- **Teaching / fairness:** Keep connected bends readable; the hint explains candidate sets rather than color area.

### Level 228 — Two Colors, Two Columns — Central Window

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Medium · practice.
- **Layout idea:** Author a fresh connected-region partition: put a compact region near the center with connected neighbors on different sides. Focus attention on the central boundary.
- **Intended solve:** A central column pair forces a queen in an outside region.
- **Teaching / fairness:** Move the reasoning to the interior while retaining a recognizable opening.

### Level 229 — Two Colors, Two Columns — Uneven Shores

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Medium · practice.
- **Layout idea:** Author a fresh connected-region partition: use two opposing edge regions with deliberately different depths. Focus attention on the deeper edge region.
- **Intended solve:** Regions on opposite edges share the same two candidate columns.
- **Teaching / fairness:** Compare clues on opposite sides; either valid deduction order is acceptable.

### Level 230 — Two Colors, Two Columns — Open Courtyard

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Medium · practice.
- **Layout idea:** Author a fresh connected-region partition: place a broad connected region around two clearly separated compact neighbors. Focus attention on the space between the compact regions.
- **Intended solve:** Use one column pair and one straightforward row lock for the checkpoint.
- **Teaching / fairness:** Checkpoint: confirm the skill without introducing a new rule.

### Level 231 — Two Colors, Two Columns — Distant Partners

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Medium · integration.
- **Layout idea:** Author a fresh connected-region partition: separate the two important shapes across the board while their candidate lines overlap. Focus attention on the shared candidate lines.
- **Intended solve:** Widely separated candidate pockets still form a valid column pair.
- **Teaching / fairness:** Increase scanning distance while keeping the logical relationship explicit.

### Level 232 — Two Colors, Two Columns — Turned Key

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Medium · integration.
- **Layout idea:** Author a fresh connected-region partition: orient the key clue horizontally while the surrounding useful deduction is vertical. Focus attention on the perpendicular line.
- **Intended solve:** A row-to-color lock reveals the column pair.
- **Teaching / fairness:** Change axis and clue orientation; use an independently authored partition.

### Level 233 — Two Colors, Two Columns — Three Corners

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Medium · integration.
- **Layout idea:** Author a fresh connected-region partition: use compact regions near three corners and a connected middle region. Focus attention on the corner with the fewest candidates.
- **Intended solve:** Choose the correct two colors among three nearby compact regions.
- **Teaching / fairness:** Offer several plausible-looking shapes, but keep the decisive candidate relationship explainable.

### Level 234 — Two Colors, Two Columns — Narrow Waist

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Medium · integration.
- **Layout idea:** Author a fresh connected-region partition: create a connected region with a one-cell-wide neck joining two wider parts. Focus attention on the candidates on either side of the neck.
- **Intended solve:** The region neck stays connected but contributes no live candidate to the pair.
- **Teaching / fairness:** Distinguish connected region shape from live candidate positions; never treat eliminated cells as walls.

### Level 235 — Two Colors, Two Columns — Soft Landing

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Recovery · easier than nearby levels.
- **Layout idea:** Author a fresh connected-region partition: use uncomplicated rectangular pieces with one offset boundary and an obvious entry clue. Focus attention on the clean entry clue.
- **Intended solve:** Give an obvious column-pair example as relief.
- **Teaching / fairness:** Recovery level: one obvious opening and a shorter finish.

### Level 236 — Two Colors, Two Columns — Nested Elbows

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Medium · integration.
- **Layout idea:** Author a fresh connected-region partition: use two interlocking connected L-shaped regions with a third region outside them. Focus attention on the inner elbow.
- **Intended solve:** A column pair reveals a row single that exposes a second reservation.
- **Teaching / fairness:** Combine the chapter technique with one previously learned deduction.

### Level 237 — Two Colors, Two Columns — Broken Balance

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Medium · integration.
- **Layout idea:** Author a fresh connected-region partition: make two sides nearly balanced but add one deliberate region-boundary offset. Focus attention on the asymmetric offset.
- **Intended solve:** One boundary offset provides the exclusion needed to complete the pair.
- **Teaching / fairness:** Use a visible asymmetry; avoid color similarity as the source of difficulty.

### Level 238 — Two Colors, Two Columns — Many Borders

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Medium · integration.
- **Layout idea:** Author a fresh connected-region partition: let several regions meet near one useful candidate, keeping their outlines readable. Focus attention on the meeting of boundaries.
- **Intended solve:** The pair eliminates candidates from several different colors.
- **Teaching / fairness:** Add an extra interaction, but preserve thick readable region boundaries.

### Level 239 — Two Colors, Two Columns — Long Return

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Medium · integration.
- **Layout idea:** Author a fresh connected-region partition: extend the important region from an edge into the interior and back along a different row. Focus attention on the region’s interior endpoint.
- **Intended solve:** A long returning region interacts with the reserved columns at both ends.
- **Teaching / fairness:** Rehearsal: combine two established techniques with clear intermediate progress.

### Level 240 — Two Colors, Two Columns — Chapter Crown

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Medium · chapter finale.
- **Layout idea:** Author a fresh connected-region partition: combine an edge clue, an interior interaction, and a clear final region. Focus attention on the link between edge and interior.
- **Intended solve:** Finish with a column pair, a row pair, and a singles cascade.
- **Teaching / fairness:** Chapter finale: demonstrate mastery, then finish through rewarding forced placements.

## Chapter 13 — Two Lines, Two Columns

Two rows whose candidates occupy only two columns reserve those columns. Combine a standard line pair with colored regions.

### Level 241 — Two Lines, Two Columns — Corner Seed

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Medium / hard · introduction.
- **Layout idea:** Author a fresh connected-region partition: place the key region in the upper-left corner, with a short connected arm along one edge. Focus attention on the upper-left neighborhood.
- **Intended solve:** Two rows have candidates in the same two columns; exclude those columns in other rows.
- **Teaching / fairness:** Introduce this chapter’s technique with a clear candidate set; an optional hint names the key region or line.

### Level 242 — Two Lines, Two Columns — Bottom Anchor

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Medium / hard · introduction.
- **Layout idea:** Author a fresh connected-region partition: put the key shape against the bottom edge and leave an open-looking region above it. Focus attention on the bottom two rows.
- **Intended solve:** Use a bottom-row pair to reveal a queen in an upper region.
- **Teaching / fairness:** Repeat the technique in a different location; keep the consequence close to the clue.

### Level 243 — Two Lines, Two Columns — Left Gate

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Medium / hard · introduction.
- **Layout idea:** Author a fresh connected-region partition: use a narrow left-edge region beside a larger region extending inward. Focus attention on the leftmost columns.
- **Intended solve:** A left-biased pair excludes a candidate near the opposite edge.
- **Teaching / fairness:** Use a clean vertical arrangement; include one direct deduction after the main step.

### Level 244 — Two Lines, Two Columns — Right Gate

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Medium / hard · introduction.
- **Layout idea:** Author a fresh connected-region partition: use a stepped right-edge region with one inward extension. Focus attention on the rightmost columns.
- **Intended solve:** A right-biased pair simplifies a broad region on the left.
- **Teaching / fairness:** Use an unequal counterpart rather than a simple reflected duplicate of an earlier board.

### Level 245 — Two Lines, Two Columns — Clear Skyline

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Recovery · easier than nearby levels.
- **Layout idea:** Author a fresh connected-region partition: use broad, clean bands with one small bend; keep the opening clue visually prominent. Focus attention on the top half of the board.
- **Intended solve:** Show the two-row/two-column relationship clearly and finish with singles.
- **Teaching / fairness:** Recovery level: simplify the opening and shorten the deduction chain.

### Level 246 — Two Lines, Two Columns — Offset Steps

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Medium / hard · practice.
- **Layout idea:** Author a fresh connected-region partition: arrange connected staircase boundaries with unequal step lengths. Focus attention on the staircase’s first inward turn.
- **Intended solve:** A color lock reduces two stepped rows to a shared column pair.
- **Teaching / fairness:** Add one preparatory exclusion before the chapter’s main technique.

### Level 247 — Two Lines, Two Columns — Bent Ribbon

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Medium / hard · practice.
- **Layout idea:** Author a fresh connected-region partition: give one region a short connected L-shaped ribbon and its neighbor a complementary bend. Focus attention on the elbow of the ribbon.
- **Intended solve:** Different colors occupy the paired rows; the reservation follows from lines, not color.
- **Teaching / fairness:** Keep connected bends readable; the hint explains candidate sets rather than color area.

### Level 248 — Two Lines, Two Columns — Central Window

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Medium / hard · practice.
- **Layout idea:** Author a fresh connected-region partition: put a compact region near the center with connected neighbors on different sides. Focus attention on the central boundary.
- **Intended solve:** A central line pair forces an outer-region single.
- **Teaching / fairness:** Move the reasoning to the interior while retaining a recognizable opening.

### Level 249 — Two Lines, Two Columns — Uneven Shores

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Medium / hard · practice.
- **Layout idea:** Author a fresh connected-region partition: use two opposing edge regions with deliberately different depths. Focus attention on the deeper edge region.
- **Intended solve:** Two separated rows form a pair whose exclusions cross the middle of the board.
- **Teaching / fairness:** Compare clues on opposite sides; either valid deduction order is acceptable.

### Level 250 — Two Lines, Two Columns — Open Courtyard

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Medium / hard · practice.
- **Layout idea:** Author a fresh connected-region partition: place a broad connected region around two clearly separated compact neighbors. Focus attention on the space between the compact regions.
- **Intended solve:** Use a line pair followed by a straightforward color reservation.
- **Teaching / fairness:** Checkpoint: confirm the skill without introducing a new rule.

### Level 251 — Two Lines, Two Columns — Distant Partners

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Medium / hard · integration.
- **Layout idea:** Author a fresh connected-region partition: separate the two important shapes across the board while their candidate lines overlap. Focus attention on the shared candidate lines.
- **Intended solve:** The two paired rows are far apart and have different colored compositions.
- **Teaching / fairness:** Increase scanning distance while keeping the logical relationship explicit.

### Level 252 — Two Lines, Two Columns — Turned Key

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Medium / hard · integration.
- **Layout idea:** Author a fresh connected-region partition: orient the key clue horizontally while the surrounding useful deduction is vertical. Focus attention on the perpendicular line.
- **Intended solve:** Use the transpose: two columns whose candidates are confined to two rows.
- **Teaching / fairness:** Change axis and clue orientation; use an independently authored partition.

### Level 253 — Two Lines, Two Columns — Three Corners

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Medium / hard · integration.
- **Layout idea:** Author a fresh connected-region partition: use compact regions near three corners and a connected middle region. Focus attention on the corner with the fewest candidates.
- **Intended solve:** Compare a region-row pair and a row-column pair on one board.
- **Teaching / fairness:** Offer several plausible-looking shapes, but keep the decisive candidate relationship explainable.

### Level 254 — Two Lines, Two Columns — Narrow Waist

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Medium / hard · integration.
- **Layout idea:** Author a fresh connected-region partition: create a connected region with a one-cell-wide neck joining two wider parts. Focus attention on the candidates on either side of the neck.
- **Intended solve:** Candidate sets have gaps but still share exactly the same two columns.
- **Teaching / fairness:** Distinguish connected region shape from live candidate positions; never treat eliminated cells as walls.

### Level 255 — Two Lines, Two Columns — Soft Landing

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Recovery · easier than nearby levels.
- **Layout idea:** Author a fresh connected-region partition: use uncomplicated rectangular pieces with one offset boundary and an obvious entry clue. Focus attention on the clean entry clue.
- **Intended solve:** Return to a visible, compact line pair as relief.
- **Teaching / fairness:** Recovery level: one obvious opening and a shorter finish.

### Level 256 — Two Lines, Two Columns — Nested Elbows

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Medium / hard · integration.
- **Layout idea:** Author a fresh connected-region partition: use two interlocking connected L-shaped regions with a third region outside them. Focus attention on the inner elbow.
- **Intended solve:** A line pair creates a region single, then an all-candidate exclusion.
- **Teaching / fairness:** Combine the chapter technique with one previously learned deduction.

### Level 257 — Two Lines, Two Columns — Broken Balance

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Medium / hard · integration.
- **Layout idea:** Author a fresh connected-region partition: make two sides nearly balanced but add one deliberate region-boundary offset. Focus attention on the asymmetric offset.
- **Intended solve:** A small asymmetry creates the last exclusion needed for the pair.
- **Teaching / fairness:** Use a visible asymmetry; avoid color similarity as the source of difficulty.

### Level 258 — Two Lines, Two Columns — Many Borders

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Medium / hard · integration.
- **Layout idea:** Author a fresh connected-region partition: let several regions meet near one useful candidate, keeping their outlines readable. Focus attention on the meeting of boundaries.
- **Intended solve:** Apply a pair even though several different regions meet in both rows.
- **Teaching / fairness:** Add an extra interaction, but preserve thick readable region boundaries.

### Level 259 — Two Lines, Two Columns — Long Return

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Medium / hard · integration.
- **Layout idea:** Author a fresh connected-region partition: extend the important region from an edge into the interior and back along a different row. Focus attention on the region’s interior endpoint.
- **Intended solve:** Use a line pair to simplify both endpoints of a long connected region.
- **Teaching / fairness:** Rehearsal: combine two established techniques with clear intermediate progress.

### Level 260 — Two Lines, Two Columns — Chapter Crown

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Medium / hard · chapter finale.
- **Layout idea:** Author a fresh connected-region partition: combine an edge clue, an interior interaction, and a clear final region. Focus attention on the link between edge and interior.
- **Intended solve:** Finish with a line pair, a color pair, and local-touch deductions.
- **Teaching / fairness:** Chapter finale: demonstrate mastery, then finish through rewarding forced placements.

## Chapter 14 — Across the Boundaries

A queen candidate is excluded because every option in another region conflicts with it. Look across region borders using row, column, color, and local-touch constraints together.

### Level 261 — Across the Boundaries — Corner Seed

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Medium / hard · introduction.
- **Layout idea:** Author a fresh connected-region partition: place the key region in the upper-left corner, with a short connected arm along one edge. Focus attention on the upper-left neighborhood.
- **Intended solve:** A target across a corner boundary conflicts with every candidate of a neighboring color.
- **Teaching / fairness:** Introduce this chapter’s technique with a clear candidate set; an optional hint names the key region or line.

### Level 262 — Across the Boundaries — Bottom Anchor

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Medium / hard · introduction.
- **Layout idea:** Author a fresh connected-region partition: put the key shape against the bottom edge and leave an open-looking region above it. Focus attention on the bottom two rows.
- **Intended solve:** A lower border interaction removes a candidate from a region above it.
- **Teaching / fairness:** Repeat the technique in a different location; keep the consequence close to the clue.

### Level 263 — Across the Boundaries — Left Gate

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Medium / hard · introduction.
- **Layout idea:** Author a fresh connected-region partition: use a narrow left-edge region beside a larger region extending inward. Focus attention on the leftmost columns.
- **Intended solve:** A left-edge region excludes an interior target through a mixture of row and touch conflicts.
- **Teaching / fairness:** Use a clean vertical arrangement; include one direct deduction after the main step.

### Level 264 — Across the Boundaries — Right Gate

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Medium / hard · introduction.
- **Layout idea:** Author a fresh connected-region partition: use a stepped right-edge region with one inward extension. Focus attention on the rightmost columns.
- **Intended solve:** A right-side candidate set excludes a target through column and color conflicts.
- **Teaching / fairness:** Use an unequal counterpart rather than a simple reflected duplicate of an earlier board.

### Level 265 — Across the Boundaries — Clear Skyline

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Recovery · easier than nearby levels.
- **Layout idea:** Author a fresh connected-region partition: use broad, clean bands with one small bend; keep the opening clue visually prominent. Focus attention on the top half of the board.
- **Intended solve:** Use one clear cross-boundary deduction and several easy singles.
- **Teaching / fairness:** Recovery level: simplify the opening and shorten the deduction chain.

### Level 266 — Across the Boundaries — Offset Steps

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Medium / hard · practice.
- **Layout idea:** Author a fresh connected-region partition: arrange connected staircase boundaries with unequal step lengths. Focus attention on the staircase’s first inward turn.
- **Intended solve:** A stepped boundary leaves candidates whose combined conflicts cover one outside square.
- **Teaching / fairness:** Add one preparatory exclusion before the chapter’s main technique.

### Level 267 — Across the Boundaries — Bent Ribbon

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Medium / hard · practice.
- **Layout idea:** Author a fresh connected-region partition: give one region a short connected L-shaped ribbon and its neighbor a complementary bend. Focus attention on the elbow of the ribbon.
- **Intended solve:** Two elbows interact even though no single candidate supplies all the exclusions.
- **Teaching / fairness:** Keep connected bends readable; the hint explains candidate sets rather than color area.

### Level 268 — Across the Boundaries — Central Window

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Medium / hard · practice.
- **Layout idea:** Author a fresh connected-region partition: put a compact region near the center with connected neighbors on different sides. Focus attention on the central boundary.
- **Intended solve:** At a central window, compare all candidates rather than just adjacent colored cells.
- **Teaching / fairness:** Move the reasoning to the interior while retaining a recognizable opening.

### Level 269 — Across the Boundaries — Uneven Shores

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Medium / hard · practice.
- **Layout idea:** Author a fresh connected-region partition: use two opposing edge regions with deliberately different depths. Focus attention on the deeper edge region.
- **Intended solve:** Opposite boundary shapes restrict one another through shared lines.
- **Teaching / fairness:** Compare clues on opposite sides; either valid deduction order is acceptable.

### Level 270 — Across the Boundaries — Open Courtyard

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Medium / hard · practice.
- **Layout idea:** Author a fresh connected-region partition: place a broad connected region around two clearly separated compact neighbors. Focus attention on the space between the compact regions.
- **Intended solve:** Use a pair reservation to make a boundary deduction available.
- **Teaching / fairness:** Checkpoint: confirm the skill without introducing a new rule.

### Level 271 — Across the Boundaries — Distant Partners

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Medium / hard · integration.
- **Layout idea:** Author a fresh connected-region partition: separate the two important shapes across the board while their candidate lines overlap. Focus attention on the shared candidate lines.
- **Intended solve:** A faraway region constrains a target through column conflict, while a nearer candidate uses touching.
- **Teaching / fairness:** Increase scanning distance while keeping the logical relationship explicit.

### Level 272 — Across the Boundaries — Turned Key

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Medium / hard · integration.
- **Layout idea:** Author a fresh connected-region partition: orient the key clue horizontally while the surrounding useful deduction is vertical. Focus attention on the perpendicular line.
- **Intended solve:** Transpose a mixed row/touch boundary deduction into column/touch reasoning.
- **Teaching / fairness:** Change axis and clue orientation; use an independently authored partition.

### Level 273 — Across the Boundaries — Three Corners

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Medium / hard · integration.
- **Layout idea:** Author a fresh connected-region partition: use compact regions near three corners and a connected middle region. Focus attention on the corner with the fewest candidates.
- **Intended solve:** Two boundary deductions trim a third region from opposite sides.
- **Teaching / fairness:** Offer several plausible-looking shapes, but keep the decisive candidate relationship explainable.

### Level 274 — Across the Boundaries — Narrow Waist

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Medium / hard · integration.
- **Layout idea:** Author a fresh connected-region partition: create a connected region with a one-cell-wide neck joining two wider parts. Focus attention on the candidates on either side of the neck.
- **Intended solve:** The connected neck of a region lies between candidate pockets; exclude an outside target, not the neck itself.
- **Teaching / fairness:** Distinguish connected region shape from live candidate positions; never treat eliminated cells as walls.

### Level 275 — Across the Boundaries — Soft Landing

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Recovery · easier than nearby levels.
- **Layout idea:** Author a fresh connected-region partition: use uncomplicated rectangular pieces with one offset boundary and an obvious entry clue. Focus attention on the clean entry clue.
- **Intended solve:** Use a short two-candidate boundary example as relief.
- **Teaching / fairness:** Recovery level: one obvious opening and a shorter finish.

### Level 276 — Across the Boundaries — Nested Elbows

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Medium / hard · integration.
- **Layout idea:** Author a fresh connected-region partition: use two interlocking connected L-shaped regions with a third region outside them. Focus attention on the inner elbow.
- **Intended solve:** A boundary deduction reveals a lock that reveals a second boundary deduction.
- **Teaching / fairness:** Combine the chapter technique with one previously learned deduction.

### Level 277 — Across the Boundaries — Broken Balance

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Medium / hard · integration.
- **Layout idea:** Author a fresh connected-region partition: make two sides nearly balanced but add one deliberate region-boundary offset. Focus attention on the asymmetric offset.
- **Intended solve:** An offset changes one candidate’s conflict and prevents a false exclusion.
- **Teaching / fairness:** Use a visible asymmetry; avoid color similarity as the source of difficulty.

### Level 278 — Across the Boundaries — Many Borders

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Medium / hard · integration.
- **Layout idea:** Author a fresh connected-region partition: let several regions meet near one useful candidate, keeping their outlines readable. Focus attention on the meeting of boundaries.
- **Intended solve:** One target at a multi-region junction conflicts with every option of exactly one required queen.
- **Teaching / fairness:** Add an extra interaction, but preserve thick readable region boundaries.

### Level 279 — Across the Boundaries — Long Return

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Medium / hard · integration.
- **Layout idea:** Author a fresh connected-region partition: extend the important region from an edge into the interior and back along a different row. Focus attention on the region’s interior endpoint.
- **Intended solve:** A returning region provides conflicts at both endpoints against the same target.
- **Teaching / fairness:** Rehearsal: combine two established techniques with clear intermediate progress.

### Level 280 — Across the Boundaries — Chapter Crown

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Medium / hard · chapter finale.
- **Layout idea:** Author a fresh connected-region partition: combine an edge clue, an interior interaction, and a clear final region. Focus attention on the link between edge and interior.
- **Intended solve:** Finish with boundary coverage, a region pair, and a clean placement chain.
- **Teaching / fairness:** Chapter finale: demonstrate mastery, then finish through rewarding forced placements.

## Chapter 15 — Almost a Mirror

A small asymmetry changes the candidate relationships on an otherwise balanced board. Read the actual cells instead of assuming a mirrored solution.

### Level 281 — Almost a Mirror — Corner Seed

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Medium / hard · introduction.
- **Layout idea:** Author a fresh connected-region partition: place the key region in the upper-left corner, with a short connected arm along one edge. Focus attention on the upper-left neighborhood.
- **Intended solve:** A corner offset confines one color to a line while its apparent mirror remains unconfined.
- **Teaching / fairness:** Introduce this chapter’s technique with a clear candidate set; an optional hint names the key region or line.

### Level 282 — Almost a Mirror — Bottom Anchor

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Medium / hard · introduction.
- **Layout idea:** Author a fresh connected-region partition: put the key shape against the bottom edge and leave an open-looking region above it. Focus attention on the bottom two rows.
- **Intended solve:** A bottom-side extension changes which of two shapes can create the opening lock.
- **Teaching / fairness:** Repeat the technique in a different location; keep the consequence close to the clue.

### Level 283 — Almost a Mirror — Left Gate

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Medium / hard · introduction.
- **Layout idea:** Author a fresh connected-region partition: use a narrow left-edge region beside a larger region extending inward. Focus attention on the leftmost columns.
- **Intended solve:** One extra left-side cell prevents a tempting but invalid pair; find the valid pair elsewhere.
- **Teaching / fairness:** Use a clean vertical arrangement; include one direct deduction after the main step.

### Level 284 — Almost a Mirror — Right Gate

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Medium / hard · introduction.
- **Layout idea:** Author a fresh connected-region partition: use a stepped right-edge region with one inward extension. Focus attention on the rightmost columns.
- **Intended solve:** A right-side notch makes a shared-touch deduction possible on only one side.
- **Teaching / fairness:** Use an unequal counterpart rather than a simple reflected duplicate of an earlier board.

### Level 285 — Almost a Mirror — Clear Skyline

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Recovery · easier than nearby levels.
- **Layout idea:** Author a fresh connected-region partition: use broad, clean bands with one small bend; keep the opening clue visually prominent. Focus attention on the top half of the board.
- **Intended solve:** Use a large, visible asymmetry and a short chain as relief.
- **Teaching / fairness:** Recovery level: simplify the opening and shorten the deduction chain.

### Level 286 — Almost a Mirror — Offset Steps

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Medium / hard · practice.
- **Layout idea:** Author a fresh connected-region partition: arrange connected staircase boundaries with unequal step lengths. Focus attention on the staircase’s first inward turn.
- **Intended solve:** Unequal staircase lengths produce different candidate-row sets.
- **Teaching / fairness:** Add one preparatory exclusion before the chapter’s main technique.

### Level 287 — Almost a Mirror — Bent Ribbon

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Medium / hard · practice.
- **Layout idea:** Author a fresh connected-region partition: give one region a short connected L-shaped ribbon and its neighbor a complementary bend. Focus attention on the elbow of the ribbon.
- **Intended solve:** Two similar elbows differ in one live candidate, so only one reserves a line.
- **Teaching / fairness:** Keep connected bends readable; the hint explains candidate sets rather than color area.

### Level 288 — Almost a Mirror — Central Window

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Medium / hard · practice.
- **Layout idea:** Author a fresh connected-region partition: put a compact region near the center with connected neighbors on different sides. Focus attention on the central boundary.
- **Intended solve:** A center-adjacent cell breaks a visually balanced two-way choice.
- **Teaching / fairness:** Move the reasoning to the interior while retaining a recognizable opening.

### Level 289 — Almost a Mirror — Uneven Shores

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Medium / hard · practice.
- **Layout idea:** Author a fresh connected-region partition: use two opposing edge regions with deliberately different depths. Focus attention on the deeper edge region.
- **Intended solve:** Different edge depths make one opposing region solve before the other.
- **Teaching / fairness:** Compare clues on opposite sides; either valid deduction order is acceptable.

### Level 290 — Almost a Mirror — Open Courtyard

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Medium / hard · practice.
- **Layout idea:** Author a fresh connected-region partition: place a broad connected region around two clearly separated compact neighbors. Focus attention on the space between the compact regions.
- **Intended solve:** Recognize the correct starter from an obvious asymmetry for the checkpoint.
- **Teaching / fairness:** Checkpoint: confirm the skill without introducing a new rule.

### Level 291 — Almost a Mirror — Distant Partners

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Medium / hard · integration.
- **Layout idea:** Author a fresh connected-region partition: separate the two important shapes across the board while their candidate lines overlap. Focus attention on the shared candidate lines.
- **Intended solve:** Two distant similar regions reserve different line sets because of one boundary shift.
- **Teaching / fairness:** Increase scanning distance while keeping the logical relationship explicit.

### Level 292 — Almost a Mirror — Turned Key

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Medium / hard · integration.
- **Layout idea:** Author a fresh connected-region partition: orient the key clue horizontally while the surrounding useful deduction is vertical. Focus attention on the perpendicular line.
- **Intended solve:** A horizontal/vertical near-symmetry hides different logical relationships.
- **Teaching / fairness:** Change axis and clue orientation; use an independently authored partition.

### Level 293 — Almost a Mirror — Three Corners

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Medium / hard · integration.
- **Layout idea:** Author a fresh connected-region partition: use compact regions near three corners and a connected middle region. Focus attention on the corner with the fewest candidates.
- **Intended solve:** Three corner shapes look alike but only one has a valid all-candidate exclusion.
- **Teaching / fairness:** Offer several plausible-looking shapes, but keep the decisive candidate relationship explainable.

### Level 294 — Almost a Mirror — Narrow Waist

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Medium / hard · integration.
- **Layout idea:** Author a fresh connected-region partition: create a connected region with a one-cell-wide neck joining two wider parts. Focus attention on the candidates on either side of the neck.
- **Intended solve:** Two lobed regions have different neck positions and different live candidate sets.
- **Teaching / fairness:** Distinguish connected region shape from live candidate positions; never treat eliminated cells as walls.

### Level 295 — Almost a Mirror — Soft Landing

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Recovery · easier than nearby levels.
- **Layout idea:** Author a fresh connected-region partition: use uncomplicated rectangular pieces with one offset boundary and an obvious entry clue. Focus attention on the clean entry clue.
- **Intended solve:** Return to a plainly visible broken-symmetry clue as relief.
- **Teaching / fairness:** Recovery level: one obvious opening and a shorter finish.

### Level 296 — Almost a Mirror — Nested Elbows

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Medium / hard · integration.
- **Layout idea:** Author a fresh connected-region partition: use two interlocking connected L-shaped regions with a third region outside them. Focus attention on the inner elbow.
- **Intended solve:** An asymmetry creates a pair, which starts a longer chain.
- **Teaching / fairness:** Combine the chapter technique with one previously learned deduction.

### Level 297 — Almost a Mirror — Broken Balance

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Medium / hard · integration.
- **Layout idea:** Author a fresh connected-region partition: make two sides nearly balanced but add one deliberate region-boundary offset. Focus attention on the asymmetric offset.
- **Intended solve:** Use one deliberate offset to change which side can force the first queen.
- **Teaching / fairness:** Use a visible asymmetry; avoid color similarity as the source of difficulty.

### Level 298 — Almost a Mirror — Many Borders

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Medium / hard · integration.
- **Layout idea:** Author a fresh connected-region partition: let several regions meet near one useful candidate, keeping their outlines readable. Focus attention on the meeting of boundaries.
- **Intended solve:** A central junction looks balanced until one region’s candidate is removed.
- **Teaching / fairness:** Add an extra interaction, but preserve thick readable region boundaries.

### Level 299 — Almost a Mirror — Long Return

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Medium / hard · integration.
- **Layout idea:** Author a fresh connected-region partition: extend the important region from an edge into the interior and back along a different row. Focus attention on the region’s interior endpoint.
- **Intended solve:** An extra endpoint candidate prevents an invalid reservation in a long returning region.
- **Teaching / fairness:** Rehearsal: combine two established techniques with clear intermediate progress.

### Level 300 — Almost a Mirror — Chapter Crown

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Medium / hard · chapter finale.
- **Layout idea:** Author a fresh connected-region partition: combine an edge clue, an interior interaction, and a clear final region. Focus attention on the link between edge and interior.
- **Intended solve:** Finish with a small asymmetry unlocking a clear sequence of known deductions.
- **Teaching / fairness:** Chapter finale: demonstrate mastery, then finish through rewarding forced placements.

## Chapter 16 — No Tiny Shortcuts

Create the first forced queen using reservations rather than a one-cell region. Every region starts with at least three cells; avoid artificial starting clues.

### Level 301 — No Tiny Shortcuts — Corner Seed

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Hard · introduction.
- **Layout idea:** Author a fresh connected-region partition: place the key region in the upper-left corner, with a short connected arm along one edge. Focus attention on the upper-left neighborhood.
- **Intended solve:** Start without one-cell regions; a corner color-to-line reservation supplies the first progress.
- **Teaching / fairness:** Introduce this chapter’s technique with a clear candidate set; an optional hint names the key region or line.

### Level 302 — No Tiny Shortcuts — Bottom Anchor

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Hard · introduction.
- **Layout idea:** Author a fresh connected-region partition: put the key shape against the bottom edge and leave an open-looking region above it. Focus attention on the bottom two rows.
- **Intended solve:** A lower candidate pair creates a shared-touch elimination before any queen is placed.
- **Teaching / fairness:** Repeat the technique in a different location; keep the consequence close to the clue.

### Level 303 — No Tiny Shortcuts — Left Gate

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Hard · introduction.
- **Layout idea:** Author a fresh connected-region partition: use a narrow left-edge region beside a larger region extending inward. Focus attention on the leftmost columns.
- **Intended solve:** A left-edge line-to-color lock opens the board without a tiny starter.
- **Teaching / fairness:** Use a clean vertical arrangement; include one direct deduction after the main step.

### Level 304 — No Tiny Shortcuts — Right Gate

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Hard · introduction.
- **Layout idea:** Author a fresh connected-region partition: use a stepped right-edge region with one inward extension. Focus attention on the rightmost columns.
- **Intended solve:** A right-edge reservation narrows an interior region to a single.
- **Teaching / fairness:** Use an unequal counterpart rather than a simple reflected duplicate of an earlier board.

### Level 305 — No Tiny Shortcuts — Clear Skyline

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Recovery · easier than nearby levels.
- **Layout idea:** Author a fresh connected-region partition: use broad, clean bands with one small bend; keep the opening clue visually prominent. Focus attention on the top half of the board.
- **Intended solve:** Use broad rectangular regions and one obvious reservation as relief.
- **Teaching / fairness:** Recovery level: simplify the opening and shorten the deduction chain.

### Level 306 — No Tiny Shortcuts — Offset Steps

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Hard · practice.
- **Layout idea:** Author a fresh connected-region partition: arrange connected staircase boundaries with unequal step lengths. Focus attention on the staircase’s first inward turn.
- **Intended solve:** Two stair-shaped regions create a row pair after one direct candidate exclusion.
- **Teaching / fairness:** Add one preparatory exclusion before the chapter’s main technique.

### Level 307 — No Tiny Shortcuts — Bent Ribbon

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Hard · practice.
- **Layout idea:** Author a fresh connected-region partition: give one region a short connected L-shaped ribbon and its neighbor a complementary bend. Focus attention on the elbow of the ribbon.
- **Intended solve:** Elbows create a column pair; no color starts with fewer than three cells.
- **Teaching / fairness:** Keep connected bends readable; the hint explains candidate sets rather than color area.

### Level 308 — No Tiny Shortcuts — Central Window

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Hard · practice.
- **Layout idea:** Author a fresh connected-region partition: put a compact region near the center with connected neighbors on different sides. Focus attention on the central boundary.
- **Intended solve:** A central all-candidate exclusion provides the first forced queen.
- **Teaching / fairness:** Move the reasoning to the interior while retaining a recognizable opening.

### Level 309 — No Tiny Shortcuts — Uneven Shores

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Hard · practice.
- **Layout idea:** Author a fresh connected-region partition: use two opposing edge regions with deliberately different depths. Focus attention on the deeper edge region.
- **Intended solve:** Two edge locks jointly create the opening single.
- **Teaching / fairness:** Compare clues on opposite sides; either valid deduction order is acceptable.

### Level 310 — No Tiny Shortcuts — Open Courtyard

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Hard · practice.
- **Layout idea:** Author a fresh connected-region partition: place a broad connected region around two clearly separated compact neighbors. Focus attention on the space between the compact regions.
- **Intended solve:** Require one reservation and one neighbor exclusion before the first queen.
- **Teaching / fairness:** Checkpoint: confirm the skill without introducing a new rule.

### Level 311 — No Tiny Shortcuts — Distant Partners

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Hard · integration.
- **Layout idea:** Author a fresh connected-region partition: separate the two important shapes across the board while their candidate lines overlap. Focus attention on the shared candidate lines.
- **Intended solve:** Distant candidate sets create an opening pair without compact starter regions.
- **Teaching / fairness:** Increase scanning distance while keeping the logical relationship explicit.

### Level 312 — No Tiny Shortcuts — Turned Key

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Hard · integration.
- **Layout idea:** Author a fresh connected-region partition: orient the key clue horizontally while the surrounding useful deduction is vertical. Focus attention on the perpendicular line.
- **Intended solve:** Alternate a horizontal lock and vertical lock to reveal the first single.
- **Teaching / fairness:** Change axis and clue orientation; use an independently authored partition.

### Level 313 — No Tiny Shortcuts — Three Corners

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Hard · integration.
- **Layout idea:** Author a fresh connected-region partition: use compact regions near three corners and a connected middle region. Focus attention on the corner with the fewest candidates.
- **Intended solve:** Corner regions remain broad; use their candidate-line relationships rather than area.
- **Teaching / fairness:** Offer several plausible-looking shapes, but keep the decisive candidate relationship explainable.

### Level 314 — No Tiny Shortcuts — Narrow Waist

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Hard · integration.
- **Layout idea:** Author a fresh connected-region partition: create a connected region with a one-cell-wide neck joining two wider parts. Focus attention on the candidates on either side of the neck.
- **Intended solve:** A connected waist-shaped region is narrowed by line reservation, not its neck’s size.
- **Teaching / fairness:** Distinguish connected region shape from live candidate positions; never treat eliminated cells as walls.

### Level 315 — No Tiny Shortcuts — Soft Landing

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Recovery · easier than nearby levels.
- **Layout idea:** Author a fresh connected-region partition: use uncomplicated rectangular pieces with one offset boundary and an obvious entry clue. Focus attention on the clean entry clue.
- **Intended solve:** Offer a large, clear line reservation and an easy finish as relief.
- **Teaching / fairness:** Recovery level: one obvious opening and a shorter finish.

### Level 316 — No Tiny Shortcuts — Nested Elbows

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Hard · integration.
- **Layout idea:** Author a fresh connected-region partition: use two interlocking connected L-shaped regions with a third region outside them. Focus attention on the inner elbow.
- **Intended solve:** A pair creates a lock, then a shared-touch exclusion, then the opening queen.
- **Teaching / fairness:** Combine the chapter technique with one previously learned deduction.

### Level 317 — No Tiny Shortcuts — Broken Balance

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Hard · integration.
- **Layout idea:** Author a fresh connected-region partition: make two sides nearly balanced but add one deliberate region-boundary offset. Focus attention on the asymmetric offset.
- **Intended solve:** One visible asymmetry exposes the initial reservation.
- **Teaching / fairness:** Use a visible asymmetry; avoid color similarity as the source of difficulty.

### Level 318 — No Tiny Shortcuts — Many Borders

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Hard · integration.
- **Layout idea:** Author a fresh connected-region partition: let several regions meet near one useful candidate, keeping their outlines readable. Focus attention on the meeting of boundaries.
- **Intended solve:** At a junction, find the required queen whose candidates cover the target’s conflicts.
- **Teaching / fairness:** Add an extra interaction, but preserve thick readable region boundaries.

### Level 319 — No Tiny Shortcuts — Long Return

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Hard · integration.
- **Layout idea:** Author a fresh connected-region partition: extend the important region from an edge into the interior and back along a different row. Focus attention on the region’s interior endpoint.
- **Intended solve:** Two endpoints of one region support an opening reservation elsewhere.
- **Teaching / fairness:** Rehearsal: combine two established techniques with clear intermediate progress.

### Level 320 — No Tiny Shortcuts — Chapter Crown

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Hard · chapter finale.
- **Layout idea:** Author a fresh connected-region partition: combine an edge clue, an interior interaction, and a clear final region. Focus attention on the link between edge and interior.
- **Intended solve:** Finish with no singleton regions and a complete explainable opening chain.
- **Teaching / fairness:** Chapter finale: demonstrate mastery, then finish through rewarding forced placements.

## Chapter 17 — Three Colors, Three Rows

Three regions confined to three rows reserve that set of rows. The reasoning counts required queens and available rows, with no branching.

### Level 321 — Three Colors, Three Rows — Corner Seed

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Hard · introduction.
- **Layout idea:** Author a fresh connected-region partition: place the key region in the upper-left corner, with a short connected arm along one edge. Focus attention on the upper-left neighborhood.
- **Intended solve:** Three regions have candidates only in three rows; remove an outside color from those rows.
- **Teaching / fairness:** Introduce this chapter’s technique with a clear candidate set; an optional hint names the key region or line.

### Level 322 — Three Colors, Three Rows — Bottom Anchor

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Hard · introduction.
- **Layout idea:** Author a fresh connected-region partition: put the key shape against the bottom edge and leave an open-looking region above it. Focus attention on the bottom two rows.
- **Intended solve:** A lower trio reserves three rows and opens a queen above it.
- **Teaching / fairness:** Repeat the technique in a different location; keep the consequence close to the clue.

### Level 323 — Three Colors, Three Rows — Left Gate

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Hard · introduction.
- **Layout idea:** Author a fresh connected-region partition: use a narrow left-edge region beside a larger region extending inward. Focus attention on the leftmost columns.
- **Intended solve:** Three left-side shapes share a three-row set despite different outlines.
- **Teaching / fairness:** Use a clean vertical arrangement; include one direct deduction after the main step.

### Level 324 — Three Colors, Three Rows — Right Gate

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Hard · introduction.
- **Layout idea:** Author a fresh connected-region partition: use a stepped right-edge region with one inward extension. Focus attention on the rightmost columns.
- **Intended solve:** An unequal right-side trio supplies the same three-row reservation.
- **Teaching / fairness:** Use an unequal counterpart rather than a simple reflected duplicate of an earlier board.

### Level 325 — Three Colors, Three Rows — Clear Skyline

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Recovery · easier than nearby levels.
- **Layout idea:** Author a fresh connected-region partition: use broad, clean bands with one small bend; keep the opening clue visually prominent. Focus attention on the top half of the board.
- **Intended solve:** Use a clearly visible triple followed by singles as relief.
- **Teaching / fairness:** Recovery level: simplify the opening and shorten the deduction chain.

### Level 326 — Three Colors, Three Rows — Offset Steps

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Hard · practice.
- **Layout idea:** Author a fresh connected-region partition: arrange connected staircase boundaries with unequal step lengths. Focus attention on the staircase’s first inward turn.
- **Intended solve:** Stepped regions become a triple after a familiar pair exclusion.
- **Teaching / fairness:** Add one preparatory exclusion before the chapter’s main technique.

### Level 327 — Three Colors, Three Rows — Bent Ribbon

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Hard · practice.
- **Layout idea:** Author a fresh connected-region partition: give one region a short connected L-shaped ribbon and its neighbor a complementary bend. Focus attention on the elbow of the ribbon.
- **Intended solve:** Two elbows and a compact third region jointly reserve three rows.
- **Teaching / fairness:** Keep connected bends readable; the hint explains candidate sets rather than color area.

### Level 328 — Three Colors, Three Rows — Central Window

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Hard · practice.
- **Layout idea:** Author a fresh connected-region partition: put a compact region near the center with connected neighbors on different sides. Focus attention on the central boundary.
- **Intended solve:** A central triple opens an edge single.
- **Teaching / fairness:** Move the reasoning to the interior while retaining a recognizable opening.

### Level 329 — Three Colors, Three Rows — Uneven Shores

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Hard · practice.
- **Layout idea:** Author a fresh connected-region partition: use two opposing edge regions with deliberately different depths. Focus attention on the deeper edge region.
- **Intended solve:** Three widely separated colors jointly occupy the same three possible rows.
- **Teaching / fairness:** Compare clues on opposite sides; either valid deduction order is acceptable.

### Level 330 — Three Colors, Three Rows — Open Courtyard

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Hard · practice.
- **Layout idea:** Author a fresh connected-region partition: place a broad connected region around two clearly separated compact neighbors. Focus attention on the space between the compact regions.
- **Intended solve:** Use one triple and a straightforward color lock for the checkpoint.
- **Teaching / fairness:** Checkpoint: confirm the skill without introducing a new rule.

### Level 331 — Three Colors, Three Rows — Distant Partners

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Hard · integration.
- **Layout idea:** Author a fresh connected-region partition: separate the two important shapes across the board while their candidate lines overlap. Focus attention on the shared candidate lines.
- **Intended solve:** Separated candidate pockets form a triple when their row union is counted.
- **Teaching / fairness:** Increase scanning distance while keeping the logical relationship explicit.

### Level 332 — Three Colors, Three Rows — Turned Key

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Hard · integration.
- **Layout idea:** Author a fresh connected-region partition: orient the key clue horizontally while the surrounding useful deduction is vertical. Focus attention on the perpendicular line.
- **Intended solve:** An initial column lock removes the extra row that prevents the triple.
- **Teaching / fairness:** Change axis and clue orientation; use an independently authored partition.

### Level 333 — Three Colors, Three Rows — Three Corners

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Hard · integration.
- **Layout idea:** Author a fresh connected-region partition: use compact regions near three corners and a connected middle region. Focus attention on the corner with the fewest candidates.
- **Intended solve:** Find the valid three-region set among four corner-adjacent possibilities.
- **Teaching / fairness:** Offer several plausible-looking shapes, but keep the decisive candidate relationship explainable.

### Level 334 — Three Colors, Three Rows — Narrow Waist

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Hard · integration.
- **Layout idea:** Author a fresh connected-region partition: create a connected region with a one-cell-wide neck joining two wider parts. Focus attention on the candidates on either side of the neck.
- **Intended solve:** Connected outlines span many rows; only live candidate rows belong to the triple.
- **Teaching / fairness:** Distinguish connected region shape from live candidate positions; never treat eliminated cells as walls.

### Level 335 — Three Colors, Three Rows — Soft Landing

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Recovery · easier than nearby levels.
- **Layout idea:** Author a fresh connected-region partition: use uncomplicated rectangular pieces with one offset boundary and an obvious entry clue. Focus attention on the clean entry clue.
- **Intended solve:** Return to three clean row-confined shapes as a recovery puzzle.
- **Teaching / fairness:** Recovery level: one obvious opening and a shorter finish.

### Level 336 — Three Colors, Three Rows — Nested Elbows

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Hard · integration.
- **Layout idea:** Author a fresh connected-region partition: use two interlocking connected L-shaped regions with a third region outside them. Focus attention on the inner elbow.
- **Intended solve:** A triple produces a pair in the remaining rows.
- **Teaching / fairness:** Combine the chapter technique with one previously learned deduction.

### Level 337 — Three Colors, Three Rows — Broken Balance

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Hard · integration.
- **Layout idea:** Author a fresh connected-region partition: make two sides nearly balanced but add one deliberate region-boundary offset. Focus attention on the asymmetric offset.
- **Intended solve:** An asymmetry removes one candidate and completes the three-row set.
- **Teaching / fairness:** Use a visible asymmetry; avoid color similarity as the source of difficulty.

### Level 338 — Three Colors, Three Rows — Many Borders

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Hard · integration.
- **Layout idea:** Author a fresh connected-region partition: let several regions meet near one useful candidate, keeping their outlines readable. Focus attention on the meeting of boundaries.
- **Intended solve:** The triple clears candidates from several central colors at once.
- **Teaching / fairness:** Add an extra interaction, but preserve thick readable region boundaries.

### Level 339 — Three Colors, Three Rows — Long Return

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Hard · integration.
- **Layout idea:** Author a fresh connected-region partition: extend the important region from an edge into the interior and back along a different row. Focus attention on the region’s interior endpoint.
- **Intended solve:** A long region belongs to the triple through two separated candidate pockets.
- **Teaching / fairness:** Rehearsal: combine two established techniques with clear intermediate progress.

### Level 340 — Three Colors, Three Rows — Chapter Crown

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Hard · chapter finale.
- **Layout idea:** Author a fresh connected-region partition: combine an edge clue, an interior interaction, and a clear final region. Focus attention on the link between edge and interior.
- **Intended solve:** Finish with a triple, a pair, and a final placement cascade.
- **Teaching / fairness:** Chapter finale: demonstrate mastery, then finish through rewarding forced placements.

## Chapter 18 — Three Colors, Three Columns

Three regions confined to three columns reserve that set of columns. The first useful exclusion lies outside the reserved column set.

### Level 341 — Three Colors, Three Columns — Corner Seed

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Hard · introduction.
- **Layout idea:** Author a fresh connected-region partition: place the key region in the upper-left corner, with a short connected arm along one edge. Focus attention on the upper-left neighborhood.
- **Intended solve:** Three regions have candidates only in three columns; reserve that set of columns.
- **Teaching / fairness:** Introduce this chapter’s technique with a clear candidate set; an optional hint names the key region or line.

### Level 342 — Three Colors, Three Columns — Bottom Anchor

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Hard · introduction.
- **Layout idea:** Author a fresh connected-region partition: put the key shape against the bottom edge and leave an open-looking region above it. Focus attention on the bottom two rows.
- **Intended solve:** A lower trio forces a queen near the top through its column reservation.
- **Teaching / fairness:** Repeat the technique in a different location; keep the consequence close to the clue.

### Level 343 — Three Colors, Three Columns — Left Gate

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Hard · introduction.
- **Layout idea:** Author a fresh connected-region partition: use a narrow left-edge region beside a larger region extending inward. Focus attention on the leftmost columns.
- **Intended solve:** Three left-side shapes share three live candidate columns.
- **Teaching / fairness:** Use a clean vertical arrangement; include one direct deduction after the main step.

### Level 344 — Three Colors, Three Columns — Right Gate

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Hard · introduction.
- **Layout idea:** Author a fresh connected-region partition: use a stepped right-edge region with one inward extension. Focus attention on the rightmost columns.
- **Intended solve:** A right-side trio removes candidates from a broad region elsewhere.
- **Teaching / fairness:** Use an unequal counterpart rather than a simple reflected duplicate of an earlier board.

### Level 345 — Three Colors, Three Columns — Clear Skyline

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Recovery · easier than nearby levels.
- **Layout idea:** Author a fresh connected-region partition: use broad, clean bands with one small bend; keep the opening clue visually prominent. Focus attention on the top half of the board.
- **Intended solve:** Use a clearly visible column triple and a short follow-up.
- **Teaching / fairness:** Recovery level: simplify the opening and shorten the deduction chain.

### Level 346 — Three Colors, Three Columns — Offset Steps

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Hard · practice.
- **Layout idea:** Author a fresh connected-region partition: arrange connected staircase boundaries with unequal step lengths. Focus attention on the staircase’s first inward turn.
- **Intended solve:** Stepped regions form a triple after one familiar row reservation.
- **Teaching / fairness:** Add one preparatory exclusion before the chapter’s main technique.

### Level 347 — Three Colors, Three Columns — Bent Ribbon

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Hard · practice.
- **Layout idea:** Author a fresh connected-region partition: give one region a short connected L-shaped ribbon and its neighbor a complementary bend. Focus attention on the elbow of the ribbon.
- **Intended solve:** Interlocking elbows and a third shape reserve three columns.
- **Teaching / fairness:** Keep connected bends readable; the hint explains candidate sets rather than color area.

### Level 348 — Three Colors, Three Columns — Central Window

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Hard · practice.
- **Layout idea:** Author a fresh connected-region partition: put a compact region near the center with connected neighbors on different sides. Focus attention on the central boundary.
- **Intended solve:** A central triple produces an outside region single.
- **Teaching / fairness:** Move the reasoning to the interior while retaining a recognizable opening.

### Level 349 — Three Colors, Three Columns — Uneven Shores

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Hard · practice.
- **Layout idea:** Author a fresh connected-region partition: use two opposing edge regions with deliberately different depths. Focus attention on the deeper edge region.
- **Intended solve:** Three separated edge regions jointly reserve the same three columns.
- **Teaching / fairness:** Compare clues on opposite sides; either valid deduction order is acceptable.

### Level 350 — Three Colors, Three Columns — Open Courtyard

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Hard · practice.
- **Layout idea:** Author a fresh connected-region partition: place a broad connected region around two clearly separated compact neighbors. Focus attention on the space between the compact regions.
- **Intended solve:** Use one column triple and one easy line-to-color lock.
- **Teaching / fairness:** Checkpoint: confirm the skill without introducing a new rule.

### Level 351 — Three Colors, Three Columns — Distant Partners

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Hard · integration.
- **Layout idea:** Author a fresh connected-region partition: separate the two important shapes across the board while their candidate lines overlap. Focus attention on the shared candidate lines.
- **Intended solve:** Count candidate columns across distant pockets rather than across region outlines.
- **Teaching / fairness:** Increase scanning distance while keeping the logical relationship explicit.

### Level 352 — Three Colors, Three Columns — Turned Key

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Hard · integration.
- **Layout idea:** Author a fresh connected-region partition: orient the key clue horizontally while the surrounding useful deduction is vertical. Focus attention on the perpendicular line.
- **Intended solve:** A row lock removes the fourth candidate column and completes the triple.
- **Teaching / fairness:** Change axis and clue orientation; use an independently authored partition.

### Level 353 — Three Colors, Three Columns — Three Corners

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Hard · integration.
- **Layout idea:** Author a fresh connected-region partition: use compact regions near three corners and a connected middle region. Focus attention on the corner with the fewest candidates.
- **Intended solve:** Find the valid trio among four visually compact regions.
- **Teaching / fairness:** Offer several plausible-looking shapes, but keep the decisive candidate relationship explainable.

### Level 354 — Three Colors, Three Columns — Narrow Waist

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Hard · integration.
- **Layout idea:** Author a fresh connected-region partition: create a connected region with a one-cell-wide neck joining two wider parts. Focus attention on the candidates on either side of the neck.
- **Intended solve:** One narrow connected shape contributes only two candidate columns to the three-column union.
- **Teaching / fairness:** Distinguish connected region shape from live candidate positions; never treat eliminated cells as walls.

### Level 355 — Three Colors, Three Columns — Soft Landing

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Recovery · easier than nearby levels.
- **Layout idea:** Author a fresh connected-region partition: use uncomplicated rectangular pieces with one offset boundary and an obvious entry clue. Focus attention on the clean entry clue.
- **Intended solve:** Offer three simple shapes and a prominent triple as relief.
- **Teaching / fairness:** Recovery level: one obvious opening and a shorter finish.

### Level 356 — Three Colors, Three Columns — Nested Elbows

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Hard · integration.
- **Layout idea:** Author a fresh connected-region partition: use two interlocking connected L-shaped regions with a third region outside them. Focus attention on the inner elbow.
- **Intended solve:** A column triple creates a row pair and then a queen.
- **Teaching / fairness:** Combine the chapter technique with one previously learned deduction.

### Level 357 — Three Colors, Three Columns — Broken Balance

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Hard · integration.
- **Layout idea:** Author a fresh connected-region partition: make two sides nearly balanced but add one deliberate region-boundary offset. Focus attention on the asymmetric offset.
- **Intended solve:** One asymmetric cell exclusion completes the triple.
- **Teaching / fairness:** Use a visible asymmetry; avoid color similarity as the source of difficulty.

### Level 358 — Three Colors, Three Columns — Many Borders

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Hard · integration.
- **Layout idea:** Author a fresh connected-region partition: let several regions meet near one useful candidate, keeping their outlines readable. Focus attention on the meeting of boundaries.
- **Intended solve:** The triple trims several colors meeting in the interior.
- **Teaching / fairness:** Add an extra interaction, but preserve thick readable region boundaries.

### Level 359 — Three Colors, Three Columns — Long Return

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Hard · integration.
- **Layout idea:** Author a fresh connected-region partition: extend the important region from an edge into the interior and back along a different row. Focus attention on the region’s interior endpoint.
- **Intended solve:** A returning region joins the triple through separated endpoints.
- **Teaching / fairness:** Rehearsal: combine two established techniques with clear intermediate progress.

### Level 360 — Three Colors, Three Columns — Chapter Crown

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Hard · chapter finale.
- **Layout idea:** Author a fresh connected-region partition: combine an edge clue, an interior interaction, and a clear final region. Focus attention on the link between edge and interior.
- **Intended solve:** Finish with a column triple, a row reservation, and local-touch deductions.
- **Teaching / fairness:** Chapter finale: demonstrate mastery, then finish through rewarding forced placements.

## Chapter 19 — Crossroads

Alternate region-line and line-line subset deductions. Each subset must be shown explicitly so the solving trace stays understandable.

### Level 361 — Crossroads — Corner Seed

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Hard · introduction.
- **Layout idea:** Author a fresh connected-region partition: place the key region in the upper-left corner, with a short connected arm along one edge. Focus attention on the upper-left neighborhood.
- **Intended solve:** A region-row pair exposes a row-column pair.
- **Teaching / fairness:** Introduce this chapter’s technique with a clear candidate set; an optional hint names the key region or line.

### Level 362 — Crossroads — Bottom Anchor

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Hard · introduction.
- **Layout idea:** Author a fresh connected-region partition: put the key shape against the bottom edge and leave an open-looking region above it. Focus attention on the bottom two rows.
- **Intended solve:** A lower region-column pair opens an upper row reservation.
- **Teaching / fairness:** Repeat the technique in a different location; keep the consequence close to the clue.

### Level 363 — Crossroads — Left Gate

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Hard · introduction.
- **Layout idea:** Author a fresh connected-region partition: use a narrow left-edge region beside a larger region extending inward. Focus attention on the leftmost columns.
- **Intended solve:** A line-to-color lock on the left reveals a region-row triple.
- **Teaching / fairness:** Use a clean vertical arrangement; include one direct deduction after the main step.

### Level 364 — Crossroads — Right Gate

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Hard · introduction.
- **Layout idea:** Author a fresh connected-region partition: use a stepped right-edge region with one inward extension. Focus attention on the rightmost columns.
- **Intended solve:** A right-side column triple reveals a region single on the left.
- **Teaching / fairness:** Use an unequal counterpart rather than a simple reflected duplicate of an earlier board.

### Level 365 — Crossroads — Clear Skyline

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Recovery · easier than nearby levels.
- **Layout idea:** Author a fresh connected-region partition: use broad, clean bands with one small bend; keep the opening clue visually prominent. Focus attention on the top half of the board.
- **Intended solve:** Use one familiar pair and direct follow-up moves as relief.
- **Teaching / fairness:** Recovery level: simplify the opening and shorten the deduction chain.

### Level 366 — Crossroads — Offset Steps

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Hard · practice.
- **Layout idea:** Author a fresh connected-region partition: arrange connected staircase boundaries with unequal step lengths. Focus attention on the staircase’s first inward turn.
- **Intended solve:** A stepped color lock completes a mixed subset reservation.
- **Teaching / fairness:** Add one preparatory exclusion before the chapter’s main technique.

### Level 367 — Crossroads — Bent Ribbon

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Hard · practice.
- **Layout idea:** Author a fresh connected-region partition: give one region a short connected L-shaped ribbon and its neighbor a complementary bend. Focus attention on the elbow of the ribbon.
- **Intended solve:** Two elbows reserve lines, exposing a line-line pair in the remaining area.
- **Teaching / fairness:** Keep connected bends readable; the hint explains candidate sets rather than color area.

### Level 368 — Crossroads — Central Window

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Hard · practice.
- **Layout idea:** Author a fresh connected-region partition: put a compact region near the center with connected neighbors on different sides. Focus attention on the central boundary.
- **Intended solve:** A central region triple leaves an edge row with one candidate color.
- **Teaching / fairness:** Move the reasoning to the interior while retaining a recognizable opening.

### Level 369 — Crossroads — Uneven Shores

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Hard · practice.
- **Layout idea:** Author a fresh connected-region partition: use two opposing edge regions with deliberately different depths. Focus attention on the deeper edge region.
- **Intended solve:** Opposing edge pairs produce a shared interior single.
- **Teaching / fairness:** Compare clues on opposite sides; either valid deduction order is acceptable.

### Level 370 — Crossroads — Open Courtyard

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Hard · practice.
- **Layout idea:** Author a fresh connected-region partition: place a broad connected region around two clearly separated compact neighbors. Focus attention on the space between the compact regions.
- **Intended solve:** Use two different subset types in a short checkpoint.
- **Teaching / fairness:** Checkpoint: confirm the skill without introducing a new rule.

### Level 371 — Crossroads — Distant Partners

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Hard · integration.
- **Layout idea:** Author a fresh connected-region partition: separate the two important shapes across the board while their candidate lines overlap. Focus attention on the shared candidate lines.
- **Intended solve:** A distant region pair affects a line pair on the opposite side.
- **Teaching / fairness:** Increase scanning distance while keeping the logical relationship explicit.

### Level 372 — Crossroads — Turned Key

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Hard · integration.
- **Layout idea:** Author a fresh connected-region partition: orient the key clue horizontally while the surrounding useful deduction is vertical. Focus attention on the perpendicular line.
- **Intended solve:** Alternate row-based and column-based subsets before placing a queen.
- **Teaching / fairness:** Change axis and clue orientation; use an independently authored partition.

### Level 373 — Crossroads — Three Corners

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Hard · integration.
- **Layout idea:** Author a fresh connected-region partition: use compact regions near three corners and a connected middle region. Focus attention on the corner with the fewest candidates.
- **Intended solve:** Choose the correct subset among three plausible corner relationships.
- **Teaching / fairness:** Offer several plausible-looking shapes, but keep the decisive candidate relationship explainable.

### Level 374 — Crossroads — Narrow Waist

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Hard · integration.
- **Layout idea:** Author a fresh connected-region partition: create a connected region with a one-cell-wide neck joining two wider parts. Focus attention on the candidates on either side of the neck.
- **Intended solve:** Count live candidates across a connected region’s two pockets before reserving lines.
- **Teaching / fairness:** Distinguish connected region shape from live candidate positions; never treat eliminated cells as walls.

### Level 375 — Crossroads — Soft Landing

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Recovery · easier than nearby levels.
- **Layout idea:** Author a fresh connected-region partition: use uncomplicated rectangular pieces with one offset boundary and an obvious entry clue. Focus attention on the clean entry clue.
- **Intended solve:** Return to an obvious pair-to-lock sequence as recovery.
- **Teaching / fairness:** Recovery level: one obvious opening and a shorter finish.

### Level 376 — Crossroads — Nested Elbows

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Hard · integration.
- **Layout idea:** Author a fresh connected-region partition: use two interlocking connected L-shaped regions with a third region outside them. Focus attention on the inner elbow.
- **Intended solve:** A triple creates a pair, which creates a region-to-line lock.
- **Teaching / fairness:** Combine the chapter technique with one previously learned deduction.

### Level 377 — Crossroads — Broken Balance

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Hard · integration.
- **Layout idea:** Author a fresh connected-region partition: make two sides nearly balanced but add one deliberate region-boundary offset. Focus attention on the asymmetric offset.
- **Intended solve:** Use an asymmetric candidate removal to reveal the second subset.
- **Teaching / fairness:** Use a visible asymmetry; avoid color similarity as the source of difficulty.

### Level 378 — Crossroads — Many Borders

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Hard · integration.
- **Layout idea:** Author a fresh connected-region partition: let several regions meet near one useful candidate, keeping their outlines readable. Focus attention on the meeting of boundaries.
- **Intended solve:** A subset clears a central junction, enabling a shared-touch deduction.
- **Teaching / fairness:** Add an extra interaction, but preserve thick readable region boundaries.

### Level 379 — Crossroads — Long Return

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Hard · integration.
- **Layout idea:** Author a fresh connected-region partition: extend the important region from an edge into the interior and back along a different row. Focus attention on the region’s interior endpoint.
- **Intended solve:** A returning region links a row subset to a column subset.
- **Teaching / fairness:** Rehearsal: combine two established techniques with clear intermediate progress.

### Level 380 — Crossroads — Chapter Crown

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Hard · chapter finale.
- **Layout idea:** Author a fresh connected-region partition: combine an edge clue, an interior interaction, and a clear final region. Focus attention on the link between edge and interior.
- **Intended solve:** Finish with row, column, and region reservations in one explainable chain.
- **Teaching / fairness:** Chapter finale: demonstrate mastery, then finish through rewarding forced placements.

## Chapter 20 — Long, Fair Chains

Several already-learned deductions form one sustained chain. Depth increases through linked deductions, not hidden guesses.

### Level 381 — Long, Fair Chains — Corner Seed

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Hard · introduction.
- **Layout idea:** Author a fresh connected-region partition: place the key region in the upper-left corner, with a short connected arm along one edge. Focus attention on the upper-left neighborhood.
- **Intended solve:** An edge lock leads to a region single, a pair, and an interior queen.
- **Teaching / fairness:** Introduce this chapter’s technique with a clear candidate set; an optional hint names the key region or line.

### Level 382 — Long, Fair Chains — Bottom Anchor

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Hard · introduction.
- **Layout idea:** Author a fresh connected-region partition: put the key shape against the bottom edge and leave an open-looking region above it. Focus attention on the bottom two rows.
- **Intended solve:** A bottom-region single initiates a chain that ends near the top.
- **Teaching / fairness:** Repeat the technique in a different location; keep the consequence close to the clue.

### Level 383 — Long, Fair Chains — Left Gate

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Hard · introduction.
- **Layout idea:** Author a fresh connected-region partition: use a narrow left-edge region beside a larger region extending inward. Focus attention on the leftmost columns.
- **Intended solve:** A left-column reservation opens a right-side row pair.
- **Teaching / fairness:** Use a clean vertical arrangement; include one direct deduction after the main step.

### Level 384 — Long, Fair Chains — Right Gate

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Hard · introduction.
- **Layout idea:** Author a fresh connected-region partition: use a stepped right-edge region with one inward extension. Focus attention on the rightmost columns.
- **Intended solve:** A right-edge neighbor exclusion opens a left-side color lock.
- **Teaching / fairness:** Use an unequal counterpart rather than a simple reflected duplicate of an earlier board.

### Level 385 — Long, Fair Chains — Clear Skyline

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Recovery · easier than nearby levels.
- **Layout idea:** Author a fresh connected-region partition: use broad, clean bands with one small bend; keep the opening clue visually prominent. Focus attention on the top half of the board.
- **Intended solve:** Provide a short familiar chain as relief before longer sequences.
- **Teaching / fairness:** Recovery level: simplify the opening and shorten the deduction chain.

### Level 386 — Long, Fair Chains — Offset Steps

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Hard · practice.
- **Layout idea:** Author a fresh connected-region partition: arrange connected staircase boundaries with unequal step lengths. Focus attention on the staircase’s first inward turn.
- **Intended solve:** Follow a staircase through successive row and column reservations.
- **Teaching / fairness:** Add one preparatory exclusion before the chapter’s main technique.

### Level 387 — Long, Fair Chains — Bent Ribbon

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Hard · practice.
- **Layout idea:** Author a fresh connected-region partition: give one region a short connected L-shaped ribbon and its neighbor a complementary bend. Focus attention on the elbow of the ribbon.
- **Intended solve:** An elbow pair creates an all-candidate exclusion that unlocks another pair.
- **Teaching / fairness:** Keep connected bends readable; the hint explains candidate sets rather than color area.

### Level 388 — Long, Fair Chains — Central Window

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Hard · practice.
- **Layout idea:** Author a fresh connected-region partition: put a compact region near the center with connected neighbors on different sides. Focus attention on the central boundary.
- **Intended solve:** A central single sends the next two deductions outward.
- **Teaching / fairness:** Move the reasoning to the interior while retaining a recognizable opening.

### Level 389 — Long, Fair Chains — Uneven Shores

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Hard · practice.
- **Layout idea:** Author a fresh connected-region partition: use two opposing edge regions with deliberately different depths. Focus attention on the deeper edge region.
- **Intended solve:** Two edge chains merge and open the central triple.
- **Teaching / fairness:** Compare clues on opposite sides; either valid deduction order is acceptable.

### Level 390 — Long, Fair Chains — Open Courtyard

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Hard · practice.
- **Layout idea:** Author a fresh connected-region partition: place a broad connected region around two clearly separated compact neighbors. Focus attention on the space between the compact regions.
- **Intended solve:** Use four linked known deductions for the checkpoint.
- **Teaching / fairness:** Checkpoint: confirm the skill without introducing a new rule.

### Level 391 — Long, Fair Chains — Distant Partners

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Hard · integration.
- **Layout idea:** Author a fresh connected-region partition: separate the two important shapes across the board while their candidate lines overlap. Focus attention on the shared candidate lines.
- **Intended solve:** The chain jumps between distant regions sharing candidate lines.
- **Teaching / fairness:** Increase scanning distance while keeping the logical relationship explicit.

### Level 392 — Long, Fair Chains — Turned Key

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Hard · integration.
- **Layout idea:** Author a fresh connected-region partition: orient the key clue horizontally while the surrounding useful deduction is vertical. Focus attention on the perpendicular line.
- **Intended solve:** Alternate axes after each useful deduction.
- **Teaching / fairness:** Change axis and clue orientation; use an independently authored partition.

### Level 393 — Long, Fair Chains — Three Corners

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Hard · integration.
- **Layout idea:** Author a fresh connected-region partition: use compact regions near three corners and a connected middle region. Focus attention on the corner with the fewest candidates.
- **Intended solve:** A corner clue travels through the center before resolving another corner.
- **Teaching / fairness:** Offer several plausible-looking shapes, but keep the decisive candidate relationship explainable.

### Level 394 — Long, Fair Chains — Narrow Waist

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Hard · integration.
- **Layout idea:** Author a fresh connected-region partition: create a connected region with a one-cell-wide neck joining two wider parts. Focus attention on the candidates on either side of the neck.
- **Intended solve:** A narrow connected shape becomes forced only at the chain’s final step.
- **Teaching / fairness:** Distinguish connected region shape from live candidate positions; never treat eliminated cells as walls.

### Level 395 — Long, Fair Chains — Soft Landing

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Recovery · easier than nearby levels.
- **Layout idea:** Author a fresh connected-region partition: use uncomplicated rectangular pieces with one offset boundary and an obvious entry clue. Focus attention on the clean entry clue.
- **Intended solve:** Use an obvious opener and three easy follow-up queens as relief.
- **Teaching / fairness:** Recovery level: one obvious opening and a shorter finish.

### Level 396 — Long, Fair Chains — Nested Elbows

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Hard · integration.
- **Layout idea:** Author a fresh connected-region partition: use two interlocking connected L-shaped regions with a third region outside them. Focus attention on the inner elbow.
- **Intended solve:** Require five justified deductions before the second queen is placed.
- **Teaching / fairness:** Combine the chapter technique with one previously learned deduction.

### Level 397 — Long, Fair Chains — Broken Balance

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Hard · integration.
- **Layout idea:** Author a fresh connected-region partition: make two sides nearly balanced but add one deliberate region-boundary offset. Focus attention on the asymmetric offset.
- **Intended solve:** One offset selects the valid starting chain and avoids circular reasoning.
- **Teaching / fairness:** Use a visible asymmetry; avoid color similarity as the source of difficulty.

### Level 398 — Long, Fair Chains — Many Borders

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Hard · integration.
- **Layout idea:** Author a fresh connected-region partition: let several regions meet near one useful candidate, keeping their outlines readable. Focus attention on the meeting of boundaries.
- **Intended solve:** A central intersection supports the middle link of a longer chain.
- **Teaching / fairness:** Add an extra interaction, but preserve thick readable region boundaries.

### Level 399 — Long, Fair Chains — Long Return

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Hard · integration.
- **Layout idea:** Author a fresh connected-region partition: extend the important region from an edge into the interior and back along a different row. Focus attention on the region’s interior endpoint.
- **Intended solve:** The chain follows one long region to the interior and returns to its edge.
- **Teaching / fairness:** Rehearsal: combine two established techniques with clear intermediate progress.

### Level 400 — Long, Fair Chains — Chapter Crown

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Hard · chapter finale.
- **Layout idea:** Author a fresh connected-region partition: combine an edge clue, an interior interaction, and a clear final region. Focus attention on the link between edge and interior.
- **Intended solve:** Finish with a long but steadily rewarding sequence of pairs, locks, and singles.
- **Teaching / fairness:** Chapter finale: demonstrate mastery, then finish through rewarding forced placements.

## Chapter 21 — Small Board, Big Logic

Fit advanced but readable relationships into a compact board. Difficulty comes from interactions rather than from a larger cell count.

### Level 401 — Small Board, Big Logic — Corner Seed

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Hard · introduction.
- **Layout idea:** Author a fresh connected-region partition: place the key region in the upper-left corner, with a short connected arm along one edge. Focus attention on the upper-left neighborhood.
- **Intended solve:** A compact corner pair yields a surprisingly strong interior exclusion.
- **Teaching / fairness:** Introduce this chapter’s technique with a clear candidate set; an optional hint names the key region or line.

### Level 402 — Small Board, Big Logic — Bottom Anchor

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Hard · introduction.
- **Layout idea:** Author a fresh connected-region partition: put the key shape against the bottom edge and leave an open-looking region above it. Focus attention on the bottom two rows.
- **Intended solve:** A small lower triple opens a broad upper region.
- **Teaching / fairness:** Repeat the technique in a different location; keep the consequence close to the clue.

### Level 403 — Small Board, Big Logic — Left Gate

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Hard · introduction.
- **Layout idea:** Author a fresh connected-region partition: use a narrow left-edge region beside a larger region extending inward. Focus attention on the leftmost columns.
- **Intended solve:** A left-edge all-candidate exclusion reveals a hidden line pair.
- **Teaching / fairness:** Use a clean vertical arrangement; include one direct deduction after the main step.

### Level 404 — Small Board, Big Logic — Right Gate

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Hard · introduction.
- **Layout idea:** Author a fresh connected-region partition: use a stepped right-edge region with one inward extension. Focus attention on the rightmost columns.
- **Intended solve:** A right-side pair forces a queen without needing a larger board.
- **Teaching / fairness:** Use an unequal counterpart rather than a simple reflected duplicate of an earlier board.

### Level 405 — Small Board, Big Logic — Clear Skyline

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Recovery · easier than nearby levels.
- **Layout idea:** Author a fresh connected-region partition: use broad, clean bands with one small bend; keep the opening clue visually prominent. Focus attention on the top half of the board.
- **Intended solve:** Use a smaller board with familiar singles as a relief level.
- **Teaching / fairness:** Recovery level: simplify the opening and shorten the deduction chain.

### Level 406 — Small Board, Big Logic — Offset Steps

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Hard · practice.
- **Layout idea:** Author a fresh connected-region partition: arrange connected staircase boundaries with unequal step lengths. Focus attention on the staircase’s first inward turn.
- **Intended solve:** Short stair boundaries encode two linked reservations.
- **Teaching / fairness:** Add one preparatory exclusion before the chapter’s main technique.

### Level 407 — Small Board, Big Logic — Bent Ribbon

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Hard · practice.
- **Layout idea:** Author a fresh connected-region partition: give one region a short connected L-shaped ribbon and its neighbor a complementary bend. Focus attention on the elbow of the ribbon.
- **Intended solve:** Compact elbows support a pair followed by a local-touch elimination.
- **Teaching / fairness:** Keep connected bends readable; the hint explains candidate sets rather than color area.

### Level 408 — Small Board, Big Logic — Central Window

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Hard · practice.
- **Layout idea:** Author a fresh connected-region partition: put a compact region near the center with connected neighbors on different sides. Focus attention on the central boundary.
- **Intended solve:** A small central window produces a region-line triple.
- **Teaching / fairness:** Move the reasoning to the interior while retaining a recognizable opening.

### Level 409 — Small Board, Big Logic — Uneven Shores

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Hard · practice.
- **Layout idea:** Author a fresh connected-region partition: use two opposing edge regions with deliberately different depths. Focus attention on the deeper edge region.
- **Intended solve:** Opposing edges share a candidate-line relationship in a tight space.
- **Teaching / fairness:** Compare clues on opposite sides; either valid deduction order is acceptable.

### Level 410 — Small Board, Big Logic — Open Courtyard

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Hard · practice.
- **Layout idea:** Author a fresh connected-region partition: place a broad connected region around two clearly separated compact neighbors. Focus attention on the space between the compact regions.
- **Intended solve:** Demonstrate advanced logic on the chapter’s smaller board size.
- **Teaching / fairness:** Checkpoint: confirm the skill without introducing a new rule.

### Level 411 — Small Board, Big Logic — Distant Partners

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Hard · integration.
- **Layout idea:** Author a fresh connected-region partition: separate the two important shapes across the board while their candidate lines overlap. Focus attention on the shared candidate lines.
- **Intended solve:** Distant compact regions form a pair whose target lies in a narrow middle band.
- **Teaching / fairness:** Increase scanning distance while keeping the logical relationship explicit.

### Level 412 — Small Board, Big Logic — Turned Key

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Hard · integration.
- **Layout idea:** Author a fresh connected-region partition: orient the key clue horizontally while the surrounding useful deduction is vertical. Focus attention on the perpendicular line.
- **Intended solve:** Transpose the clue’s orientation while keeping the board compact.
- **Teaching / fairness:** Change axis and clue orientation; use an independently authored partition.

### Level 413 — Small Board, Big Logic — Three Corners

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Hard · integration.
- **Layout idea:** Author a fresh connected-region partition: use compact regions near three corners and a connected middle region. Focus attention on the corner with the fewest candidates.
- **Intended solve:** Choose the useful subset among three close corner shapes.
- **Teaching / fairness:** Offer several plausible-looking shapes, but keep the decisive candidate relationship explainable.

### Level 414 — Small Board, Big Logic — Narrow Waist

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Hard · integration.
- **Layout idea:** Author a fresh connected-region partition: create a connected region with a one-cell-wide neck joining two wider parts. Focus attention on the candidates on either side of the neck.
- **Intended solve:** A waist-shaped region supports separate candidate pockets without disconnected color.
- **Teaching / fairness:** Distinguish connected region shape from live candidate positions; never treat eliminated cells as walls.

### Level 415 — Small Board, Big Logic — Soft Landing

- **Board / queens:** 7×7; 7 total queens, no prefilled queens.
- **Difficulty target:** Recovery · easier than nearby levels.
- **Layout idea:** Author a fresh connected-region partition: use uncomplicated rectangular pieces with one offset boundary and an obvious entry clue. Focus attention on the clean entry clue.
- **Intended solve:** Return to an obvious compact pair and quick finish as relief.
- **Teaching / fairness:** Recovery level: one obvious opening and a shorter finish.

### Level 416 — Small Board, Big Logic — Nested Elbows

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Hard · integration.
- **Layout idea:** Author a fresh connected-region partition: use two interlocking connected L-shaped regions with a third region outside them. Focus attention on the inner elbow.
- **Intended solve:** A triple opens a pair inside a small central area.
- **Teaching / fairness:** Combine the chapter technique with one previously learned deduction.

### Level 417 — Small Board, Big Logic — Broken Balance

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Hard · integration.
- **Layout idea:** Author a fresh connected-region partition: make two sides nearly balanced but add one deliberate region-boundary offset. Focus attention on the asymmetric offset.
- **Intended solve:** A boundary offset changes the available subset on a compact board.
- **Teaching / fairness:** Use a visible asymmetry; avoid color similarity as the source of difficulty.

### Level 418 — Small Board, Big Logic — Many Borders

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Hard · integration.
- **Layout idea:** Author a fresh connected-region partition: let several regions meet near one useful candidate, keeping their outlines readable. Focus attention on the meeting of boundaries.
- **Intended solve:** A crowded-looking junction has one concise all-candidate explanation.
- **Teaching / fairness:** Add an extra interaction, but preserve thick readable region boundaries.

### Level 419 — Small Board, Big Logic — Long Return

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Hard · integration.
- **Layout idea:** Author a fresh connected-region partition: extend the important region from an edge into the interior and back along a different row. Focus attention on the region’s interior endpoint.
- **Intended solve:** A returning region spans the compact board and links two reservations.
- **Teaching / fairness:** Rehearsal: combine two established techniques with clear intermediate progress.

### Level 420 — Small Board, Big Logic — Chapter Crown

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Hard · chapter finale.
- **Layout idea:** Author a fresh connected-region partition: combine an edge clue, an interior interaction, and a clear final region. Focus attention on the link between edge and interior.
- **Intended solve:** Finish with compact shapes and advanced deductions, without visual clutter.
- **Teaching / fairness:** Chapter finale: demonstrate mastery, then finish through rewarding forced placements.

## Chapter 22 — Wide Open Kingdoms

Use familiar deductions on a larger board with generous early progress. The transition to nine queens includes relief puzzles and readable shapes.

### Level 421 — Wide Open Kingdoms — Corner Seed

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Medium / hard · introduction.
- **Layout idea:** Author a fresh connected-region partition: place the key region in the upper-left corner, with a short connected arm along one edge. Focus attention on the upper-left neighborhood.
- **Intended solve:** Use a clear corner single to introduce the larger board comfortably.
- **Teaching / fairness:** Introduce this chapter’s technique with a clear candidate set; an optional hint names the key region or line.

### Level 422 — Wide Open Kingdoms — Bottom Anchor

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Medium / hard · introduction.
- **Layout idea:** Author a fresh connected-region partition: put the key shape against the bottom edge and leave an open-looking region above it. Focus attention on the bottom two rows.
- **Intended solve:** A bottom-edge line lock makes several easy upper placements available.
- **Teaching / fairness:** Repeat the technique in a different location; keep the consequence close to the clue.

### Level 423 — Wide Open Kingdoms — Left Gate

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Medium / hard · introduction.
- **Layout idea:** Author a fresh connected-region partition: use a narrow left-edge region beside a larger region extending inward. Focus attention on the leftmost columns.
- **Intended solve:** Reserve an obvious left column, then complete broad regions with singles.
- **Teaching / fairness:** Use a clean vertical arrangement; include one direct deduction after the main step.

### Level 424 — Wide Open Kingdoms — Right Gate

- **Board / queens:** 9×9; 9 total queens, no prefilled queens.
- **Difficulty target:** Medium / hard · introduction.
- **Layout idea:** Author a fresh connected-region partition: use a stepped right-edge region with one inward extension. Focus attention on the rightmost columns.
- **Intended solve:** A right-edge color lock opens a readable interior chain.
- **Teaching / fairness:** Use an unequal counterpart rather than a simple reflected duplicate of an earlier board.

### Level 425 — Wide Open Kingdoms — Clear Skyline

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Recovery · easier than nearby levels.
- **Layout idea:** Author a fresh connected-region partition: use broad, clean bands with one small bend; keep the opening clue visually prominent. Focus attention on the top half of the board.
- **Intended solve:** Use broad clean bands and several obvious queens as a recovery level.
- **Teaching / fairness:** Recovery level: simplify the opening and shorten the deduction chain.

### Level 426 — Wide Open Kingdoms — Offset Steps

- **Board / queens:** 9×9; 9 total queens, no prefilled queens.
- **Difficulty target:** Medium / hard · practice.
- **Layout idea:** Author a fresh connected-region partition: arrange connected staircase boundaries with unequal step lengths. Focus attention on the staircase’s first inward turn.
- **Intended solve:** A large staircase supports familiar line reservations one at a time.
- **Teaching / fairness:** Add one preparatory exclusion before the chapter’s main technique.

### Level 427 — Wide Open Kingdoms — Bent Ribbon

- **Board / queens:** 9×9; 9 total queens, no prefilled queens.
- **Difficulty target:** Medium / hard · practice.
- **Layout idea:** Author a fresh connected-region partition: give one region a short connected L-shaped ribbon and its neighbor a complementary bend. Focus attention on the elbow of the ribbon.
- **Intended solve:** A generous elbow region becomes confined to a line after direct exclusions.
- **Teaching / fairness:** Keep connected bends readable; the hint explains candidate sets rather than color area.

### Level 428 — Wide Open Kingdoms — Central Window

- **Board / queens:** 9×9; 9 total queens, no prefilled queens.
- **Difficulty target:** Medium / hard · practice.
- **Layout idea:** Author a fresh connected-region partition: put a compact region near the center with connected neighbors on different sides. Focus attention on the central boundary.
- **Intended solve:** A compact central clue opens broad easy outer regions.
- **Teaching / fairness:** Move the reasoning to the interior while retaining a recognizable opening.

### Level 429 — Wide Open Kingdoms — Uneven Shores

- **Board / queens:** 9×9; 9 total queens, no prefilled queens.
- **Difficulty target:** Medium / hard · practice.
- **Layout idea:** Author a fresh connected-region partition: use two opposing edge regions with deliberately different depths. Focus attention on the deeper edge region.
- **Intended solve:** Opposing edge locks make the large middle section straightforward.
- **Teaching / fairness:** Compare clues on opposite sides; either valid deduction order is acceptable.

### Level 430 — Wide Open Kingdoms — Open Courtyard

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Medium / hard · practice.
- **Layout idea:** Author a fresh connected-region partition: place a broad connected region around two clearly separated compact neighbors. Focus attention on the space between the compact regions.
- **Intended solve:** Use one pair and a generous singles finish on the larger board.
- **Teaching / fairness:** Checkpoint: confirm the skill without introducing a new rule.

### Level 431 — Wide Open Kingdoms — Distant Partners

- **Board / queens:** 9×9; 9 total queens, no prefilled queens.
- **Difficulty target:** Medium / hard · integration.
- **Layout idea:** Author a fresh connected-region partition: separate the two important shapes across the board while their candidate lines overlap. Focus attention on the shared candidate lines.
- **Intended solve:** Distant colors interact through a familiar shared-column reservation.
- **Teaching / fairness:** Increase scanning distance while keeping the logical relationship explicit.

### Level 432 — Wide Open Kingdoms — Turned Key

- **Board / queens:** 9×9; 9 total queens, no prefilled queens.
- **Difficulty target:** Medium / hard · integration.
- **Layout idea:** Author a fresh connected-region partition: orient the key clue horizontally while the surrounding useful deduction is vertical. Focus attention on the perpendicular line.
- **Intended solve:** Alternate a horizontal and vertical reservation on spacious shapes.
- **Teaching / fairness:** Change axis and clue orientation; use an independently authored partition.

### Level 433 — Wide Open Kingdoms — Three Corners

- **Board / queens:** 9×9; 9 total queens, no prefilled queens.
- **Difficulty target:** Medium / hard · integration.
- **Layout idea:** Author a fresh connected-region partition: use compact regions near three corners and a connected middle region. Focus attention on the corner with the fewest candidates.
- **Intended solve:** Three compact corner starters provide several equivalent solving orders.
- **Teaching / fairness:** Offer several plausible-looking shapes, but keep the decisive candidate relationship explainable.

### Level 434 — Wide Open Kingdoms — Narrow Waist

- **Board / queens:** 9×9; 9 total queens, no prefilled queens.
- **Difficulty target:** Medium / hard · integration.
- **Layout idea:** Author a fresh connected-region partition: create a connected region with a one-cell-wide neck joining two wider parts. Focus attention on the candidates on either side of the neck.
- **Intended solve:** A broad region’s narrow waist is resolved with familiar direct exclusions.
- **Teaching / fairness:** Distinguish connected region shape from live candidate positions; never treat eliminated cells as walls.

### Level 435 — Wide Open Kingdoms — Soft Landing

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Recovery · easier than nearby levels.
- **Layout idea:** Author a fresh connected-region partition: use uncomplicated rectangular pieces with one offset boundary and an obvious entry clue. Focus attention on the clean entry clue.
- **Intended solve:** Offer a large board whose logic is easier than the surrounding levels.
- **Teaching / fairness:** Recovery level: one obvious opening and a shorter finish.

### Level 436 — Wide Open Kingdoms — Nested Elbows

- **Board / queens:** 9×9; 9 total queens, no prefilled queens.
- **Difficulty target:** Medium / hard · integration.
- **Layout idea:** Author a fresh connected-region partition: use two interlocking connected L-shaped regions with a third region outside them. Focus attention on the inner elbow.
- **Intended solve:** A clear pair produces several rewarding placements in sequence.
- **Teaching / fairness:** Combine the chapter technique with one previously learned deduction.

### Level 437 — Wide Open Kingdoms — Broken Balance

- **Board / queens:** 9×9; 9 total queens, no prefilled queens.
- **Difficulty target:** Medium / hard · integration.
- **Layout idea:** Author a fresh connected-region partition: make two sides nearly balanced but add one deliberate region-boundary offset. Focus attention on the asymmetric offset.
- **Intended solve:** Use a visible asymmetry to expose a simple larger-board lock.
- **Teaching / fairness:** Use a visible asymmetry; avoid color similarity as the source of difficulty.

### Level 438 — Wide Open Kingdoms — Many Borders

- **Board / queens:** 9×9; 9 total queens, no prefilled queens.
- **Difficulty target:** Medium / hard · integration.
- **Layout idea:** Author a fresh connected-region partition: let several regions meet near one useful candidate, keeping their outlines readable. Focus attention on the meeting of boundaries.
- **Intended solve:** A readable central junction supports one neighbor exclusion.
- **Teaching / fairness:** Add an extra interaction, but preserve thick readable region boundaries.

### Level 439 — Wide Open Kingdoms — Long Return

- **Board / queens:** 9×9; 9 total queens, no prefilled queens.
- **Difficulty target:** Medium / hard · integration.
- **Layout idea:** Author a fresh connected-region partition: extend the important region from an edge into the interior and back along a different row. Focus attention on the region’s interior endpoint.
- **Intended solve:** A long edge-to-interior region uses only familiar row and column constraints.
- **Teaching / fairness:** Rehearsal: combine two established techniques with clear intermediate progress.

### Level 440 — Wide Open Kingdoms — Chapter Crown

- **Board / queens:** 9×9; 9 total queens, no prefilled queens.
- **Difficulty target:** Medium / hard · chapter finale.
- **Layout idea:** Author a fresh connected-region partition: combine an edge clue, an interior interaction, and a clear final region. Focus attention on the link between edge and interior.
- **Intended solve:** Finish the large-board introduction with a pair, a lock, and a clean cascade.
- **Teaching / fairness:** Chapter finale: demonstrate mastery, then finish through rewarding forced placements.

## Chapter 23 — Royal Reasoning

Use two or three intersecting reservations before placing a queen. All eliminations must have a concise explanation; reject speculative branches.

### Level 441 — Royal Reasoning — Corner Seed

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Expert · introduction.
- **Layout idea:** Author a fresh connected-region partition: place the key region in the upper-left corner, with a short connected arm along one edge. Focus attention on the upper-left neighborhood.
- **Intended solve:** A corner triple exposes a distant pair before any queen is placed.
- **Teaching / fairness:** Introduce this chapter’s technique with a clear candidate set; an optional hint names the key region or line.

### Level 442 — Royal Reasoning — Bottom Anchor

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Expert · introduction.
- **Layout idea:** Author a fresh connected-region partition: put the key shape against the bottom edge and leave an open-looking region above it. Focus attention on the bottom two rows.
- **Intended solve:** A bottom-region pair creates a line-to-color lock and then a triple.
- **Teaching / fairness:** Repeat the technique in a different location; keep the consequence close to the clue.

### Level 443 — Royal Reasoning — Left Gate

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Expert · introduction.
- **Layout idea:** Author a fresh connected-region partition: use a narrow left-edge region beside a larger region extending inward. Focus attention on the leftmost columns.
- **Intended solve:** A left-side subset creates an all-candidate exclusion on the right.
- **Teaching / fairness:** Use a clean vertical arrangement; include one direct deduction after the main step.

### Level 444 — Royal Reasoning — Right Gate

- **Board / queens:** 9×9; 9 total queens, no prefilled queens.
- **Difficulty target:** Expert · introduction.
- **Layout idea:** Author a fresh connected-region partition: use a stepped right-edge region with one inward extension. Focus attention on the rightmost columns.
- **Intended solve:** A right-side triple creates a second reservation in the interior.
- **Teaching / fairness:** Use an unequal counterpart rather than a simple reflected duplicate of an earlier board.

### Level 445 — Royal Reasoning — Clear Skyline

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Recovery · easier than nearby levels.
- **Layout idea:** Author a fresh connected-region partition: use broad, clean bands with one small bend; keep the opening clue visually prominent. Focus attention on the top half of the board.
- **Intended solve:** Provide a clear expert pair with an easy finish as relative relief.
- **Teaching / fairness:** Recovery level: simplify the opening and shorten the deduction chain.

### Level 446 — Royal Reasoning — Offset Steps

- **Board / queens:** 9×9; 9 total queens, no prefilled queens.
- **Difficulty target:** Expert · practice.
- **Layout idea:** Author a fresh connected-region partition: arrange connected staircase boundaries with unequal step lengths. Focus attention on the staircase’s first inward turn.
- **Intended solve:** Stepped boundaries support two overlapping but separately justified reservations.
- **Teaching / fairness:** Add one preparatory exclusion before the chapter’s main technique.

### Level 447 — Royal Reasoning — Bent Ribbon

- **Board / queens:** 9×9; 9 total queens, no prefilled queens.
- **Difficulty target:** Expert · practice.
- **Layout idea:** Author a fresh connected-region partition: give one region a short connected L-shaped ribbon and its neighbor a complementary bend. Focus attention on the elbow of the ribbon.
- **Intended solve:** Nested elbows require a pair, a triple, and then a shared-touch exclusion.
- **Teaching / fairness:** Keep connected bends readable; the hint explains candidate sets rather than color area.

### Level 448 — Royal Reasoning — Central Window

- **Board / queens:** 9×9; 9 total queens, no prefilled queens.
- **Difficulty target:** Expert · practice.
- **Layout idea:** Author a fresh connected-region partition: put a compact region near the center with connected neighbors on different sides. Focus attention on the central boundary.
- **Intended solve:** A central triple leaves a line whose candidates all belong to one color.
- **Teaching / fairness:** Move the reasoning to the interior while retaining a recognizable opening.

### Level 449 — Royal Reasoning — Uneven Shores

- **Board / queens:** 9×9; 9 total queens, no prefilled queens.
- **Difficulty target:** Expert · practice.
- **Layout idea:** Author a fresh connected-region partition: use two opposing edge regions with deliberately different depths. Focus attention on the deeper edge region.
- **Intended solve:** Opposing edge subsets jointly force a middle-region queen.
- **Teaching / fairness:** Compare clues on opposite sides; either valid deduction order is acceptable.

### Level 450 — Royal Reasoning — Open Courtyard

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Expert · practice.
- **Layout idea:** Author a fresh connected-region partition: place a broad connected region around two clearly separated compact neighbors. Focus attention on the space between the compact regions.
- **Intended solve:** Use two advanced reservations and one obvious queen for the checkpoint.
- **Teaching / fairness:** Checkpoint: confirm the skill without introducing a new rule.

### Level 451 — Royal Reasoning — Distant Partners

- **Board / queens:** 9×9; 9 total queens, no prefilled queens.
- **Difficulty target:** Expert · integration.
- **Layout idea:** Author a fresh connected-region partition: separate the two important shapes across the board while their candidate lines overlap. Focus attention on the shared candidate lines.
- **Intended solve:** Widely separated regions form the initial triple, exposing a different distant pair.
- **Teaching / fairness:** Increase scanning distance while keeping the logical relationship explicit.

### Level 452 — Royal Reasoning — Turned Key

- **Board / queens:** 9×9; 9 total queens, no prefilled queens.
- **Difficulty target:** Expert · integration.
- **Layout idea:** Author a fresh connected-region partition: orient the key clue horizontally while the surrounding useful deduction is vertical. Focus attention on the perpendicular line.
- **Intended solve:** Alternate region-row, region-column, and line-line reservations.
- **Teaching / fairness:** Change axis and clue orientation; use an independently authored partition.

### Level 453 — Royal Reasoning — Three Corners

- **Board / queens:** 9×9; 9 total queens, no prefilled queens.
- **Difficulty target:** Expert · integration.
- **Layout idea:** Author a fresh connected-region partition: use compact regions near three corners and a connected middle region. Focus attention on the corner with the fewest candidates.
- **Intended solve:** Find a valid trio among four tempting compact-region groupings.
- **Teaching / fairness:** Offer several plausible-looking shapes, but keep the decisive candidate relationship explainable.

### Level 454 — Royal Reasoning — Narrow Waist

- **Board / queens:** 9×9; 9 total queens, no prefilled queens.
- **Difficulty target:** Expert · integration.
- **Layout idea:** Author a fresh connected-region partition: create a connected region with a one-cell-wide neck joining two wider parts. Focus attention on the candidates on either side of the neck.
- **Intended solve:** Track separate live candidate pockets through two successive subset deductions.
- **Teaching / fairness:** Distinguish connected region shape from live candidate positions; never treat eliminated cells as walls.

### Level 455 — Royal Reasoning — Soft Landing

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Recovery · easier than nearby levels.
- **Layout idea:** Author a fresh connected-region partition: use uncomplicated rectangular pieces with one offset boundary and an obvious entry clue. Focus attention on the clean entry clue.
- **Intended solve:** Use a familiar obvious subset and a modest chain as expert recovery.
- **Teaching / fairness:** Recovery level: one obvious opening and a shorter finish.

### Level 456 — Royal Reasoning — Nested Elbows

- **Board / queens:** 9×9; 9 total queens, no prefilled queens.
- **Difficulty target:** Expert · integration.
- **Layout idea:** Author a fresh connected-region partition: use two interlocking connected L-shaped regions with a third region outside them. Focus attention on the inner elbow.
- **Intended solve:** Three justified eliminations reveal the first forced queen.
- **Teaching / fairness:** Combine the chapter technique with one previously learned deduction.

### Level 457 — Royal Reasoning — Broken Balance

- **Board / queens:** 9×9; 9 total queens, no prefilled queens.
- **Difficulty target:** Expert · integration.
- **Layout idea:** Author a fresh connected-region partition: make two sides nearly balanced but add one deliberate region-boundary offset. Focus attention on the asymmetric offset.
- **Intended solve:** A slight asymmetry completes one subset while disproving a similar-looking alternative.
- **Teaching / fairness:** Use a visible asymmetry; avoid color similarity as the source of difficulty.

### Level 458 — Royal Reasoning — Many Borders

- **Board / queens:** 9×9; 9 total queens, no prefilled queens.
- **Difficulty target:** Expert · integration.
- **Layout idea:** Author a fresh connected-region partition: let several regions meet near one useful candidate, keeping their outlines readable. Focus attention on the meeting of boundaries.
- **Intended solve:** A central junction is resolved by combined row, column, and touch coverage.
- **Teaching / fairness:** Add an extra interaction, but preserve thick readable region boundaries.

### Level 459 — Royal Reasoning — Long Return

- **Board / queens:** 9×9; 9 total queens, no prefilled queens.
- **Difficulty target:** Expert · integration.
- **Layout idea:** Author a fresh connected-region partition: extend the important region from an edge into the interior and back along a different row. Focus attention on the region’s interior endpoint.
- **Intended solve:** A returning region links two distant subset relationships.
- **Teaching / fairness:** Rehearsal: combine two established techniques with clear intermediate progress.

### Level 460 — Royal Reasoning — Chapter Crown

- **Board / queens:** 9×9; 9 total queens, no prefilled queens.
- **Difficulty target:** Expert · chapter finale.
- **Layout idea:** Author a fresh connected-region partition: combine an edge clue, an interior interaction, and a clear final region. Focus attention on the link between edge and interior.
- **Intended solve:** Finish with an expert chain that every hint can explain without guessing.
- **Teaching / fairness:** Chapter finale: demonstrate mastery, then finish through rewarding forced placements.

## Chapter 24 — The Grand Review

Identify the right known technique without being told its name. Alternate compact and larger boards, with deliberate recovery levels.

### Level 461 — The Grand Review — Corner Seed

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Hard / expert · introduction.
- **Layout idea:** Author a fresh connected-region partition: place the key region in the upper-left corner, with a short connected arm along one edge. Focus attention on the upper-left neighborhood.
- **Intended solve:** Identify whether the corner clue is a single, lock, or pair without a technique label.
- **Teaching / fairness:** Introduce this chapter’s technique with a clear candidate set; an optional hint names the key region or line.

### Level 462 — The Grand Review — Bottom Anchor

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Hard / expert · introduction.
- **Layout idea:** Author a fresh connected-region partition: put the key shape against the bottom edge and leave an open-looking region above it. Focus attention on the bottom two rows.
- **Intended solve:** A lower region starts a chain mixing direct exclusions and reservations.
- **Teaching / fairness:** Repeat the technique in a different location; keep the consequence close to the clue.

### Level 463 — The Grand Review — Left Gate

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Hard / expert · introduction.
- **Layout idea:** Author a fresh connected-region partition: use a narrow left-edge region beside a larger region extending inward. Focus attention on the leftmost columns.
- **Intended solve:** Choose between a left-column color lock and a line-to-color lock.
- **Teaching / fairness:** Use a clean vertical arrangement; include one direct deduction after the main step.

### Level 464 — The Grand Review — Right Gate

- **Board / queens:** 9×9; 9 total queens, no prefilled queens.
- **Difficulty target:** Hard / expert · introduction.
- **Layout idea:** Author a fresh connected-region partition: use a stepped right-edge region with one inward extension. Focus attention on the rightmost columns.
- **Intended solve:** A right-edge region needs a shared-touch exclusion before its pair appears.
- **Teaching / fairness:** Use an unequal counterpart rather than a simple reflected duplicate of an earlier board.

### Level 465 — The Grand Review — Clear Skyline

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Recovery · easier than nearby levels.
- **Layout idea:** Author a fresh connected-region partition: use broad, clean bands with one small bend; keep the opening clue visually prominent. Focus attention on the top half of the board.
- **Intended solve:** Use a smaller, familiar board as a deliberate recovery level.
- **Teaching / fairness:** Recovery level: simplify the opening and shorten the deduction chain.

### Level 466 — The Grand Review — Offset Steps

- **Board / queens:** 9×9; 9 total queens, no prefilled queens.
- **Difficulty target:** Hard / expert · practice.
- **Layout idea:** Author a fresh connected-region partition: arrange connected staircase boundaries with unequal step lengths. Focus attention on the staircase’s first inward turn.
- **Intended solve:** A staircase mixes row locks with region pairs.
- **Teaching / fairness:** Add one preparatory exclusion before the chapter’s main technique.

### Level 467 — The Grand Review — Bent Ribbon

- **Board / queens:** 9×9; 9 total queens, no prefilled queens.
- **Difficulty target:** Hard / expert · practice.
- **Layout idea:** Author a fresh connected-region partition: give one region a short connected L-shaped ribbon and its neighbor a complementary bend. Focus attention on the elbow of the ribbon.
- **Intended solve:** Interlocking elbows combine line pairs and candidate coverage.
- **Teaching / fairness:** Keep connected bends readable; the hint explains candidate sets rather than color area.

### Level 468 — The Grand Review — Central Window

- **Board / queens:** 9×9; 9 total queens, no prefilled queens.
- **Difficulty target:** Hard / expert · practice.
- **Layout idea:** Author a fresh connected-region partition: put a compact region near the center with connected neighbors on different sides. Focus attention on the central boundary.
- **Intended solve:** A central clue uses a triple, followed by simple outer singles.
- **Teaching / fairness:** Move the reasoning to the interior while retaining a recognizable opening.

### Level 469 — The Grand Review — Uneven Shores

- **Board / queens:** 9×9; 9 total queens, no prefilled queens.
- **Difficulty target:** Hard / expert · practice.
- **Layout idea:** Author a fresh connected-region partition: use two opposing edge regions with deliberately different depths. Focus attention on the deeper edge region.
- **Intended solve:** Different edge clues reward either of two valid deduction orders.
- **Teaching / fairness:** Compare clues on opposite sides; either valid deduction order is acceptable.

### Level 470 — The Grand Review — Open Courtyard

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Hard / expert · practice.
- **Layout idea:** Author a fresh connected-region partition: place a broad connected region around two clearly separated compact neighbors. Focus attention on the space between the compact regions.
- **Intended solve:** Review singles, locks, and pairs in a clean medium-hard checkpoint.
- **Teaching / fairness:** Checkpoint: confirm the skill without introducing a new rule.

### Level 471 — The Grand Review — Distant Partners

- **Board / queens:** 9×9; 9 total queens, no prefilled queens.
- **Difficulty target:** Hard / expert · integration.
- **Layout idea:** Author a fresh connected-region partition: separate the two important shapes across the board while their candidate lines overlap. Focus attention on the shared candidate lines.
- **Intended solve:** Distant regions require candidate-line counting before their relationship is visible.
- **Teaching / fairness:** Increase scanning distance while keeping the logical relationship explicit.

### Level 472 — The Grand Review — Turned Key

- **Board / queens:** 9×9; 9 total queens, no prefilled queens.
- **Difficulty target:** Hard / expert · integration.
- **Layout idea:** Author a fresh connected-region partition: orient the key clue horizontally while the surrounding useful deduction is vertical. Focus attention on the perpendicular line.
- **Intended solve:** Use the transposed form of an earlier technique, without announcing it.
- **Teaching / fairness:** Change axis and clue orientation; use an independently authored partition.

### Level 473 — The Grand Review — Three Corners

- **Board / queens:** 9×9; 9 total queens, no prefilled queens.
- **Difficulty target:** Hard / expert · integration.
- **Layout idea:** Author a fresh connected-region partition: use compact regions near three corners and a connected middle region. Focus attention on the corner with the fewest candidates.
- **Intended solve:** Choose the correct pair or triple among several nearby region shapes.
- **Teaching / fairness:** Offer several plausible-looking shapes, but keep the decisive candidate relationship explainable.

### Level 474 — The Grand Review — Narrow Waist

- **Board / queens:** 9×9; 9 total queens, no prefilled queens.
- **Difficulty target:** Hard / expert · integration.
- **Layout idea:** Author a fresh connected-region partition: create a connected region with a one-cell-wide neck joining two wider parts. Focus attention on the candidates on either side of the neck.
- **Intended solve:** A connected region’s neck teaches careful distinction between outline and live candidates.
- **Teaching / fairness:** Distinguish connected region shape from live candidate positions; never treat eliminated cells as walls.

### Level 475 — The Grand Review — Soft Landing

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Recovery · easier than nearby levels.
- **Layout idea:** Author a fresh connected-region partition: use uncomplicated rectangular pieces with one offset boundary and an obvious entry clue. Focus attention on the clean entry clue.
- **Intended solve:** Provide familiar geometry, an obvious starter, and a short finish as relief.
- **Teaching / fairness:** Recovery level: one obvious opening and a shorter finish.

### Level 476 — The Grand Review — Nested Elbows

- **Board / queens:** 9×9; 9 total queens, no prefilled queens.
- **Difficulty target:** Hard / expert · integration.
- **Layout idea:** Author a fresh connected-region partition: use two interlocking connected L-shaped regions with a third region outside them. Focus attention on the inner elbow.
- **Intended solve:** Link a triple, pair, lock, and shared-touch deduction.
- **Teaching / fairness:** Combine the chapter technique with one previously learned deduction.

### Level 477 — The Grand Review — Broken Balance

- **Board / queens:** 9×9; 9 total queens, no prefilled queens.
- **Difficulty target:** Hard / expert · integration.
- **Layout idea:** Author a fresh connected-region partition: make two sides nearly balanced but add one deliberate region-boundary offset. Focus attention on the asymmetric offset.
- **Intended solve:** A boundary offset reveals the correct chain in an almost-balanced board.
- **Teaching / fairness:** Use a visible asymmetry; avoid color similarity as the source of difficulty.

### Level 478 — The Grand Review — Many Borders

- **Board / queens:** 9×9; 9 total queens, no prefilled queens.
- **Difficulty target:** Hard / expert · integration.
- **Layout idea:** Author a fresh connected-region partition: let several regions meet near one useful candidate, keeping their outlines readable. Focus attention on the meeting of boundaries.
- **Intended solve:** Resolve a multi-region intersection using the right known technique.
- **Teaching / fairness:** Add an extra interaction, but preserve thick readable region boundaries.

### Level 479 — The Grand Review — Long Return

- **Board / queens:** 9×9; 9 total queens, no prefilled queens.
- **Difficulty target:** Hard / expert · integration.
- **Layout idea:** Author a fresh connected-region partition: extend the important region from an edge into the interior and back along a different row. Focus attention on the region’s interior endpoint.
- **Intended solve:** Return a deduction from the center to the region where the puzzle began.
- **Teaching / fairness:** Rehearsal: combine two established techniques with clear intermediate progress.

### Level 480 — The Grand Review — Chapter Crown

- **Board / queens:** 9×9; 9 total queens, no prefilled queens.
- **Difficulty target:** Hard / expert · chapter finale.
- **Layout idea:** Author a fresh connected-region partition: combine an edge clue, an interior interaction, and a clear final region. Focus attention on the link between edge and interior.
- **Intended solve:** Finish the review with all major techniques and a steadily opening board.
- **Teaching / fairness:** Chapter finale: demonstrate mastery, then finish through rewarding forced placements.

## Chapter 25 — The Final Kingdom

Combine the campaign’s techniques in memorable, fair finales. Finish with a satisfying deduction sequence, not a difficulty spike or a new rule.

### Level 481 — The Final Kingdom — Corner Seed

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Expert finale · introduction.
- **Layout idea:** Author a fresh connected-region partition: place the key region in the upper-left corner, with a short connected arm along one edge. Focus attention on the upper-left neighborhood.
- **Intended solve:** A corner reservation begins an elegant final-chapter opening rather than an immediate difficulty spike.
- **Teaching / fairness:** Introduce this chapter’s technique with a clear candidate set; an optional hint names the key region or line.

### Level 482 — The Final Kingdom — Bottom Anchor

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Expert finale · introduction.
- **Layout idea:** Author a fresh connected-region partition: put the key shape against the bottom edge and leave an open-looking region above it. Focus attention on the bottom two rows.
- **Intended solve:** A lower triple leads to an upper pair and a satisfying early queen.
- **Teaching / fairness:** Repeat the technique in a different location; keep the consequence close to the clue.

### Level 483 — The Final Kingdom — Left Gate

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Expert finale · introduction.
- **Layout idea:** Author a fresh connected-region partition: use a narrow left-edge region beside a larger region extending inward. Focus attention on the leftmost columns.
- **Intended solve:** A left-edge clue connects to an interior all-candidate exclusion.
- **Teaching / fairness:** Use a clean vertical arrangement; include one direct deduction after the main step.

### Level 484 — The Final Kingdom — Right Gate

- **Board / queens:** 9×9; 9 total queens, no prefilled queens.
- **Difficulty target:** Expert finale · introduction.
- **Layout idea:** Author a fresh connected-region partition: use a stepped right-edge region with one inward extension. Focus attention on the rightmost columns.
- **Intended solve:** A right-side reservation creates a distant row triple.
- **Teaching / fairness:** Use an unequal counterpart rather than a simple reflected duplicate of an earlier board.

### Level 485 — The Final Kingdom — Clear Skyline

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Recovery · easier than nearby levels.
- **Layout idea:** Author a fresh connected-region partition: use broad, clean bands with one small bend; keep the opening clue visually prominent. Focus attention on the top half of the board.
- **Intended solve:** Offer a memorable clean layout with an accessible opening as relief.
- **Teaching / fairness:** Recovery level: simplify the opening and shorten the deduction chain.

### Level 486 — The Final Kingdom — Offset Steps

- **Board / queens:** 9×9; 9 total queens, no prefilled queens.
- **Difficulty target:** Expert finale · practice.
- **Layout idea:** Author a fresh connected-region partition: arrange connected staircase boundaries with unequal step lengths. Focus attention on the staircase’s first inward turn.
- **Intended solve:** A connected staircase encodes a pair-to-triple-to-single chain.
- **Teaching / fairness:** Add one preparatory exclusion before the chapter’s main technique.

### Level 487 — The Final Kingdom — Bent Ribbon

- **Board / queens:** 9×9; 9 total queens, no prefilled queens.
- **Difficulty target:** Expert finale · practice.
- **Layout idea:** Author a fresh connected-region partition: give one region a short connected L-shaped ribbon and its neighbor a complementary bend. Focus attention on the elbow of the ribbon.
- **Intended solve:** Interlocking elbows create two different valid reservations in sequence.
- **Teaching / fairness:** Keep connected bends readable; the hint explains candidate sets rather than color area.

### Level 488 — The Final Kingdom — Central Window

- **Board / queens:** 9×9; 9 total queens, no prefilled queens.
- **Difficulty target:** Expert finale · practice.
- **Layout idea:** Author a fresh connected-region partition: put a compact region near the center with connected neighbors on different sides. Focus attention on the central boundary.
- **Intended solve:** A central-window clue sends progress outward before returning to the center.
- **Teaching / fairness:** Move the reasoning to the interior while retaining a recognizable opening.

### Level 489 — The Final Kingdom — Uneven Shores

- **Board / queens:** 9×9; 9 total queens, no prefilled queens.
- **Difficulty target:** Expert finale · practice.
- **Layout idea:** Author a fresh connected-region partition: use two opposing edge regions with deliberately different depths. Focus attention on the deeper edge region.
- **Intended solve:** Opposing edge subsets jointly open a broad middle kingdom.
- **Teaching / fairness:** Compare clues on opposite sides; either valid deduction order is acceptable.

### Level 490 — The Final Kingdom — Open Courtyard

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Expert finale · practice.
- **Layout idea:** Author a fresh connected-region partition: place a broad connected region around two clearly separated compact neighbors. Focus attention on the space between the compact regions.
- **Intended solve:** Use a balanced expert checkpoint with clear intermediate rewards.
- **Teaching / fairness:** Checkpoint: confirm the skill without introducing a new rule.

### Level 491 — The Final Kingdom — Distant Partners

- **Board / queens:** 9×9; 9 total queens, no prefilled queens.
- **Difficulty target:** Expert finale · integration.
- **Layout idea:** Author a fresh connected-region partition: separate the two important shapes across the board while their candidate lines overlap. Focus attention on the shared candidate lines.
- **Intended solve:** Distant regions form a triple, then a pair, then a local-touch deduction.
- **Teaching / fairness:** Increase scanning distance while keeping the logical relationship explicit.

### Level 492 — The Final Kingdom — Turned Key

- **Board / queens:** 9×9; 9 total queens, no prefilled queens.
- **Difficulty target:** Expert finale · integration.
- **Layout idea:** Author a fresh connected-region partition: orient the key clue horizontally while the surrounding useful deduction is vertical. Focus attention on the perpendicular line.
- **Intended solve:** Alternate axes in a long chain that revisits earlier colors.
- **Teaching / fairness:** Change axis and clue orientation; use an independently authored partition.

### Level 493 — The Final Kingdom — Three Corners

- **Board / queens:** 9×9; 9 total queens, no prefilled queens.
- **Difficulty target:** Expert finale · integration.
- **Layout idea:** Author a fresh connected-region partition: use compact regions near three corners and a connected middle region. Focus attention on the corner with the fewest candidates.
- **Intended solve:** Three corner shapes interact through a central subset reservation.
- **Teaching / fairness:** Offer several plausible-looking shapes, but keep the decisive candidate relationship explainable.

### Level 494 — The Final Kingdom — Narrow Waist

- **Board / queens:** 9×9; 9 total queens, no prefilled queens.
- **Difficulty target:** Expert finale · integration.
- **Layout idea:** Author a fresh connected-region partition: create a connected region with a one-cell-wide neck joining two wider parts. Focus attention on the candidates on either side of the neck.
- **Intended solve:** A connected waist-shaped region receives the final forced queen after its two pockets resolve.
- **Teaching / fairness:** Distinguish connected region shape from live candidate positions; never treat eliminated cells as walls.

### Level 495 — The Final Kingdom — Soft Landing

- **Board / queens:** 8×8; 8 total queens, no prefilled queens.
- **Difficulty target:** Recovery · easier than nearby levels.
- **Layout idea:** Author a fresh connected-region partition: use uncomplicated rectangular pieces with one offset boundary and an obvious entry clue. Focus attention on the clean entry clue.
- **Intended solve:** Give a calmer elegant puzzle before the closing five levels.
- **Teaching / fairness:** Recovery level: one obvious opening and a shorter finish.

### Level 496 — The Final Kingdom — Nested Elbows

- **Board / queens:** 9×9; 9 total queens, no prefilled queens.
- **Difficulty target:** Expert finale · integration.
- **Layout idea:** Author a fresh connected-region partition: use two interlocking connected L-shaped regions with a third region outside them. Focus attention on the inner elbow.
- **Intended solve:** A sustained known-technique chain reveals the first queen and then several more.
- **Teaching / fairness:** Combine the chapter technique with one previously learned deduction.

### Level 497 — The Final Kingdom — Broken Balance

- **Board / queens:** 9×9; 9 total queens, no prefilled queens.
- **Difficulty target:** Expert finale · integration.
- **Layout idea:** Author a fresh connected-region partition: make two sides nearly balanced but add one deliberate region-boundary offset. Focus attention on the asymmetric offset.
- **Intended solve:** One small asymmetry supplies the final missing exclusion of a triple.
- **Teaching / fairness:** Use a visible asymmetry; avoid color similarity as the source of difficulty.

### Level 498 — The Final Kingdom — Many Borders

- **Board / queens:** 9×9; 9 total queens, no prefilled queens.
- **Difficulty target:** Expert finale · integration.
- **Layout idea:** Author a fresh connected-region partition: let several regions meet near one useful candidate, keeping their outlines readable. Focus attention on the meeting of boundaries.
- **Intended solve:** Several boundaries meet at the last advanced all-candidate deduction.
- **Teaching / fairness:** Add an extra interaction, but preserve thick readable region boundaries.

### Level 499 — The Final Kingdom — Long Return

- **Board / queens:** 9×9; 9 total queens, no prefilled queens.
- **Difficulty target:** Expert finale · integration.
- **Layout idea:** Author a fresh connected-region partition: extend the important region from an edge into the interior and back along a different row. Focus attention on the region’s interior endpoint.
- **Intended solve:** Rehearse the finale: edge reservation, interior subset, return to the original region.
- **Teaching / fairness:** Rehearsal: combine two established techniques with clear intermediate progress.

### Level 500 — The Final Kingdom — Chapter Crown

- **Board / queens:** 9×9; 9 total queens, no prefilled queens.
- **Difficulty target:** Expert finale · chapter finale.
- **Layout idea:** Author a fresh connected-region partition: combine an edge clue, an interior interaction, and a clear final region. Focus attention on the link between edge and interior.
- **Intended solve:** Use an original nine-queen board with multiple justified opening deductions, a row/column/region synthesis in the middle, and a clearly forced final crown.
- **Teaching / fairness:** Chapter finale: demonstrate mastery, then finish through rewarding forced placements.

## Planning boundary

This completes the 500-idea catalog. It does not promise 500 verified puzzles yet.
Implementation should begin with the revised tutorials, then proceed chapter by
chapter, admitting only boards that pass the uniqueness, deduction, visual, and
player-experience gates above. No runtime level files were generated by this work.
