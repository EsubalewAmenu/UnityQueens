using System;
using System.Collections.Generic;
using UnityEngine;

namespace Queens.Editor
{
    // Preview and interaction tools must not alter the player's mastery or timing history.
    internal sealed class QueensEditorMasteryScope : IDisposable
    {
        private readonly List<Action> restore=new List<Action>();
        public QueensEditorMasteryScope()
        {
            for(int id=1;id<=500;id++)
            {
                foreach(string key in new[]{QueensMastery.Prefix+"Hints."+id,QueensMastery.Prefix+"Stars."+id})
                {
                    bool existed=PlayerPrefs.HasKey(key);int value=PlayerPrefs.GetInt(key);
                    restore.Add(()=>{if(existed)PlayerPrefs.SetInt(key,value);else PlayerPrefs.DeleteKey(key);});
                }
                foreach(string key in new[]{QueensLevelTime.Key(id)+".Elapsed",QueensLevelTime.Key(id)+".Best"})
                {
                    bool existed=PlayerPrefs.HasKey(key);float value=PlayerPrefs.GetFloat(key);
                    restore.Add(()=>{if(existed)PlayerPrefs.SetFloat(key,value);else PlayerPrefs.DeleteKey(key);});
                }
            }
        }
        public void Dispose(){foreach(var action in restore)action();PlayerPrefs.Save();}
    }
}
