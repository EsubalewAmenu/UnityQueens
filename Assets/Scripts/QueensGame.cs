using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem.UI;
#endif

namespace Queens
{
    public sealed class QueensGame : MonoBehaviour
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
        private RectTransform safe, page, canvasRect;
        private Text status, message;
        private Image[] cellImages;
        private Text[] marks;
        private CrownGraphic[] crowns;
        private Outline[] outlines;
        private Button undo, next;
        private bool awarded;
        private int hintCell = -1;
        private Rect lastSafe;
        private Vector2 lastScreen;
        private const string Prefix = "Queens.v1.";
        [Serializable] private sealed class SavedBoard { public int[] cells; }

        public static bool Completed(int id) => PlayerPrefs.GetInt(Prefix + "Complete." + id, 0) == 1;
        public static bool Unlocked(int id) => id >= 1 && id <= QueensCampaign.Levels.Length && (id == 1 || Completed(id - 1));

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Register()
        {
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
            if (gameplay) BuildPuzzle(); else BuildLanding();
        }
        private void Update()
        {
            if (lastSafe != Screen.safeArea || lastScreen != new Vector2(Screen.width,Screen.height)) Layout();
        }
        private void Layout()
        {
            lastSafe = Screen.safeArea; lastScreen = new Vector2(Screen.width,Screen.height);
            if (Screen.width == 0 || Screen.height == 0) return;
            safe.anchorMin = lastSafe.position / lastScreen; safe.anchorMax = (lastSafe.position + lastSafe.size) / lastScreen;
            safe.offsetMin = safe.offsetMax = Vector2.zero;
            Canvas.ForceUpdateCanvases();
            page.localScale = Vector3.one * Mathf.Min(safe.rect.width / 1000, safe.rect.height / 1600);
        }
        private void BuildLanding()
        {
            var crown = Box("Royal mark",page,new Vector2(110,90),new Vector2(0,615));
            crown.gameObject.AddComponent<CrownGraphic>().color = Accent;
            Label("A LITTLE LOGIC. A LITTLE ROYALTY.",page,23,new Vector2(900,50),new Vector2(0,515),Accent);
            Label("Queens",page,100,new Vector2(900,150),new Vector2(0,405),Ink);
            Label("One queen. Every color.",page,36,new Vector2(900,60),new Vector2(0,280),Ink);
            Label("Find the harmony in every row, column, and region.",page,26,new Vector2(880,100),new Vector2(0,200),Ink);
            Label("YOUR FIRST TWO PUZZLES",page,24,new Vector2(840,50),new Vector2(0,65),Accent);
            for (int i = 0; i < QueensCampaign.Levels.Length; i++)
            {
                var level = QueensCampaign.Levels[i]; int id = level.id; bool unlocked = Unlocked(id);
                float y = -65 - i * 190;
                var button = MakeButton("",new Vector2(840,155),new Vector2(0,y),()=>OpenLevel(id),unlocked ? Color.white : new Color(.91f,.90f,.88f));
                button.interactable = unlocked;
                Label(id.ToString("00"),button.transform,48,new Vector2(120,90),new Vector2(-325,0),Accent);
                Label(level.title,button.transform,34,new Vector2(490,55),new Vector2(20,30),Ink,TextAnchor.MiddleLeft);
                Label(level.size + " × " + level.size + "  /  " + (Completed(id) ? "Completed · Play again" : unlocked ? (id == 1 ? "Learn the rules" : "Practice color logic") : "Complete Level 1 to unlock"),button.transform,23,new Vector2(570,50),new Vector2(60,-32),Ink,TextAnchor.MiddleLeft);
            }
            Label("2 available  /  500 planned",page,25,new Vector2(840,50),new Vector2(0,-450),Accent);
            Label("HOW TO PLAY\nOne queen per row, column, and colored region.\nQueens cannot touch, even at a corner.",page,28,new Vector2(900,165),new Vector2(0,-600),Ink);
        }
        public void OpenLevel(int id)
        {
            if (!Unlocked(id)) return;
            Save(); SelectedLevel = id; PlayerPrefs.SetInt(Prefix + "Selected",id); PlayerPrefs.Save();
            SceneManager.LoadScene("Gameplay");
        }
        private void Home() { Save(); SceneManager.LoadScene("Landing_Page"); }
        private void BuildPuzzle()
        {
            if (!Unlocked(SelectedLevel)) SelectedLevel = 1;
            Puzzle = new QueensPuzzle(QueensCampaign.Levels[SelectedLevel - 1]);
            try
            {
                var saved = JsonUtility.FromJson<SavedBoard>(PlayerPrefs.GetString(Prefix + "Board." + SelectedLevel,"{}"));
                if (saved != null) Puzzle.Restore(saved.cells);
            }
            catch (ArgumentException) { PlayerPrefs.DeleteKey(Prefix + "Board." + SelectedLevel); }
            MakeButton("‹  Home",new Vector2(190,68),new Vector2(-335,705),Home,Color.white);
            Label("QUEENS",page,29,new Vector2(400,60),new Vector2(0,705),Accent);
            Label("LEVEL " + SelectedLevel.ToString("00"),page,23,new Vector2(840,45),new Vector2(0,610),Accent);
            Label(Puzzle.Level.title,page,52,new Vector2(900,80),new Vector2(0,545),Ink);
            Label("One per row · column · color\nNo touching, even diagonally",page,27,new Vector2(900,85),new Vector2(0,450),Ink);
            BuildBoard();
            status = Label("",page,28,new Vector2(900,55),new Vector2(0,-475),Accent);
            message = Label(Puzzle.Level.introduction,page,27,new Vector2(865,85),new Vector2(0,-540),Ink);
            Label("Tap: empty → X → queen → empty",page,24,new Vector2(900,50),new Vector2(0,-600),Ink);
            undo = MakeButton("Undo",new Vector2(260,80),new Vector2(-290,-675),()=>{ Puzzle.Undo(); hintCell=-1; message.text=Puzzle.Level.introduction; Changed(); },Color.white);
            MakeButton("Clear",new Vector2(260,80),new Vector2(0,-675),()=>{ Puzzle.Clear(); awarded=false; hintCell=-1; message.text=Puzzle.Level.introduction; Changed(); },Color.white);
            MakeButton("Hint",new Vector2(260,80),new Vector2(290,-675),()=>{ message.text=Puzzle.Hint(out hintCell); Refresh(); },Color.white);
            next = MakeButton("",new Vector2(840,65),new Vector2(0,-755),()=>{
                if (SelectedLevel < QueensCampaign.Levels.Length) OpenLevel(SelectedLevel+1); else Home();
            },Accent);
            next.GetComponentInChildren<Text>().color=Color.white;
            Changed();
        }
        private void BuildBoard()
        {
            int n=Puzzle.Level.size; float span=840,cell=span/n;
            var board=Box("Board",page,new Vector2(span+8,span+8),new Vector2(0,390-span/2));
            board.gameObject.AddComponent<Image>().color=Ink;
            cellImages=new Image[n*n]; marks=new Text[n*n]; crowns=new CrownGraphic[n*n]; outlines=new Outline[n*n];
            for(int i=0;i<n*n;i++)
            {
                int index=i,row=i/n,col=i%n,region=Puzzle.Level.regions[i];
                var rect=Box("R"+(row+1)+" C"+(col+1),board,new Vector2(cell-2,cell-2),new Vector2(-span/2+cell*(col+.5f),span/2-cell*(row+.5f)));
                cellImages[i]=rect.gameObject.AddComponent<Image>();cellImages[i].color=Palette[region];
                var button=rect.gameObject.AddComponent<Button>();button.targetGraphic=cellImages[i];button.transition=Selectable.Transition.None;
                button.onClick.AddListener(()=>{Puzzle.Cycle(index);hintCell=-1;message.text=Puzzle.Level.introduction;Changed();});
                Label(((char)('A'+region)).ToString(),rect,22,new Vector2(35,35),new Vector2(-cell/2+24,cell/2-24),Ink);
                marks[i]=Label("×",rect,Mathf.RoundToInt(cell*.42f),new Vector2(cell*.65f,cell*.65f),Vector2.zero,Ink);
                var crown=Box("Queen",rect,new Vector2(cell*.49f,cell*.40f),Vector2.zero);
                crowns[i]=crown.gameObject.AddComponent<CrownGraphic>();crowns[i].color=Ink;
                outlines[i]=rect.gameObject.AddComponent<Outline>();outlines[i].effectDistance=new Vector2(5,-5);outlines[i].effectColor=new Color(.80f,.12f,.23f);outlines[i].enabled=false;
                // Heavier region seams make boundaries legible independently of hue.
                if(col<n-1 && region!=Puzzle.Level.regions[i+1]) Edge(rect,new Vector2(4,cell),new Vector2(cell/2,0));
                if(row<n-1 && region!=Puzzle.Level.regions[i+n]) Edge(rect,new Vector2(cell,4),new Vector2(0,-cell/2));
            }
        }
        private void Edge(Transform parent,Vector2 size,Vector2 pos) { Box("Region seam",parent,size,pos).gameObject.AddComponent<Image>().color=Ink; }
        private void Changed()
        {
            if(Puzzle.Solved && !awarded)
            {
                awarded=true;PlayerPrefs.SetInt(Prefix+"Complete."+SelectedLevel,1);
                message.text=SelectedLevel==1 ? "Beautifully solved. Your next puzzle is ready." : "Both opening puzzles are complete. More kingdoms will follow.";
            }
            Save();Refresh();
        }
        private void Refresh()
        {
            var conflicts=Puzzle.ConflictCells();
            for(int i=0;i<Puzzle.Cells.Length;i++)
            {
                marks[i].gameObject.SetActive(Puzzle.Cells[i]==1); crowns[i].gameObject.SetActive(Puzzle.Cells[i]==2);
                outlines[i].enabled=conflicts.Contains(i)||hintCell==i;
                outlines[i].effectColor=conflicts.Contains(i)?new Color(.80f,.12f,.23f):Accent;
            }
            status.text=Puzzle.Solved ? "All queens in harmony" : conflicts.Count>0 ? "Rule conflict · check outlined queens" : Puzzle.QueenCount+" / "+Puzzle.Level.size+" queens placed";
            undo.interactable=Puzzle.CanUndo;
            next.gameObject.SetActive(Puzzle.Solved);
            next.GetComponentInChildren<Text>().text=SelectedLevel<QueensCampaign.Levels.Length ? "Continue to Level 02  →" : "Back to your puzzles  →";
        }
        private void Save()
        {
            if(Puzzle==null)return;
            PlayerPrefs.SetString(Prefix+"Board."+Puzzle.Level.id,JsonUtility.ToJson(new SavedBoard {cells=Puzzle.Cells}));PlayerPrefs.Save();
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
