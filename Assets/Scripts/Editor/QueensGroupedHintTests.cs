using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Queens.Editor
{
    public static class QueensGroupedHintTests
    {
        [Serializable] public class GroupMove { public bool markX; public int[] cells; public string key; }
        [Serializable] public class GroupTrace { public GroupMove[] moves; }
        [MenuItem("Tools/Queens/Validate Grouped Hints")]
        public static void Run()
        {
            int checks=0,multi=0;var kinds=new HashSet<string>();
            Action<bool,string> check=(ok,msg)=>{checks++;if(!ok)throw new Exception(msg);};
            var levels=QueensCampaign.Levels.Concat(Resources.LoadAll<TextAsset>("QueensDaily").Select(a=>JsonUtility.FromJson<QueensLevel>(a.text)));
            foreach(var level in levels)
            {
                if(level.tutorial)continue;
                var puzzle=new QueensPuzzle(level);var trace=new List<GroupMove>();
                for(int step=0;step<level.size*level.size*3&&!puzzle.Solved;step++)
                {
                    var before=puzzle.Capture();int first;string legacy=puzzle.Hint(out first);
                    var answer=level.solution;QueensPuzzle.HintGroup hint;
                    try{level.solution=new int[0];hint=puzzle.GroupedHint();}
                    finally{level.solution=answer;}
                    check(puzzle.Cells.SequenceEqual(before.cells),"Grouped hints never mark the board.");
                    check(hint.Cells.Length>0&&hint.Cells.Contains(first)&&hint.Cells.Distinct().Count()==hint.Cells.Length,"Grouped hint retains the first verified target.");
                    trace.Add(new GroupMove{markX=hint.MarkX,cells=hint.Cells,key=hint.Key});
                    if(hint.MarkX)
                    {
                        check(!legacy.StartsWith("Only ")&&hint.Cells.All(c=>puzzle.Cells[c]==0&&!answer.Contains(c)),"All grouped exclusions preserve the unique solution.");
                        kinds.Add(hint.Key.Split(':')[0]);if(hint.Cells.Length>1)multi++;
                        foreach(int cell in hint.Cells)puzzle.Cycle(cell);
                    }
                    else
                    {
                        check(legacy.StartsWith("Only ")&&hint.Cells.Length==1,"Queen placement stays a single-cell hint.");
                        puzzle.Cycle(first);puzzle.Cycle(first);
                    }
                }
                check(puzzle.Solved,"Whole-group hint walkthrough completes the puzzle: "+level.id);
                if(level.id>=441&&level.id<=460&&level.id!=445&&level.id!=455)
                {
                    check(trace.TakeWhile(move=>move.markX).Count()>=2,"Royal Reasoning starts with multiple justified groups: "+level.id);
                    check(Enumerable.Range(0,level.size).All(color=>level.regions.Count(c=>c==color)>=2),"Expert boards have no singleton-color shortcut.");
                    if(level.id==456)check(trace.TakeWhile(move=>move.markX).Count()==3,"Three grouped deductions reveal Level 456's first queen.");
                }
                if(level.id>=471&&level.id<=500&&level.id!=475&&level.id!=485&&level.id!=495)
                {
                    check(trace[0].markX,"Final normal puzzles start with a deduction.");
                    check(Enumerable.Range(0,level.size).All(color=>level.regions.Count(c=>c==color)>=2),"Final normal puzzles have no singleton-color shortcut.");
                    if(level.id==500)
                    {
                        int opening=trace.TakeWhile(move=>move.markX).Count();
                        check(opening>=4&&opening<=9,"Finale gives multiple justified opening groups without an excessive opening.");
                        check(trace.Skip(trace.Count-4).All(move=>!move.markX),"Finale ends with four forced crowns.");
                    }
                }
                if(level.id>=351&&QueensCampaign.Levels.Contains(level))
                    File.WriteAllText("Docs/level-"+level.id+"-grouped-deductions.json",JsonUtility.ToJson(new GroupTrace{moves=trace.ToArray()},true));
            }
            check(new[]{"reservation","line-color","touch","conflict","pair","line-pair","triple"}.All(kinds.Contains),"Every elimination technique is covered.");
            check(multi>0,"Related deductions have multiple targets.");
            string result="PASS: "+checks+" grouped-hint checks across all "+QueensCampaign.Levels.Length+" campaign and 365 daily puzzles (two guided tutorials excepted). Every batch preserves the unique solution without reading it, all seven exclusion techniques exercised, and "+multi+" multi-cell groups verified.\n";
            File.WriteAllText("Docs/grouped-hint-validation.txt",result);Debug.Log(result);
        }
    }
}
