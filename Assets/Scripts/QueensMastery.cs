using UnityEngine;

namespace Queens
{
    /// <summary>Untimed campaign mastery. Only a new actionable hint counts; best scores never decrease.</summary>
    public static class QueensMastery
    {
        public const string Prefix="Queens.v2.Mastery.";
        public static int Hints(int level)=>Mathf.Max(0,PlayerPrefs.GetInt(Prefix+"Hints."+level));
        public static int Stars(int level)=>Mathf.Clamp(PlayerPrefs.GetInt(Prefix+"Stars."+level,QueensGame.Completed(level)?1:0),0,3);
        public static int Score(int hints)=>hints==0?3:hints<=2?2:1;
        public static void BeginReplay(int level){PlayerPrefs.DeleteKey(Prefix+"Hints."+level);PlayerPrefs.Save();}
        public static void RecordHint(int level){PlayerPrefs.SetInt(Prefix+"Hints."+level,Hints(level)+1);PlayerPrefs.Save();}
        public static void Complete(int level){PlayerPrefs.SetInt(Prefix+"Stars."+level,Mathf.Max(Stars(level),Score(Hints(level))));PlayerPrefs.Save();}
    }
}
