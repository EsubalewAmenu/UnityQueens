using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Queens
{
    [Serializable]
    public sealed class QueensLevel
    {
        public int id, size;
        public string title, introduction;
        public int[] regions, solution;

        public void Validate()
        {
            if (id < 1 || size < 4 || size > 12 || regions == null || regions.Length != size * size)
                throw new ArgumentException("Invalid Queens board dimensions.");
            if (regions.Any(r => r < 0 || r >= size)) throw new ArgumentException("Invalid region ID.");
            for (int region = 0; region < size; region++)
            {
                var cells = Enumerable.Range(0, regions.Length).Where(i => regions[i] == region).ToList();
                if (cells.Count == 0) throw new ArgumentException("Missing colored region.");
                var visited = new HashSet<int> { cells[0] };
                var queue = new Queue<int>(); queue.Enqueue(cells[0]);
                while (queue.Count > 0)
                {
                    int cell = queue.Dequeue();
                    foreach (int next in cells)
                        if (Math.Abs(cell / size - next / size) + Math.Abs(cell % size - next % size) == 1 && visited.Add(next))
                            queue.Enqueue(next);
                }
                if (visited.Count != cells.Count) throw new ArgumentException("Regions must be connected.");
            }
            if (solution == null || solution.Length != size || solution.Distinct().Count() != size ||
                solution.Any(c => c < 0 || c >= regions.Length)) throw new ArgumentException("Invalid solution.");
            for (int a = 0; a < solution.Length; a++)
                for (int b = a + 1; b < solution.Length; b++)
                    if (Conflicts(solution[a], solution[b])) throw new ArgumentException("Solution breaks Queens rules.");
            if (CountSolutions(2) != 1) throw new ArgumentException("Puzzle must have exactly one solution.");
        }

        public bool Conflicts(int a, int b)
        {
            int ar = a / size, ac = a % size, br = b / size, bc = b % size;
            return ar == br || ac == bc || regions[a] == regions[b] ||
                   (Math.Abs(ar - br) <= 1 && Math.Abs(ac - bc) <= 1);
        }

        public int CountSolutions(int limit = 2)
        {
            int count = 0;
            var placed = new List<int>();
            Action<int> visit = null;
            visit = row => {
                if (count >= limit) return;
                if (row == size) { count++; return; }
                for (int col = 0; col < size; col++)
                {
                    int cell = row * size + col;
                    if (placed.Any(p => Conflicts(p, cell))) continue;
                    placed.Add(cell); visit(row + 1); placed.RemoveAt(placed.Count - 1);
                }
            };
            visit(0); return count;
        }
    }

    public static class QueensCampaign
    {
        public const int PlannedLevelCount = 500;
        private static QueensLevel[] cached;
        public static QueensLevel[] Levels
        {
            get
            {
                if (cached != null) return cached;
                var levels = Resources.LoadAll<TextAsset>("QueensLevels")
                    .Select(a => JsonUtility.FromJson<QueensLevel>(a.text)).OrderBy(l => l.id).ToArray();
                for (int i = 0; i < levels.Length; i++)
                {
                    if (levels[i].id != i + 1) throw new ArgumentException("Campaign IDs must be consecutive.");
                    levels[i].Validate();
                }
                cached = levels; return cached;
            }
        }
    }

    public sealed class QueensPuzzle
    {
        // 0 = empty, 1 = player elimination, 2 = queen.
        public QueensLevel Level { get; private set; }
        public int[] Cells { get; private set; }
        private readonly Stack<int[]> history = new Stack<int[]>();
        public bool CanUndo => history.Count > 0;
        public int QueenCount => Cells.Count(v => v == 2);
        public bool Solved => QueenCount == Level.size && ConflictCells().Count == 0;
        public QueensPuzzle(QueensLevel level) { Level = level; Cells = new int[level.size * level.size]; }
        public void Cycle(int cell)
        {
            if (cell < 0 || cell >= Cells.Length || Solved) return;
            history.Push((int[])Cells.Clone()); Cells[cell] = (Cells[cell] + 1) % 3;
        }
        public void Undo() { if (CanUndo) Cells = history.Pop(); }
        public void Clear()
        {
            if (Cells.All(v => v == 0)) return;
            history.Push((int[])Cells.Clone()); Cells = new int[Cells.Length];
        }
        public bool Restore(int[] cells)
        {
            if (cells == null || cells.Length != Cells.Length || cells.Any(v => v < 0 || v > 2)) return false;
            Cells = (int[])cells.Clone(); history.Clear(); return true;
        }
        public HashSet<int> ConflictCells()
        {
            var bad = new HashSet<int>();
            for (int a = 0; a < Cells.Length; a++) if (Cells[a] == 2)
                for (int b = a + 1; b < Cells.Length; b++) if (Cells[b] == 2 && Level.Conflicts(a, b))
                { bad.Add(a); bad.Add(b); }
            return bad;
        }
        // Explain a rule deduction; hints never reveal a stored answer or mutate the board.
        public string Hint(out int highlighted)
        {
            highlighted = -1;
            var bad = ConflictCells();
            if (bad.Count > 0) { highlighted = bad.Min(); return "The outlined queens share a row, column, color, or touch. Remove one before continuing."; }
            var queens = Enumerable.Range(0, Cells.Length).Where(c => Cells[c] == 2).ToArray();
            var candidates = new HashSet<int>(Enumerable.Range(0, Cells.Length)
                .Where(c => Cells[c] != 1 && !queens.Any(q => Level.Conflicts(c, q))));
            var units = new List<HashSet<int>>(); var names = new List<string>();
            for (int type = 0; type < 3; type++) for (int k = 0; k < Level.size; k++)
            {
                int key = k;
                var unit = new HashSet<int>(Enumerable.Range(0, Cells.Length).Where(c =>
                    type == 0 ? c / Level.size == key : type == 1 ? c % Level.size == key : Level.regions[c] == key));
                if (queens.Any(q => unit.Contains(q))) continue;
                units.Add(unit); names.Add(type == 0 ? "row " + (k + 1) : type == 1 ? "column " + (k + 1) : "region " + (char)('A' + k));
            }
            for (int i = 0; i < units.Count; i++)
            {
                var options = units[i].Where(candidates.Contains).ToArray();
                if (options.Length == 0) return "There is no available square in " + names[i] + ". Undo a queen or an X and reconsider.";
                if (options.Length == 1)
                {
                    highlighted = options[0];
                    return "Only " + Position(highlighted) + " remains in " + names[i] + ". Place its queen there.";
                }
            }
            for (int i = 0; i < units.Count; i++)
            {
                var options = units[i].Where(candidates.Contains).ToArray();
                foreach (int cell in candidates.OrderBy(c => c))
                    if (!units[i].Contains(cell) && options.All(p => Level.Conflicts(p, cell)))
                    {
                        highlighted = cell;
                        return "Every possible queen in " + names[i] + " conflicts with " + Position(cell) + ". Mark that square X.";
                    }
            }
            return Solved ? "Every queen is in harmony. Puzzle complete!" : "Look for a color confined to one row or column. That line belongs to its queen.";
        }
        private string Position(int cell) => "R" + (cell / Level.size + 1) + " C" + (cell % Level.size + 1);
    }
}
