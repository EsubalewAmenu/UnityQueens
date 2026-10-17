using System;
using System.IO;
using System.Linq;
using System.Diagnostics;
using Debug = UnityEngine.Debug;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Queens.Editor
{
    public static class QueensAndroidBuild
    {
        [Serializable] private sealed class Signing {public string keystorePath,alias,storePassword,keyPassword;}
        [MenuItem("Tools/Queens/Build Startup Fix (1.0.1)")]
        public static void BuildStartupFix()
        {
            PlayerSettings.bundleVersion="1.0.1";PlayerSettings.Android.bundleVersionCode=2;
            try{Build();}
            catch(Exception error){File.WriteAllText("Builds/GooglePlay/build-result.txt","FAILED\nDo not upload this build.\n"+error.Message+"\n");throw;}
        }
        [MenuItem("Tools/Queens/Build Google Play AAB and Symbols")]
        public static void Build()
        {
            string signingFile=Environment.GetEnvironmentVariable("QUEENS_SIGNING_FILE");
            if(string.IsNullOrEmpty(signingFile))signingFile=Path.GetFullPath("Keystore/queens-signing.local.json");
            if(!File.Exists(signingFile))throw new BuildFailedException("Missing local Queens upload signing file.");
            var signing=JsonUtility.FromJson<Signing>(File.ReadAllText(signingFile));
            if(signing==null||!File.Exists(signing.keystorePath)||string.IsNullOrEmpty(signing.storePassword))
                throw new BuildFailedException("Incomplete upload signing configuration.");
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android,"com.herma.queensgame");
            PlayerSettings.productName="Queens: Color Kingdoms";
            var icon=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Art/QueensIcon.png");
            if(icon!=null)PlayerSettings.SetIconsForTargetGroup(BuildTargetGroup.Unknown,new[]{icon});
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android,ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures=AndroidArchitecture.ARM64|AndroidArchitecture.ARMv7;
            PlayerSettings.Android.targetSdkVersion=AndroidSdkVersions.AndroidApiLevel36;
            PlayerSettings.Android.useCustomKeystore=true;PlayerSettings.Android.keystoreName=signing.keystorePath;
            PlayerSettings.Android.keyaliasName=signing.alias;PlayerSettings.Android.keystorePass=signing.storePassword;
            PlayerSettings.Android.keyaliasPass=signing.keyPassword;
            EditorPrefs.SetBool("JdkUseEmbedded",true);EditorPrefs.SetBool("SdkUseEmbedded",true);
            EditorPrefs.SetBool("NdkUseEmbedded",true);EditorPrefs.SetBool("GradleUseEmbedded",true);
            EditorUserBuildSettings.buildAppBundle=true;EditorUserBuildSettings.development=false;
            EditorUserBuildSettings.allowDebugging=false;EditorUserBuildSettings.connectProfiler=false;
#pragma warning disable CS0618
            EditorUserBuildSettings.androidCreateSymbols=AndroidCreateSymbols.Debugging;
#pragma warning restore CS0618
            string output=Environment.GetEnvironmentVariable("QUEENS_RELEASE_OUTPUT");
            if(string.IsNullOrEmpty(output))output=Path.GetFullPath("Builds/GooglePlay");
            Directory.CreateDirectory(output);
            int version=Math.Max(1,PlayerSettings.Android.bundleVersionCode);
            PlayerSettings.Android.bundleVersionCode=version;
            string name="QueensColorKingdoms_v"+PlayerSettings.bundleVersion+"_"+version+".aab";
            File.WriteAllText(Path.Combine(output,"build-result.txt"),"RUNNING\nBuilding "+name+". Do not upload until verified.\n");
            AssetDatabase.SaveAssets();
            var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions {
                scenes=EditorBuildSettings.scenes.Where(s=>s.enabled).Select(s=>s.path).ToArray(),
                target=BuildTarget.Android,locationPathName=Path.Combine(output,name),options=BuildOptions.None
            });
            if(report.summary.result!=BuildResult.Succeeded)throw new BuildFailedException("Queens Android build: "+report.summary.result);
            string java=Path.Combine(EditorApplication.applicationContentsPath,"../..","PlaybackEngines/AndroidPlayer/OpenJDK/bin/java");
            string bundletool=Path.Combine(EditorApplication.applicationContentsPath,"../..","PlaybackEngines/AndroidPlayer/Tools/bundletool-all-1.17.2.jar");
            string bundle=Path.Combine(output,name);
            Run(java,"-jar "+Quote(bundletool)+" validate --bundle="+Quote(bundle));
            string manifest=Run(java,"-jar "+Quote(bundletool)+" dump manifest --bundle="+Quote(bundle)+" --module=base");
            QueensAndroidManifest.Verify(manifest,version);
            File.WriteAllText(Path.Combine(output,"AndroidManifest.verified.xml"),manifest);
            File.WriteAllText(Path.Combine(output,"build-result.txt"),"BUNDLE_VALIDATED\nPackage: com.herma.queensgame\nVersion: "+PlayerSettings.bundleVersion+" ("+version+")\nBundle: "+name+"\nArchitectures: ARM64, ARMv7\nTarget SDK: 36\nSigned with Queens upload key.\n");
            Debug.Log("Queens Google Play build succeeded: "+name);
        }
        static string Quote(string value)=>"\""+value.Replace("\"","\\\"")+"\"";
        static string Run(string file,string arguments)
        {
            var start=new ProcessStartInfo(file,arguments){UseShellExecute=false,RedirectStandardOutput=true,RedirectStandardError=true,CreateNoWindow=true};
            using(var process=Process.Start(start))
            {
                var errors=process.StandardError.ReadToEndAsync();string output=process.StandardOutput.ReadToEnd();process.WaitForExit();
                if(process.ExitCode!=0)throw new BuildFailedException("Release verification failed: "+errors.Result);
                return output;
            }
        }

    }
}
