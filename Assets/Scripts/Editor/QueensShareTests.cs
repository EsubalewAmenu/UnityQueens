using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace Queens.Editor
{
    public static class QueensShareTests
    {
        [MenuItem("Tools/Queens/Validate Completion Sharing")]
        public static void Run()
        {
            using var mastery=new QueensEditorMasteryScope();
            int checks=0;Action<bool,string> check=(ok,msg)=>{checks++;if(!ok)throw new Exception(msg);};
            check(QueensShare.AndroidAppUrl=="https://play.google.com/store/apps/details?id=com.herma.queensgame","Share link uses the production app package.");
            check(QueensShare.Text(8).Contains("Level 8")&&QueensShare.Text(8).Contains(QueensShare.AppUrl),"Normal win includes level and game link.");
            check(QueensShare.Text(500).Contains("completed all 500 kingdoms"),"Final win celebrates the full campaign.");
            check(QueensShare.Text(5,new DateTime(2026,10,20)).Contains("20 Oct 2026 daily challenge")&&!QueensShare.Text(5,new DateTime(2026,10,20)).Contains("Level 5"),"Daily share has the played date rather than an ad-placement level.");
            string clipboard=GUIUtility.systemCopyBuffer;
            int selected=QueensGame.SelectedLevel;var daily=typeof(QueensGame).GetProperty("SelectedDailyDate");var oldDaily=daily.GetValue(null);
            var keys=new[]{QueensGame.SavePrefix+"Complete.8",QueensGame.SavePrefix+"Board.8"};bool[] existed=keys.Select(PlayerPrefs.HasKey).ToArray();int complete=PlayerPrefs.GetInt(keys[0]);string board=PlayerPrefs.GetString(keys[1]);
            GameObject root=null;
            try
            {
                string feedback;string text=QueensShare.Text(8);check(QueensShare.Open(text,out feedback)&&GUIUtility.systemCopyBuffer==text&&feedback.Contains("copied"),"Editor share copies exact message and URL without claiming it was posted.");
                daily.SetValue(null,null);typeof(QueensGame).GetProperty("SelectedLevel").SetValue(null,8);PlayerPrefs.DeleteKey(keys[1]);PlayerPrefs.DeleteKey(keys[0]);
                root=new GameObject("Completion share test");var game=root.AddComponent<QueensGame>();game.Build(true);
                check(!game.CompletionVisible,"Unfinished board has no results popup.");
                foreach(int cell in game.Puzzle.Level.solution)
                {
                    var button=root.GetComponentsInChildren<Button>().First(b=>b.name=="R"+(cell/game.Puzzle.Level.size+1)+" C"+(cell%game.Puzzle.Level.size+1));button.onClick.Invoke();button.onClick.Invoke();
                }
                check(game.CompletionVisible&&QueensGame.Completed(8),"Win saves completion before showing the popup.");
                Func<string,Button> find=name=>root.GetComponentsInChildren<Button>().First(b=>b.name==name);
                var advance=find("Completion next button");check(advance.GetComponentInChildren<Text>().text.Contains("09"),"Next button names the unlocked destination.");
                var before=game.Puzzle.Capture();find("Completion share button").onClick.Invoke();
                check(GUIUtility.systemCopyBuffer==text&&game.Puzzle.Cells.SequenceEqual(before.cells)&&QueensGame.Completed(8),"Sharing does not alter or advance the completed board.");
                check(!root.GetComponentsInChildren<Button>().Any(b=>b.GetComponentInChildren<Text>()?.text.StartsWith("Continue to Level ")==true),"Old inline Continue button is removed.");
                find("View board button").onClick.Invoke();check(!game.CompletionVisible,"View board dismisses results without losing the win.");
                find("Level complete · Results button").onClick.Invoke();check(game.CompletionVisible,"Results can be reopened after viewing the board.");
            }
            finally
            {
                if(root!=null)UnityEngine.Object.DestroyImmediate(root);
                typeof(QueensGame).GetProperty("SelectedLevel").SetValue(null,selected);daily.SetValue(null,oldDaily);GUIUtility.systemCopyBuffer=clipboard;
                if(existed[0])PlayerPrefs.SetInt(keys[0],complete);else PlayerPrefs.DeleteKey(keys[0]);
                if(existed[1])PlayerPrefs.SetString(keys[1],board);else PlayerPrefs.DeleteKey(keys[1]);PlayerPrefs.Save();
            }
            string result="PASS: "+checks+" completion/share checks. Correct level, daily, and finale copy; production app link; editor clipboard fallback; saved completion; unchanged board after sharing; Next destination; View board and results reopening validated. Native chooser and cancel/return behavior require Android/iOS device checks.\n";
            Directory.CreateDirectory("Docs");File.WriteAllText("Docs/share-validation.txt",result);Debug.Log(result);
        }
        public static void VerifyAndRender(){Run();QueensAdTests.Run();QueensPreview.Render();}
    }
}
