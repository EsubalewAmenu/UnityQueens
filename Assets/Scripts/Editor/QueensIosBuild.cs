using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
#if UNITY_IOS
using UnityEditor.Callbacks;
using UnityEditor.iOS.Xcode;
#endif

namespace Queens.Editor
{
    public static class QueensIosBuild
    {
        public const string TrackingDescription="Allow tracking to help support Queens with ads that are more relevant to you.";
        [MenuItem("Tools/Queens/iOS/Export TestFlight Xcode Project")]
        public static void ExportTestFlight()=>Export(false);
        [MenuItem("Tools/Queens/iOS/Export App Store Xcode Project")]
        public static void ExportAppStore()=>Export(true);
        public static string[] ReleaseIssues()
        {
            var issues=new System.Collections.Generic.List<string>();var store=QueensStore.Load();var ads=QueensAdsConfig.Load();
            if(string.IsNullOrEmpty(QueensStore.IosUrl(store.iosAppId)))issues.Add("Set the numeric App Store app ID in Assets/Resources/QueensStore.json.");
            if(!QueensStore.IsWebUrl(store.privacyPolicyUrl))issues.Add("Set a published HTTPS privacy policy URL in QueensStore.json.");
            if(!QueensStore.IsWebUrl(store.supportUrl))issues.Add("Set a published HTTPS support URL in QueensStore.json.");
            if(ads.iosUseTestAds)issues.Add("Set iosUseTestAds=false after testing with iOS production ad units.");
            foreach(string id in new[]{ads.iosBanner,ads.iosInterstitial,ads.iosRewarded})
                if(string.IsNullOrEmpty(id)||!System.Text.RegularExpressions.Regex.IsMatch(id,@"^ca-app-pub-\d{16}/\d{10}$")||id.Contains("3940256099942544"))issues.Add("Configure all three production iOS AdMob unit IDs.");
            string settings=File.ReadAllText("Assets/GoogleMobileAds/Resources/GoogleMobileAdsSettings.asset");
            if(!System.Text.RegularExpressions.Regex.IsMatch(settings,@"adMobIOSAppId: ca-app-pub-(?!3940256099942544)\d{16}~\d{10}"))issues.Add("Set the production iOS AdMob app ID in Google Mobile Ads Settings.");
            if(string.IsNullOrEmpty(Environment.GetEnvironmentVariable("QUEENS_APPLE_TEAM_ID"))&&string.IsNullOrEmpty(PlayerSettings.iOS.appleDeveloperTeamID))issues.Add("Set QUEENS_APPLE_TEAM_ID or select the Apple signing team in Unity.");
            return issues.Distinct().ToArray();
        }
        public static void ValidateAdsAndExport(){QueensAdTests.Run();ExportAppStore();}
        public static void PrepareAndExport()
        {
            QueensIosValidation.Run();
            QueensPreview.RenderAppStore();
            ExportTestFlight();
        }
        static void Export(bool production)
        {
#if !UNITY_IOS
            throw new BuildFailedException("Switch the active Unity build platform to iOS first.");
#else
            string output=Environment.GetEnvironmentVariable("QUEENS_IOS_OUTPUT");
            if(string.IsNullOrEmpty(output))output=Path.GetFullPath("Builds/AppStore/"+PlayerSettings.bundleVersion+"-1");
            Directory.CreateDirectory(output);
            var issues=ReleaseIssues();
            File.WriteAllLines(Path.Combine(output,"release-readiness.txt"),issues.Length==0?new[]{"CONFIGURATION_READY: device testing and App Store privacy review still required."}:issues);
            if(production&&issues.Length>0)throw new BuildFailedException(string.Join("\n",issues));
            PlayerSettings.productName="Queens: Color Kingdoms";
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.iOS,"com.herma.queensgame");
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.iOS,ScriptingImplementation.IL2CPP);
            PlayerSettings.iOS.sdkVersion=iOSSdkVersion.DeviceSDK;
            PlayerSettings.iOS.targetOSVersionString="15.0";
            PlayerSettings.iOS.targetDevice=iOSTargetDevice.iPhoneAndiPad;
            PlayerSettings.iOS.requiresFullScreen=true;
            PlayerSettings.iOS.buildNumber=Environment.GetEnvironmentVariable("QUEENS_IOS_BUILD_NUMBER")??"1";
            PlayerSettings.iOS.appleEnableAutomaticSigning=true;
            var team=Environment.GetEnvironmentVariable("QUEENS_APPLE_TEAM_ID");
            if(!string.IsNullOrEmpty(team))PlayerSettings.iOS.appleDeveloperTeamID=team;
            var importer=(TextureImporter)AssetImporter.GetAtPath("Assets/Art/QueensAppStoreIcon.png");
            importer.maxTextureSize=1024;importer.mipmapEnabled=false;importer.textureCompression=TextureImporterCompression.Uncompressed;
            var platform=importer.GetPlatformTextureSettings("iPhone");platform.overridden=false;importer.SetPlatformTextureSettings(platform);importer.SaveAndReimport();
            var icon=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Art/QueensAppStoreIcon.png");
            if(icon==null||icon.width!=1024||icon.height!=1024)throw new BuildFailedException("Missing 1024x1024 App Store icon.");
            foreach(var kind in PlayerSettings.GetSupportedIconKindsForPlatform(BuildTargetGroup.iOS))
            {
                var icons=PlayerSettings.GetPlatformIcons(NamedBuildTarget.iOS,kind);
                foreach(var entry in icons)entry.SetTexture(icon);
                PlayerSettings.SetPlatformIcons(NamedBuildTarget.iOS,kind,icons);
            }
            EditorUserBuildSettings.development=false;
            AssetDatabase.SaveAssets();
            string status=Path.Combine(output,"build-result.txt");File.WriteAllText(status,"EXPORTING_XCODE_PROJECT\n");
            try
            {
                var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions {
                    scenes=EditorBuildSettings.scenes.Where(s=>s.enabled).Select(s=>s.path).ToArray(),target=BuildTarget.iOS,
                    locationPathName=Path.Combine(output,"Xcode"),options=BuildOptions.None
                });
                if(report.summary.result!=BuildResult.Succeeded)throw new BuildFailedException("iOS export: "+report.summary.result);
                File.WriteAllText(status,"XCODE_EXPORTED\nVersion: "+PlayerSettings.bundleVersion+" ("+PlayerSettings.iOS.buildNumber+")\nBundle ID: com.herma.queensgame\nMode: "+(production?"App Store configuration":"TestFlight preparation; see release-readiness.txt")+"\nOpen Unity-iPhone.xcworkspace after CocoaPods installation. Signing, archive, dSYMs and device verification are separate steps.\n");
            }
            catch(Exception error){File.WriteAllText(status,"FAILED\n"+error.Message+"\n");throw;}
#endif
        }
#if UNITY_IOS
        [PostProcessBuild(45)]
        public static void UseCocoapodsCdn(BuildTarget target,string path)
        {
            if(target!=BuildTarget.iOS)return;
            string file=Path.Combine(path,"Podfile");
            if(File.Exists(file))File.WriteAllText(file,File.ReadAllText(file).Replace("source 'https://github.com/CocoaPods/Specs'", "source 'https://cdn.cocoapods.org/'"));
        }
        [PostProcessBuild(1000)]
        public static void ConfigureXcode(BuildTarget target,string path)
        {
            if(target!=BuildTarget.iOS)return;
            string plistPath=Path.Combine(path,"Info.plist");var plist=new PlistDocument();plist.ReadFromFile(plistPath);
            // Only HTTPS/Apple system encryption is used; there is no custom cryptography.
            plist.root.SetBoolean("ITSAppUsesNonExemptEncryption",false);
            plist.root.SetBoolean("GADDelayAppMeasurementInit",true);
            plist.root.SetString("NSUserTrackingUsageDescription",TrackingDescription);
            plist.root.SetString("CFBundleDisplayName","Queens: Color Kingdoms");plist.WriteToFile(plistPath);
            string projectPath=PBXProject.GetPBXProjectPath(path);var project=new PBXProject();project.ReadFromFile(projectPath);
            var main=project.GetUnityMainTargetGuid();var framework=project.GetUnityFrameworkTargetGuid();
            project.AddFrameworkToProject(framework,"AppTrackingTransparency.framework",false);
            foreach(var targetGuid in new[]{main,framework})
            {
                project.SetBuildProperty(targetGuid,"DEBUG_INFORMATION_FORMAT","dwarf-with-dsym");
                project.SetBuildProperty(targetGuid,"ENABLE_BITCODE","NO");
            }
            project.SetBuildProperty(main,"CODE_SIGN_STYLE","Automatic");
            if(!string.IsNullOrEmpty(PlayerSettings.iOS.appleDeveloperTeamID))project.SetBuildProperty(main,"DEVELOPMENT_TEAM",PlayerSettings.iOS.appleDeveloperTeamID);
            project.WriteToFile(projectPath);
            // Preserve Unity's required-reason manifest and every dependency's own manifest.
            var manifests=Directory.GetFiles(path,"PrivacyInfo.xcprivacy",SearchOption.AllDirectories);
            if(manifests.Length==0||!manifests.Any(p=>File.ReadAllText(p).Contains("CA92.1")))throw new BuildFailedException("Unity PlayerPrefs privacy reason is missing from the iOS export.");
        }
#endif
    }
}
