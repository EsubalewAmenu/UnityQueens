using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using Unity.Notifications;
using System.Reflection;

namespace Queens.Editor
{
    public static class QueensReminderTests
    {
        [MenuItem("Tools/Queens/Validate Daily Reminders")]
        public static void Run()
        {
            int checks=0;Action<bool,string> check=(ok,msg)=>{checks++;if(!ok)throw new Exception(msg);};
            var day=new DateTime(2096,2,28,18,0,0);
            check(QueensReminderPlan.Messages.Length>=10&&QueensReminderPlan.Messages.Distinct().Count()==QueensReminderPlan.Messages.Length,"At least ten unique reminder messages ship.");
            check(Enumerable.Range(0,12).Select(i=>QueensReminderPlan.Message(day.AddDays(i))).Distinct().Count()==12,"All twelve messages rotate before repeating.");
            check(QueensReminderPlan.Build(day,19,false,d=>false).Count==0,"Opt-out has no reminders.");
            var slots=QueensReminderPlan.Build(day,19,true,d=>false);
            check(slots.Count==14&&slots[0].FireTime.Date==day.Date,"Before the chosen hour, today's unfinished puzzle is eligible.");
            check(slots[1].FireTime.Date==new DateTime(2096,2,29)&&slots[2].FireTime.Date==new DateTime(2096,3,1),"Leap day and month rollover retain local calendar dates.");
            check(QueensReminderPlan.Build(day.AddHours(1),19,true,d=>false)[0].FireTime.Date==day.Date.AddDays(1),"No immediate backfill at the chosen hour.");
            check(QueensReminderPlan.Build(day.AddHours(3),19,true,d=>false)[0].FireTime.Date==day.Date.AddDays(1),"Late opening starts tomorrow.");
            check(QueensReminderPlan.Build(day,19,true,d=>d.Date==day.Date)[0].FireTime.Date==day.Date.AddDays(1),"A completed daily never receives today's reminder.");
            check(QueensReminderPlan.Build(day,21,true,d=>false,QueensDaily.Stamp(day))[0].FireTime.Date==day.Date.AddDays(1),"Changing the time after an attempt cannot create a second reminder today.");
            check(QueensReminderPlan.DueDate(slots,day.AddHours(2),"")==QueensDaily.Stamp(day),"Returning after a due notification remembers today's attempt.");
            check(QueensReminderPlan.DueDate(slots,day,"previous")=="previous","Returning before a due time does not suppress a later reminder.");
            var shifted=new QueensReminderPlan.Slot{ticks=day.AddHours(5).Ticks,utcTicks=day.AddHours(1).ToUniversalTime().Ticks};
            check(QueensReminderPlan.DueDate(new[]{shifted},day.AddHours(2),"")==QueensDaily.Stamp(day),"A timezone shift cannot forget an already-due UTC appointment.");
            check(QueensReminderPlan.DueDate(new QueensReminderPlan.Slot[]{null},day,"previous")=="previous","Malformed null queue entries cannot break startup.");
            foreach(var now in new[]{day,new DateTime(2099,12,31,20,0,0),new DateTime(2096,3,25,7,0,0),new DateTime(2096,10,28,18,0,0)})
            foreach(int hour in new[]{6,12,19,22})
            {
                var plan=QueensReminderPlan.Build(now,hour,true,d=>false);
                check(plan.Count<=14&&plan.All(s=>s.FireTime>now&&s.FireTime.Hour==hour&&s.FireTime.Kind==DateTimeKind.Local),"Every appointment is in the future at the chosen local hour.");
                check(plan.Select(s=>s.FireTime.Date).Distinct().Count()==plan.Count,"At most one reminder per calendar day.");
                check(plan.All(s=>QueensReminderPlan.IsDailyPayload(s.payload)&&!string.IsNullOrEmpty(s.body)),"Every appointment has safe daily routing and message text.");
            }
            check(!QueensReminderPlan.IsDailyPayload(null)&&!QueensReminderPlan.IsDailyPayload("queens.daily.v1|2096-02-30")&&!QueensReminderPlan.IsDailyPayload("other|2096-02-28"),"Invalid and unrelated payloads do not hijack navigation.");
            string[] names={"Enabled","Hour","Offered","Queue","Attempted","LastTap"};
            var keys=names.Select(n=>QueensReminders.Prefix+n).ToArray();var existed=new HashSet<string>(keys.Where(PlayerPrefs.HasKey));
            var strings=keys.Skip(3).ToDictionary(k=>k,k=>PlayerPrefs.GetString(k));var ints=keys.Take(3).ToDictionary(k=>k,k=>PlayerPrefs.GetInt(k));
            try
            {
                foreach(var key in keys)PlayerPrefs.DeleteKey(key);
                check(!QueensReminders.Enabled&&QueensReminders.Hour==19&&!QueensReminders.Offered,"Fresh install is opt-in at 19:00 with no automatic permission request.");
                QueensReminders.SetHour(23);check(QueensReminders.Hour==22,"Reminder time stays within waking hours.");
                QueensReminders.SetHour(5);check(QueensReminders.Hour==6,"Early hour is bounded.");
                QueensReminders.SetHour(20);QueensReminders.RequestEnable();
                check(QueensReminders.Enabled&&QueensReminders.Hour==20&&QueensReminders.Offered,"Editor opt-in and selected hour persist.");
                var field=typeof(QueensReminders).GetField("instance",BindingFlags.Static|BindingFlags.NonPublic);
                var oldInstance=field.GetValue(null);var holder=new GameObject("Reminder lifecycle probe");var probe=holder.AddComponent<QueensReminders>();
                try
                {
                    field.SetValue(null,probe);
                    var resume=(System.Collections.IEnumerator)typeof(QueensReminders).GetMethod("Resume",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(probe,null);
                    resume.MoveNext();
                    typeof(QueensReminders).GetMethod("OnApplicationPause",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(probe,new object[]{true});
                    check(PlayerPrefs.HasKey(QueensReminders.Prefix+"Queue"),"Backgrounding schedules reminders after opt-in.");
                    while(resume.MoveNext()){}
                    check(PlayerPrefs.HasKey(QueensReminders.Prefix+"Queue"),"A late foreground callback cannot cancel the background queue.");
                    QueensReminders.Disable();
                    check(!PlayerPrefs.HasKey(QueensReminders.Prefix+"Queue"),"Opt-out immediately cancels the owned queue.");
                }
                finally{field.SetValue(null,oldInstance);UnityEngine.Object.DestroyImmediate(holder);}
                check(!QueensReminders.Enabled&&QueensReminders.Hour==20,"Opt-out keeps the preferred hour.");
            }
            finally
            {
                foreach(var key in keys)if(!existed.Contains(key))PlayerPrefs.DeleteKey(key);else if(strings.ContainsKey(key))PlayerPrefs.SetString(key,strings[key]);else PlayerPrefs.SetInt(key,ints[key]);
                PlayerPrefs.Save();
            }
            QueensReminderBuildSettings.Configure();
            check(!NotificationSettings.iOSSettings.RequestAuthorizationOnAppLaunch&&!NotificationSettings.iOSSettings.AddRemoteNotificationCapability,"No startup prompt or unnecessary remote push entitlement.");
            check((int)NotificationSettings.AndroidSettings.ExactSchedulingOption==0&&NotificationSettings.AndroidSettings.RescheduleOnDeviceRestart,"Android uses inexact alarms and restores scheduled reminders after restart.");
            var icon=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Art/QueensNotificationCrown.png");
            check(icon!=null&&icon.isReadable&&icon.width>=48&&icon.height==icon.width,"Notification crown is a readable square with sufficient resolution: "+(icon==null?"missing":icon.width+"x"+icon.height+" readable="+icon.isReadable));
            var manager=Resources.FindObjectsOfTypeAll<ScriptableObject>().First(o=>o.GetType().FullName=="Unity.Notifications.NotificationSettingsManager");
            var exported=(Dictionary<string,byte[]>)manager.GetType().GetMethod("GenerateDrawableResourcesForExport").Invoke(manager,null);
            check(exported.Count(kv=>kv.Key.Contains("queens_crown"))>=4,"The native package exports the crown at Android icon densities.");
            QueensReminderBuildSettings.Configure();
            var resources=new SerializedObject(manager).FindProperty("DrawableResources");int crowns=0;
            for(int i=0;i<resources.arraySize;i++)if(resources.GetArrayElementAtIndex(i).FindPropertyRelative("Id").stringValue=="queens_crown")crowns++;
            check(crowns==1,"Repeated configuration cannot duplicate notification icons.");
            string result="PASS: "+checks+" reminder checks. Twelve rotating messages; opt-in, hour preferences, one per local day, completion suppression, no backfill, duplicate-attempt suppression, payload validation, leap/month/year boundaries, and notification build settings verified. Actual OS delivery, permission dialogs, reboot, timezone travel, and cold/warm notification taps require mobile device checks.\n";
            Directory.CreateDirectory("Docs");File.WriteAllText("Docs/reminder-validation.txt",result);Debug.Log(result);
        }
        public static void VerifyUI(){Run();QueensPreview.RenderReminderPreviews();}
        public static void VerifyAndRender()
        {
            Run();QueensValidation.Run();QueensGroupedHintTests.Run();QueensFeatureTests.Run();QueensAdTests.Run();QueensPreview.Render();
        }
    }
}
