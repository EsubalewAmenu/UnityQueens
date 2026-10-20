using System;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem.UI;
#endif

namespace Queens
{
    public sealed partial class QueensGame : MonoBehaviour
    {
        private static readonly Color Ink = new Color(.18f, .15f, .26f);
        private static readonly Color Paper = new Color(.98f, .97f, .94f);
        private static readonly Color Accent = new Color(.40f, .28f, .67f);
        private static readonly Color[] Palette = {
            new Color(.79f,.71f,.94f), new Color(.98f,.72f,.62f), new Color(.66f,.84f,.74f),
            new Color(.69f,.79f,.96f), new Color(.97f,.84f,.52f), new Color(.94f,.68f,.80f),
            new Color(.65f,.84f,.88f), new Color(.85f,.83f,.69f), new Color(.82f,.72f,.67f),
            new Color(.78f,.85f,.98f), new Color(.88f,.78f,.92f), new Color(.87f,.89f,.66f) };
        public static int SelectedLevel { get; private set; } = 1;
        public QueensPuzzle Puzzle { get; private set; }
        public static DateTime? SelectedDailyDate {get;private set;}
        public bool IsDaily=>SelectedDailyDate.HasValue;
        private int AdLevel=>IsDaily?5:SelectedLevel;
        private QueensFeedback presentation;
        private readonly System.Collections.Generic.HashSet<int> hintErrors=new System.Collections.Generic.HashSet<int>();
        private RectTransform safe, page, canvasRect;
        private Text status, message;
        private Image[] cellImages;
        private Text[] marks;
        private CrownGraphic[] crowns;
        private Outline[] outlines;
        private GameObject[] guideFrames;
        private Button undo, next, privacy, watchReward;
        private QueensAds ads;
        private QueensBoardDrag dragBoard;
        private RectTransform bannerStrip;
        private CanvasGroup pageInput;
        private GameObject creditOverlay;
        private Text creditText;
        private float lastBannerPixels;
        private int paidHintCell=-1;
        private string paidHintText, paidHintBoard;
        private Button[] cellButtons;
        private int focusCell = -1;
        private bool awarded,completionPending;
        private int hintCell = -1;
        private QueensPuzzle.HintGroup activeHintGroup;
        private int[] activeHintBoard;
        private readonly System.Collections.Generic.HashSet<int> hintGroupCells=new System.Collections.Generic.HashSet<int>();
        private bool GroupStillValid()=>activeHintGroup!=null&&activeHintGroup.MarkX&&activeHintBoard!=null&&
            Enumerable.Range(0,Puzzle.Cells.Length).All(c=>Puzzle.Cells[c]==activeHintBoard[c]||
                activeHintGroup.Cells.Contains(c)&&activeHintBoard[c]==0&&Puzzle.Cells[c]==1);
        private bool ShowRemainingGroup()
        {
            hintGroupCells.Clear();
            if(!GroupStillValid()){activeHintGroup=null;activeHintBoard=null;return false;}
            foreach(int c in activeHintGroup.Cells)if(Puzzle.Cells[c]==0)hintGroupCells.Add(c);
            if(hintGroupCells.Count==0)return false;
            hintCell=-1;message.text=activeHintGroup.Explain(hintGroupCells.Count);return true;
        }
        private Rect lastSafe;
        private Vector2 lastScreen;
        public const string SavePrefix = "Queens.v2.";
        private const string Prefix = SavePrefix;

        public static bool Completed(int id) => PlayerPrefs.GetInt(Prefix + "Complete." + id, 0) == 1;
        public static bool Unlocked(int id) => id >= 1 && id <= QueensCampaign.Levels.Length && (id == 1 || Completed(id - 1));
        public static int CurrentLevel => QueensCampaign.Levels.LastOrDefault(l=>Unlocked(l.id)&&!Completed(l.id))?.id
            ?? QueensCampaign.Levels.Last(l=>Unlocked(l.id)).id;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Register()
        {
            SelectedDailyDate=null;
            SelectedLevel = Mathf.Clamp(PlayerPrefs.GetInt(Prefix + "Selected", 1), 1, Mathf.Max(1, QueensCampaign.Levels.Length));
            if (!Unlocked(SelectedLevel)) SelectedLevel = 1;
            Screen.orientation = ScreenOrientation.Portrait;
            SceneManager.sceneLoaded -= OpenScene; SceneManager.sceneLoaded += OpenScene;
        }
        private static void OpenScene(Scene scene, LoadSceneMode mode)
        {
            if (scene.name != "Landing_Page" && scene.name != "Gameplay") return;
            if (EventSystem.current == null)
            {
                var events = new GameObject("Queens Events", typeof(EventSystem));
#if ENABLE_INPUT_SYSTEM
                events.AddComponent<InputSystemUIInputModule>();
#else
                events.AddComponent<StandaloneInputModule>();
#endif
            }
            new GameObject("Queens").AddComponent<QueensGame>().Build(scene.name == "Gameplay");
        }
        public void Build(bool gameplay)
        {
            presentation=gameObject.AddComponent<QueensFeedback>();
            var root = new GameObject("Queens Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            root.transform.SetParent(transform, false);
            var canvas = root.GetComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = root.GetComponent<CanvasScaler>(); scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1000,1600); scaler.matchWidthOrHeight = .5f;
            canvasRect = root.GetComponent<RectTransform>();
            root.AddComponent<Image>().color = Paper;
            safe = Box("Safe area", canvasRect, Vector2.zero, Vector2.zero);
            page = Box("Page", safe, new Vector2(1000,1600), Vector2.zero);
            Canvas.ForceUpdateCanvases(); Layout();
            pageInput=page.gameObject.AddComponent<CanvasGroup>();
            ads=QueensAds.Instance;ads.Changed+=AdsChanged;ads.Enter(gameplay?AdLevel:0);
            bannerStrip=Box("Ad strip",canvasRect,Vector2.zero,Vector2.zero);
            bannerStrip.gameObject.AddComponent<Image>().color=Paper;
            bannerStrip.anchorMin=new Vector2(0,1);bannerStrip.anchorMax=Vector2.one;bannerStrip.pivot=new Vector2(.5f,1);
#if UNITY_EDITOR
            var bannerLabel=Label("TEST BANNER · Editor simulation",bannerStrip,20,new Vector2(900,60),Vector2.zero,Ink);
            bannerLabel.rectTransform.anchorMin=Vector2.zero;bannerLabel.rectTransform.anchorMax=Vector2.one;
            bannerLabel.rectTransform.offsetMin=bannerLabel.rectTransform.offsetMax=Vector2.zero;
#endif
            if (gameplay) BuildPuzzle(); else BuildLanding();
            privacy=MakeButton("Ad privacy",new Vector2(200,50),new Vector2(320,710),()=>ads.ShowPrivacyOptions(text=>{if(message!=null)message.text=text;}),Color.white);
            MakeButton("Settings",new Vector2(190,50),new Vector2(-335,gameplay?620:710),ShowSettings,Color.white);
            AdsChanged();
            if(!gameplay&&Application.isPlaying)MaybeOfferReminders();
        }
        private void Update()
        {
            RefreshDailyDate();
            RefreshReminderSettings();
            if(QueensReminders.HasDailyOpenRequest&&!completionPending&&ads!=null&&!ads.Busy)
            {
                QueensReminders.ConsumeDailyOpenRequest();
                if(!IsDaily||SelectedDailyDate!=DateTime.Today)OpenDaily();
            }
            if (lastSafe != Screen.safeArea || lastScreen != new Vector2(Screen.width,Screen.height) || (ads!=null&&lastBannerPixels!=ads.BannerReservedPixels)) Layout();
        }
        private void Layout()
        {
            lastSafe = Screen.safeArea; lastScreen = new Vector2(Screen.width,Screen.height);
            if (Screen.width == 0 || Screen.height == 0) return;
            var usable=lastSafe;
            lastBannerPixels=ads==null?0:ads.BannerReservedPixels;
            if(lastBannerPixels>0)usable.yMax=Mathf.Min(usable.yMax,Screen.height-lastBannerPixels);
            safe.anchorMin = usable.position / lastScreen; safe.anchorMax = (usable.position + usable.size) / lastScreen;
            if(bannerStrip!=null)
            {
                float height=lastBannerPixels*canvasRect.rect.height/Screen.height;
                bannerStrip.sizeDelta=new Vector2(0,height);bannerStrip.anchoredPosition=Vector2.zero;
                bannerStrip.gameObject.SetActive(lastBannerPixels>0);
            }
            safe.offsetMin = safe.offsetMax = Vector2.zero;
            Canvas.ForceUpdateCanvases();
            page.localScale = Vector3.one * Mathf.Min(safe.rect.width / 1000, safe.rect.height / 1600);
        }
        private void BuildLanding()
        {
            var crown = Box("Royal mark",page,new Vector2(75,60),new Vector2(0,710));
            crown.gameObject.AddComponent<CrownGraphic>().color = Accent;
            Label("Queens",page,72,new Vector2(900,100),new Vector2(0,610),Ink);
            Label("COLOR KINGDOMS",page,24,new Vector2(900,45),new Vector2(0,555),Accent);
            Label("Your kingdom · " + QueensCampaign.Levels.Length + " puzzles",page,28,new Vector2(900,60),new Vector2(0,505),Accent);
            int current=CurrentLevel;
            BuildDailyCard();
            Label(current==1?"Start with only two queens to place.":Completed(current)?"Your kingdom is complete · Replay any puzzle.":"Your next puzzle · Level "+current.ToString("00"),page,25,new Vector2(900,50),new Vector2(0,325),Ink);
            var viewport=Box("Level viewport",page,new Vector2(860,735),new Vector2(0,-80));
            viewport.gameObject.AddComponent<Image>().color=Paper;
            viewport.gameObject.AddComponent<RectMask2D>();
            var content=Box("Level list",viewport,new Vector2(840,QueensCampaign.Levels.Length*136),Vector2.zero);
            content.anchorMin=new Vector2(.5f,1);content.anchorMax=new Vector2(.5f,1);content.pivot=new Vector2(.5f,1);
            var scroll=viewport.gameObject.AddComponent<ScrollRect>();scroll.viewport=viewport;scroll.content=content;
            scroll.horizontal=false;scroll.vertical=true;scroll.movementType=ScrollRect.MovementType.Clamped;scroll.scrollSensitivity=40;
            for(int i=0;i<QueensCampaign.Levels.Length;i++)
            {
                var level=QueensCampaign.Levels[i];int id=level.id;bool unlocked=Unlocked(id);
                var button=MakeButton("",new Vector2(840,120),Vector2.zero,()=>OpenLevel(id),id==current?new Color(.93f,.90f,1):unlocked?Color.white:new Color(.91f,.90f,.88f));
                var rect=button.GetComponent<RectTransform>();rect.SetParent(content,false);
                rect.anchorMin=rect.anchorMax=new Vector2(.5f,1);rect.anchoredPosition=new Vector2(0,-60-i*136);
                button.interactable=unlocked;
                Label(id.ToString("00"),button.transform,40,new Vector2(110,70),new Vector2(-335,0),Accent);
                var title=Label(level.title,button.transform,29,new Vector2(630,48),new Vector2(70,24),Ink,TextAnchor.MiddleLeft);
                title.resizeTextForBestFit=true;title.resizeTextMinSize=20;title.resizeTextMaxSize=29;
                string detail=Completed(id)?"Completed · Play again":unlocked?
                    (level.lesson!=null?"Tutorial · ":"")+(level.size-level.givens.Length)+" queens to place · "+level.size+" × "+level.size:
                    "Complete Level "+(id-1).ToString("00")+" to unlock";
                Label(detail,button.transform,22,new Vector2(630,42),new Vector2(70,-26),Ink,TextAnchor.MiddleLeft);
            }
            Canvas.ForceUpdateCanvases();
            float travel=Mathf.Max(0,content.rect.height-viewport.rect.height);
            float offset=Mathf.Clamp((current-1)*136+60-viewport.rect.height/2,0,travel);
            scroll.verticalNormalizedPosition=travel>0?1-offset/travel:1;
            Label(QueensCampaign.Levels.Length+" available  /  "+QueensCampaign.PlannedLevelCount+" planned · Scroll for all levels",page,24,new Vector2(900,50),new Vector2(0,-505),Accent);
            Label("HOW TO PLAY\nOne queen per row, column, and color.\nQueens cannot touch, even at a corner.\nQueens marked FIXED are already placed for you.",page,26,new Vector2(900,165),new Vector2(0,-640),Ink);
        }
        public void OpenLevel(int id)
        {
            if (!Unlocked(id) || completionPending || (ads!=null&&ads.Busy)) return;
            Save();SelectedDailyDate=null; SelectedLevel = id; PlayerPrefs.SetInt(Prefix + "Selected",id); PlayerPrefs.Save();
            SceneManager.LoadScene("Gameplay");
        }
        private void Home() { if(completionPending||ads!=null&&ads.Busy)return;Save();SelectedDailyDate=null; SceneManager.LoadScene("Landing_Page"); }
        public void OpenDaily()
        {
            if(ads!=null&&ads.Busy)return;
            Save();SelectedDailyDate=DateTime.Today;SceneManager.LoadScene("Gameplay");
        }
        public static QueensPuzzle LoadBoard(int id)
        {
            var puzzle=new QueensPuzzle(QueensCampaign.Levels[id-1]);
            if(Completed(id))
            {
                PlayerPrefs.DeleteKey(Prefix+"Board."+id);return puzzle;
            }
            try
            {
                var saved=JsonUtility.FromJson<QueensBoardState>(PlayerPrefs.GetString(Prefix+"Board."+id,"{}"));
                if(saved!=null)puzzle.Restore(saved);
            }
            catch(ArgumentException){PlayerPrefs.DeleteKey(Prefix+"Board."+id);}
            return puzzle;
        }
        private void BuildPuzzle()
        {
            if (!IsDaily&&!Unlocked(SelectedLevel)) SelectedLevel = 1;
            Puzzle=IsDaily?QueensDaily.Load(SelectedDailyDate.Value):LoadBoard(SelectedLevel);
            MakeButton("‹  Home",new Vector2(190,68),new Vector2(-335,705),Home,Color.white);
            Label("QUEENS",page,29,new Vector2(400,45),new Vector2(0,715),Accent);
            Label("COLOR KINGDOMS",page,18,new Vector2(400,30),new Vector2(0,680),Accent);
            Label(IsDaily?"DAILY · "+SelectedDailyDate.Value.ToString("dd MMM yyyy"):"LEVEL " + SelectedLevel.ToString("00"),page,23,new Vector2(840,45),new Vector2(0,610),Accent);
            var title=Label(Puzzle.Level.title,page,52,new Vector2(900,80),new Vector2(0,545),Ink);
            title.resizeTextForBestFit=true;title.resizeTextMinSize=32;title.resizeTextMaxSize=52;
            Label("One per row · column · color\nNo touching, even diagonally",page,27,new Vector2(900,85),new Vector2(0,450),Ink);
            focusCell = Puzzle.Level.givens.Length > 0 ? Puzzle.Level.givens[0] : -1;
            BuildBoard();
            status = Label("",page,28,new Vector2(900,55),new Vector2(0,-440),Accent);
            message = Label(Puzzle.Level.introduction,page,25,new Vector2(870,120),new Vector2(0,-520),Ink);
            Label("Tap: empty → X → queen → empty\nDrag from empty to mark X · Drag from X to erase",page,22,new Vector2(900,60),new Vector2(0,-605),Ink);
            undo = MakeButton("Undo",new Vector2(260,80),new Vector2(-290,-675),()=>{ dragBoard.Cancel();Puzzle.Undo(); focusCell=-1; Changed(); },Color.white);
            MakeButton("Clear",new Vector2(260,80),new Vector2(0,-675),()=>{ dragBoard.Cancel();Puzzle.Clear(); awarded=false; focusCell=Puzzle.Level.givens.FirstOrDefault(); Changed(); },Color.white);
            MakeButton("Hint",new Vector2(260,80),new Vector2(290,-675),RequestHint,Color.white);
            next = MakeButton("Level complete · Results",new Vector2(840,65),new Vector2(0,-755),ShowCompletionPopup,Accent);
            next.GetComponentInChildren<Text>().color=Color.white;
            BuildCreditPanel();
            awarded=Puzzle.Solved&&(IsDaily?QueensDaily.Completed(SelectedDailyDate.Value):Completed(SelectedLevel));
            Changed();
        }
        private void BuildBoard()
        {
            int n=Puzzle.Level.size; float span=780,cell=span/n;
            var board=Box("Board",page,new Vector2(span+8,span+8),new Vector2(0,390-span/2));
            board.gameObject.AddComponent<Image>().color=Ink;
            dragBoard=board.gameObject.AddComponent<QueensBoardDrag>();
            dragBoard.Configure(Puzzle,span,()=>!ads.Busy&&pageInput.interactable&&!creditOverlay.activeSelf,()=>Changed());
            guideFrames=new GameObject[n*n];cellButtons=new Button[n*n];cellImages=new Image[n*n]; marks=new Text[n*n]; crowns=new CrownGraphic[n*n]; outlines=new Outline[n*n];
            for(int i=0;i<n*n;i++)
            {
                int index=i,row=i/n,col=i%n,region=Puzzle.Level.regions[i];
                var rect=Box("R"+(row+1)+" C"+(col+1),board,new Vector2(cell-2,cell-2),new Vector2(-span/2+cell*(col+.5f),span/2-cell*(row+.5f)));
                cellImages[i]=rect.gameObject.AddComponent<Image>();cellImages[i].color=Palette[region];
                var button=rect.gameObject.AddComponent<Button>();button.targetGraphic=cellImages[i];button.transition=Selectable.Transition.None;
                cellButtons[i]=button;
                rect.gameObject.AddComponent<QueensCellDrag>().Board=dragBoard;
                button.onClick.AddListener(()=>{
                    int before=Puzzle.Cells[index];Puzzle.Cycle(index);
                    if(Puzzle.Cells[index]==2 && before!=2)focusCell=index;
                    string feedback=null;
                    if(Puzzle.Level.lesson!=null && Puzzle.Cells[index]==2 && before!=2)
                    {
                        int step=Array.IndexOf(Puzzle.Level.lesson.order,index);
                        if(step>=0)feedback=Puzzle.Level.lesson.feedback[step];
                    }
                    Changed(feedback);
                    if(Puzzle.Cells[index]==2&&before!=2&&!Puzzle.Solved)presentation.Queen(crowns[index].rectTransform);
                });
                Label(((char)('A'+region)).ToString(),rect,22,new Vector2(35,35),new Vector2(-cell/2+24,cell/2-24),Ink);
                marks[i]=Label("×",rect,Mathf.RoundToInt(cell*.42f),new Vector2(cell*.65f,cell*.65f),Vector2.zero,Ink);
                var crown=Box("Queen",rect,new Vector2(cell*.49f,cell*.40f),Vector2.zero);
                crowns[i]=crown.gameObject.AddComponent<CrownGraphic>();crowns[i].color=Ink;
                if(Puzzle.IsGiven(i))
                    Label("FIXED",rect,17,new Vector2(65,25),new Vector2(cell/2-40,cell/2-22),Ink);
                outlines[i]=rect.gameObject.AddComponent<Outline>();outlines[i].effectDistance=new Vector2(5,-5);outlines[i].effectColor=new Color(.80f,.12f,.23f);outlines[i].enabled=false;
                var guide=Box("Guide frame",rect,new Vector2(cell-14,cell-14),Vector2.zero);
                guideFrames[i]=guide.gameObject;
                float inset=(cell-14)/2;
                GuideEdge(guide,new Vector2(cell-14,5),new Vector2(0,inset));
                GuideEdge(guide,new Vector2(cell-14,5),new Vector2(0,-inset));
                GuideEdge(guide,new Vector2(5,cell-14),new Vector2(inset,0));
                GuideEdge(guide,new Vector2(5,cell-14),new Vector2(-inset,0));
                // Heavier region seams make boundaries legible independently of hue.
                if(col<n-1 && region!=Puzzle.Level.regions[i+1]) Edge(rect,new Vector2(4,cell),new Vector2(cell/2,0));
                if(row<n-1 && region!=Puzzle.Level.regions[i+n]) Edge(rect,new Vector2(cell,4),new Vector2(0,-cell/2));
            }
        }
        private void GuideEdge(Transform parent,Vector2 size,Vector2 pos)
        {
            var line=Box("Guide line",parent,size,pos).gameObject.AddComponent<Image>();
            line.color=Accent;line.raycastTarget=false;
        }
        private void Edge(Transform parent,Vector2 size,Vector2 pos) { Box("Region seam",parent,size,pos).gameObject.AddComponent<Image>().color=Ink; }
        private void Changed(string feedback=null)
        {
            hintErrors.Clear();
            string guidance=Puzzle.Guidance(out hintCell);
            string conflict=Puzzle.ConflictExplanation();
            message.text=conflict.Length>0?conflict:feedback==null?guidance:feedback+"\n"+guidance;
            if(Puzzle.Solved)
            {
                if(!awarded)
                {
                    awarded=true;
                    if(IsDaily)QueensDaily.Complete(SelectedDailyDate.Value);
                    else{PlayerPrefs.SetInt(Prefix+"Complete."+SelectedLevel,1);PlayerPrefs.Save();}
                    presentation.Complete(crowns.Where((c,i)=>Puzzle.Cells[i]==2).Select(c=>c.rectTransform),status.rectTransform);
                    if(Application.isPlaying){completionPending=true;StartCoroutine(CompletionAd());}
                }
                message.text=IsDaily?"Daily kingdom complete · "+QueensDaily.Streak(DateTime.Today)+" day streak. Come back tomorrow!":SelectedLevel<QueensCampaign.Levels.Length?
                    "Beautifully solved. Your next puzzle is ready.":"All "+QueensCampaign.Levels.Length+" kingdoms complete. You've mastered the campaign!";
            }
            ShowRemainingGroup();Save();Refresh();
            if(Puzzle.Solved&&!Application.isPlaying)ShowCompletionPopup();
        }
        private System.Collections.IEnumerator CompletionAd()
        {
            yield return new WaitForSecondsRealtime(.65f);
            if(Puzzle==null||!Puzzle.Solved||!awarded){completionPending=false;yield break;}
            ads.ShowCompletion(AdLevel,()=>{
                if(this==null)return;
                completionPending=false;Refresh();ShowCompletionPopup();
            });
        }
        private bool LessonFocus(int cell)
        {
            var lesson=Puzzle.Level.lesson;if(lesson==null)return false;
            int anchor=lesson.focus=="touch"||lesson.focus=="diagonal"?lesson.anchorCell:focusCell;
            if(anchor<0)return false;int n=Puzzle.Level.size;
            switch(lesson.focus)
            {
                case "row":return cell/n==anchor/n;
                case "column":return cell%n==anchor%n;
                case "region":return Puzzle.Level.regions[cell]==Puzzle.Level.regions[anchor];
                case "touch":return Math.Abs(cell/n-anchor/n)<=1 && Math.Abs(cell%n-anchor%n)<=1;
                case "diagonal":return Math.Abs(cell/n-anchor/n)==Math.Abs(cell%n-anchor%n);
                default:return false;
            }
        }
        private void Refresh()
        {
            var conflicts=hintErrors.Count>0?hintErrors:Puzzle.ConflictCells();
            for(int i=0;i<Puzzle.Cells.Length;i++)
            {
                cellImages[i].color=Color.Lerp(Palette[Puzzle.Level.regions[i]],Color.white,LessonFocus(i)?.25f:0);
                marks[i].gameObject.SetActive(Puzzle.Cells[i]==1);crowns[i].gameObject.SetActive(Puzzle.Cells[i]==2);
                crowns[i].color=conflicts.Contains(i)?new Color(.80f,.12f,.23f):Ink;
                cellButtons[i].interactable=Puzzle.CanCycle(i);
                guideFrames[i].SetActive(conflicts.Contains(i)||hintCell==i||hintGroupCells.Contains(i));
                foreach(var line in guideFrames[i].GetComponentsInChildren<Image>())
                    line.color=conflicts.Contains(i)?new Color(.80f,.12f,.23f):Accent;
                outlines[i].enabled=conflicts.Contains(i)||hintCell==i||hintGroupCells.Contains(i);
                outlines[i].effectColor=conflicts.Contains(i)?new Color(.80f,.12f,.23f):Accent;
            }
            int total=Puzzle.Level.size-Puzzle.Level.givens.Length;
            status.text=Puzzle.Solved?"All queens in harmony":hintErrors.Count>0?"Incorrect queen · remove the red queen":conflicts.Count>0?"Rule conflict · use Undo or remove a queen":
                Puzzle.PlayerQueenCount+" / "+total+" queens placed by you"+(Puzzle.Level.givens.Length>0?" · "+Puzzle.Level.givens.Length+" fixed":"");
            undo.interactable=Puzzle.CanUndo;
            if(!Puzzle.Solved&&completionOverlay!=null)completionOverlay.SetActive(false);
            next.gameObject.SetActive(Puzzle.Solved&&!CompletionVisible);next.interactable=!completionPending&&!ads.Busy;
        }
        private void RequestHint()
        {
            if(ads.Busy||Puzzle.Solved)return;
            dragBoard.Cancel();
            if(ShowRemainingGroup()){Refresh();return;}
            var group=Puzzle.GroupedHint();int target=(group.Cells.Length>0?group.Cells[0]:-1);string text=group.Explain(group.Cells.Length);
            hintErrors.Clear();foreach(int cell in Puzzle.IncorrectQueens())hintErrors.Add(cell);
            bool cached=target==paidHintCell&&text==paidHintText&&paidHintBoard==string.Join(",",Puzzle.Cells);
            // Rule-error feedback never costs a credit. A new actionable hint costs one from Level 5.
            if(target<0||hintErrors.Count>0||Puzzle.ConflictCells().Count>0||cached||QueensHintWallet.TrySpend(AdLevel))
            {
                activeHintGroup=group;activeHintBoard=(int[])Puzzle.Cells.Clone();
                hintGroupCells.Clear();hintCell=target;message.text=text;
                if(group.MarkX)ShowRemainingGroup();
                if(target>=0){paidHintCell=target;paidHintText=text;paidHintBoard=string.Join(",",Puzzle.Cells);}
                Refresh();return;
            }
            creditOverlay.SetActive(true);AdsChanged();
        }
        private void BuildCreditPanel()
        {
            var overlay=Box("Hint credits overlay",page,new Vector2(1000,1600),Vector2.zero);
            overlay.gameObject.AddComponent<Image>().color=new Color(.10f,.08f,.15f,.75f);creditOverlay=overlay.gameObject;
            var panel=Box("Hint credits",overlay,new Vector2(900,440),Vector2.zero);panel.gameObject.AddComponent<Image>().color=Paper;
            Label("Need a hint?",panel,42,new Vector2(800,70),new Vector2(0,140),Ink);
            creditText=Label("",panel,27,new Vector2(800,115),new Vector2(0,40),Ink);
            watchReward=MakeButton("Watch ad · Get 3 hints",new Vector2(760,75),new Vector2(0,-75),()=>{
                if(!ads.ShowReward(RewardPlacement.Hint,earned=>{
                    if(this==null)return;
                    if(earned){creditOverlay.SetActive(false);RequestHint();}
                    else{creditText.text="No reward earned. You can keep playing or try again.";}
                }))creditText.text="No ad available right now. Please try again later.";
            },Accent);
            watchReward.GetComponent<RectTransform>().SetParent(panel,false);watchReward.GetComponentInChildren<Text>().color=Color.white;
            var cancel=MakeButton("Keep playing",new Vector2(400,60),new Vector2(0,-165),()=>creditOverlay.SetActive(false),Color.white);
            cancel.GetComponent<RectTransform>().SetParent(panel,false);creditOverlay.SetActive(false);
        }
        private void AdsChanged()
        {
            if(this==null||ads==null)return;
            if(ads.Busy&&dragBoard!=null)dragBoard.Cancel();
            if(pageInput!=null)pageInput.interactable=!ads.Busy;
            if(privacy!=null)privacy.gameObject.SetActive(ads.PrivacyRequired);
            if(watchReward!=null)watchReward.interactable=ads.RewardReady(RewardPlacement.Hint);
            if(creditOverlay!=null&&creditOverlay.activeSelf)
                creditText.text=ads.RewardReady(RewardPlacement.Hint)?"Watch a rewarded ad for 3 hint credits. Each new hint uses 1 credit.":"An ad is not ready yet. You can keep playing and try again later.";
            Layout();
        }
        private void OnDestroy()
        {
            if(ads!=null){ads.Changed-=AdsChanged;ads.Enter(0);}
        }
        private void Save()
        {
            if(Puzzle==null)return;
            PlayerPrefs.SetString(IsDaily?QueensDaily.BoardKey(SelectedDailyDate.Value):Prefix+"Board."+Puzzle.Level.id,JsonUtility.ToJson(Puzzle.Capture()));PlayerPrefs.Save();
        }
        private void OnApplicationPause(bool paused) { if(paused)Save(); }
        private void OnApplicationQuit() { Save(); }
        private static RectTransform Box(string name,Transform parent,Vector2 size,Vector2 pos)
        {
            var obj=new GameObject(name,typeof(RectTransform));obj.transform.SetParent(parent,false);
            var rect=obj.GetComponent<RectTransform>();rect.sizeDelta=size;rect.anchoredPosition=pos;return rect;
        }
        private static Text Label(string text,Transform parent,int fontSize,Vector2 size,Vector2 pos,Color color,TextAnchor align=TextAnchor.MiddleCenter)
        {
            var rect=Box(text,parent,size,pos);var label=rect.gameObject.AddComponent<Text>();
            label.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");label.text=text;label.fontSize=fontSize;label.color=color;
            label.alignment=align;label.raycastTarget=false;label.horizontalOverflow=HorizontalWrapMode.Wrap;label.verticalOverflow=VerticalWrapMode.Truncate;return label;
        }
        private Button MakeButton(string text,Vector2 size,Vector2 pos,UnityEngine.Events.UnityAction action,Color background)
        {
            var rect=Box(text+" button",page,size,pos);var image=rect.gameObject.AddComponent<Image>();image.color=background;
            var button=rect.gameObject.AddComponent<Button>();button.targetGraphic=image;button.onClick.AddListener(action);
            Label(text,rect,29,size-Vector2.one*12,Vector2.zero,Ink);return button;
        }
    }

}
