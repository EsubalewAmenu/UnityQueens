using System;
using UnityEngine;
using UnityEngine.UI;

namespace Queens
{
    public sealed partial class QueensGame
    {
        private GameObject calendarOverlay,settingsOverlay;
        private DateTime calendarMonth;
        private Button reminderToggle;
        private Text reminderTime,reminderDescription;
        private DateTime landingDate;
        private static string DayCount(int count)=>count+(count==1?" day":" days");
        private void BuildDailyCard()
        {
            landingDate=DateTime.Today;
            var daily=MakeButton("",new Vector2(650,105),new Vector2(-105,420),OpenDaily,Accent);
            daily.gameObject.name="Daily puzzle button";
            Label((QueensDaily.Completed(landingDate)?"Replay daily puzzle":"Play daily puzzle")+" · "+landingDate.ToString("dd MMM"),daily.transform,29,new Vector2(620,45),new Vector2(0,22),Color.white);
            Label("6 × 6 · "+QueensDaily.Streak(landingDate)+" day streak",daily.transform,23,new Vector2(620,40),new Vector2(0,-23),Color.white);
            MakeButton("Calendar",new Vector2(190,105),new Vector2(335,420),()=>ShowCalendar(DateTime.Today),Color.white);
        }
        private GameObject Modal(string name,Vector2 size)
        {
            var shade=Box(name,page,Vector2.zero,Vector2.zero);
            shade.anchorMin=Vector2.zero;shade.anchorMax=Vector2.one;shade.offsetMin=shade.offsetMax=Vector2.zero;
            shade.gameObject.AddComponent<Image>().color=new Color(.10f,.08f,.15f,.82f);
            var panel=Box("Panel",shade,size,Vector2.zero);panel.gameObject.AddComponent<Image>().color=Paper;
            timerModals.RemoveAll(m=>m==null);timerModals.Add(shade.gameObject);
            return shade.gameObject;
        }
        private Button PanelButton(Transform parent,string text,Vector2 size,Vector2 pos,UnityEngine.Events.UnityAction action,Color color)
        {
            var button=MakeButton(text,size,pos,action,color);button.transform.SetParent(parent,false);return button;
        }
        public void ShowCalendar(DateTime month)
        {
            if(ads.Busy)return;
            if(calendarOverlay!=null){calendarOverlay.SetActive(false);Destroy(calendarOverlay);}
            calendarMonth=new DateTime(month.Year,month.Month,1);
            calendarOverlay=Modal("Daily calendar",new Vector2(900,1140));var panel=calendarOverlay.transform.Find("Panel");
            Label("Daily kingdom",panel,43,new Vector2(800,65),new Vector2(0,505),Accent);
            Label("Streak "+DayCount(QueensDaily.Streak(DateTime.Today))+" · Best "+DayCount(QueensDaily.BestStreak()),panel,25,new Vector2(800,45),new Vector2(0,445),Ink);
            Label(calendarMonth.ToString("MMMM yyyy"),panel,31,new Vector2(550,60),new Vector2(0,365),Ink);
            var prev=PanelButton(panel,"‹",new Vector2(85,65),new Vector2(-350,365),()=>ShowCalendar(calendarMonth.AddMonths(-1)),Color.white);
            prev.interactable=calendarMonth>new DateTime(QueensDaily.Epoch.Year,QueensDaily.Epoch.Month,1);
            var nextMonth=PanelButton(panel,"›",new Vector2(85,65),new Vector2(350,365),()=>ShowCalendar(calendarMonth.AddMonths(1)),Color.white);
            nextMonth.interactable=calendarMonth<new DateTime(DateTime.Today.Year,DateTime.Today.Month,1);
            string[] weekdays={"M","T","W","T","F","S","S"};
            for(int col=0;col<7;col++)Label(weekdays[col],panel,23,new Vector2(95,35),new Vector2((col-3)*110,300),Accent);
            int offset=((int)calendarMonth.DayOfWeek+6)%7;
            for(int day=1;day<=DateTime.DaysInMonth(calendarMonth.Year,calendarMonth.Month);day++)
            {
                var date=calendarMonth.AddDays(day-1);int slot=offset+day-1;
                var rect=Box("Day "+QueensDaily.Stamp(date),panel,new Vector2(98,84),new Vector2((slot%7-3)*110,235-slot/7*94));
                bool done=QueensDaily.Completed(date),today=date==DateTime.Today;
                rect.gameObject.AddComponent<Image>().color=done?new Color(.89f,.84f,.98f):Color.white;
                Label(day.ToString(),rect,27,new Vector2(90,40),new Vector2(0,done?15:0),date>DateTime.Today?Color.gray:Ink);
                if(done){var crown=Box("Completed crown",rect,new Vector2(30,24),new Vector2(0,-20));crown.gameObject.AddComponent<CrownGraphic>().color=Accent;}
                if(today){var outline=rect.gameObject.AddComponent<Outline>();outline.effectColor=Accent;outline.effectDistance=new Vector2(3,-3);}
            }
            Label("Crown = completed · Outline = today\nA missed day starts a new streak. Your crowns stay.",panel,23,new Vector2(800,80),new Vector2(0,-315),Ink);
            var play=PanelButton(panel,QueensDaily.Completed(DateTime.Today)?"Replay today's puzzle":"Play today's puzzle",new Vector2(760,75),new Vector2(0,-405),OpenDaily,Accent);
            play.GetComponentInChildren<Text>().color=Color.white;
            PanelButton(panel,"Close",new Vector2(400,60),new Vector2(0,-500),()=>Destroy(calendarOverlay),Color.white);
        }
        private void ShowSettings()
        {
            if(ads.Busy||settingsOverlay!=null)return;
            settingsOverlay=Modal("Settings",new Vector2(850,1240));var panel=settingsOverlay.transform.Find("Panel");
            Label("Make it yours",panel,43,new Vector2(750,70),new Vector2(0,455),Accent);
            Button sound=null,haptics=null,motion=null;
            sound=PanelButton(panel,"Sound · "+(QueensFeedback.Sound?"On":"Off"),new Vector2(650,75),new Vector2(0,350),()=>{
                QueensFeedback.Sound=!QueensFeedback.Sound;sound.GetComponentInChildren<Text>().text="Sound · "+(QueensFeedback.Sound?"On":"Off");
            },Color.white);
            haptics=PanelButton(panel,"Completion haptics · "+(QueensFeedback.Haptics?"On":"Off"),new Vector2(650,75),new Vector2(0,250),()=>{
                QueensFeedback.Haptics=!QueensFeedback.Haptics;haptics.GetComponentInChildren<Text>().text="Completion haptics · "+(QueensFeedback.Haptics?"On":"Off");
            },Color.white);
            motion=PanelButton(panel,"Animations · "+(QueensFeedback.Motion?"On":"Off"),new Vector2(650,75),new Vector2(0,150),()=>{
                QueensFeedback.Motion=!QueensFeedback.Motion;motion.GetComponentInChildren<Text>().text="Animations · "+(QueensFeedback.Motion?"On":"Off");
            },Color.white);
            reminderToggle=PanelButton(panel,"",new Vector2(650,75),new Vector2(0,50),()=>{
                if(QueensReminders.Enabled)QueensReminders.Disable();else QueensReminders.RequestEnable();
                RefreshReminderSettings();
            },Color.white);
            PanelButton(panel,"‹",new Vector2(80,65),new Vector2(-285,-55),()=>QueensReminders.SetHour(QueensReminders.Hour==6?22:QueensReminders.Hour-1),Color.white);
            reminderTime=Label("",panel,27,new Vector2(470,60),new Vector2(0,-55),Ink);
            PanelButton(panel,"›",new Vector2(80,65),new Vector2(285,-55),()=>QueensReminders.SetHour(QueensReminders.Hour==22?6:QueensReminders.Hour+1),Color.white);
            reminderDescription=Label("",panel,23,new Vector2(750,105),new Vector2(0,-165),Ink);
            PanelButton(panel,"Device notification settings",new Vector2(650,60),new Vector2(0,-285),QueensReminders.OpenDeviceSettings,Color.white);
#if UNITY_IOS
            var store=QueensStore.Load();
            if(QueensStore.IsWebUrl(store.privacyPolicyUrl))PanelButton(panel,"Privacy policy",new Vector2(310,50),new Vector2(-170,-355),()=>Application.OpenURL(store.privacyPolicyUrl),Color.white);
            if(QueensStore.IsWebUrl(store.supportUrl))PanelButton(panel,"Support",new Vector2(310,50),new Vector2(170,-355),()=>Application.OpenURL(store.supportUrl),Color.white);
#endif
#if UNITY_IOS
            const float footerY=-405,doneY=-475;
#else
            const float footerY=-355,doneY=-445;
#endif
            Label("Local time · At most one reminder a day",panel,22,new Vector2(750,45),new Vector2(0,footerY),Ink);
            var reset=PanelButton(panel,"Reset progress",new Vector2(650,65),new Vector2(0,doneY-20),ConfirmResetProgress,Color.white);
            reset.GetComponentInChildren<Text>().color=new Color(.72f,.16f,.24f);
            PanelButton(panel,"Done",new Vector2(400,65),new Vector2(0,-565),()=>Destroy(settingsOverlay),Color.white);
            RefreshReminderSettings();
        }
        private void RefreshReminderSettings()
        {
            if(settingsOverlay==null||reminderToggle==null)return;
            reminderToggle.GetComponentInChildren<Text>().text="Daily reminders · "+QueensReminders.Status;
            reminderToggle.interactable=!QueensReminders.Busy;
            reminderTime.text="Remind me around "+QueensReminders.TimeLabel;
            reminderDescription.text=string.IsNullOrEmpty(QueensReminders.LastError)?
                "A gentle nudge if today's daily puzzle is unfinished.\nTurn reminders off whenever you like.":QueensReminders.LastError;
        }
        private void MaybeOfferReminders()
        {
            if(QueensReminders.Offered||QueensReminders.Enabled||QueensDaily.BestStreak()==0)return;
            QueensReminders.MarkOffered();
            ShowReminderInvitation();
        }
        private void ShowReminderInvitation()
        {
            var offer=Modal("Daily reminder invitation",new Vector2(850,560));var panel=offer.transform.Find("Panel");
            Label("Keep your daily rhythm",panel,40,new Vector2(750,70),new Vector2(0,190),Accent);
            Label("Would you like a gentle reminder around "+QueensReminders.TimeLabel+"\nwhen your daily puzzle is still waiting?\nYou can change the time or turn it off in Settings.",panel,26,new Vector2(750,170),new Vector2(0,50),Ink);
            var enable=PanelButton(panel,"Enable daily reminders",new Vector2(650,70),new Vector2(0,-100),()=>{Destroy(offer);QueensReminders.RequestEnable();ShowSettings();},Accent);
            enable.GetComponentInChildren<Text>().color=Color.white;
            PanelButton(panel,"Maybe later",new Vector2(400,60),new Vector2(0,-200),()=>Destroy(offer),Color.white);
        }

        private void RefreshDailyDate()
        {
            if(Puzzle==null&&landingDate!=DateTime.Today&&ads!=null&&!ads.Busy)
            {
                // A calendar left open overnight must not keep yesterday's progress.
                UnityEngine.SceneManagement.SceneManager.LoadScene("Landing_Page");
            }
        }
    }
}
