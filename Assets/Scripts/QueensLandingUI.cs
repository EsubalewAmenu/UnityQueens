using System;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace Queens
{
    public sealed partial class QueensGame
    {
        private RectTransform levelViewport,levelContent,landingHeader,landingResume,landingDaily,landingSection,landingFooter;
        private ScrollRect levelScroll;
        private const int GridColumns=4;
        private const float TileStep=208,RowStep=193;
        private static readonly Color Gold=new Color(.95f,.65f,.17f);
        private static readonly Color Muted=new Color(.49f,.46f,.56f);
        private void Surface(RectTransform rect,Color color,float radius=24)
        {var shape=rect.gameObject.AddComponent<QueensUiGraphic>();shape.radius=radius;shape.color=color;shape.raycastTarget=false;}
        private Button Card(string name,Transform parent,Vector2 size,Vector2 pos,Color color,UnityEngine.Events.UnityAction action)
        {
            var rect=Box(name,parent,size,pos);var graphic=rect.gameObject.AddComponent<QueensUiGraphic>();graphic.color=color;graphic.radius=24;
            var button=rect.gameObject.AddComponent<Button>();button.targetGraphic=graphic;
            var colors=button.colors;colors.pressedColor=new Color(.85f,.81f,.94f);colors.disabledColor=Color.white;button.colors=colors;
            button.onClick.AddListener(action);return button;
        }
        private void Stars(Transform parent,int count,Vector2 center,float size=34,float gap=43)
        {
            for(int i=0;i<3;i++)
            {
                var star=Box("Star "+(i+1)+(i<count?" earned":" empty"),parent,new Vector2(size,size),center+new Vector2((i-1)*gap,0));
                var graphic=star.gameObject.AddComponent<QueensUiGraphic>();graphic.shape=QueensUiGraphic.Shape.Star;
                graphic.color=i<count?Gold:new Color(.82f,.80f,.85f);graphic.raycastTarget=false;
            }
        }
        private void BuildLanding()
        {
            int current=CurrentLevel,completed=QueensCampaign.Levels.Count(l=>Completed(l.id)),stars=QueensCampaign.Levels.Sum(l=>QueensMastery.Stars(l.id));
            landingDate=DateTime.Today;
            landingHeader=Box("Kingdom header",page,new Vector2(880,220),Vector2.zero);
            var crest=Box("Royal crest",landingHeader,new Vector2(85,72),new Vector2(-365,30));crest.gameObject.AddComponent<CrownGraphic>().color=Accent;
            Label("Queens",landingHeader,66,new Vector2(600,85),new Vector2(45,45),Ink,TextAnchor.MiddleLeft);
            Label("COLOR KINGDOMS",landingHeader,21,new Vector2(600,40),new Vector2(50,-15),Accent,TextAnchor.MiddleLeft);
            var progress=Box("Campaign progress track",landingHeader,new Vector2(510,12),new Vector2(-180,-57));Surface(progress,new Color(.88f,.85f,.92f),6);
            var fill=Box("Campaign progress",progress,new Vector2(510f*completed/QueensCampaign.Levels.Length,12),Vector2.zero);
            fill.anchorMin=fill.anchorMax=new Vector2(0,.5f);fill.pivot=new Vector2(0,.5f);Surface(fill,Accent,6);
            Label(completed+" / 500 crowns",landingHeader,23,new Vector2(250,40),new Vector2(310,-57),Muted);
            landingResume=Box("Resume section",page,new Vector2(880,165),Vector2.zero);
            var resume=Card("Continue kingdom button",landingResume,new Vector2(880,165),Vector2.zero,Accent,()=>OpenLevel(current));
            Label(completed==0?"YOUR FIRST CROWN":"YOUR NEXT CROWN",resume.transform,20,new Vector2(700,35),new Vector2(-30,50),new Color(.86f,.80f,1),TextAnchor.MiddleLeft);
            Label(completed==0?"Let's play · Level 01":"Continue · Level "+current.ToString("00"),resume.transform,39,new Vector2(700,65),new Vector2(-30,3),Color.white,TextAnchor.MiddleLeft);
            Label(current<=2?"A gentle start · Learn as you play":QueensCampaign.Levels[current-1].size+" × "+QueensCampaign.Levels[current-1].size+" · Find a crown for every color",resume.transform,22,new Vector2(700,36),new Vector2(-30,-48),Color.white,TextAnchor.MiddleLeft);
            Label("›",resume.transform,65,new Vector2(70,95),new Vector2(365,0),Color.white);
            landingDaily=Box("Daily section",page,new Vector2(880,130),Vector2.zero);
            var daily=Card("Daily puzzle button",landingDaily,new Vector2(660,130),new Vector2(-110,0),new Color(.91f,.88f,.98f),OpenDaily);
            Label("DAILY KINGDOM  ·  "+landingDate.ToString("dd MMM"),daily.transform,22,new Vector2(600,40),new Vector2(0,32),Accent,TextAnchor.MiddleLeft);
            Label((QueensDaily.Completed(landingDate)?"Solved today":"A new challenge awaits")+"   ·   "+QueensDaily.Streak(landingDate)+" day streak",daily.transform,23,new Vector2(600,42),new Vector2(0,-21),Ink,TextAnchor.MiddleLeft);
            var calendar=Card("Calendar button",landingDaily,new Vector2(195,130),new Vector2(342,0),Color.white,()=>ShowCalendar(DateTime.Today));
            Label("Calendar",calendar.transform,25,new Vector2(180,60),Vector2.zero,Accent);
            landingSection=Box("Level section heading",page,new Vector2(880,60),Vector2.zero);
            Label("Explore your kingdom",landingSection,31,new Vector2(600,60),new Vector2(-140,0),Ink,TextAnchor.MiddleLeft);
            var totalStar=Box("Total stars icon",landingSection,new Vector2(29,29),new Vector2(255,0));
            var totalGraphic=totalStar.gameObject.AddComponent<QueensUiGraphic>();totalGraphic.shape=QueensUiGraphic.Shape.Star;totalGraphic.color=Gold;totalGraphic.raycastTarget=false;
            Label(stars+" / 1500",landingSection,21,new Vector2(140,45),new Vector2(360,0),Muted);
            levelViewport=Box("Level viewport",page,new Vector2(880,600),Vector2.zero);levelViewport.gameObject.AddComponent<RectMask2D>();
            var background=levelViewport.gameObject.AddComponent<Image>();background.color=Paper;
            int rows=Mathf.CeilToInt(QueensCampaign.Levels.Length/(float)GridColumns);
            levelContent=Box("Level grid",levelViewport,new Vector2(880,rows*RowStep+20),Vector2.zero);
            levelContent.anchorMin=levelContent.anchorMax=new Vector2(.5f,1);levelContent.pivot=new Vector2(.5f,1);
            levelScroll=levelViewport.gameObject.AddComponent<ScrollRect>();levelScroll.viewport=levelViewport;levelScroll.content=levelContent;
            levelScroll.horizontal=false;levelScroll.vertical=true;levelScroll.movementType=ScrollRect.MovementType.Clamped;levelScroll.scrollSensitivity=55;
            foreach(var level in QueensCampaign.Levels)
            {
                int id=level.id,index=id-1;bool unlocked=Unlocked(id),done=Completed(id),active=id==current;
                var tile=Card("Level "+id+" button",levelContent,new Vector2(190,174),new Vector2((index%GridColumns-1.5f)*TileStep,-97-index/GridColumns*RowStep),active?Accent:unlocked?Color.white:new Color(.91f,.90f,.93f),()=>OpenLevel(id));
                var rect=tile.GetComponent<RectTransform>();rect.anchorMin=rect.anchorMax=new Vector2(.5f,1);tile.interactable=unlocked;
                Label(id.ToString("00"),tile.transform,45,new Vector2(170,65),new Vector2(0,27),active?Color.white:unlocked?Ink:Muted);
                if(unlocked)Stars(tile.transform,QueensMastery.Stars(id),new Vector2(0,-32),30,40);
                else
                {
                    var icon=Box("Locked",tile.transform,new Vector2(26,31),new Vector2(0,-32));var graphic=icon.gameObject.AddComponent<QueensUiGraphic>();graphic.shape=QueensUiGraphic.Shape.Lock;graphic.color=Muted;graphic.raycastTarget=false;
                }
                Label(active?"PLAY":done?"REPLAY":id<=2?"TUTORIAL":unlocked?level.size+" × "+level.size:"LOCKED",tile.transform,16,new Vector2(170,26),new Vector2(0,-68),active?Color.white:Muted);
            }
            landingFooter=Box("Kingdom footer",page,new Vector2(880,100),Vector2.zero);
            var help=Card("Star guide button",landingFooter,new Vector2(550,110),new Vector2(-165,0),Color.white,ShowStarGuide);
            Label("Earn stars · Improve your best",help.transform,23,new Vector2(520,60),Vector2.zero,Accent);
            var rules=Card("How to play button",landingFooter,new Vector2(300,110),new Vector2(290,0),Color.white,ShowHowToPlay);
            Label("How to play",rules.transform,23,new Vector2(280,60),Vector2.zero,Accent);
            LayoutLanding();
        }
        private void LayoutLanding()
        {
            float top=page.rect.height/2,bottom=-top;
            landingHeader.anchoredPosition=new Vector2(0,top-100);
            landingResume.anchoredPosition=new Vector2(0,top-360);
            landingDaily.anchoredPosition=new Vector2(0,top-525);
            landingSection.anchoredPosition=new Vector2(0,top-650);
            float viewportTop=top-695,viewportBottom=bottom+145;
            float previous=levelScroll.verticalNormalizedPosition;
            bool initial=levelViewport.rect.height==600;
            levelViewport.sizeDelta=new Vector2(880,Mathf.Max(220,viewportTop-viewportBottom));
            levelViewport.anchoredPosition=new Vector2(0,(viewportTop+viewportBottom)/2);
            landingFooter.anchoredPosition=new Vector2(0,bottom+80);
            if(privacy!=null){var rect=privacy.GetComponent<RectTransform>();rect.anchoredPosition=new Vector2(320,top-230);rect.sizeDelta=new Vector2(rect.sizeDelta.x,70);}
            var settings=page.Find("Settings button");if(settings!=null){var rect=settings.GetComponent<RectTransform>();rect.anchoredPosition=new Vector2(-335,top-230);rect.sizeDelta=new Vector2(rect.sizeDelta.x,70);}
            Canvas.ForceUpdateCanvases();
            if(initial)ScrollToCurrent();else levelScroll.verticalNormalizedPosition=previous;
        }
        public void ScrollToCurrent()
        {
            if(levelScroll==null)return;
            float travel=Mathf.Max(0,levelContent.rect.height-levelViewport.rect.height);
            float target=(CurrentLevel-1)/GridColumns*RowStep+97-levelViewport.rect.height/2;
            levelScroll.verticalNormalizedPosition=travel>0?1-Mathf.Clamp(target,0,travel)/travel:1;
        }
        private void ShowStarGuide()
        {
            if(ads.Busy)return;
            var modal=Modal("Star guide",new Vector2(860,720));var panel=modal.transform.Find("Panel");
            Stars(panel,3,new Vector2(0,225),55,75);
            Label("A little more mastery",panel,39,new Vector2(770,70),new Vector2(0,130),Ink);
            Label("1 star · Complete the puzzle\n2 stars · Finish with at most 2 hints\n3 stars · Solve without hints\n\nStars are not timed. Undo and X notes are free.\nReplay to improve · Your best score stays.\nEarlier wins keep 1 completion star.",panel,27,new Vector2(760,330),new Vector2(0,-75),Ink);
            PanelButton(panel,"Got it",new Vector2(400,70),new Vector2(0,-280),()=>Destroy(modal),Color.white);
        }
        private void ShowHowToPlay()
        {
            if(ads.Busy)return;
            var modal=Modal("How to play",new Vector2(880,900));var panel=modal.transform.Find("Panel");
            Label("Every crown has a place",panel,39,new Vector2(790,80),new Vector2(0,330),Accent);
            Label("1. Place exactly one queen in each row,\n    column, and colored region.\n\n2. Queens cannot touch — even at a corner.\n    Queens farther apart diagonally are allowed.\n\n3. Tap: empty → X → queen → empty.\n    Drag from an empty cell to mark X notes.\n    Drag from an X to erase notes.\n\nHint previews a crown or shaded X notes.\nUndo and Clear give you room to rethink.",panel,29,new Vector2(770,600),new Vector2(0,-15),Ink,TextAnchor.MiddleLeft);
            PanelButton(panel,"Let's play",new Vector2(500,75),new Vector2(0,-350),()=>Destroy(modal),Color.white);
        }
    }
}
