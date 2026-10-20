using System;
using System.Collections.Generic;
using UnityEngine;

namespace Queens
{
    public sealed class QueensFeedback : MonoBehaviour
    {
        public const string Prefix="Queens.Settings.";
        public static bool Sound {get=>PlayerPrefs.GetInt(Prefix+"Sound",1)==1;set{PlayerPrefs.SetInt(Prefix+"Sound",value?1:0);PlayerPrefs.Save();}}
        public static bool Haptics {get=>PlayerPrefs.GetInt(Prefix+"Haptics",0)==1;set{PlayerPrefs.SetInt(Prefix+"Haptics",value?1:0);PlayerPrefs.Save();}}
        public static bool Motion {get=>PlayerPrefs.GetInt(Prefix+"Motion",1)==1;set{PlayerPrefs.SetInt(Prefix+"Motion",value?1:0);PlayerPrefs.Save();}}
        private AudioSource source;
        private AudioClip placement,completion;
        private readonly Dictionary<RectTransform,float> pops=new Dictionary<RectTransform,float>();
        private readonly List<RectTransform> finished=new List<RectTransform>();
        public int ActiveAnimations=>pops.Count;
        private void EnsureAudio()
        {
            if(source!=null)return;
            source=gameObject.AddComponent<AudioSource>();source.playOnAwake=false;source.spatialBlend=0;source.volume=.23f;
            if(FindFirstObjectByType<AudioListener>()==null)gameObject.AddComponent<AudioListener>();
            placement=Tone("Queen placement",new[]{659f,880f},.075f);
            completion=Tone("Kingdom complete",new[]{523.25f,659.25f,783.99f,1046.5f},.13f);
        }
        private static AudioClip Tone(string name,float[] notes,float duration)
        {
            const int rate=22050;int length=Mathf.CeilToInt(rate*duration);var samples=new float[length*notes.Length];
            for(int note=0;note<notes.Length;note++)for(int i=0;i<length;i++)
            {
                float t=(float)i/rate;float envelope=Mathf.Min(1,t/.008f)*Mathf.Pow(1-(float)i/length,2);
                samples[note*length+i]=Mathf.Sin(2*Mathf.PI*notes[note]*t)*envelope*.5f;
            }
            var clip=AudioClip.Create(name,samples.Length,1,rate,false);clip.SetData(samples,0);return clip;
        }
        public void Queen(RectTransform queen)
        {
            Pop(queen);
            if(Application.isPlaying&&Sound){EnsureAudio();source.PlayOneShot(placement);}
        }
        public void Complete(IEnumerable<RectTransform> queens,RectTransform status)
        {
            float delay=0;foreach(var queen in queens){Pop(queen,delay);delay+=.035f;}Pop(status,.05f);
            if(Application.isPlaying&&Sound){EnsureAudio();source.PlayOneShot(completion);}
            // The platform vibration is reserved for completion and is opt-in.
            if(Application.isPlaying&&Haptics&&Application.isMobilePlatform)Handheld.Vibrate();
        }
        public static float ScaleAt(float t)=>t<=0||t>=1?1:1+.17f*Mathf.Sin(t*Mathf.PI)*Mathf.Exp(-2*t);
        private void Pop(RectTransform rect,float delay=0)
        {
            if(rect==null||!Motion||!Application.isPlaying)return;
            pops[rect]=Time.unscaledTime+delay;rect.localScale=Vector3.one;
        }
        private void Update()
        {
            if(source!=null&&!Sound&&source.isPlaying)source.Stop();
            finished.Clear();
            foreach(var item in pops)
            {
                var rect=item.Key;float t=(Time.unscaledTime-item.Value)/.26f;
                if(rect==null){finished.Add(rect);continue;}
                if(!Motion||!rect.gameObject.activeInHierarchy||t>=1){rect.localScale=Vector3.one;finished.Add(rect);continue;}
                if(t<0)continue;
                float scale=ScaleAt(t);rect.localScale=Vector3.one*scale;
            }
            foreach(var rect in finished)pops.Remove(rect);
        }
        private void OnDestroy(){if(placement!=null)Destroy(placement);if(completion!=null)Destroy(completion);}
    }
}
