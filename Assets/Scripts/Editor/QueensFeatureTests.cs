using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace Queens.Editor
{
    public static class QueensFeatureTests
    {
        [MenuItem("Tools/Queens/Validate Daily Puzzles and Feedback")]
        public static void Run()
        {
            int checks=0;Action<bool,string> check=(ok,msg)=>{checks++;if(!ok)throw new Exception(msg);};
            var assets=Resources.LoadAll<TextAsset>("QueensDaily");check(assets.Length==365,"365 daily boards ship.");
            foreach(var asset in assets)
            {
                var level=JsonUtility.FromJson<QueensLevel>(asset.text);level.Validate();
                check(!level.tutorial&&level.givens.Length==0&&level.size==6,"Daily boards start empty at six queens.");
                var puzzle=new QueensPuzzle(level);int notes=0;
                for(int step=0;step<108&&!puzzle.Solved;step++)
                {
                    int target;string hint=puzzle.Hint(out target);check(target>=0,"Daily hint stalled: "+asset.name);
                    if(hint.StartsWith("Only ")){puzzle.Cycle(target);puzzle.Cycle(target);}
                    else{puzzle.Cycle(target);notes++;}
                }
                check(puzzle.Solved&&notes>=2&&notes<=12,"Daily puzzle has a fair logical finish: "+asset.name);
            }
            check(QueensDaily.Index(QueensDaily.Epoch)==1&&QueensDaily.Index(QueensDaily.Epoch.AddDays(364))==365&&QueensDaily.Index(QueensDaily.Epoch.AddDays(365))==1,"Daily rotation is stable across the full pool.");
            check(QueensDaily.Index(QueensDaily.Epoch.AddHours(23))==1&&QueensDaily.Index(QueensDaily.Epoch.AddDays(-1))==365,"Local-day selection ignores time and handles earlier clocks.");
            var dates=new[]{new DateTime(2096,2,28),new DateTime(2096,2,29),new DateTime(2096,3,1),new DateTime(2096,3,3)};
            var keys=dates.SelectMany(d=>new[]{QueensDaily.BoardKey(d),QueensDaily.CompleteKey(d)}).Concat(new[]{QueensDaily.Prefix+"Dates",QueensFeedback.Prefix+"Sound",QueensFeedback.Prefix+"Haptics",QueensFeedback.Prefix+"Motion"}).ToArray();
            var existed=new HashSet<string>(keys.Where(PlayerPrefs.HasKey));
            var strings=keys.Where(k=>k.Contains("Board")||k.EndsWith("Dates")).ToDictionary(k=>k,k=>PlayerPrefs.GetString(k));
            var ints=keys.Except(strings.Keys).ToDictionary(k=>k,k=>PlayerPrefs.GetInt(k));
            try
            {
                foreach(string key in keys)PlayerPrefs.DeleteKey(key);
                check(QueensFeedback.Sound&&!QueensFeedback.Haptics&&QueensFeedback.Motion,"Sound and animation default on, completion haptics opt-in.");
                QueensFeedback.Sound=false;QueensFeedback.Haptics=true;QueensFeedback.Motion=false;
                check(!QueensFeedback.Sound&&QueensFeedback.Haptics&&!QueensFeedback.Motion,"Feedback preferences persist independently.");
                var date=dates[0];var daily=QueensDaily.Load(date);int move=daily.Level.solution[0];daily.Cycle(move);
                PlayerPrefs.SetString(QueensDaily.BoardKey(date),JsonUtility.ToJson(daily.Capture()));
                check(QueensDaily.Load(date).Cells[move]==1,"Unfinished daily marks resume.");
                int campaignCount=QueensCampaign.Levels.Count(l=>QueensGame.Completed(l.id));
                foreach(var d in dates.Take(3))QueensDaily.Complete(d);
                QueensDaily.Complete(dates[2]);
                check(QueensDaily.Streak(dates[2])==3&&QueensDaily.Streak(dates[2].AddDays(1))==3,"Leap day/month boundary and yesterday grace preserve streak.");
                check(QueensDaily.Streak(dates[3])==0,"A missed day breaks the streak.");
                QueensDaily.Complete(dates[3]);
                check(QueensDaily.Streak(dates[3])==1&&QueensDaily.BestStreak()==3,"New streak keeps the historical best.");
                check(PlayerPrefs.GetString(QueensDaily.Prefix+"Dates").Split('|').Length==4,"Replay cannot duplicate completion dates.");
                check(QueensDaily.Load(date).Cells.All(v=>v==0),"Completed daily replays are clean.");
                check(QueensCampaign.Levels.Count(l=>QueensGame.Completed(l.id))==campaignCount,"Daily progress never unlocks campaign levels.");
            }
            finally
            {
                foreach(string key in keys)
                    if(!existed.Contains(key))PlayerPrefs.DeleteKey(key);
                    else if(strings.ContainsKey(key))PlayerPrefs.SetString(key,strings[key]);else PlayerPrefs.SetInt(key,ints[key]);
                PlayerPrefs.Save();
            }
            var testLevel=QueensCampaign.Levels[338];var marked=new QueensPuzzle(testLevel);
            int wrong=Enumerable.Range(0,marked.Cells.Length).First(c=>!testLevel.solution.Contains(c));
            int correct=testLevel.solution.First();marked.Cycle(wrong);marked.Cycle(wrong);marked.Cycle(correct);marked.Cycle(correct);
            var before=(int[])marked.Cells.Clone();var answer=testLevel.solution;
            try
            {
                testLevel.solution=new int[0];int target;string hint=marked.Hint(out target);
                check(marked.IncorrectQueens().SequenceEqual(new[]{wrong})&&target==wrong&&hint.Contains("Remove the red queen"),"Only the provably wrong queen is identified, without reading the answer.");
                check(marked.Cells.SequenceEqual(before),"Correction never changes player moves.");
            }
            finally{testLevel.solution=answer;}
            marked=new QueensPuzzle(testLevel);marked.Cycle(correct);marked.Cycle(correct);marked.Cycle(testLevel.solution.Last());
            check(marked.IncorrectQueens().Count==0,"A wrong X does not label a correct queen as incorrect.");
            check(QueensFeedback.ScaleAt(0)==1&&QueensFeedback.ScaleAt(1)==1&&QueensFeedback.ScaleAt(.3f)>1,"Crown animation settles at original geometry after a gentle pop.");
            string result="PASS: "+checks+" daily/feedback checks. All 365 daily boards uniquely solvable through logical hints; date rotation, leap-day streaks, missed days, replay, separate saves/progress, settings, and answer-independent queen correction verified. Native audio/haptics require device listening/touch checks.\n";
            Directory.CreateDirectory("Docs");File.WriteAllText("Docs/daily-feedback-validation.txt",result);Debug.Log(result);
        }
    }
}
