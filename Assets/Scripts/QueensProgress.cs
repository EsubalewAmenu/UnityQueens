using System;
using System.Collections.Generic;
using UnityEngine;

namespace Queens
{
    public static class QueensProgress
    {
        public static void Reset(bool rescheduleReminders=true)
        {
            for(int id=1;id<=QueensCampaign.Levels.Length;id++)
            {
                foreach(string key in new[]{QueensGame.SavePrefix+"Complete."+id,QueensGame.SavePrefix+"Board."+id,
                    QueensMastery.Prefix+"Stars."+id,QueensMastery.Prefix+"Hints."+id,
                    QueensLevelTime.Key(id)+".Elapsed",QueensLevelTime.Key(id)+".Best"})PlayerPrefs.DeleteKey(key);
            }
            var dates=new HashSet<string>(PlayerPrefs.GetString(QueensDaily.Prefix+"Dates","").Split('|'));
            // Previous versions only offered today's puzzle, so this also clears old unfinished daily boards.
            for(var day=QueensDaily.Epoch.Date;day<=DateTime.Today;day=day.AddDays(1))dates.Add(QueensDaily.Stamp(day));
            dates.Add(QueensDaily.Stamp(DateTime.Today));
            foreach(string stamp in dates)
                foreach(string suffix in new[]{"Board."+stamp,"Done."+stamp,"Time."+stamp+".Elapsed","Time."+stamp+".Best"})PlayerPrefs.DeleteKey(QueensDaily.Prefix+suffix);
            PlayerPrefs.DeleteKey(QueensDaily.Prefix+"Dates");PlayerPrefs.DeleteKey(QueensGame.SavePrefix+"Selected");PlayerPrefs.Save();
            if(rescheduleReminders)QueensReminders.DailyCompleted();
        }
    }
}
