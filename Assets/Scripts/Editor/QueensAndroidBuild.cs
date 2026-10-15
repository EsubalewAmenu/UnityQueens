using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Queens.Editor
{
    public static class QueensAndroidBuild
    {
        [Serializable] private sealed class Signing {public string keystorePath,alias,storePassword,keyPassword;}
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
            int version=Math.Max(4,PlayerSettings.Android.bundleVersionCode);
            foreach(string existing in Directory.GetFiles(output,"QueensColorKingdoms_v*.aab"))
            {
                var stem=Path.GetFileNameWithoutExtension(existing);int previous;
                if(int.TryParse(stem.Substring(stem.LastIndexOf('_')+1),out previous))version=Math.Max(version,previous+1);
            }
            PlayerSettings.Android.bundleVersionCode=version;
            string name="QueensColorKingdoms_v"+PlayerSettings.bundleVersion+"_"+version+".aab";
            AssetDatabase.SaveAssets();
            var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions {
                scenes=EditorBuildSettings.scenes.Where(s=>s.enabled).Select(s=>s.path).ToArray(),
                target=BuildTarget.Android,locationPathName=Path.Combine(output,name),options=BuildOptions.None
            });
            if(report.summary.result!=BuildResult.Succeeded)throw new BuildFailedException("Queens Android build: "+report.summary.result);
            File.WriteAllText(Path.Combine(output,"build-result.txt"),"SUCCESS\nPackage: com.herma.queensgame\nVersion: "+PlayerSettings.bundleVersion+" ("+version+")\nBundle: "+name+"\nArchitectures: ARM64, ARMv7\nTarget SDK: 36\nSigned with Queens upload key.\n");
            Debug.Log("Queens Google Play build succeeded: "+name);
        }
    }
}
