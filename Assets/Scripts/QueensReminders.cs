using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
#if UNITY_ANDROID
using Unity.Notifications.Android;
#elif UNITY_IOS
using Unity.Notifications.iOS;
#endif

namespace Queens
{
    public static class QueensReminderPlan
    {
        public const int Days=14;
        public const string PayloadPrefix="queens.daily.v1|";
        public static readonly string[] Messages={
            "Your next crown is waiting. Play today's daily puzzle and keep your streak growing.",
            "A fresh kingdom, a fresh challenge. Make room for today's daily crown.",
            "Keep your daily rhythm going: one puzzle, six queens, a satisfying finish.",
            "Your daily kingdom is ready. A little logic today can build a lasting streak.",
            "Ready for a clever little challenge? Today's six queens are waiting for you.",
            "One more day, one more crown. Visit today's daily puzzle when you have a moment.",
            "Give your mind a playful break. Your daily Queens challenge is ready.",
            "Turn today's puzzle into another crown on your calendar.",
            "A new pattern is waiting to be discovered. Come back for your daily challenge.",
            "Small daily wins add up. Find today's queens and grow your streak.",
            "Your next logic adventure is here. Keep the daily crown collection growing.",
            "Make today a crowned day. Your daily kingdom is ready whenever you are."
        };
        [Serializable] public sealed class Slot { public long ticks,utcTicks;public string payload,body;public DateTime FireTime=>new DateTime(ticks,DateTimeKind.Local); }
        [Serializable] public sealed class Queue { public Slot[] slots=new Slot[0]; }
        public static string Message(DateTime day)=>Messages[(int)(day.Date.Ticks/TimeSpan.TicksPerDay%Messages.Length)];
        public static List<Slot> Build(DateTime now,int hour,bool enabled,Func<DateTime,bool> completed,string attemptedDate="")
        {
            var result=new List<Slot>();if(!enabled)return result;
            hour=Math.Max(6,Math.Min(22,hour));
            for(int offset=0;offset<=Days&&result.Count<Days;offset++)
            {
                var date=now.Date.AddDays(offset);var fire=DateTime.SpecifyKind(date.AddHours(hour),DateTimeKind.Local);
                if(fire<=now||completed(date)||QueensDaily.Stamp(date)==attemptedDate)continue;
                result.Add(new Slot{ticks=fire.Ticks,utcTicks=fire.ToUniversalTime().Ticks,payload=PayloadPrefix+QueensDaily.Stamp(date),body=Message(date)});
            }
            return result;
        }
        public static bool IsDailyPayload(string payload)
        {
            DateTime date;return payload!=null&&payload.StartsWith(PayloadPrefix,StringComparison.Ordinal)&&DateTime.TryParseExact(payload.Substring(PayloadPrefix.Length),"yyyy-MM-dd",CultureInfo.InvariantCulture,DateTimeStyles.None,out date);
        }
        public static string DueDate(IEnumerable<Slot> queue,DateTime now,string previous)
        {
            foreach(var slot in queue)
            {
                if(slot==null)continue;
                var utc=slot.utcTicks>0?new DateTime(slot.utcTicks,DateTimeKind.Utc):slot.FireTime.ToUniversalTime();
                if(utc<=now.ToUniversalTime()&&utc.ToLocalTime().Date==now.Date)return QueensDaily.Stamp(now);
            }
            return previous;
        }
    }

    // Local notifications: no account, remote push registration, or server required.
    public sealed class QueensReminders : MonoBehaviour
    {
        public const string Prefix="Queens.Reminders.v1.";
        public const string Channel="queens_daily";
        private const int FirstId=725100;
        private static QueensReminders instance;
        private string pendingTap;
        private Coroutine resume;
        private bool background;
        private static int permissionVersion;
        private static int permissionCache=-1;
        public static bool Busy {get;private set;}
        public static string LastError {get;private set;}="";
        public static bool Enabled=>PlayerPrefs.GetInt(Prefix+"Enabled",0)==1;
        public static int Hour=>Mathf.Clamp(PlayerPrefs.GetInt(Prefix+"Hour",19),6,22);
        public static bool Offered=>PlayerPrefs.GetInt(Prefix+"Offered",0)==1;
        public static string TimeLabel=>Hour.ToString("00")+":00";
        public static bool PermissionGranted
        {
            get { if(permissionCache<0)permissionCache=ReadPermission()?1:0;return permissionCache==1; }
        }
        private static bool ReadPermission()
        {
                try
                {
#if UNITY_ANDROID && !UNITY_EDITOR
                    var channel=AndroidNotificationCenter.GetNotificationChannel(Channel);
                    return AndroidNotificationCenter.UserPermissionToPost==PermissionStatus.Allowed&&(string.IsNullOrEmpty(channel.Id)||channel.Enabled);
#elif UNITY_IOS && !UNITY_EDITOR
                    var status=iOSNotificationCenter.GetNotificationSettings().AuthorizationStatus;
                    return status==AuthorizationStatus.Authorized||status==AuthorizationStatus.Provisional;
#else
                    return true;
#endif
                }
                catch(Exception){return false;}
        }
        public static string Status=>Busy?"Requesting permission…":!Enabled?"Off":PermissionGranted?"On":"Blocked by device";
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Boot()
        {
            if(instance!=null)return;
            Busy=false;permissionCache=-1;
            instance=new GameObject("Daily reminders").AddComponent<QueensReminders>();DontDestroyOnLoad(instance.gameObject);
        }
        private IEnumerator Start(){yield return null;BeginResume();}
        public static void MarkOffered(){PlayerPrefs.SetInt(Prefix+"Offered",1);PlayerPrefs.Save();}
        public static void SetHour(int hour)
        {
            PlayerPrefs.SetInt(Prefix+"Hour",Mathf.Clamp(hour,6,22));PlayerPrefs.Save();LastError="";
            if(instance!=null)instance.ClearForeground();
        }
        public static void Disable()
        {
            permissionVersion++;
            PlayerPrefs.SetInt(Prefix+"Enabled",0);PlayerPrefs.Save();LastError="";
            if(instance!=null)instance.ClearForeground();
        }
        public static void RequestEnable()
        {
            if(Busy)return;MarkOffered();LastError="";
#if UNITY_EDITOR
            PlayerPrefs.SetInt(Prefix+"Enabled",1);PlayerPrefs.Save();
#else
            if(instance!=null)instance.StartCoroutine(instance.EnableSafely());
#endif
        }
        private IEnumerator EnableSafely()
        {
            Busy=true;var routine=AskPermission(permissionVersion);
            try
            {
                while(true)
                {
                    object current;
                    try{if(!routine.MoveNext())break;current=routine.Current;}
                    catch(Exception ex){LastError="Couldn't request notifications. Please try again in device settings.";Debug.LogWarning("Daily reminders: "+ex.Message);break;}
                    yield return current;
                }
            }
            finally{(routine as IDisposable)?.Dispose();Busy=false;}
        }
        private IEnumerator AskPermission(int version)
        {
            bool allowed=false;
#if UNITY_ANDROID && !UNITY_EDITOR
            var request=new PermissionRequest();while(request.Status==PermissionStatus.RequestPending)yield return null;
            allowed=request.Status==PermissionStatus.Allowed;
#elif UNITY_IOS && !UNITY_EDITOR
            using(var request=new AuthorizationRequest(AuthorizationOption.Alert|AuthorizationOption.Sound,false))
            {while(!request.IsFinished)yield return null;allowed=request.Granted;}
#else
            allowed=true;yield return null;
#endif
            if(version!=permissionVersion)yield break;
            PlayerPrefs.SetInt(Prefix+"Enabled",allowed?1:0);PlayerPrefs.Save();
            permissionCache=-1;
            LastError=allowed?"":"Notifications weren't enabled. You can allow them in device settings.";
            if(background)PrepareBackground();else ClearForeground();
        }
        public static void OpenDeviceSettings()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            AndroidNotificationCenter.OpenNotificationSettings();
#elif UNITY_IOS && !UNITY_EDITOR
            iOSNotificationCenter.OpenNotificationSettings();
#else
            LastError="Device notification settings are available on Android and iPhone.";
#endif
        }
        public static void DailyCompleted(){if(instance!=null)instance.ClearForeground();}
        public static bool HasDailyOpenRequest=>instance!=null&&!instance.background&&QueensReminderPlan.IsDailyPayload(instance.pendingTap);
        public static void ConsumeDailyOpenRequest()
        {
            if(!HasDailyOpenRequest)return;
            PlayerPrefs.SetString(Prefix+"LastTap",instance.pendingTap);PlayerPrefs.Save();instance.pendingTap=null;
        }
        private void AcceptTap(string payload)
        {
            if(QueensReminderPlan.IsDailyPayload(payload)&&PlayerPrefs.GetString(Prefix+"LastTap","")!=payload)pendingTap=payload;
        }
        private void OnApplicationPause(bool paused){background=paused;if(paused)PrepareBackground();else BeginResume();}
        private void OnApplicationFocus(bool focus){if(focus&&!background)BeginResume();}
        private void OnApplicationQuit(){PrepareBackground();}
        private void BeginResume(){permissionCache=-1;if(resume==null)resume=StartCoroutine(Resume());}
        private IEnumerator Resume()
        {
            yield return null;
#if UNITY_ANDROID && !UNITY_EDITOR
            try{var tap=AndroidNotificationCenter.GetLastNotificationIntent();if(tap!=null&&tap.Channel==Channel)AcceptTap(tap.Notification.IntentData);}
            catch(Exception ex){Debug.LogWarning("Daily reminder tap: "+ex.Message);}
#elif UNITY_IOS && !UNITY_EDITOR
            var query=iOSNotificationCenter.QueryLastRespondedNotification();yield return query;
            if(query.State==QueryLastRespondedNotificationState.HaveRespondedNotification)AcceptTap(query.Notification.Data);
#endif
            if(!background)ClearForeground();resume=null;
        }
        private void RememberDue()
        {
            try
            {
                var queue=JsonUtility.FromJson<QueensReminderPlan.Queue>(PlayerPrefs.GetString(Prefix+"Queue","{}"));
                string previous=PlayerPrefs.GetString(Prefix+"Attempted","");
                PlayerPrefs.SetString(Prefix+"Attempted",QueensReminderPlan.DueDate(queue?.slots??new QueensReminderPlan.Slot[0],DateTime.Now,previous));
            }
            catch(ArgumentException){PlayerPrefs.DeleteKey(Prefix+"Queue");}
        }
        private void ClearForeground()
        {
            RememberDue();CancelOwn();PlayerPrefs.DeleteKey(Prefix+"Queue");PlayerPrefs.Save();
        }
        private static string Identifier(int index)=>"queens.daily.slot."+index;
        private void CancelOwn()
        {
            try
            {
                for(int i=0;i<QueensReminderPlan.Days;i++)
                {
#if UNITY_ANDROID && !UNITY_EDITOR
                    AndroidNotificationCenter.CancelNotification(FirstId+i);
#elif UNITY_IOS && !UNITY_EDITOR
                    iOSNotificationCenter.RemoveScheduledNotification(Identifier(i));iOSNotificationCenter.RemoveDeliveredNotification(Identifier(i));
#endif
                }
            }
            catch(Exception ex){Debug.LogWarning("Daily reminder cleanup: "+ex.Message);}
        }
        private void PrepareBackground()
        {
            permissionCache=-1;
            RememberDue();CancelOwn();PlayerPrefs.DeleteKey(Prefix+"Queue");
            if(!Enabled||!PermissionGranted){PlayerPrefs.Save();return;}
            var slots=QueensReminderPlan.Build(DateTime.Now,Hour,true,QueensDaily.Completed,PlayerPrefs.GetString(Prefix+"Attempted",""));
            try
            {
#if UNITY_ANDROID && !UNITY_EDITOR
                AndroidNotificationCenter.RegisterNotificationChannel(new AndroidNotificationChannel{Id=Channel,Name="Daily challenge",Description="One gentle daily puzzle reminder",Importance=Importance.Default});
#endif
                for(int i=0;i<slots.Count;i++)
                {
                    var slot=slots[i];
#if UNITY_ANDROID && !UNITY_EDITOR
                    AndroidNotificationCenter.SendNotificationWithExplicitID(new AndroidNotification{Title="Your daily kingdom awaits",Text=slot.body,FireTime=slot.FireTime,IntentData=slot.payload,ShouldAutoCancel=true,SmallIcon="queens_crown"},Channel,FirstId+i);
#elif UNITY_IOS && !UNITY_EDITOR
                    var delay=TimeSpan.FromSeconds(Math.Max(1,(slot.FireTime.ToUniversalTime()-DateTime.UtcNow).TotalSeconds));
                    iOSNotificationCenter.ScheduleNotification(new iOSNotification{Identifier=Identifier(i),Title="Your daily kingdom awaits",Body=slot.body,Data=slot.payload,ShowInForeground=false,Trigger=new iOSNotificationTimeIntervalTrigger{TimeInterval=delay,Repeats=false}});
#endif
                }
                PlayerPrefs.SetString(Prefix+"Queue",JsonUtility.ToJson(new QueensReminderPlan.Queue{slots=slots.ToArray()}));PlayerPrefs.Save();
            }
            catch(Exception ex){CancelOwn();PlayerPrefs.DeleteKey(Prefix+"Queue");PlayerPrefs.Save();Debug.LogWarning("Daily reminder scheduling: "+ex.Message);}
        }
    }
}
