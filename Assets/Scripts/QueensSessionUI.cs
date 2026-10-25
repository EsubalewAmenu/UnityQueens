using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Queens
{
    public sealed partial class QueensGame
    {
        private readonly List<GameObject> timerModals=new List<GameObject>();
        private Text timerLabel;
        private string timeKey;
        private float elapsedSeconds,nextTimeSave;
        private int displayedTimerSecond=-1;
        private float displayedBestTime=-1;
        private bool applicationPaused,applicationFocused=true,skipTimerFrame,progressReset,newBestTime;
        private void StartLevelTimer()
        {
            timeKey=QueensLevelTime.Key(SelectedLevel,SelectedDailyDate);
            elapsedSeconds=QueensLevelTime.Elapsed(timeKey);nextTimeSave=elapsedSeconds+5;
            timerLabel=Label("",page,22,new Vector2(840,30),new Vector2(0,650),Ink);
            timerLabel.gameObject.name="Level timer";RefreshTimer();
        }
        private void TickLevelTimer(float seconds)
        {
            if(skipTimerFrame){skipTimerFrame=false;return;}
            if(Puzzle==null||Puzzle.Solved||progressReset||applicationPaused||!applicationFocused||ads.Busy||
                creditOverlay!=null&&creditOverlay.activeSelf||timerModals.Any(m=>m!=null&&m.activeInHierarchy))return;
            elapsedSeconds+=Mathf.Max(0,seconds);RefreshTimer();
            if(elapsedSeconds>=nextTimeSave){Save();nextTimeSave=elapsedSeconds+5;}
        }
        private void RefreshTimer()
        {
            if(timerLabel==null)return;
            float best=QueensLevelTime.Best(timeKey);
            int second=Mathf.FloorToInt(elapsedSeconds);
            if(second==displayedTimerSecond&&best==displayedBestTime)return;
            displayedTimerSecond=second;displayedBestTime=best;
            string text="Time "+QueensLevelTime.Format(elapsedSeconds)+(best>0?"   ·   Best "+QueensLevelTime.Format(best,true):"");
            if(timerLabel.text!=text)timerLabel.text=text;
        }
        private void OnApplicationFocus(bool focused)
        {
            applicationFocused=focused;skipTimerFrame=true;if(!focused)Save();
        }
        private void ConfirmResetProgress()
        {
            var modal=Modal("Reset progress confirmation",new Vector2(850,650));var panel=modal.transform.Find("Panel");
            Label("Start a fresh kingdom?",panel,40,new Vector2(770,80),new Vector2(0,215),Accent);
            Label("This clears all level progress, stars, saved boards,\nbest times, and daily challenge streaks on this device.\n\nYour settings and hint credits stay.\nThis cannot be undone.",panel,28,new Vector2(770,270),new Vector2(0,25),Ink);
            PanelButton(panel,"Keep my progress",new Vector2(690,75),new Vector2(0,-155),()=>Destroy(modal),Color.white);
            var reset=PanelButton(panel,"Reset all progress",new Vector2(690,75),new Vector2(0,-250),()=>{
                progressReset=true;QueensProgress.Reset();SelectedLevel=1;SelectedDailyDate=null;
                SceneManager.LoadScene("Landing_Page");
            },new Color(.72f,.16f,.24f));reset.GetComponentInChildren<Text>().color=Color.white;
        }
    }
}
