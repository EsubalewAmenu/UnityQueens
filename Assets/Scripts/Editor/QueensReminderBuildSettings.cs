using UnityEditor;
using System.Linq;
using UnityEngine;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using Unity.Notifications;

namespace Queens.Editor
{
    [InitializeOnLoad]
    public sealed class QueensReminderBuildSettings : IPreprocessBuildWithReport
    {
        public int callbackOrder=>-100;
        static QueensReminderBuildSettings(){EditorApplication.delayCall+=Configure;}
        public static void Configure()
        {
            NotificationSettings.iOSSettings.RequestAuthorizationOnAppLaunch=false;
            NotificationSettings.iOSSettings.AddRemoteNotificationCapability=false;
            NotificationSettings.iOSSettings.NotificationRequestAuthorizationForRemoteNotificationsOnAppLaunch=false;
            NotificationSettings.AndroidSettings.ExactSchedulingOption=(AndroidExactSchedulingOption)0;
            NotificationSettings.AndroidSettings.RescheduleOnDeviceRestart=true;
            var icon=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Art/QueensNotificationCrown.png");
            if(icon==null)return;
            var importer=(TextureImporter)AssetImporter.GetAtPath("Assets/Art/QueensNotificationCrown.png");
            if(!importer.isReadable||!importer.alphaIsTransparency||importer.textureCompression!=TextureImporterCompression.Uncompressed)
            {
                importer.isReadable=true;importer.alphaIsTransparency=true;importer.textureCompression=TextureImporterCompression.Uncompressed;importer.SaveAndReimport();
                icon=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Art/QueensNotificationCrown.png");
            }
            var manager=Resources.FindObjectsOfTypeAll<ScriptableObject>().First(o=>o.GetType().FullName=="Unity.Notifications.NotificationSettingsManager");
            var resources=new SerializedObject(manager).FindProperty("DrawableResources");
            for(int i=0;i<resources.arraySize;i++)
            {
                var entry=resources.GetArrayElementAtIndex(i);
                if(entry.FindPropertyRelative("Id").stringValue!="queens_crown")continue;
                if(entry.FindPropertyRelative("Asset").objectReferenceValue==icon)return;
                NotificationSettings.AndroidSettings.RemoveDrawableResource(i);break;
            }
            NotificationSettings.AndroidSettings.AddDrawableResource("queens_crown",icon,NotificationIconType.Small);
        }
        public void OnPreprocessBuild(BuildReport report){Configure();}
    }
}
