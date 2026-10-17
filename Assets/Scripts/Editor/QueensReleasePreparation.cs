using System;
using System.IO;
using System.Xml.Linq;
using UnityEditor.Build;
using UnityEngine;

namespace Queens.Editor
{
    public static class QueensReleasePreparation
    {
        public static void Run()
        {
            string path=Path.GetFullPath("Temp/queens-manifest-test.xml");Directory.CreateDirectory("Temp");
            int checks=0;Action<bool,string> check=(ok,message)=>{checks++;if(!ok)throw new Exception(message);};
            try
            {
                string start="<manifest xmlns:android=\"http://schemas.android.com/apk/res/android\" package=\"com.herma.queensgame\" android:versionCode=\"2\"><application><activity android:name=\"ExistingActivity\" /></application></manifest>";
                File.WriteAllText(path,start);QueensAndroidManifest.EnsureAppId(path);QueensAndroidManifest.Verify(File.ReadAllText(path),2);checks++;
                QueensAndroidManifest.EnsureAppId(path);QueensAndroidManifest.Verify(File.ReadAllText(path),2);checks++;
                check(XDocument.Load(path).Root.Element("application").Element("activity")!=null,"Existing Unity activity preserved.");
                bool rejected=false;try{QueensAndroidManifest.Verify(start,2);}catch(BuildFailedException){rejected=true;}
                check(rejected,"Release check rejects the exact missing-app-ID startup defect.");
                string wrong=File.ReadAllText(path).Replace(QueensAndroidManifest.AppId,"wrong-app-id");File.WriteAllText(path,wrong);
                QueensAndroidManifest.EnsureAppId(path);QueensAndroidManifest.Verify(File.ReadAllText(path),2);checks++;
                Directory.CreateDirectory("Docs");File.WriteAllText("Docs/android-startup-validation.txt","PASS: "+checks+" Android manifest checks. Missing AdMob app ID inserted, stale value corrected, existing activity preserved, repeated injection idempotent, defective release rejected.\n");
                QueensValidation.VerifyAndRender();
            }
            finally{File.Delete(path);}
        }
    }
}
