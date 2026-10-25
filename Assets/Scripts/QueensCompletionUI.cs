using System;
using UnityEngine;
using UnityEngine.UI;

namespace Queens
{
    public sealed partial class QueensGame
    {
        private GameObject completionOverlay;
        private Text shareFeedback;
        private float nextShareAt;
        public bool CompletionVisible=>completionOverlay!=null&&completionOverlay.activeSelf;
        private void ShowCompletionPopup()
        {
            if(Puzzle==null||!Puzzle.Solved||completionPending||ads.Busy||CompletionVisible)return;
            dragBoard.Cancel();
            if(completionOverlay!=null)Destroy(completionOverlay);
            completionOverlay=Modal("Level complete popup",new Vector2(880,850));var panel=completionOverlay.transform.Find("Panel");
            var crown=Box("Completion crown",panel,new Vector2(95,75),new Vector2(0,320));crown.gameObject.AddComponent<CrownGraphic>().color=Accent;
            bool final=!IsDaily&&SelectedLevel==QueensCampaign.Levels.Length;
            Label(final?"A kingdom of 500 crowns!":IsDaily?"Daily kingdom complete!":"Beautifully solved!",panel,40,new Vector2(800,75),new Vector2(0,225),Accent);
            string detail=IsDaily?SelectedDailyDate.Value.ToString("dd MMM yyyy")+" · "+DayCount(QueensDaily.Streak(DateTime.Today))+" streak":final?
                "You've mastered all "+QueensCampaign.Levels.Length+" levels.":"Level "+SelectedLevel.ToString("00")+" complete · "+Puzzle.Level.size+" queens in harmony";
            Label(detail,panel,27,new Vector2(790,55),new Vector2(0,170),Ink);
            Label("Time "+QueensLevelTime.Format(elapsedSeconds,true)+" · "+(newBestTime?"New best!":"Best "+QueensLevelTime.Format(QueensLevelTime.Best(timeKey),true)),panel,24,new Vector2(790,45),new Vector2(0,115),Accent);
            if(!IsDaily)
            {
                Stars(panel,QueensMastery.Score(QueensMastery.Hints(SelectedLevel)),new Vector2(0,60),44,60);
                Label("Best: "+QueensMastery.Stars(SelectedLevel)+" / 3 stars · No time pressure",panel,20,new Vector2(790,30),new Vector2(0,12),Ink);
            }
            string destination=IsDaily?"Back to your kingdom  →":final?"Back to your puzzles  →":"Next Level · "+(SelectedLevel+1).ToString("00")+"  →";
            var advance=PanelButton(panel,destination,new Vector2(720,85),new Vector2(0,-60),()=>{
                if(completionPending||ads.Busy)return;
                if(!IsDaily&&SelectedLevel<QueensCampaign.Levels.Length)OpenLevel(SelectedLevel+1);else Home();
            },Accent);advance.gameObject.name="Completion next button";advance.GetComponentInChildren<Text>().color=Color.white;
            var share=PanelButton(panel,"Share your crown",new Vector2(720,85),new Vector2(0,-165),ShareCompletedLevel,Color.white);share.gameObject.name="Completion share button";
            shareFeedback=Label("Invite a friend to their next logic adventure.",panel,23,new Vector2(780,105),new Vector2(0,-265),Ink);
            PanelButton(panel,"View board",new Vector2(400,60),new Vector2(0,-365),()=>{completionOverlay.SetActive(false);Refresh();},Color.white);
            next.gameObject.SetActive(false);
        }
        private void ShareCompletedLevel()
        {
            if(!CompletionVisible||!Puzzle.Solved||completionPending||ads.Busy||Time.unscaledTime<nextShareAt)return;
            nextShareAt=Time.unscaledTime+1;
            string feedback;QueensShare.Open(QueensShare.Text(SelectedLevel,SelectedDailyDate),out feedback);shareFeedback.text=feedback;
        }
    }
}
