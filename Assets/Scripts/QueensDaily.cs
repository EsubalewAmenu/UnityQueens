using System;
using System.Globalization;
using System.Linq;
using UnityEngine;

namespace Queens
{
    public static class QueensDaily
    {
        public const string Prefix="QueensDaily.v1.";
        public const int PoolSize=365;
        public static readonly DateTime Epoch=new DateTime(2026,10,20);
        public static string Stamp(DateTime date)=>date.ToString("yyyy-MM-dd",CultureInfo.InvariantCulture);
        public static string BoardKey(DateTime date)=>Prefix+"Board."+Stamp(date);
        public static string CompleteKey(DateTime date)=>Prefix+"Done."+Stamp(date);
        public static bool Completed(DateTime date)=>PlayerPrefs.GetInt(CompleteKey(date),0)==1;
        public static int Index(DateTime date)=>((date.Date-Epoch).Days%PoolSize+PoolSize)%PoolSize+1;
        public static QueensLevel Level(DateTime date)
        {
            var asset=Resources.Load<TextAsset>("QueensDaily/daily_"+Index(date).ToString("000"));
            if(asset==null)throw new InvalidOperationException("Daily puzzle is missing.");
            var level=JsonUtility.FromJson<QueensLevel>(asset.text);level.Validate();return level;
        }
        public static QueensPuzzle Load(DateTime date)
        {
            var puzzle=new QueensPuzzle(Level(date));
            if(Completed(date)){PlayerPrefs.DeleteKey(BoardKey(date));QueensLevelTime.Replay(QueensLevelTime.Key(0,date));return puzzle;}
            try{puzzle.Restore(JsonUtility.FromJson<QueensBoardState>(PlayerPrefs.GetString(BoardKey(date),"{}")));}
            catch(ArgumentException){PlayerPrefs.DeleteKey(BoardKey(date));}
            return puzzle;
        }
        public static void Complete(DateTime date)
        {
            string stamp=Stamp(date);
            var dates=PlayerPrefs.GetString(Prefix+"Dates","").Split('|').Where(s=>s.Length>0).Append(stamp).Distinct().OrderBy(s=>s);
            PlayerPrefs.SetString(Prefix+"Dates",string.Join("|",dates));
            PlayerPrefs.SetInt(CompleteKey(date),1);PlayerPrefs.Save();
            QueensReminders.DailyCompleted();
        }
        public static int Streak(DateTime today)
        {
            var day=Completed(today)?today.Date:today.Date.AddDays(-1);int count=0;
            while(Completed(day)&&count<100000){count++;day=day.AddDays(-1);}
            return count;
        }
        public static int BestStreak()
        {
            DateTime last=DateTime.MinValue;int run=0,best=0;
            foreach(string stamp in PlayerPrefs.GetString(Prefix+"Dates","").Split('|').Distinct().OrderBy(s=>s))
            {
                DateTime day;
                if(!DateTime.TryParseExact(stamp,"yyyy-MM-dd",CultureInfo.InvariantCulture,DateTimeStyles.None,out day)||!Completed(day))continue;
                run=(day-last).Days==1?run+1:1;last=day;best=Math.Max(best,run);
            }
            return best;
        }
    }
}
