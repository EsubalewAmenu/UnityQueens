using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace Queens.Editor
{
    public static class QueensSessionTests
    {
        static int checks;
        static readonly BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
        static void Check(bool value,string message){checks++;if(!value)throw new Exception(message);}
        static void Call(QueensGame game,string name,params object[] args)=>typeof(QueensGame).GetMethod(name,Private).Invoke(game,args);
        static T Field<T>(QueensGame game,string name)=>(T)typeof(QueensGame).GetField(name,Private).GetValue(game);
        class Saved
        {
            public string key,kind,text;public bool exists;public float number;
            public Saved(string k,string type){key=k;kind=type;exists=PlayerPrefs.HasKey(k);if(type=="s")text=PlayerPrefs.GetString(k);else number=type=="f"?PlayerPrefs.GetFloat(k):PlayerPrefs.GetInt(k);}
            public void Restore(){if(!exists)PlayerPrefs.DeleteKey(key);else if(kind=="s")PlayerPrefs.SetString(key,text);else if(kind=="f")PlayerPrefs.SetFloat(key,number);else PlayerPrefs.SetInt(key,(int)number);}
        }
        [MenuItem("Tools/Queens/Validate Session Features")]
        public static void Run()
        {
            checks=0;var saved=new List<Saved>();
            for(int id=1;id<=500;id++)
            {
                foreach(string suffix in new[]{"Complete.","Mastery.Stars.","Mastery.Hints."})saved.Add(new Saved(QueensGame.SavePrefix+suffix+id,"i"));
                saved.Add(new Saved(QueensGame.SavePrefix+"Board."+id,"s"));
                foreach(string suffix in new[]{".Elapsed",".Best"})saved.Add(new Saved(QueensLevelTime.Key(id)+suffix,"f"));
            }
            var dates=new HashSet<string>(PlayerPrefs.GetString(QueensDaily.Prefix+"Dates","").Split('|'));
            for(var day=QueensDaily.Epoch;day<=DateTime.Today;day=day.AddDays(1))dates.Add(QueensDaily.Stamp(day));
            dates.Add(QueensDaily.Stamp(DateTime.Today));
            foreach(string stamp in dates)
            {
                saved.Add(new Saved(QueensDaily.Prefix+"Done."+stamp,"i"));saved.Add(new Saved(QueensDaily.Prefix+"Board."+stamp,"s"));
                foreach(string suffix in new[]{".Elapsed",".Best"})saved.Add(new Saved(QueensDaily.Prefix+"Time."+stamp+suffix,"f"));
            }
            saved.Add(new Saved(QueensDaily.Prefix+"Dates","s"));
            foreach(string key in new[]{QueensGame.SavePrefix+"Selected",QueensHintWallet.Key,QueensFeedback.Prefix+"Sound",QueensReminders.Prefix+"Enabled"})saved.Add(new Saved(key,"i"));
            int selected=QueensGame.SelectedLevel;var daily=QueensGame.SelectedDailyDate;
            try
            {
                foreach(var pref in saved)PlayerPrefs.DeleteKey(pref.key);
                ResetChecks(saved);
                typeof(QueensGame).GetProperty("SelectedDailyDate").SetValue(null,null);
                for(int id=1;id<=500;id++)PlayerPrefs.SetInt(QueensGame.SavePrefix+"Complete."+id,1);
                PlayChecks();
                QueensLandingTests.Run();
                Render(320,568,false,1,"session-settings-small");
                Render(768,1024,false,1,"session-reset-tablet");
                Render(390,844,true,3,"session-hint-queen");
                Render(390,844,true,500,"session-hint-x");
                Render(320,568,true,3,"session-timed-completion");
                Directory.CreateDirectory("Docs");
                File.WriteAllText("Docs/session-features-validation.txt","PASS: "+checks+" session feature checks. All 500 campaign saves and daily progress reset; preferences/credits preserved; reset confirmation; hint previews leave board/history unchanged; grouped X shading; timer persistence, background/modal/ad pauses, replay best-time comparison and completion recording verified. Landing, sharing and ad regression suites also passed. Previews in Docs/Previews/Refresh/session-*.png. Device smoke testing remains recommended.\n");
            }
            finally
            {
                foreach(var pref in saved)pref.Restore();PlayerPrefs.Save();
                typeof(QueensGame).GetProperty("SelectedLevel").SetValue(null,selected);typeof(QueensGame).GetProperty("SelectedDailyDate").SetValue(null,daily);QueensAds.Instance.Enter(0);
            }
        }
        static void ResetChecks(List<Saved> saved)
        {
            foreach(var pref in saved)if(pref.kind=="s")PlayerPrefs.SetString(pref.key,"test");else if(pref.kind=="f")PlayerPrefs.SetFloat(pref.key,12);else PlayerPrefs.SetInt(pref.key,1);
            PlayerPrefs.SetString(QueensDaily.Prefix+"Dates",QueensDaily.Stamp(DateTime.Today));
            PlayerPrefs.SetInt(QueensHintWallet.Key,7);QueensProgress.Reset(false);
            foreach(var pref in saved.Where(p=>p.key!=QueensHintWallet.Key&&p.key!=QueensFeedback.Prefix+"Sound"&&p.key!=QueensReminders.Prefix+"Enabled"))Check(!PlayerPrefs.HasKey(pref.key),"Reset removed "+pref.key);
            Check(QueensGame.CurrentLevel==1&&QueensDaily.Streak(DateTime.Today)==0,"Reset returns campaign and daily streak to the beginning.");
            Check(QueensHintWallet.Credits==7&&QueensFeedback.Sound&&QueensReminders.Enabled,"Credits, sound and reminder settings survive reset.");
            PlayerPrefs.SetInt(QueensReminders.Prefix+"Enabled",0);
        }
        static void PlayChecks()
        {
            string key=QueensLevelTime.Key(8);
            Check(QueensLevelTime.Complete(key,100),"First completion records a best time.");
            Check(!QueensLevelTime.Complete(key,110)&&QueensLevelTime.Best(key)==100,"Slower replays retain the best.");
            Check(QueensLevelTime.Complete(key,80)&&QueensLevelTime.Best(key)==80,"Faster replay improves the best.");
            Check(QueensLevelTime.Format(3661.25f,true)=="1:01:01.25","Long durations format correctly.");
            typeof(QueensGame).GetProperty("SelectedLevel").SetValue(null,8);
            var root=new GameObject("Session gameplay test");
            try
            {
                var game=root.AddComponent<QueensGame>();game.Build(true);
                Check(Field<float>(game,"elapsedSeconds")==0&&QueensLevelTime.Best(key)==80,"Replay resets elapsed time and retains best time.");
                Call(game,"TickLevelTimer",5f);Check(Field<float>(game,"elapsedSeconds")==5,"Active play advances time.");
                Call(game,"ShowSettings");Call(game,"TickLevelTimer",10f);Check(Field<float>(game,"elapsedSeconds")==5,"Settings pauses time.");
                UnityEngine.Object.DestroyImmediate(Field<GameObject>(game,"settingsOverlay"));
                Call(game,"OnApplicationPause",true);Call(game,"TickLevelTimer",20f);Check(Field<float>(game,"elapsedSeconds")==5,"Background time is excluded.");
                Call(game,"OnApplicationPause",false);Call(game,"TickLevelTimer",1f);Call(game,"TickLevelTimer",2f);
                Check(Field<float>(game,"elapsedSeconds")==7,"Resume starts counting again after the transition frame.");
                var ads=QueensAds.Instance;ads.ShowReward(RewardPlacement.Hint,null);Check(ads.Busy,"Simulated ad is active for timer test.");
                Call(game,"TickLevelTimer",10f);Check(Field<float>(game,"elapsedSeconds")==7,"Ads pause time.");
                UnityEngine.Object.FindObjectsByType<Button>(FindObjectsSortMode.None).First(b=>b.name=="Close test ad button").onClick.Invoke();
                Call(game,"Save");Check(QueensLevelTime.Elapsed(key)==7,"Elapsed time is saved.");
                PlayerPrefs.DeleteKey(QueensGame.SavePrefix+"Complete.8");
                UnityEngine.Object.DestroyImmediate(root);root=new GameObject("Resumed timed gameplay test");game=root.AddComponent<QueensGame>();game.Build(true);
                Check(Field<float>(game,"elapsedSeconds")==7&&QueensLevelTime.Best(key)==80,"An unfinished board resumes its elapsed time and best result.");
                Call(game,"OnApplicationFocus",false);Call(game,"TickLevelTimer",10f);Call(game,"TickLevelTimer",10f);
                Check(Field<float>(game,"elapsedSeconds")==7,"Loss of application focus pauses time.");
                Call(game,"OnApplicationFocus",true);Call(game,"TickLevelTimer",0f);
                Field<GameObject>(game,"creditOverlay").SetActive(true);Call(game,"TickLevelTimer",10f);
                Check(Field<float>(game,"elapsedSeconds")==7,"Hint credit popup pauses time.");Field<GameObject>(game,"creditOverlay").SetActive(false);
                Solve(game);Check(game.Puzzle.Solved&&game.CompletionVisible&&QueensLevelTime.Best(key)==7,"Actual completion stores the improved time.");
                Call(game,"TickLevelTimer",30f);Check(Field<float>(game,"elapsedSeconds")==7,"Completed level stops the clock.");
            }
            finally{UnityEngine.Object.DestroyImmediate(root);}
        }
        static void Solve(QueensGame game)
        {
            foreach(int cell in game.Puzzle.Level.solution)
            {
                if(game.Puzzle.Cells[cell]==2)continue;
                var button=game.GetComponentsInChildren<Button>().First(b=>b.name=="R"+(cell/game.Puzzle.Level.size+1)+" C"+(cell%game.Puzzle.Level.size+1));
                if(game.Puzzle.Cells[cell]==0)button.onClick.Invoke();button.onClick.Invoke();
            }
        }
        static void Render(int w,int h,bool board,int id,string name)=>typeof(QueensLandingTests).GetMethod("Render",BindingFlags.NonPublic|BindingFlags.Static).Invoke(null,new object[]{w,h,board,id,name});
        public static void PrepareRender(QueensGame game,string name)
        {
            if(!name.StartsWith("session-"))return;
            if(name.Contains("settings")||name.Contains("reset"))
            {
                Call(game,"ShowSettings");
                Check(game.GetComponentsInChildren<Button>().Any(b=>b.name=="Reset progress button"),"Reset is reachable from Settings.");
                if(name.Contains("reset"))
                {
                    Call(game,"ConfirmResetProgress");Check(game.GetComponentsInChildren<Button>().Any(b=>b.name=="Keep my progress button"),"Destructive reset requires explicit confirmation.");
                }
            }
            if(name.Contains("hint"))
            {
                PlayerPrefs.SetInt(QueensHintWallet.Key,20);var before=game.Puzzle.Capture();bool undo=game.Puzzle.CanUndo;
                var hint=game.Puzzle.GroupedHint();Call(game,"RequestHint");
                Check(game.Puzzle.Cells.SequenceEqual(before.cells)&&game.Puzzle.CanUndo==undo,"Visual hint does not edit cells or Undo history.");
                if(name.EndsWith("queen"))
                {
                    Check(!hint.MarkX&&hint.Cells.Length==1,"Queen preview fixture provides a placement.");
                    var crown=Field<CrownGraphic[]>(game,"crowns")[hint.Cells[0]];
                    Check(crown.gameObject.activeSelf&&crown.color.a<1,"Queen hint displays a translucent crown.");
                }
                else
                {
                    Check(hint.MarkX&&hint.Cells.Length>1,"X preview fixture provides a related group.");
                    foreach(int cell in hint.Cells)Check(Field<Text[]>(game,"marks")[cell].gameObject.activeSelf&&Field<Text[]>(game,"marks")[cell].color.a<1,"X preview is visible in each hinted cell.");
                }
            }
            if(name.Contains("completion")){PlayerPrefs.SetFloat(QueensLevelTime.Key(QueensGame.SelectedLevel)+".Best",120);Call(game,"TickLevelTimer",75.32f);Solve(game);Check(game.CompletionVisible,"Timed completion popup appears.");}
        }
    }
}
