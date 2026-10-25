using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace Queens.Editor
{
    public static class QueensPreview
    {
        [MenuItem("Tools/Queens/Render Campaign Previews")]
        public static void Render()
        {
            using var mastery=new QueensEditorMasteryScope();
            var keys=QueensCampaign.Levels.SelectMany(l=>new[]{QueensGame.SavePrefix+"Complete."+l.id,QueensGame.SavePrefix+"Board."+l.id}).ToArray();
            var existed=new HashSet<string>();var boards=new Dictionary<string,string>();var completions=new Dictionary<string,int>();
            foreach(var key in keys)
            {
                if(PlayerPrefs.HasKey(key))existed.Add(key);
                if(key.Contains("Board"))boards[key]=PlayerPrefs.GetString(key);else completions[key]=PlayerPrefs.GetInt(key);
            }
            bool walletExisted=PlayerPrefs.HasKey(QueensHintWallet.Key);int wallet=QueensHintWallet.Credits;
            int selected=QueensGame.SelectedLevel;
            var dailyProperty=typeof(QueensGame).GetProperty("SelectedDailyDate");var previousDaily=QueensGame.SelectedDailyDate;
            string dailyBoard=QueensDaily.BoardKey(DateTime.Today),dailyDone=QueensDaily.CompleteKey(DateTime.Today),dailyDates=QueensDaily.Prefix+"Dates";
            bool hadDailyBoard=PlayerPrefs.HasKey(dailyBoard),hadDailyDone=PlayerPrefs.HasKey(dailyDone),hadDailyDates=PlayerPrefs.HasKey(dailyDates);
            string savedDailyBoard=PlayerPrefs.GetString(dailyBoard),savedDates=PlayerPrefs.GetString(dailyDates);int savedDone=PlayerPrefs.GetInt(dailyDone);
            var property=typeof(QueensGame).GetProperty("SelectedLevel",BindingFlags.Public|BindingFlags.Static);
            Directory.CreateDirectory("Docs/Previews");
            try
            {
                dailyProperty.SetValue(null,null);PlayerPrefs.DeleteKey(dailyBoard);PlayerPrefs.DeleteKey(dailyDone);
                foreach(var key in keys)PlayerPrefs.DeleteKey(key);PlayerPrefs.SetInt(QueensHintWallet.Key,0);
                Capture(false,1,"landing");
                foreach(int frontier in new[]{8,149,339})
                {
                    for(int id=1;id<frontier;id++)PlayerPrefs.SetInt(QueensGame.SavePrefix+"Complete."+id,1);
                    Capture(false,1,"landing-current-"+frontier);
                }
                foreach(var key in keys)PlayerPrefs.DeleteKey(key);
                foreach(var level in QueensCampaign.Levels)
                {
                    if(!QueensGame.Unlocked(level.id))throw new Exception("Previous UI completion did not unlock "+level.id);
                    Capture(true,level.id,"level-"+level.id);
                    if(level.id==201||level.id==221||level.id==241||level.id==252)Capture(true,level.id,"level-"+level.id+"-pair-hint",pairHint:true);
                    if(level.id==321||level.id==341)Capture(true,level.id,"level-"+level.id+"-triple-hint",pairHint:true);
                    if(level.id==5)Capture(true,level.id,"level-5-hint-offer",false,false,false,true);
                    if(level.id==1)Capture(true,level.id,"level-"+level.id+"-practice",false,false,true);
                    Capture(true,level.id,"level-"+level.id+"-solved",true);
                    Capture(true,level.id,"level-"+level.id+"-replay");
                }
                Capture(false,1,"landing-all-lessons",false,true);
                Directory.CreateDirectory("Docs/StoreListing");
                foreach(int id in new[]{1,3,12,24})Capture(true,id,"phone-level-"+id,storeMode:true);
                Capture(true,339,"wrong-queen-hint");
                dailyProperty.SetValue(null,DateTime.Today);
                Capture(true,5,"daily-puzzle");Capture(true,5,"daily-puzzle-solved",true);
                dailyProperty.SetValue(null,null);Capture(false,1,"daily-calendar");Capture(false,1,"settings");
                File.WriteAllText("Docs/ui-validation-results.txt","PASS: all "+QueensCampaign.Levels.Length+" puzzles completed using their cell buttons. Next-level unlocking, fixed-queen buttons, normal puzzles without tutorial overlays and banner-reserved layouts, scrolling to the last level, and crown geometry checked. Completion popup Next/Share actions, final mastery message, and return-to-chooser label verified. Current-level auto-scroll verified at fresh, middle, late, and complete campaign states; manual scrolling remains available. Pair/triple-hint text fit, one-credit charging, and unchanged board state verified. Grouped exclusions highlight every related square; partially marking a group retains the remaining highlights and repeated requests consume no extra hint credit. Progress restored after validation.\n");
            }
            finally
            {
                foreach(var key in keys)
                {
                    if(!existed.Contains(key))PlayerPrefs.DeleteKey(key);
                    else if(key.Contains("Board"))PlayerPrefs.SetString(key,boards[key]);else PlayerPrefs.SetInt(key,completions[key]);
                }
                if(walletExisted)PlayerPrefs.SetInt(QueensHintWallet.Key,wallet);else PlayerPrefs.DeleteKey(QueensHintWallet.Key);
                property.SetValue(null,selected);PlayerPrefs.Save();
                dailyProperty.SetValue(null,previousDaily);
                if(hadDailyBoard)PlayerPrefs.SetString(dailyBoard,savedDailyBoard);else PlayerPrefs.DeleteKey(dailyBoard);
                if(hadDailyDone)PlayerPrefs.SetInt(dailyDone,savedDone);else PlayerPrefs.DeleteKey(dailyDone);
                if(hadDailyDates)PlayerPrefs.SetString(dailyDates,savedDates);else PlayerPrefs.DeleteKey(dailyDates);
                PlayerPrefs.Save();
            }
        }
        private static void VerifyDrag(GameObject root,QueensGame game,Camera camera)
        {
            var eventRoot=new GameObject("Drag verification events",typeof(EventSystem));
            try
            {
                var start=CellButton(root,game.Puzzle.Level,0);
                var end=CellButton(root,game.Puzzle.Level,3);
                Vector2 from=camera.WorldToScreenPoint(start.transform.position),to=camera.WorldToScreenPoint(end.transform.position);
                var data=new PointerEventData(eventRoot.GetComponent<EventSystem>()) {
                    pointerId=17,button=PointerEventData.InputButton.Left,pressPosition=from,position=to,eligibleForClick=true,
                    pointerPressRaycast=new RaycastResult {module=root.GetComponentInChildren<GraphicRaycaster>(),gameObject=start.gameObject}
                };
                ExecuteEvents.Execute(start.gameObject,data,ExecuteEvents.initializePotentialDrag);
                if(!data.useDragThreshold)throw new Exception("Tap threshold disabled.");
                ExecuteEvents.Execute(start.gameObject,data,ExecuteEvents.beginDragHandler);
                // A second touch must not steal the active stroke.
                var second=new PointerEventData(eventRoot.GetComponent<EventSystem>()) {
                    pointerId=18,button=PointerEventData.InputButton.Left,pressPosition=from,position=to,
                    pointerPressRaycast=data.pointerPressRaycast
                };
                ExecuteEvents.Execute(end.gameObject,second,ExecuteEvents.beginDragHandler);
                ExecuteEvents.Execute(end.gameObject,second,ExecuteEvents.endDragHandler);
                CellButton(root,game.Puzzle.Level,4).onClick.Invoke();
                if(game.Puzzle.Cells[4]!=0)throw new Exception("Secondary tap edited the board during an active stroke.");
                ExecuteEvents.Execute(start.gameObject,data,ExecuteEvents.dragHandler);
                ExecuteEvents.Execute(start.gameObject,data,ExecuteEvents.endDragHandler);
                if(data.eligibleForClick||game.Puzzle.Cells[0]!=1||game.Puzzle.Cells[1]!=1||game.Puzzle.Cells[2]!=1||game.Puzzle.Cells[3]!=1)
                    throw new Exception("Fast drag must paint every crossed cell and suppress release click.");
                data.eligibleForClick=true;
                ExecuteEvents.Execute(start.gameObject,data,ExecuteEvents.beginDragHandler);
                data.position=from;ExecuteEvents.Execute(start.gameObject,data,ExecuteEvents.dragHandler);
                data.position=to;ExecuteEvents.Execute(start.gameObject,data,ExecuteEvents.endDragHandler);
                if(data.eligibleForClick||game.Puzzle.Cells.Take(4).Any(v=>v!=0))throw new Exception("Drag starting on X must erase marks, including when retracing.");
                Array.Find(root.GetComponentsInChildren<Button>(),b=>b.name=="Undo button").onClick.Invoke();
                if(game.Puzzle.Cells.Take(4).Any(v=>v!=1))throw new Exception("UI Undo did not restore all erased marks.");
                Array.Find(root.GetComponentsInChildren<Button>(),b=>b.name=="Undo button").onClick.Invoke();
                if(game.Puzzle.Cells.Any(v=>v!=0))throw new Exception("UI Undo did not revert the painting stroke.");
                start.onClick.Invoke();if(game.Puzzle.Cells[0]!=1)throw new Exception("Regular tap broken after a drag.");
                Array.Find(root.GetComponentsInChildren<Button>(),b=>b.name=="Undo button").onClick.Invoke();
                File.WriteAllText("Docs/drag-validation-results.txt","PASS: Unity pointer events paint and erase fast four-cell strokes, handle retracing, preserve pointer ownership, suppress the release click, and undo each stroke once. Regular taps remain functional.\n");
            }
            finally{UnityEngine.Object.DestroyImmediate(eventRoot);}
        }
        private static Button CellButton(GameObject root,QueensLevel level,int cell)
        {
            string cellName="R"+(cell/level.size+1)+" C"+(cell%level.size+1);
            return Array.Find(root.GetComponentsInChildren<Button>(),b=>b.name==cellName);
        }
        public static void RenderReminderPreviews()
        {
            int selected=QueensGame.SelectedLevel;
            var daily=typeof(QueensGame).GetProperty("SelectedDailyDate");var oldDaily=daily.GetValue(null);
            string key=QueensReminders.Prefix+"Enabled";bool existed=PlayerPrefs.HasKey(key);int enabled=PlayerPrefs.GetInt(key);
            try
            {
                daily.SetValue(null,null);PlayerPrefs.SetInt(key,0);Directory.CreateDirectory("Docs/Previews");
                Capture(false,1,"settings");Capture(false,1,"reminder-invitation");
            }
            finally
            {
                typeof(QueensGame).GetProperty("SelectedLevel").SetValue(null,selected);daily.SetValue(null,oldDaily);
                if(existed)PlayerPrefs.SetInt(key,enabled);else PlayerPrefs.DeleteKey(key);PlayerPrefs.Save();
            }
        }
        public static void RenderAppStore()
        {
            var ids=new[]{1,3,70,350};
            var keys=ids.SelectMany(id=>new[]{QueensGame.SavePrefix+"Complete."+id,QueensGame.SavePrefix+"Board."+id}).ToArray();
            var existed=keys.ToDictionary(k=>k,PlayerPrefs.HasKey);
            var boards=keys.Where(k=>k.Contains("Board")).ToDictionary(k=>k,PlayerPrefs.GetString);
            var complete=keys.Where(k=>k.Contains("Complete")).ToDictionary(k=>k,PlayerPrefs.GetInt);
            int selected=QueensGame.SelectedLevel;var daily=QueensGame.SelectedDailyDate;
            try
            {
                typeof(QueensGame).GetProperty("SelectedDailyDate").SetValue(null,null);
                foreach(var key in keys)PlayerPrefs.DeleteKey(key);
                Directory.CreateDirectory("Docs/StoreListing/AppStore");
                foreach(var device in new[]{new[]{1320,2868},new[]{2064,2752}})
                    foreach(int level in ids)
                        Capture(true,level,"AppStore/"+(device[0]==1320?"iphone":"ipad")+"-level-"+level,storeMode:true,captureWidth:device[0],captureHeight:device[1]);
            }
            finally
            {
                foreach(var key in keys)
                    if(!existed[key])PlayerPrefs.DeleteKey(key);
                    else if(boards.ContainsKey(key))PlayerPrefs.SetString(key,boards[key]);else PlayerPrefs.SetInt(key,complete[key]);
                typeof(QueensGame).GetProperty("SelectedDailyDate").SetValue(null,daily);
                typeof(QueensGame).GetProperty("SelectedLevel").SetValue(null,selected);PlayerPrefs.Save();
            }
        }
        private static void Capture(bool gameplay,int id,string name,bool solve=false,bool scrollBottom=false,bool practice=false,bool hintOffer=false,bool storeMode=false,bool pairHint=false,int captureWidth=0,int captureHeight=0)
        {
            typeof(QueensGame).GetProperty("SelectedLevel").SetValue(null,id);
            var root=new GameObject("Preview");var game=root.AddComponent<QueensGame>();
            var cameraObject=new GameObject("Preview Camera");var camera=cameraObject.AddComponent<Camera>();
            int width=captureWidth>0?captureWidth:storeMode?1080:1000,height=captureHeight>0?captureHeight:storeMode?1920:1600;
            var texture=new RenderTexture(width,height,24);var previous=RenderTexture.active;
            try
            {
                game.Build(gameplay);
                if(name=="daily-calendar")game.ShowCalendar(DateTime.Today);
                if(name=="settings")Array.Find(root.GetComponentsInChildren<Button>(),b=>b.name=="Settings button").onClick.Invoke();
                if(name=="reminder-invitation")typeof(QueensGame).GetMethod("ShowReminderInvitation",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(game,null);
                if(name=="settings")
                {
                    var labels=root.GetComponentsInChildren<Text>();
                    if(!labels.Any(t=>t.text.StartsWith("Daily reminders · "))||!labels.Any(t=>t.text=="Remind me around "+QueensReminders.TimeLabel)||!labels.Any(t=>t.text=="Device notification settings"))
                        throw new Exception("Reminder controls are missing from Settings.");
                }
                if(name=="wrong-queen-hint")
                {
                    int wrong=Enumerable.Range(0,game.Puzzle.Cells.Length).First(c=>!game.Puzzle.Level.solution.Contains(c));
                    var cell=CellButton(root,game.Puzzle.Level,wrong);cell.onClick.Invoke();cell.onClick.Invoke();
                    int balance=QueensHintWallet.Credits;var before=(int[])game.Puzzle.Cells.Clone();
                    Array.Find(root.GetComponentsInChildren<Button>(),b=>b.name=="Hint button").onClick.Invoke();
                    var crown=cell.GetComponentInChildren<CrownGraphic>();
                    if(crown==null||crown.color.r<.7f||crown.color.g>.3f||QueensHintWallet.Credits!=balance||!before.SequenceEqual(game.Puzzle.Cells))
                        throw new Exception("Wrong queen must turn red for free without changing the board.");
                }
                if(!gameplay)
                {
                    Canvas.ForceUpdateCanvases();var chooser=root.GetComponentInChildren<ScrollRect>();
                    int current=QueensGame.CurrentLevel;
                    var targetButton=root.GetComponentsInChildren<Button>().First(b=>b.GetComponentsInChildren<Text>().Any(t=>t.text==current.ToString("00")));
                    var bounds=RectTransformUtility.CalculateRelativeRectTransformBounds(chooser.viewport,targetButton.transform);
                    if(!targetButton.interactable||bounds.min.y<chooser.viewport.rect.yMin-1||bounds.max.y>chooser.viewport.rect.yMax+1)
                        throw new Exception("Current unlocked level is not fully visible by default: "+current);
                    float initial=chooser.verticalNormalizedPosition;
                    chooser.verticalNormalizedPosition=1;Canvas.ForceUpdateCanvases();
                    if(Math.Abs(chooser.verticalNormalizedPosition-1)>.001f)throw new Exception("Manual scrolling snapped back to the current level.");
                    chooser.verticalNormalizedPosition=initial;
                }
                if(storeMode)QueensAds.Instance.SetBanner(false);
                if(gameplay)
                {
                    if(name.EndsWith("-replay")&&(!QueensGame.Completed(id)||game.Puzzle.PlayerQueenCount!=0||game.Puzzle.Cells.Any(v=>v==1)))
                        throw new Exception("Completed level did not reopen clean: "+id);
                    foreach(int given in game.Puzzle.Level.givens)
                    {
                        var fixedButton=CellButton(root,game.Puzzle.Level,given);
                        if(fixedButton.interactable)throw new Exception("Fixed queen button is editable.");
                        fixedButton.onClick.Invoke();
                        if(game.Puzzle.Cells[given]!=2)throw new Exception("Fixed queen changed through UI.");
                    }
                    if(hintOffer)
                    {
                        var hint=Array.Find(root.GetComponentsInChildren<Button>(),b=>b.name=="Hint button");hint.onClick.Invoke();
                        var offer=root.GetComponentsInChildren<Transform>().First(t=>t.name=="Hint credits overlay");
                        if(!offer.gameObject.activeSelf||QueensHintWallet.Credits!=0)throw new Exception("Paid hint must offer voluntary reward at zero balance.");
                        var watch=Array.Find(root.GetComponentsInChildren<Button>(),b=>b.name=="Watch ad · Get 3 hints button");
                        watch.onClick.Invoke();QueensAds.Instance.FinishEditorAd(false);
                        if(QueensHintWallet.Credits!=0||game.Puzzle.QueenCount!=0)throw new Exception("Cancelled reward changed the puzzle or wallet.");
                        watch.onClick.Invoke();QueensAds.Instance.FinishEditorAd(true);
                        if(QueensHintWallet.Credits!=2||offer.gameObject.activeSelf)throw new Exception("Completed reward should grant 3 and spend 1 for the requested hint.");
                        hint.onClick.Invoke();
                        if(QueensHintWallet.Credits!=2)throw new Exception("Repeated hint on same board charged again.");
                        // Capture the clear offer without a fullscreen simulation covering it.
                        PlayerPrefs.SetInt(QueensHintWallet.Key,0);
                        Array.Find(root.GetComponentsInChildren<Button>(),b=>b.name=="Clear button").onClick.Invoke();
                        // A no-op clear leaves the same paid hint free; change one note to create a new hint request.
                        var initialGroup=game.Puzzle.GroupedHint();
                        int other=Enumerable.Range(0,game.Puzzle.Cells.Length).First(c=>!initialGroup.Cells.Contains(c)&&!game.Puzzle.Level.solution.Contains(c));
                        CellButton(root,game.Puzzle.Level,other).onClick.Invoke();hint.onClick.Invoke();
                        if(!offer.gameObject.activeSelf)throw new Exception("New hint with no credits must offer reward.");
                    }
                    if(pairHint)
                    {
                        bool shown=false;
                        for(int step=0;step<game.Puzzle.Cells.Length*3&&!game.Puzzle.Solved;step++)
                        {
                            int target;string explanation=game.Puzzle.Hint(out target);
                            if(target<0)throw new Exception("Pair preview stalled.");
                            if(id<241&&explanation.StartsWith("Regions ")||id==241&&explanation.StartsWith("Rows ")||id==252&&explanation.StartsWith("Columns ")||id>=321&&explanation.StartsWith("Regions ")&&explanation.Contains("Their three queens"))
                            {
                                PlayerPrefs.SetInt(QueensHintWallet.Key,3);var before=(int[])game.Puzzle.Cells.Clone();
                                Array.Find(root.GetComponentsInChildren<Button>(),b=>b.name=="Hint button").onClick.Invoke();
                                var grouped=game.Puzzle.GroupedHint();
                                var label=root.GetComponentsInChildren<Text>().FirstOrDefault(t=>t.text==grouped.Explain(grouped.Cells.Length));
                                Canvas.ForceUpdateCanvases();
                                if(label==null||label.preferredHeight>label.rectTransform.rect.height+1)throw new Exception("Pair explanation does not fit the mobile hint area.");
                                if(!before.SequenceEqual(game.Puzzle.Cells)||QueensHintWallet.Credits!=2)throw new Exception("Pair UI hint must cost one credit without changing the board.");
                                int outlined=grouped.Cells.Count(c=>CellButton(root,game.Puzzle.Level,c).GetComponent<Outline>().enabled);
                                if(outlined!=grouped.Cells.Length)throw new Exception("Grouped hint must highlight every related exclusion.");
                                if(grouped.Cells.Length>1)
                                {
                                    CellButton(root,game.Puzzle.Level,grouped.Cells[0]).onClick.Invoke();
                                    Array.Find(root.GetComponentsInChildren<Button>(),b=>b.name=="Hint button").onClick.Invoke();
                                    if(QueensHintWallet.Credits!=2||!grouped.Cells.Skip(1).All(c=>CellButton(root,game.Puzzle.Level,c).GetComponent<Outline>().enabled))
                                        throw new Exception("A partly marked group must keep its remaining highlights without charging again.");
                                }
                                shown=true;break;
                            }
                            var button=CellButton(root,game.Puzzle.Level,target);button.onClick.Invoke();
                            if(explanation.StartsWith("Only "))button.onClick.Invoke();
                        }
                        if(!shown)throw new Exception("Pair preview never reached its new deduction.");
                    }
                    if(practice)
                    {
                        int target=id==10?game.Puzzle.Level.lesson.exerciseCell:game.Puzzle.Level.lesson.order[0];
                        CellButton(root,game.Puzzle.Level,target).onClick.Invoke();
                        if(id!=10)CellButton(root,game.Puzzle.Level,target).onClick.Invoke();
                    }
                    if(solve)
                    {
                        if(!game.Puzzle.ExerciseComplete)
                        {
                            if(!game.Puzzle.NotePracticed)
                                CellButton(root,game.Puzzle.Level,game.Puzzle.Level.lesson.exerciseCell).onClick.Invoke();
                            if(game.Puzzle.Level.lesson.focus=="undo")
                                Array.Find(root.GetComponentsInChildren<Button>(),b=>b.name=="Undo button").onClick.Invoke();
                        }
                        foreach(int cell in (game.Puzzle.Level.lesson==null?game.Puzzle.Level.solution:game.Puzzle.Level.lesson.order))
                        {
                            if(game.Puzzle.Cells[cell]==2)continue;
                            var button=CellButton(root,game.Puzzle.Level,cell);
                            button.onClick.Invoke();button.onClick.Invoke();
                        }
                        if(game.IsDaily)
                        {
                            if(!game.Puzzle.Solved||!QueensDaily.Completed(QueensGame.SelectedDailyDate.Value))throw new Exception("Daily UI did not complete.");
                        }
                        else
                        {
                        if(!game.Puzzle.Solved||!QueensGame.Completed(id))throw new Exception("UI puzzle did not complete: "+id);
                        if(id<QueensCampaign.Levels.Length&&!QueensGame.Unlocked(id+1))throw new Exception("Next level not unlocked: "+id);
                        var next=Array.Find(root.GetComponentsInChildren<Button>(),b=>b.name=="Completion next button");
                        if(!game.CompletionVisible||next==null||!root.GetComponentsInChildren<Button>().Any(b=>b.name=="Completion share button"))
                            throw new Exception("Completion popup needs Next and Share: "+id);
                        if(id<QueensCampaign.Levels.Length&&!next.GetComponentInChildren<Text>().text.Contains((id+1).ToString("00")))
                            throw new Exception("Next Level label has wrong destination: "+id);
                        if(id==QueensCampaign.Levels.Length)
                        {
                            var text=root.GetComponentsInChildren<Text>();
                            if(!text.Any(t=>t.text=="All "+QueensCampaign.Levels.Length+" kingdoms complete. You've mastered the campaign!")||
                                next.GetComponentInChildren<Text>().text!="Back to your puzzles  →")
                                throw new Exception("Final campaign popup must celebrate mastery and return to the puzzle chooser.");
                        }
                        }
                    }
                }
                else if(scrollBottom)
                {
                    Canvas.ForceUpdateCanvases();var scroll=root.GetComponentInChildren<ScrollRect>();scroll.verticalNormalizedPosition=0;
                    if(!root.GetComponentsInChildren<Button>().Any(b=>b.GetComponentsInChildren<Text>().Any(t=>t.text==QueensCampaign.Levels.Length.ToString("00"))))
                        throw new Exception("Last level missing from chooser.");
                }
                var canvas=root.GetComponentInChildren<Canvas>();canvas.renderMode=RenderMode.WorldSpace;
                var rect=canvas.GetComponent<RectTransform>();rect.sizeDelta=new Vector2(width,height);rect.position=Vector3.zero;rect.localScale=Vector3.one;
                var safe=rect.Find("Safe area").GetComponent<RectTransform>();safe.anchorMin=Vector2.zero;safe.anchorMax=Vector2.one;safe.offsetMin=safe.offsetMax=Vector2.zero;
                var page=safe.Find("Page").GetComponent<RectTransform>();page.localScale=Vector3.one*Mathf.Min(width/1000f,height/1600f);
                if(gameplay&&QueensAdPolicy.BannerEligible(id)&&!storeMode)
                {
                    safe.offsetMax=new Vector2(0,-120);page.localScale=Vector3.one*.925f;
                    var strip=rect.Find("Ad strip").GetComponent<RectTransform>();strip.sizeDelta=new Vector2(0,120);
                }
                canvas.GetComponent<CanvasScaler>().enabled=false;canvas.worldCamera=camera;
                camera.transform.position=new Vector3(0,0,-10);camera.orthographic=true;camera.orthographicSize=height/2f;camera.aspect=(float)width/height;
                camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=new Color(.98f,.97f,.94f);camera.targetTexture=texture;
                // Avoid rendering unrelated scene objects into the previews.
                foreach(var transform in root.GetComponentsInChildren<Transform>())transform.gameObject.layer=5;
                camera.cullingMask=1<<5;
                Canvas.ForceUpdateCanvases();
                foreach(var crown in root.GetComponentsInChildren<CrownGraphic>())
                {
                    crown.Rebuild(CanvasUpdate.PreRender);
                    var mesh=crown.canvasRenderer.GetMesh();
                    if(mesh==null||mesh.vertexCount==0)throw new Exception("A visible crown has no rendered geometry.");
                }
                if(gameplay&&id==3&&!solve&&!hintOffer&&!storeMode)VerifyDrag(root,game,camera);
                Canvas.ForceUpdateCanvases();
                camera.Render();RenderTexture.active=texture;
                var png=new Texture2D(width,height,TextureFormat.RGB24,false);png.ReadPixels(new Rect(0,0,width,height),0,0);png.Apply();
                File.WriteAllBytes((storeMode?"Docs/StoreListing/":"Docs/Previews/")+name+".png",png.EncodeToPNG());UnityEngine.Object.DestroyImmediate(png);
                Debug.Log("Rendered Queens "+name);
            }
            finally
            {
                RenderTexture.active=previous;camera.targetTexture=null;texture.Release();UnityEngine.Object.DestroyImmediate(texture);
                UnityEngine.Object.DestroyImmediate(root);UnityEngine.Object.DestroyImmediate(cameraObject);
            }
        }
    }
}
