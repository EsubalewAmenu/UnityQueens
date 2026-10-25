using System;
using System.Globalization;
using UnityEngine;
#if UNITY_IOS && !UNITY_EDITOR
using System.Runtime.InteropServices;
#endif

namespace Queens
{
    public static class QueensShare
    {
        public const string AndroidAppUrl="https://play.google.com/store/apps/details?id=com.herma.queensgame";
        public static string AppUrl
        {
            get
            {
#if UNITY_IOS
                return QueensStore.IosUrl(QueensStore.Load().iosAppId);
#else
                return AndroidAppUrl;
#endif
            }
        }
        public static string Text(int level,DateTime? daily=null)
        {
            string achievement=daily.HasValue?"I solved the "+daily.Value.ToString("dd MMM yyyy",CultureInfo.InvariantCulture)+" daily challenge":
                level==QueensCampaign.Levels.Length?"I completed all "+QueensCampaign.Levels.Length+" kingdoms":"I solved Level "+level;
            string message=achievement+" in Queens: Color Kingdoms! Can you find a crown for every row, column and color?";
            return string.IsNullOrEmpty(AppUrl)?message:message+"\nPlay with me:\n"+AppUrl;
        }
#if UNITY_IOS && !UNITY_EDITOR
        [DllImport("__Internal")]
        [return: MarshalAs(UnmanagedType.I1)] private static extern bool QueensShareText(string text);
#endif
        public static bool Open(string text,out string feedback)
        {
            try
            {
#if UNITY_ANDROID && !UNITY_EDITOR
                using(var unity=new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                using(var activity=unity.GetStatic<AndroidJavaObject>("currentActivity"))
                using(var intent=new AndroidJavaObject("android.content.Intent","android.intent.action.SEND"))
                {
                    intent.Call<AndroidJavaObject>("setType","text/plain").Dispose();
                    intent.Call<AndroidJavaObject>("putExtra","android.intent.extra.TEXT",text).Dispose();
                    intent.Call<AndroidJavaObject>("putExtra","android.intent.extra.SUBJECT","Queens: Color Kingdoms").Dispose();
                    using(var intents=new AndroidJavaClass("android.content.Intent"))
                    using(var chooser=intents.CallStatic<AndroidJavaObject>("createChooser",intent,"Share your crown"))activity.Call("startActivity",chooser);
                }
                feedback="Choose an app to share your crown.";return true;
#elif UNITY_IOS && !UNITY_EDITOR
                if(!QueensShareText(text)){feedback="Sharing is unavailable right now. Please try again.";return false;}
                feedback="Choose an app to share your crown.";return true;
#else
                GUIUtility.systemCopyBuffer=text;feedback="Message and game link copied. Paste them into your favorite app.";return true;
#endif
            }
            catch(Exception ex)
            {
                Debug.LogWarning("Queens sharing: "+ex.Message);
                feedback="Couldn't open sharing. Please try again.";return false;
            }
        }
    }
}
