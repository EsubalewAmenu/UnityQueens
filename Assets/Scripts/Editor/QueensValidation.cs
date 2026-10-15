using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Queens.Editor
{
    public static class QueensValidation
    {
        public static void VerifyAndRender() { Run(); QueensPreview.Render(); }

        [MenuItem("Tools/Queens/Validate Tutorial Campaign")]
        public static void Run()
        {
            int assertions=0;
            Action<bool,string> check=(condition,message)=>{assertions++;if(!condition)throw new Exception(message);};
            var levels=QueensCampaign.Levels;
            check(levels.Length==10,"Exactly ten tutorials must ship.");
            int[] givenCounts={2,1,0,2,2,2,2,2,1,1};
            foreach(var level in levels)
            {
                level.Validate();check(level.CountSolutions(100)==1,"Underlying board is unique: "+level.id);
                check(level.givens.Length==givenCounts[level.id-1],"Catalog assistance count: "+level.id);
                check(level.size==(level.id==8?5:4),"Tutorial board dimensions: "+level.id);
                var puzzle=new QueensPuzzle(level);
                check(!puzzle.Solved,"Initial board cannot win.");
                check(puzzle.QueenCount==level.givens.Length,"All givens present initially.");
                foreach(int given in level.givens)
                {
                    puzzle.Cycle(given);check(puzzle.Cells[given]==2 && !puzzle.CanUndo,"Fixed queen cannot be edited.");
                }
                int guideTarget;var initialGuide=puzzle.Guidance(out guideTarget);
                check(initialGuide.Length>0,"Lesson has instruction.");
                if(level.id==1)check(guideTarget==1,"Level 1 points to lavender singleton.");
                if(level.id==2)check(guideTarget==-1,"Level 2 reveals no unsolicited target.");
                if(level.id==9||level.id==10)
                {
                    int exercise=level.lesson.exerciseCell;
                    int blocked=Enumerable.Range(0,puzzle.Cells.Length).First(c=>c!=exercise&&!puzzle.IsGiven(c));
                    puzzle.Cycle(blocked);check(puzzle.Cells[blocked]==0,"Exercise precedes other board edits.");
                    check(guideTarget==exercise,"Exercise highlights the requested note.");
                    puzzle.Cycle(exercise);check(puzzle.Cells[exercise]==1&&puzzle.NotePracticed,"First tap practices an X.");
                    var resumed=new QueensPuzzle(level);check(resumed.Restore(puzzle.Capture()),"Exercise save restores.");
                    if(level.id==10)
                    {
                        check(!resumed.ExerciseComplete&&resumed.CanUndo,"Pending Undo is usable after reload.");
                        resumed.Undo();check(resumed.ExerciseComplete&&resumed.Cells[exercise]==0,"Undo removes the practice note after reload.");
                        puzzle.Undo();check(puzzle.UndoPracticed&&puzzle.ExerciseComplete,"Undo lesson advances.");
                        check(puzzle.Guidance(out guideTarget).Contains("note is gone"),"Undo feedback transitions to legal placement.");
                    }
                    else check(puzzle.ExerciseComplete,"X lesson advances.");
                }
                int editable=Enumerable.Range(0,puzzle.Cells.Length).First(c=>!puzzle.IsGiven(c)&&puzzle.Cells[c]==0);
                puzzle.Cycle(editable);check(puzzle.Cells[editable]==1,"First tap marks X.");
                puzzle.Cycle(editable);check(puzzle.Cells[editable]==2,"Second tap places queen.");
                puzzle.Undo();check(puzzle.Cells[editable]==1,"Undo restores prior note.");
                puzzle.Clear();check(puzzle.QueenCount==level.givens.Length&&puzzle.PlayerQueenCount==0,"Clear preserves givens.");
                check(!puzzle.NotePracticed&&!puzzle.UndoPracticed,"Clear resets tutorial exercises.");
                puzzle.Undo();check(puzzle.Cells[editable]==1,"Clear remains undoable.");
                check(!puzzle.Restore(new[]{9}),"Malformed saves rejected.");
                var stale=puzzle.Capture();stale.revision--;
                check(!puzzle.Restore(stale),"Changed level revisions reject stale boards.");
                if(level.givens.Length>0)
                {
                    var invalid=puzzle.Capture();invalid.cells[level.givens[0]]=0;
                    check(!puzzle.Restore(invalid),"A save cannot remove a fixed queen.");
                }
                // Follow explanatory rule hints without reading the answer array.
                puzzle=new QueensPuzzle(level);var steps=new List<string>();
                if(!puzzle.ExerciseComplete)
                {
                    steps.Add(puzzle.Guidance(out guideTarget));puzzle.Cycle(level.lesson.exerciseCell);
                    if(level.id==10){steps.Add(puzzle.Guidance(out guideTarget));puzzle.Undo();}
                }
                for(int step=0;step<level.size*level.size*2&&!puzzle.Solved;step++)
                {
                    int cell;string hint=puzzle.Hint(out cell);check(cell>=0,"No-guess hint progress on "+level.id+": "+hint);
                    steps.Add(hint);
                    if(hint.StartsWith("Only ")) {puzzle.Cycle(cell);puzzle.Cycle(cell);}
                    else {check(hint.StartsWith("Every possible queen"),"Unexpected hint: "+hint);puzzle.Cycle(cell);}
                }
                check(puzzle.Solved,"Rule hints solve level "+level.id);
                var copy=puzzle.Capture();var restored=new QueensPuzzle(level);
                check(restored.Restore(copy)&&restored.Solved,"Solved progress reloads including tutorial flags.");
                copy.cells[0]=9;check(restored.Cells[0]!=9,"Restore clones the input array.");
                File.WriteAllText("Docs/level-"+level.id+"-deductions.txt",string.Join("\n",steps)+"\n");
                // The authored tutorial order must itself consist of singles.
                puzzle=new QueensPuzzle(level);
                if(!puzzle.ExerciseComplete){puzzle.Cycle(level.lesson.exerciseCell);if(level.id==10)puzzle.Undo();}
                foreach(int cell in level.lesson.order)
                {
                    var candidates=Enumerable.Range(0,puzzle.Cells.Length).Where(c=>puzzle.Cells[c]!=1&&
                        !Enumerable.Range(0,puzzle.Cells.Length).Any(q=>puzzle.Cells[q]==2&&level.Conflicts(c,q))).ToArray();
                    check(candidates.Contains(cell)&&
                        (candidates.Count(c=>c/level.size==cell/level.size)==1||
                         candidates.Count(c=>c%level.size==cell%level.size)==1||
                         candidates.Count(c=>level.regions[c]==level.regions[cell])==1),"Tutorial step is a direct single: "+level.id);
                    puzzle.Cycle(cell);puzzle.Cycle(cell);
                }
                check(puzzle.Solved,"Authored tutorial path wins: "+level.id);
            }
            var touch=new QueensPuzzle(levels[6]);touch.Cycle(10);touch.Cycle(10);
            check(touch.ConflictExplanation().Contains("touch diagonally"),"Level 7 explains the specific corner conflict.");
            touch.Undo();check(touch.ConflictCells().Count==0,"Corner mistake is reversible.");
            var far=levels[7];check(far.solution.Contains(10)&&far.solution.Contains(22)&&!far.Conflicts(10,22),"Level 8 has actual distant diagonal solution queens.");
            check(Math.Abs(10/far.size-22/far.size)==2&&Math.Abs(10%far.size-22%far.size)==2,"Distant diagonal spans exactly two rows and columns.");
            var note=new QueensPuzzle(levels[8]);check(note.Level.givens.Any(q=>q%4==note.Level.lesson.exerciseCell%4),"Level 9 marks a taken column.");
            var undoLesson=levels[9];check(undoLesson.solution.Contains(undoLesson.lesson.exerciseCell),"Level 10 practice X is explicitly on a legal solution square.");
            var result="PASS: "+assertions+" assertions. All 10 tutorial boards are connected, uniquely solvable, and solvable by direct deductions. Fixed queens, exercises, Undo/Clear, save revisions, and reloads validated.\n";
            File.WriteAllText("Docs/validation-results.txt",result);Debug.Log(result);
        }
    }

    [InitializeOnLoad]
    public static class QueensProjectSettings
    {
        static QueensProjectSettings()
        {
            EditorApplication.delayCall+=()=>{
                PlayerSettings.defaultInterfaceOrientation=UIOrientation.Portrait;
                PlayerSettings.allowedAutorotateToPortrait=true;
                PlayerSettings.allowedAutorotateToPortraitUpsideDown=false;
                PlayerSettings.allowedAutorotateToLandscapeLeft=false;
                PlayerSettings.allowedAutorotateToLandscapeRight=false;
            };
        }
    }
}
