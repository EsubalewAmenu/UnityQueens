using System;
using UnityEngine;

namespace Queens
{
    public static class QueensLevelTime
    {
        public const string Prefix="Queens.v2.Time.";
        public static string Key(int level,DateTime? date=null)=>date.HasValue?QueensDaily.Prefix+"Time."+QueensDaily.Stamp(date.Value):Prefix+level;
        public static float Elapsed(string key)=>Mathf.Max(0,PlayerPrefs.GetFloat(key+".Elapsed"));
        public static float Best(string key)=>Mathf.Max(0,PlayerPrefs.GetFloat(key+".Best"));
        public static void Save(string key,float seconds)=>PlayerPrefs.SetFloat(key+".Elapsed",Mathf.Max(0,seconds));
        public static void Replay(string key)=>PlayerPrefs.DeleteKey(key+".Elapsed");
        public static bool Complete(string key,float seconds)
        {
            seconds=Mathf.Max(.01f,seconds);float previous=Best(key);
            bool improved=previous<=0||seconds<previous;
            if(improved)PlayerPrefs.SetFloat(key+".Best",seconds);
            Save(key,seconds);PlayerPrefs.Save();return improved;
        }
        public static string Format(float seconds,bool precise=false)
        {
            var t=TimeSpan.FromSeconds(Mathf.Max(0,seconds));
            string text=t.TotalHours>=1?((int)t.TotalHours)+":"+t.Minutes.ToString("00")+":"+t.Seconds.ToString("00"):((int)t.TotalMinutes).ToString("00")+":"+t.Seconds.ToString("00");
            return precise?text+"."+(t.Milliseconds/10).ToString("00"):text;
        }
    }
}
