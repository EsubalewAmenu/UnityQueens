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
        public static void VerifyAndRender(){Run();QueensAdTests.Run();QueensPreview.Render();}
        [MenuItem("Tools/Queens/Validate Campaign")]
        public static void Run()
        {
            int assertions=0;
            Action<bool,string> check=(ok,message)=>{assertions++;if(!ok)throw new Exception(message);};
            var levels=QueensCampaign.Levels;check(levels.Length==10,"Ten levels ship.");
            foreach(var level in levels)
            {
                level.Validate();check(level.CountSolutions(100)==1,"Unique full board: "+level.id);
                check(level.givens.Length==(level.id==1?2:level.id==2?1:0),"Only tutorials have fixed queens.");
                check((level.lesson!=null)==(level.id<=2),"Only Levels 1 and 2 are tutorials.");
                var puzzle=new QueensPuzzle(level);check(!puzzle.Solved,"Initial board does not win.");
                int target;string prompt=puzzle.Guidance(out target);
                check(level.id<=2||target==-1,"No automatic square hint on normal levels.");
                foreach(int given in level.givens){puzzle.Cycle(given);check(puzzle.Cells[given]==2&&!puzzle.CanUndo,"Fixed queen immutable.");}
                int cell=Enumerable.Range(0,puzzle.Cells.Length).First(c=>!puzzle.IsGiven(c));
                puzzle.Cycle(cell);check(puzzle.Cells[cell]==1,"First tap is X.");
                puzzle.Cycle(cell);check(puzzle.Cells[cell]==2,"Second tap is queen.");
                puzzle.Undo();check(puzzle.Cells[cell]==1,"Undo works.");
                puzzle.Clear();check(puzzle.QueenCount==level.givens.Length,"Clear keeps only tutorial givens.");
                puzzle.Undo();check(puzzle.Cells[cell]==1,"Clear is undoable.");
                var stale=puzzle.Capture();stale.revision--;check(!puzzle.Restore(stale),"Old tutorial saves rejected.");
                check(!puzzle.Restore(new[]{99}),"Malformed board rejected.");
                puzzle=new QueensPuzzle(level);var steps=new List<string>();
                for(int step=0;step<level.size*level.size*3&&!puzzle.Solved;step++)
                {
                    string hint=puzzle.Hint(out target);check(target>=0,"No-guess progress: "+level.id+" "+hint);steps.Add(hint);
                    if(hint.StartsWith("Only ")){puzzle.Cycle(target);puzzle.Cycle(target);}
                    else{check(hint.StartsWith("Every possible queen"),"Unexpected deduction.");puzzle.Cycle(target);}
                }
                check(puzzle.Solved,"Rule hints solve level "+level.id);
                var restored=new QueensPuzzle(level);check(restored.Restore(puzzle.Capture())&&restored.Solved,"Solved save resumes.");
                File.WriteAllText("Docs/level-"+level.id+"-deductions.txt",string.Join("\n",steps)+"\n");
            }
            string result="PASS: "+assertions+" puzzle assertions. Two guided tutorials and eight normal empty-board puzzles; all uniquely solvable by rule deductions. Undo/Clear, fixed queens, and save revisions validated.\n";
            File.WriteAllText("Docs/validation-results.txt",result);Debug.Log(result);
        }
    }
    [InitializeOnLoad]
    public static class QueensProjectSettings
    {
        static QueensProjectSettings(){EditorApplication.delayCall+=()=>{
            PlayerSettings.defaultInterfaceOrientation=UIOrientation.Portrait;
            PlayerSettings.allowedAutorotateToPortrait=true;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown=false;
            PlayerSettings.allowedAutorotateToLandscapeLeft=false;
            PlayerSettings.allowedAutorotateToLandscapeRight=false;
        };}
    }
}
