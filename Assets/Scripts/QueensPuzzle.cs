using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Queens
{
    [Serializable]
    public sealed class QueensLesson
    {
        public string focus;
        public int[] order;
        public string[] prompts, feedback, exercisePrompts;
        public bool showTarget;
        public int anchorCell = -1, exerciseCell = -1;
    }

    [Serializable]
    public sealed class QueensBoardState
    {
        public int revision;
        public int[] cells;
        public bool notePracticed, undoPracticed;
    }

    [Serializable]
    public sealed class QueensLevel
    {
        public int id, size, revision;
        public bool tutorial;
        public string title, introduction;
        public int[] regions, solution;
        public int[] givens = new int[0];
        public QueensLesson lesson;

        public void Validate()
        {
            if(!tutorial)lesson=null;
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
            if (givens == null) givens = new int[0];
            if (givens.Distinct().Count() != givens.Length || givens.Any(c => !solution.Contains(c)))
                throw new ArgumentException("Tutorial givens must be distinct solution queens.");
            if (lesson != null)
            {
                if (lesson.order == null || !new HashSet<int>(lesson.order).SetEquals(solution.Except(givens)) ||
                    lesson.order.Length != size - givens.Length || lesson.prompts == null ||
                    lesson.prompts.Length != lesson.order.Length || lesson.feedback == null || lesson.feedback.Length != lesson.order.Length)
                    throw new ArgumentException("Tutorial placements must cover exactly the remaining queens.");
                if ((lesson.focus == "mark" || lesson.focus == "undo") &&
                    (lesson.exerciseCell < 0 || lesson.exerciseCell >= regions.Length || givens.Contains(lesson.exerciseCell) ||
                     lesson.exercisePrompts == null || lesson.exercisePrompts.Length != (lesson.focus == "undo" ? 2 : 1)))
                    throw new ArgumentException("Invalid tutorial exercise.");
                if ((lesson.focus == "touch" || lesson.focus == "diagonal") && !givens.Contains(lesson.anchorCell))
                    throw new ArgumentException("Tutorial anchor must be a fixed queen.");
            }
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
        private readonly Stack<QueensBoardState> history = new Stack<QueensBoardState>();
        private QueensBoardState markStroke;
        private bool strokeRecorded;
        public bool NotePracticed { get; private set; }
        public bool UndoPracticed { get; private set; }
        public bool CanUndo => history.Count > 0;
        public int QueenCount => Cells.Count(v => v == 2);
        public int PlayerQueenCount => QueenCount - Level.givens.Length;
        public bool ExerciseComplete => Level.lesson == null ||
            (Level.lesson.focus != "mark" && Level.lesson.focus != "undo") ||
            (Level.lesson.focus == "mark" ? NotePracticed : UndoPracticed);
        public bool Solved => QueenCount == Level.size && ConflictCells().Count == 0 && ExerciseComplete;
        public QueensPuzzle(QueensLevel level) { Level = level; ResetCells(); }
        private void ResetCells()
        {
            Cells = new int[Level.size * Level.size];
            foreach (int cell in Level.givens) Cells[cell] = 2;
        }
        public bool IsGiven(int cell) => Level.givens.Contains(cell);
        public bool CanCycle(int cell)
        {
            if (cell < 0 || cell >= Cells.Length || IsGiven(cell) || Solved) return false;
            if (Level.lesson != null && !ExerciseComplete)
                return !NotePracticed && cell == Level.lesson.exerciseCell;
            return true;
        }
        public void Cycle(int cell)
        {
            if (!CanCycle(cell)||markStroke!=null) return;
            history.Push(Capture()); Cells[cell] = (Cells[cell] + 1) % 3;
            if (Level.lesson != null && cell == Level.lesson.exerciseCell && Cells[cell] == 1) NotePracticed = true;
        }
        public void BeginMarkStroke()
        {
            if(markStroke!=null)return;
            markStroke=Capture();strokeRecorded=false;
        }
        public bool MarkEmpty(int cell)
        {
            if(!CanCycle(cell)||Cells[cell]!=0)return false;
            RecordStroke();
            Cells[cell]=1;
            if(Level.lesson!=null&&cell==Level.lesson.exerciseCell)NotePracticed=true;
            return true;
        }
        public bool EraseMark(int cell)
        {
            if(!CanCycle(cell)||Cells[cell]!=1)return false;
            RecordStroke();Cells[cell]=0;return true;
        }
        private void RecordStroke()
        {
            if(markStroke==null)history.Push(Capture());
            else if(!strokeRecorded){history.Push(markStroke);strokeRecorded=true;}
        }
        public void EndMarkStroke(){markStroke=null;strokeRecorded=false;}
        public void Undo()
        {
            EndMarkStroke();
            if (!CanUndo) return;
            var previous = history.Pop();
            bool learnedUndo = Level.lesson != null && Level.lesson.focus == "undo" && NotePracticed &&
                Cells[Level.lesson.exerciseCell] == 1 && previous.cells[Level.lesson.exerciseCell] == 0;
            Apply(previous);
            if (learnedUndo) { NotePracticed = true; UndoPracticed = true; }
        }
        public void Clear()
        {
            EndMarkStroke();
            if (Cells.Where((v,c) => !IsGiven(c)).All(v => v == 0) && !NotePracticed && !UndoPracticed) return;
            history.Push(Capture()); ResetCells(); NotePracticed = UndoPracticed = false;
        }
        public bool Restore(int[] cells)
        {
            return Restore(new QueensBoardState { revision = Level.revision, cells = cells });
        }
        public QueensBoardState Capture() => new QueensBoardState {
            revision = Level.revision, cells = (int[])Cells.Clone(), notePracticed = NotePracticed, undoPracticed = UndoPracticed };
        public bool Restore(QueensBoardState state)
        {
            if (state == null || state.revision != Level.revision || state.cells == null || state.cells.Length != Cells.Length ||
                state.cells.Any(v => v < 0 || v > 2) || Level.givens.Any(c => state.cells[c] != 2) ||
                (state.undoPracticed && !state.notePracticed)) return false;
            EndMarkStroke();Apply(state); history.Clear();
            // A paused Undo lesson must still have its practice move available to undo.
            if (Level.lesson != null && Level.lesson.focus == "undo" && NotePracticed && !UndoPracticed)
            {
                if (Cells[Level.lesson.exerciseCell] != 1) { NotePracticed = false; return true; }
                var beforeNote = Capture(); beforeNote.cells[Level.lesson.exerciseCell] = 0; beforeNote.notePracticed = false;
                history.Push(beforeNote);
            }
            return true;
        }
        private void Apply(QueensBoardState state)
        {
            Cells = (int[])state.cells.Clone(); NotePracticed = state.notePracticed; UndoPracticed = state.undoPracticed;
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
        // Check the player's marks against the rules, independently of the
        // authored answer. Stop misleading singles from an inconsistent board.
        private bool HasContinuation(int row=0,int columns=0,int colors=0,int previousColumn=-2,int requiredQueen=-1,bool useMarks=true)
        {
            if(row==Level.size)return true;
            int queen=-1;
            if(requiredQueen>=0&&requiredQueen/Level.size==row)queen=requiredQueen%Level.size;
            else if(useMarks)for(int col=0;col<Level.size;col++)if(Cells[row*Level.size+col]==2)queen=col;
            for(int col=0;col<Level.size;col++)
            {
                int cell=row*Level.size+col,color=Level.regions[cell];
                if(useMarks&&Cells[cell]==1||queen>=0&&col!=queen||(columns&(1<<col))!=0||(colors&(1<<color))!=0||Math.Abs(col-previousColumn)<=1)continue;
                if(HasContinuation(row+1,columns|(1<<col),colors|(1<<color),col,requiredQueen,useMarks))return true;
            }
            return false;
        }
        public List<int> IncorrectQueens() => Enumerable.Range(0,Cells.Length)
            .Where(c=>Cells[c]==2&&!IsGiven(c)&&!HasContinuation(requiredQueen:c,useMarks:false)).ToList();
        private int[] groupedTargets;
        private string groupedMessage,groupedKey;
        public sealed class HintGroup
        {
            public int[] Cells;
            public string Message,Key;
            public bool MarkX;
            public string Explain(int remaining)=>MarkX?Message+" Mark the "+remaining+" highlighted square"+(remaining==1?"":"s")+" X.":Message;
        }
        public HintGroup GroupedHint()
        {
            int cell;string text=Hint(out cell);
            return new HintGroup{Cells=groupedTargets??(cell<0?new int[0]:new[]{cell}),Message=groupedMessage??text,
                Key=groupedKey??text,MarkX=groupedTargets!=null||!ExerciseComplete&&!NotePracticed&&cell>=0};
        }
        private string Exclusion(string original,string message,string key,IEnumerable<int> targets)
        {
            groupedTargets=targets.OrderBy(c=>c).ToArray();groupedMessage=message;groupedKey=key;return original;
        }
        public string Hint(out int highlighted)
        {
            groupedTargets=null;groupedMessage=groupedKey=null;
            highlighted = -1;
            if (!ExerciseComplete) return Guidance(out highlighted);
            var incorrect=IncorrectQueens();
            if(incorrect.Count>0)
            {
                highlighted=incorrect[0];
                return "The queen at "+Position(highlighted)+" cannot fit a legal completion. Remove the red queen and try again. This check uses no hint credit.";
            }
            var bad = ConflictCells();
            if (bad.Count > 0) { highlighted = bad.Min(); return "The outlined queens share a row, column, color, or touch. Remove one before continuing."; }
            if(Cells.Any(c=>c!=0)&&!HasContinuation())
                return "Your queens or X marks leave no legal completion. Use Undo to revisit your recent moves, or Clear to restart this puzzle. This check uses no hint credit.";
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
            // A color with multiple candidates can reserve a line before its queen is placed.
            // Explain this separately from a single so players learn the chapter's deduction.
            for(int region=0;region<Level.size;region++)
            {
                if(queens.Any(q=>Level.regions[q]==region))continue;
                var options=candidates.Where(c=>Level.regions[c]==region).ToArray();
                if(options.Length<2)continue;
                for(int axis=0;axis<2;axis++)
                {
                    int line=axis==0?options[0]/Level.size:options[0]%Level.size;
                    if(options.Any(c=>(axis==0?c/Level.size:c%Level.size)!=line))continue;
                    foreach(int cell in candidates.OrderBy(c=>c))
                    {
                        if(Level.regions[cell]==region||(axis==0?cell/Level.size:cell%Level.size)!=line)continue;
                        highlighted=cell;string color="region "+(char)('A'+region),kind=axis==0?"row":"column";
                        return Exclusion("Every possible queen in "+color+" is in "+kind+" "+(line+1)+". This "+kind+
                            " belongs to "+color+", so "+Position(cell)+" cannot hold another queen. Mark that square X.",
                            color+" must use "+kind+" "+(line+1)+". Other colors cannot place a queen there.",
                            "reservation:"+region+":"+axis+":"+line,
                            candidates.Where(c=>Level.regions[c]!=region&&(axis==0?c/Level.size:c%Level.size)==line));
                    }
                }
            }
            for (int i = 0; i < units.Count; i++)
            {
                var options = units[i].Where(candidates.Contains).ToArray();
                foreach (int cell in candidates.OrderBy(c => c))
                    if (!units[i].Contains(cell) && options.All(p => Level.Conflicts(p, cell)))
                    {
                        highlighted = cell;
                        string source=names[i];int color=Level.regions[options[0]];
                        if((source.StartsWith("row ")||source.StartsWith("column "))&&
                           options.All(p=>Level.regions[p]==color)&&Level.regions[cell]==color)
                            return Exclusion("Every possible queen in "+source+" is in region "+(char)('A'+color)+
                                ". This color belongs to "+source+", so "+Position(cell)+" cannot hold another queen. Mark that square X.",
                                source+" must use region "+(char)('A'+color)+". This color cannot place a queen outside that line.",
                                "line-color:"+source+":"+color,candidates.Where(c=>!units[i].Contains(c)&&Level.regions[c]==color));
                        if(options.All(p=>Math.Abs(p/Level.size-cell/Level.size)<=1&&Math.Abs(p%Level.size-cell%Level.size)<=1))
                            return Exclusion("Every possible queen in "+source+" touches "+Position(cell)+
                                ", including at a corner. Mark that square X.",
                                "Every possible queen in "+source+" touches each highlighted square, including at a corner.",
                                "touch:"+source,candidates.Where(c=>!units[i].Contains(c)&&options.All(p=>Math.Abs(p/Level.size-c/Level.size)<=1&&Math.Abs(p%Level.size-c%Level.size)<=1)));
                        var reasons=new List<string>();
                        if(options.Any(p=>p/Level.size==cell/Level.size))reasons.Add("same row");
                        if(options.Any(p=>p%Level.size==cell%Level.size))reasons.Add("same column");
                        if(options.Any(p=>Level.regions[p]==Level.regions[cell]))reasons.Add("same color");
                        if(options.Any(p=>Math.Abs(p/Level.size-cell/Level.size)<=1&&Math.Abs(p%Level.size-cell%Level.size)<=1))reasons.Add("touching");
                        return Exclusion("Every possible queen in "+source+" conflicts with "+Position(cell)+
                            " ("+string.Join(", ",reasons)+"). Mark that square X.",
                            "Every possible queen in "+source+" conflicts with each highlighted square by row, column, color, or touching.",
                            "conflict:"+source,candidates.Where(c=>!units[i].Contains(c)&&options.All(p=>Level.Conflicts(p,c))));
                    }
            }
            // Two unfinished colors confined to the same two lines reserve both.
            // Leave simpler deductions first, including on earlier campaign boards.
            for(int axis=0;axis<2;axis++)
                for(int first=0;first<Level.size;first++)
                {
                    if(queens.Any(q=>Level.regions[q]==first))continue;
                    var firstOptions=candidates.Where(c=>Level.regions[c]==first).ToArray();
                    var lines=firstOptions.Select(c=>axis==0?c/Level.size:c%Level.size).Distinct().OrderBy(v=>v).ToArray();
                    if(lines.Length!=2)continue;
                    for(int second=first+1;second<Level.size;second++)
                    {
                        if(queens.Any(q=>Level.regions[q]==second))continue;
                        var secondOptions=candidates.Where(c=>Level.regions[c]==second).ToArray();
                        var otherLines=secondOptions.Select(c=>axis==0?c/Level.size:c%Level.size).Distinct().OrderBy(v=>v).ToArray();
                        if(!lines.SequenceEqual(otherLines))continue;
                        foreach(int cell in candidates.OrderBy(c=>c))
                        {
                            if(Level.regions[cell]==first||Level.regions[cell]==second||!lines.Contains(axis==0?cell/Level.size:cell%Level.size))continue;
                            highlighted=cell;string kind=axis==0?"rows":"columns";
                            return Exclusion("Regions "+(char)('A'+first)+" and "+(char)('A'+second)+" each have candidates only in "+kind+" "+
                                (lines[0]+1)+" and "+(lines[1]+1)+". Their two queens must occupy both "+kind+
                                ", so "+Position(cell)+" cannot hold another color's queen. Mark that square X.",
                                "Regions "+(char)('A'+first)+" and "+(char)('A'+second)+" reserve "+kind+" "+(lines[0]+1)+" and "+(lines[1]+1)+". Other colors cannot place queens there.",
                                "pair:"+axis+":"+first+":"+second+":"+string.Join(",",lines),
                                candidates.Where(c=>Level.regions[c]!=first&&Level.regions[c]!=second&&lines.Contains(axis==0?c/Level.size:c%Level.size)));
                        }
                    }
                }
            // Two rows confined to two columns (or its transpose) reserve both.
            for(int axis=0;axis<2;axis++)
                for(int first=0;first<Level.size;first++)
                {
                    if(queens.Any(q=>(axis==0?q/Level.size:q%Level.size)==first))continue;
                    var firstOptions=candidates.Where(c=>(axis==0?c/Level.size:c%Level.size)==first).ToArray();
                    var lines=firstOptions.Select(c=>axis==0?c%Level.size:c/Level.size).Distinct().OrderBy(v=>v).ToArray();
                    if(lines.Length!=2)continue;
                    for(int second=first+1;second<Level.size;second++)
                    {
                        if(queens.Any(q=>(axis==0?q/Level.size:q%Level.size)==second))continue;
                        var secondOptions=candidates.Where(c=>(axis==0?c/Level.size:c%Level.size)==second).ToArray();
                        var otherLines=secondOptions.Select(c=>axis==0?c%Level.size:c/Level.size).Distinct().OrderBy(v=>v).ToArray();
                        if(!lines.SequenceEqual(otherLines))continue;
                        foreach(int cell in candidates.OrderBy(c=>c))
                        {
                            int source=axis==0?cell/Level.size:cell%Level.size,target=axis==0?cell%Level.size:cell/Level.size;
                            if(source==first||source==second||!lines.Contains(target))continue;
                            highlighted=cell;string sources=axis==0?"Rows":"Columns",targets=axis==0?"columns":"rows",kind=axis==0?"row":"column";
                            return Exclusion(sources+" "+(first+1)+" and "+(second+1)+" each have candidates only in "+targets+" "+
                                (lines[0]+1)+" and "+(lines[1]+1)+". Their two queens must occupy both "+targets+
                                ", so "+Position(cell)+" cannot hold another "+kind+"'s queen. Mark that square X.",
                                sources+" "+(first+1)+" and "+(second+1)+" reserve "+targets+" "+(lines[0]+1)+" and "+(lines[1]+1)+". Other "+sources.ToLowerInvariant()+" cannot place queens there.",
                                "line-pair:"+axis+":"+first+":"+second+":"+string.Join(",",lines),
                                candidates.Where(c=>(axis==0?c/Level.size:c%Level.size)!=first&&(axis==0?c/Level.size:c%Level.size)!=second&&lines.Contains(axis==0?c%Level.size:c/Level.size)));
                        }
                    }
                }
            // Three unfinished colors confined to a union of three lines reserve
            // those lines. Each color may use a different subset of the union.
            for(int axis=0;axis<2;axis++)
                for(int first=0;first<Level.size;first++)
                    for(int second=first+1;second<Level.size;second++)
                        for(int third=second+1;third<Level.size;third++)
                        {
                            var colors=new[]{first,second,third};
                            if(queens.Any(q=>colors.Contains(Level.regions[q])))continue;
                            var options=candidates.Where(c=>colors.Contains(Level.regions[c])).ToArray();
                            var lines=options.Select(c=>axis==0?c/Level.size:c%Level.size).Distinct().OrderBy(v=>v).ToArray();
                            if(lines.Length!=3)continue;
                            foreach(int cell in candidates.OrderBy(c=>c))
                            {
                                if(colors.Contains(Level.regions[cell])||!lines.Contains(axis==0?cell/Level.size:cell%Level.size))continue;
                                highlighted=cell;string kind=axis==0?"rows":"columns";
                                return Exclusion("Regions "+(char)('A'+first)+", "+(char)('A'+second)+" and "+(char)('A'+third)+
                                    " have candidates only in "+kind+" "+(lines[0]+1)+", "+(lines[1]+1)+" and "+(lines[2]+1)+
                                    ". Their three queens must occupy all three "+kind+", so "+Position(cell)+
                                    " cannot hold another color's queen. Mark that square X.",
                                    "Regions "+(char)('A'+first)+", "+(char)('A'+second)+" and "+(char)('A'+third)+" reserve "+kind+" "+string.Join(", ",lines.Select(l=>(l+1).ToString()))+". Other colors cannot place queens there.",
                                    "triple:"+axis+":"+string.Join(",",colors)+":"+string.Join(",",lines),
                                    candidates.Where(c=>!colors.Contains(Level.regions[c])&&lines.Contains(axis==0?c/Level.size:c%Level.size)));
                            }
                        }
            return Solved ? "Every queen is in harmony. Puzzle complete!" : "Look for a color confined to one row or column. That line belongs to its queen.";
        }
        public string Guidance(out int highlighted)
        {
            highlighted = -1;
            var lesson = Level.lesson;
            if (lesson == null) return Level.introduction;
            if (!ExerciseComplete)
            {
                if (!NotePracticed) { highlighted = lesson.exerciseCell; return lesson.exercisePrompts[0]; }
                return lesson.exercisePrompts[1];
            }
            for (int step = 0; step < lesson.order.Length; step++)
                if (Cells[lesson.order[step]] != 2)
                {
                    if (lesson.showTarget) highlighted = lesson.order[step];
                    return lesson.prompts[step];
                }
            return "All queens are in harmony. Tutorial complete!";
        }
        public string ConflictExplanation()
        {
            for (int a = 0; a < Cells.Length; a++) if (Cells[a] == 2)
                for (int b = a + 1; b < Cells.Length; b++) if (Cells[b] == 2 && Level.Conflicts(a,b))
                {
                    string pair = Position(a) + " and " + Position(b);
                    if (Math.Abs(a / Level.size - b / Level.size) == 1 && Math.Abs(a % Level.size - b % Level.size) == 1)
                        return pair + " touch diagonally. Queens cannot share a corner. Tap to remove one, or use Undo.";
                    if (a / Level.size == b / Level.size) return pair + " share a row. Each row needs exactly one queen.";
                    if (a % Level.size == b % Level.size) return pair + " share a column. Each column needs exactly one queen.";
                    return pair + " share region " + (char)('A' + Level.regions[a]) + ". Each color needs exactly one queen.";
                }
            return "";
        }
        private string Position(int cell) => "R" + (cell / Level.size + 1) + " C" + (cell % Level.size + 1);
    }
}
