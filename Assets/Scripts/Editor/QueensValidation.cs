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

        [MenuItem("Tools/Queens/Validate Opening Puzzles")]
        public static void Run()
        {
            int assertions=0;
            Action<bool,string> check=(condition,message)=>{assertions++;if(!condition)throw new Exception(message);};
            var levels=QueensCampaign.Levels;
            check(levels.Length==2,"Exactly two opening puzzles must ship.");
            foreach(var level in levels)
            {
                level.Validate();check(level.CountSolutions(100)==1,"Unique solution "+level.id);
                var puzzle=new QueensPuzzle(level);
                check(!puzzle.Solved,"Empty board cannot win.");
                puzzle.Cycle(0);check(puzzle.Cells[0]==1,"First tap marks X.");
                puzzle.Cycle(0);check(puzzle.Cells[0]==2,"Second tap places queen.");
                puzzle.Cycle(1);puzzle.Cycle(1);
                check(puzzle.ConflictCells().SetEquals(new[]{0,1}),"Shared-row conflicts highlight both queens.");
                puzzle.Undo();check(puzzle.Cells[1]==1,"Undo restores prior mark.");
                puzzle.Clear();check(puzzle.QueenCount==0,"Clear removes queens.");
                puzzle.Undo();check(puzzle.Cells[0]==2,"Clear is undoable.");
                check(!puzzle.Restore(new[]{9}),"Malformed saves rejected.");
                var saved=new int[level.size*level.size];foreach(int cell in level.solution)saved[cell]=2;
                check(puzzle.Restore(saved)&&puzzle.Solved,"Valid solution wins.");
                saved[0]=9;check(puzzle.Cells[0]!=9,"Restore clones save data.");
                check(!level.Conflicts(level.solution[0],level.solution[2]),"Distant diagonals must be allowed.");
                // Follow only hints based on current constraints. No stored solution is consulted.
                puzzle=new QueensPuzzle(level);var steps=new List<string>();
                for(int step=0;step<level.size*level.size*2 && !puzzle.Solved;step++)
                {
                    int cell;string hint=puzzle.Hint(out cell);check(cell>=0,"Opening puzzle requires no guessing: "+hint);
                    steps.Add(hint);
                    if(hint.StartsWith("Only ")) {puzzle.Cycle(cell);puzzle.Cycle(cell);}
                    else {check(hint.StartsWith("Every possible queen"),"Unexpected hint: "+hint);puzzle.Cycle(cell);}
                }
                check(puzzle.Solved,"Hint deductions solve level "+level.id);
                File.WriteAllText("Docs/level-"+level.id+"-deductions.txt",string.Join("\n",steps)+"\n");
            }
            var adjacent=new QueensLevel {size=5,regions=new[]{0,1,2,3,4,1,2,3,4,0,2,3,4,0,1,3,4,0,1,2,4,0,1,2,3}};
            check(adjacent.Conflicts(0,6),"Adjacent diagonal forbidden.");
            check(!adjacent.Conflicts(0,12),"Distant diagonal allowed.");
            var result="PASS: "+assertions+" assertions. Both boards are connected, uniquely solvable, and solvable by rule deductions without guessing.\n";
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
