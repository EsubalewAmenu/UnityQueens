using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace Queens.Editor
{
    public static class QueensLandingTests
    {
        static int checks;
        static void Check(bool ok,string message){checks++;if(!ok)throw new Exception(message);}
        static readonly BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
        public static void Run()
        {
            Directory.CreateDirectory("Docs/Previews/Refresh");
            var keys=Enumerable.Range(1,500).SelectMany(id=>new[]{QueensGame.SavePrefix+"Complete."+id,QueensGame.SavePrefix+"Board."+id,QueensMastery.Prefix+"Hints."+id,QueensMastery.Prefix+"Stars."+id,QueensLevelTime.Key(id)+".Elapsed",QueensLevelTime.Key(id)+".Best"}).Concat(new[]{QueensHintWallet.Key}).ToArray();
            var existed=keys.ToDictionary(k=>k,PlayerPrefs.HasKey);var values=keys.ToDictionary(k=>k,k=>k.Contains("Board.")?PlayerPrefs.GetString(k):k.StartsWith(QueensLevelTime.Prefix)?PlayerPrefs.GetFloat(k).ToString(System.Globalization.CultureInfo.InvariantCulture):PlayerPrefs.GetInt(k).ToString());
            int selected=QueensGame.SelectedLevel;var daily=QueensGame.SelectedDailyDate;
            try
            {
                foreach(var key in keys)PlayerPrefs.DeleteKey(key);
                typeof(QueensGame).GetProperty("SelectedDailyDate").SetValue(null,null);
                PlayerPrefs.SetInt(QueensGame.SavePrefix+"Complete.3",1);
                Check(QueensMastery.Stars(3)==1,"Existing wins retain one completion star.");
                Check(QueensMastery.Score(0)==3&&QueensMastery.Score(1)==2&&QueensMastery.Score(2)==2&&QueensMastery.Score(3)==1,"Untimed star thresholds cover zero, one, two, and three hints.");
                TestPlay();
                foreach(var key in keys)PlayerPrefs.DeleteKey(key);
                foreach(var size in new[]{new[]{320,568},new[]{360,640},new[]{390,844},new[]{430,932},new[]{768,1024},new[]{1024,1366}})
                {
                    Render(size[0],size[1],false,1,"home-"+size[0]+"x"+size[1]);
                    Render(size[0],size[1],true,3,"board-"+size[0]+"x"+size[1]);
                }
                for(int i=1;i<339;i++)PlayerPrefs.SetInt(QueensGame.SavePrefix+"Complete."+i,1);
                Render(390,844,false,1,"home-progress-339");
                for(int i=339;i<=500;i++)PlayerPrefs.SetInt(QueensGame.SavePrefix+"Complete."+i,1);
                Render(768,1024,false,1,"home-complete");
                Render(390,844,false,1,"star-guide");
                Render(320,568,true,3,"how-to-play");
                Render(390,844,true,3,"completion-stars");
                Render(390,844,true,500,"board-500-phone");
                Render(768,1024,true,500,"board-500-tablet");
                for(int example=0;example<4;example++)Render(example==0?320:390,example==0?568:844,true,3,"rules-example-"+example);
                Render(768,1024,false,1,"rules-example-tablet");
                QueensShareTests.Run();
                QueensAdTests.Run();
                File.WriteAllText("Docs/landing-refresh-validation.txt","PASS: "+checks+" checks. Six viewport sizes, safe-area insets, landing edge use, current-level visibility and manual scrolling, all 500 grid buttons, locks, star migration, live hint accounting, restart persistence and replay best-score preservation verified. Editor renders in Docs/Previews/Refresh. Physical device validation remains recommended.\n");
            }
            finally
            {
                foreach(var key in keys)if(!existed[key])PlayerPrefs.DeleteKey(key);else if(key.Contains("Board."))PlayerPrefs.SetString(key,values[key]);else if(key.StartsWith(QueensLevelTime.Prefix))PlayerPrefs.SetFloat(key,float.Parse(values[key],System.Globalization.CultureInfo.InvariantCulture));else PlayerPrefs.SetInt(key,int.Parse(values[key]));
                typeof(QueensGame).GetProperty("SelectedLevel").SetValue(null,selected);typeof(QueensGame).GetProperty("SelectedDailyDate").SetValue(null,daily);PlayerPrefs.Save();
                QueensAds.Instance.Enter(0);
            }
        }
        static void TestPlay()
        {
            GameObject root=null;
            try
            {
                for(int id=1;id<5;id++)PlayerPrefs.SetInt(QueensGame.SavePrefix+"Complete."+id,1);
                typeof(QueensGame).GetProperty("SelectedLevel").SetValue(null,5);PlayerPrefs.SetInt(QueensHintWallet.Key,10);
                root=new GameObject("Mastery gameplay test");var game=root.AddComponent<QueensGame>();game.Build(true);
                var hint=root.GetComponentsInChildren<Button>().First(b=>b.name=="Hint button");hint.onClick.Invoke();
                Check(QueensMastery.Hints(5)==1,"An actionable hint is recorded.");hint.onClick.Invoke();
                Check(QueensMastery.Hints(5)==1,"A repeated highlight does not count as another hint.");
                UnityEngine.Object.DestroyImmediate(root);root=null;
                Check(QueensMastery.Hints(5)==1,"Hint use survives closing the board.");
                root=new GameObject("Resumed mastery test");game=root.AddComponent<QueensGame>();game.Build(true);
                foreach(int c in game.Puzzle.Level.solution)
                {
                    var button=root.GetComponentsInChildren<Button>().First(b=>b.name=="R"+(c/game.Puzzle.Level.size+1)+" C"+(c%game.Puzzle.Level.size+1));
                    if(game.Puzzle.Cells[c]==1)button.onClick.Invoke();else{button.onClick.Invoke();button.onClick.Invoke();}
                }
                Check(game.Puzzle.Solved&&QueensMastery.Stars(5)==2,"Win with one hint earns two stars through actual gameplay.");
                UnityEngine.Object.DestroyImmediate(root);root=null;
                game=null;QueensGame.LoadBoard(5);Check(QueensMastery.Hints(5)==0,"Completed replay starts a fresh hint count.");
                QueensMastery.Complete(5);Check(QueensMastery.Stars(5)==3,"Hint-free replay improves the best result.");
                for(int i=0;i<4;i++)QueensMastery.RecordHint(5);QueensMastery.Complete(5);Check(QueensMastery.Stars(5)==3,"A later assisted result never removes earned stars.");
            }
            finally{if(root!=null)UnityEngine.Object.DestroyImmediate(root);}
        }
        static void Render(int width,int height,bool gameplay,int id,string name)
        {
            var temporarilyUnlocked=gameplay?Enumerable.Range(1,id-1).Where(i=>!QueensGame.Completed(i)).ToArray():new int[0];
            foreach(int level in temporarilyUnlocked)PlayerPrefs.SetInt(QueensGame.SavePrefix+"Complete."+level,1);
            typeof(QueensGame).GetProperty("SelectedLevel").SetValue(null,id);
            var root=new GameObject("Responsive preview");var game=root.AddComponent<QueensGame>();var camRoot=new GameObject("Preview camera");var camera=camRoot.AddComponent<Camera>();
            var rt=new RenderTexture(width*2,height*2,24);var old=RenderTexture.active;
            try
            {
                game.Build(gameplay);var canvas=root.GetComponentInChildren<Canvas>();canvas.renderMode=RenderMode.WorldSpace;
                var rect=canvas.GetComponent<RectTransform>();rect.sizeDelta=new Vector2(width,height);rect.position=Vector3.zero;rect.localScale=Vector3.one;
                canvas.GetComponent<CanvasScaler>().enabled=false;canvas.worldCamera=camera;
                var inset=width<600&&height>700?new Rect(0,34,width,height-81):new Rect(0,12,width,height-24);
                typeof(QueensGame).GetMethod("LayoutForViewport",Private).Invoke(game,new object[]{new Vector2(width,height),inset,gameplay?height*.07f:0});
                QueensSessionTests.PrepareRender(game,name);
                if(name=="star-guide"||name=="how-to-play")typeof(QueensGame).GetMethod(name=="star-guide"?"ShowStarGuide":"ShowHowToPlay",Private).Invoke(game,null);
                if(name.StartsWith("rules-example-"))
                {
                    typeof(QueensGame).GetMethod("ShowHowToPlay",Private).Invoke(game,null);
                    int example=name.EndsWith("tablet")?3:int.Parse(name.Substring("rules-example-".Length));
                    root.GetComponentsInChildren<Button>().First(b=>b.name=="Rule example "+example+" button").onClick.Invoke();
                    var board=root.GetComponentsInChildren<RectTransform>().First(r=>r.name=="Example board "+example&&r.gameObject.activeInHierarchy);
                    Check(board.GetComponentsInChildren<CrownGraphic>().Length==1,"Each example shows one queen.");
                    int xCount=board.GetComponentsInChildren<Text>().Count(t=>t.text=="×");
                    Check(xCount==(example==3?8:example==2?3:4),"Example marks exactly the correct related cells.");
                }
                if(name=="completion-stars")
                {
                    foreach(int cell in game.Puzzle.Level.solution)
                    {
                        if(game.Puzzle.Cells[cell]==2)continue;
                        var button=root.GetComponentsInChildren<Button>().First(b=>b.name=="R"+(cell/game.Puzzle.Level.size+1)+" C"+(cell%game.Puzzle.Level.size+1));
                        if(game.Puzzle.Cells[cell]==0)button.onClick.Invoke();button.onClick.Invoke();
                    }
                    Check(game.CompletionVisible,"Completion popup shows stars after solving.");
                }
                Canvas.ForceUpdateCanvases();
                var safe=rect.Find("Safe area").GetComponent<RectTransform>();var page=safe.Find("Page").GetComponent<RectTransform>();
                if(gameplay)
                {
                    var home=page.Find("‹  Home button").GetComponent<RectTransform>();var settings=page.Find("Settings button").GetComponent<RectTransform>();
                    Check(Mathf.Abs(home.anchoredPosition.y-settings.anchoredPosition.y)<1&&home.anchoredPosition.x<0&&settings.anchoredPosition.x>0,"Home and Settings share the header at opposite ends.");
                }
                var pageBottom=safe.InverseTransformPoint(page.TransformPoint(new Vector3(0,page.rect.yMin,0))).y;
                var pageTop=safe.InverseTransformPoint(page.TransformPoint(new Vector3(0,page.rect.yMax,0))).y;
                if(!gameplay)
                {
                    Check(Mathf.Abs(pageBottom-safe.rect.yMin)<1&&Mathf.Abs(pageTop-safe.rect.yMax)<1,"Landing fills safe height at "+name);
                    Check(root.GetComponentsInChildren<Button>().Count(b=>b.name.StartsWith("Level "))==500,"All 500 levels are reachable in grid.");
                    var scroll=root.GetComponentInChildren<ScrollRect>();var target=scroll.content.Find("Level "+QueensGame.CurrentLevel+" button");
                    var bounds=RectTransformUtility.CalculateRelativeRectTransformBounds(scroll.viewport,target);
                    Check(bounds.min.y>=scroll.viewport.rect.yMin-1&&bounds.max.y<=scroll.viewport.rect.yMax+1,"Current tile is fully visible: "+name);
                    float before=scroll.verticalNormalizedPosition;scroll.verticalNormalizedPosition=0;Canvas.ForceUpdateCanvases();
                    Check(scroll.verticalNormalizedPosition<.001f,"Manual scroll reaches final row.");scroll.verticalNormalizedPosition=before;
                    Check(scroll.content.Find("Level 500 button")!=null,"Final level exists.");
                    Check(!scroll.content.Find("Level 500 button").GetComponent<Button>().interactable||QueensGame.Unlocked(500),"Locked tile remains unavailable.");
                }
                var chooser=root.GetComponentInChildren<ScrollRect>();
                foreach(var button in root.GetComponentsInChildren<Button>().Where(b=>(chooser==null||!b.transform.IsChildOf(chooser.content))&&b.interactable))
                {
                    var bounds=RectTransformUtility.CalculateRelativeRectTransformBounds(safe,button.transform);
                    Check(bounds.min.y>=safe.rect.yMin-1&&bounds.max.y<=safe.rect.yMax+1,"Action fits safe area: "+button.name+" in "+name);
                }
                foreach(var t in root.GetComponentsInChildren<Transform>())t.gameObject.layer=5;
                camera.cullingMask=1<<5;camera.orthographic=true;camera.orthographicSize=height/2f;camera.aspect=(float)width/height;camera.transform.position=new Vector3(0,0,-10);camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=new Color(.98f,.97f,.94f);camera.targetTexture=rt;
                Canvas.ForceUpdateCanvases();camera.Render();RenderTexture.active=rt;
                var png=new Texture2D(width*2,height*2,TextureFormat.RGB24,false);png.ReadPixels(new Rect(0,0,width*2,height*2),0,0);png.Apply();File.WriteAllBytes("Docs/Previews/Refresh/"+name+".png",png.EncodeToPNG());UnityEngine.Object.DestroyImmediate(png);
                Debug.Log("Responsive capture "+name);
            }
            finally{RenderTexture.active=old;camera.targetTexture=null;rt.Release();UnityEngine.Object.DestroyImmediate(rt);UnityEngine.Object.DestroyImmediate(root);UnityEngine.Object.DestroyImmediate(camRoot);foreach(int level in temporarilyUnlocked)PlayerPrefs.DeleteKey(QueensGame.SavePrefix+"Complete."+level);}
        }
    }
}
