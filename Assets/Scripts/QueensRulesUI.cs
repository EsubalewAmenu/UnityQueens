using System;
using UnityEngine;
using UnityEngine.UI;

namespace Queens
{
    public sealed partial class QueensGame
    {
        private void ShowHowToPlay()
        {
            if(ads.Busy)return;
            var modal=Modal("How to play",new Vector2(900,1280));var panel=modal.transform.Find("Panel");
            Label("How to play",panel,45,new Vector2(790,75),new Vector2(0,555),Accent);
            Label("1. Find a home for <b>one queen in every row,\ncolumn, and colored region.</b>",panel,31,new Vector2(790,95),new Vector2(0,440),Ink,TextAnchor.MiddleLeft);
            Label("2. <b>Tap once for X, twice for a queen.</b>\nX is a note: a queen cannot go here. Tap again to clear.",panel,30,new Vector2(790,100),new Vector2(0,330),Ink,TextAnchor.MiddleLeft);
            Label("3. Leave space between queens: <b>no touching,\nincluding corner to corner.</b>",panel,31,new Vector2(790,95),new Vector2(0,220),Ink,TextAnchor.MiddleLeft);
            Label("See the rules in action",panel,30,new Vector2(790,55),new Vector2(0,135),Accent);
            var examples=Box("Rule example",panel,new Vector2(790,475),new Vector2(0,-205));
            string[] tabs={"Row","Column","Color","No touching"};var buttons=new Button[4];
            Action<int> show=null;
            show=selected=>{
                for(int i=examples.childCount-1;i>=0;i--){var child=examples.GetChild(i).gameObject;child.SetActive(false);if(Application.isPlaying)Destroy(child);else DestroyImmediate(child);}
                for(int i=0;i<4;i++)
                {
                    buttons[i].GetComponent<Image>().color=i==selected?Accent:Color.white;
                    buttons[i].GetComponentInChildren<Text>().color=i==selected?Color.white:Ink;
                }
                BuildRuleExample(examples,selected);
            };
            for(int i=0;i<4;i++)
            {
                int selected=i;
                buttons[i]=PanelButton(panel,tabs[i],new Vector2(185,65),new Vector2((i-1.5f)*202,65),()=>show(selected),Color.white);
                buttons[i].gameObject.name="Rule example "+i+" button";buttons[i].GetComponentInChildren<Text>().fontSize=26;
            }
            show(0);
            Label("Drag across empty cells to add X notes. Drag across X notes to erase.\nHint previews a crown or shaded X notes. Undo lets you rethink.",panel,25,new Vector2(800,80),new Vector2(0,-490),Ink);
            PanelButton(panel,"Let's play",new Vector2(650,75),new Vector2(0,-575),()=>Destroy(modal),Color.white);
        }
        private void BuildRuleExample(Transform parent,int example)
        {
            const int n=5;const float span=360,cell=72;
            int[] colors={0,0,1,1,1,0,2,2,1,1,3,2,2,4,4,3,3,3,4,4,3,3,3,4,4};
            int queen=example==2?6:example==3?12:0;
            var board=Box("Example board "+example,parent,new Vector2(span+6,span+6),new Vector2(0,40));board.gameObject.AddComponent<Image>().color=Ink;
            for(int i=0;i<n*n;i++)
            {
                int row=i/n,col=i%n;
                var rect=Box("Example cell "+i,board,new Vector2(cell-2,cell-2),new Vector2(-span/2+(col+.5f)*cell,span/2-(row+.5f)*cell));
                var image=rect.gameObject.AddComponent<Image>();image.color=Palette[colors[i]];image.raycastTarget=false;
                bool excluded=i!=queen&&(example==0?row==queen/n:example==1?col==queen%n:example==2?colors[i]==colors[queen]:Math.Abs(row-queen/n)<=1&&Math.Abs(col-queen%n)<=1);
                if(i==queen)
                {
                    var crown=Box("Example queen",rect,new Vector2(42,35),Vector2.zero).gameObject.AddComponent<CrownGraphic>();crown.color=Ink;crown.raycastTarget=false;
                }
                else if(excluded)Label("×",rect,39,new Vector2(60,60),Vector2.zero,Ink);
                if(col<n-1&&colors[i]!=colors[i+1])Edge(rect,new Vector2(4,cell),new Vector2(cell/2,0));
                if(row<n-1&&colors[i]!=colors[i+n])Edge(rect,new Vector2(cell,4),new Vector2(0,-cell/2));
            }
            string[] captions={"One queen fills a row.\nThe other cells in that row can be marked X.","One queen fills a column.\nMark the other cells in that column X.","Each color gets one queen, even across several rows.\nThe other cells of its color can be marked X.","A queen rules out every neighboring cell.\nFarther-apart diagonal queens are allowed."};
            Label(captions[example],parent,28,new Vector2(790,90),new Vector2(0,-195),Ink);
        }
    }
}
