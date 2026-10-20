using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace Queens.Editor
{
    [InitializeOnLoad]
    public static class QueensPlaySmoke
    {
        const string Running="Queens.PlaySmoke.Running";
        static GameObject root;static QueensGame game;static QueensFeedback feedback;
        static int stage,checks;static double started,deadline;static float peak;static RectTransform crown;
        static Dictionary<string,string> strings;static Dictionary<string,int> ints;static HashSet<string> existed;
        static QueensPlaySmoke(){EditorApplication.update+=Tick;}
        public static void Start()
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            SessionState.SetBool(Running,true);EditorApplication.EnterPlaymode();
        }
        static void Check(bool ok,string message){checks++;if(!ok)throw new Exception(message);}
        static Button Button(string name)=>root.GetComponentsInChildren<Button>(true).First(b=>b.name==name);
        static Button Cell(int cell)=>root.GetComponentsInChildren<Button>().First(b=>b.name=="R"+(cell/game.Puzzle.Level.size+1)+" C"+(cell%game.Puzzle.Level.size+1));
        static void Tick()
        {
            if(!SessionState.GetBool(Running,false)||!EditorApplication.isPlaying)return;
            EditorApplication.QueuePlayerLoopUpdate();
            try
            {
                if(stage==0)
                {
                    started=EditorApplication.timeSinceStartup;
                    string[] keys={QueensDaily.BoardKey(DateTime.Today),QueensDaily.CompleteKey(DateTime.Today),QueensDaily.Prefix+"Dates",QueensHintWallet.Key,QueensFeedback.Prefix+"Sound",QueensFeedback.Prefix+"Haptics",QueensFeedback.Prefix+"Motion"};
                    existed=new HashSet<string>(keys.Where(PlayerPrefs.HasKey));
                    strings=keys.Where(k=>k.Contains("Board")||k.EndsWith("Dates")).ToDictionary(k=>k,k=>PlayerPrefs.GetString(k));
                    ints=keys.Except(strings.Keys).ToDictionary(k=>k,k=>PlayerPrefs.GetInt(k));
                    PlayerPrefs.DeleteKey(QueensDaily.BoardKey(DateTime.Today));PlayerPrefs.DeleteKey(QueensDaily.CompleteKey(DateTime.Today));
                    QueensFeedback.Sound=true;QueensFeedback.Motion=true;QueensFeedback.Haptics=false;PlayerPrefs.SetInt(QueensHintWallet.Key,3);
                    typeof(QueensGame).GetProperty("SelectedDailyDate").SetValue(null,DateTime.Today);
                    QueensAds.Instance.SimulateUnavailable=true;
                    root=new GameObject("Live feedback smoke");game=root.AddComponent<QueensGame>();game.Build(true);feedback=root.GetComponent<QueensFeedback>();
                    deadline=EditorApplication.timeSinceStartup+1;stage=10;
                }
                else if(stage==10&&EditorApplication.timeSinceStartup>=deadline)
                {
                    int cell=game.Puzzle.Level.solution[0];Cell(cell).onClick.Invoke();Cell(cell).onClick.Invoke();crown=Cell(cell).GetComponentInChildren<CrownGraphic>().rectTransform;
                    Check(feedback.ActiveAnimations>0,"Placement schedules a real animation.");
                    Check(root.GetComponent<AudioSource>()!=null&&root.GetComponent<AudioListener>()!=null,"Placement initializes the audio output.");
                    deadline=EditorApplication.timeSinceStartup+.1;stage=1;
                }
                else if(stage==1&&EditorApplication.timeSinceStartup>=deadline)
                {
                    peak=Mathf.Max(peak,crown.localScale.x);
                    if(peak<=1&&feedback.ActiveAnimations>0)return;
                    Check(peak>1,"The crown actually grows during play mode. Scale="+crown.localScale.x+", time="+Time.unscaledTime);
                    int wrong=Enumerable.Range(0,game.Puzzle.Cells.Length).First(c=>!game.Puzzle.Level.solution.Contains(c));
                    Cell(wrong).onClick.Invoke();Cell(wrong).onClick.Invoke();Button("Hint button").onClick.Invoke();
                    Check(Cell(wrong).GetComponentInChildren<CrownGraphic>().color.r>.7f&&Cell(game.Puzzle.Level.solution[0]).GetComponentInChildren<CrownGraphic>().color.r<.4f,"Correction crowns remain rendered.");
                    Check(QueensHintWallet.Credits==3&&root.GetComponentsInChildren<Text>().Any(t=>t.text.Contains("Remove the red queen")),"A wrong queen receives direct correction with no credit spent.");
                    Button("Undo button").onClick.Invoke();Button("Undo button").onClick.Invoke();
                    foreach(int cell in game.Puzzle.Level.solution)
                    {
                        if(game.Puzzle.Cells[cell]==2)continue;Cell(cell).onClick.Invoke();Cell(cell).onClick.Invoke();
                    }
                    Check(game.Puzzle.Solved&&QueensDaily.Completed(DateTime.Today),"Daily completion is recorded in real play.");
                    Check(!game.CompletionVisible,"Results wait for the short completion celebration.");
                    deadline=EditorApplication.timeSinceStartup+.85;stage=2;
                }
                else if(stage==2&&EditorApplication.timeSinceStartup>=deadline)
                {
                    Check(feedback.ActiveAnimations==0&&root.GetComponentsInChildren<CrownGraphic>().All(c=>c.rectTransform.localScale==Vector3.one),"Completion animation settles without altering crown geometry.");
                    Check(game.CompletionVisible&&Button("Completion next button").interactable&&Button("Completion share button").interactable&&!QueensAds.Instance.Busy,"Completion actions are available after celebration when no ad is ready.");
                    Button("View board button").onClick.Invoke();Button("Clear button").onClick.Invoke();
                    QueensAds.Instance.SimulateUnavailable=false;
                    typeof(QueensAds).GetProperty("LastFullscreenAt").SetValue(QueensAds.Instance,-999d);
                    foreach(int cell in game.Puzzle.Level.solution){Cell(cell).onClick.Invoke();Cell(cell).onClick.Invoke();}
                    Check(!game.CompletionVisible,"Results stay hidden during the next completion celebration.");
                    deadline=EditorApplication.timeSinceStartup+.85;stage=3;
                }
                else if(stage==3&&EditorApplication.timeSinceStartup>=deadline)
                {
                    Check(QueensAds.Instance.Busy&&!game.CompletionVisible,"Interstitial finishes before results appear.");
                    QueensAds.Instance.FinishEditorAd(false);
                    Check(!QueensAds.Instance.Busy&&game.CompletionVisible&&Button("Completion share button").interactable,"Closing the interstitial exposes responsive Next and Share actions.");
                    Finish(null);
                }
                if(stage>0&&EditorApplication.timeSinceStartup-started>25)throw new Exception("Live feedback smoke timed out.");
            }
            catch(Exception error){Finish(error);}
        }
        static void Finish(Exception error)
        {
            SessionState.SetBool(Running,false);
            if(root!=null)UnityEngine.Object.DestroyImmediate(root);
            typeof(QueensGame).GetProperty("SelectedDailyDate").SetValue(null,null);
            if(strings!=null)
            {
                foreach(string key in strings.Keys.Concat(ints.Keys))
                    if(!existed.Contains(key))PlayerPrefs.DeleteKey(key);
                    else if(strings.ContainsKey(key))PlayerPrefs.SetString(key,strings[key]);else PlayerPrefs.SetInt(key,ints[key]);
                PlayerPrefs.Save();
            }
            Directory.CreateDirectory("Docs");
            string result=error==null?"PASS: "+checks+" live play-mode checks. Crown motion, audio initialization, red-queen correction without credit spending, daily completion, celebration delay, completion popup actions with no-fill and after interstitial close, and restored controls verified. Physical-device listening and vibration remain manual checks.\n":"FAIL: "+error+"\n";
            File.WriteAllText("Docs/play-feedback-validation.txt",result);Debug.Log(result);EditorApplication.Exit(error==null?0:1);
        }
    }
}
