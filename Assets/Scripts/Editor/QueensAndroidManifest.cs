using System;
using System.IO;
using System.Xml.Linq;
using UnityEditor.Android;
using UnityEditor.Build;

namespace Queens.Editor
{
    // AdMob's provider runs before Unity starts. Its app ID must exist in the
    // final application manifest, regardless of package/library import layout.
    public sealed class QueensAndroidManifest : IPostGenerateGradleAndroidProject
    {
        public const string AppId = "ca-app-pub-8011674951494696~1868224167";
        public const string AppIdKey = "com.google.android.gms.ads.APPLICATION_ID";
        public int callbackOrder => 10000;
        public void OnPostGenerateGradleAndroidProject(string path)
        {
            string manifest=Path.Combine(path,"src/main/AndroidManifest.xml");
            if(!File.Exists(manifest))throw new BuildFailedException("Generated Unity Android manifest is missing.");
            EnsureAppId(manifest);
        }
        public static void EnsureAppId(string path)
        {
            var xml=XDocument.Load(path);var app=xml.Root?.Element("application");
            if(app==null)throw new BuildFailedException("Android application manifest is invalid.");
            XNamespace android="http://schemas.android.com/apk/res/android";
            XElement entry=null;
            foreach(var item in app.Elements("meta-data"))
                if((string)item.Attribute(android+"name")==AppIdKey)
                {
                    if(entry!=null)throw new BuildFailedException("Duplicate AdMob application IDs in Android manifest.");
                    entry=item;
                }
            if(entry==null){entry=new XElement("meta-data",new XAttribute(android+"name",AppIdKey));app.Add(entry);}
            entry.SetAttributeValue(android+"value",AppId);
            bool vibrate=false;
            foreach(var permission in xml.Root.Elements("uses-permission"))
                if((string)permission.Attribute(android+"name")=="android.permission.VIBRATE")vibrate=true;
            if(!vibrate)xml.Root.AddFirst(new XElement("uses-permission",new XAttribute(android+"name","android.permission.VIBRATE")));
            xml.Save(path);
        }
        public static void Verify(string manifest,int versionCode)
        {
            var xml=XDocument.Parse(manifest);XNamespace android="http://schemas.android.com/apk/res/android";
            if((string)xml.Root.Attribute("package")!="com.herma.queensgame" ||
               (string)xml.Root.Attribute(android+"versionCode")!=versionCode.ToString())
                throw new BuildFailedException("Bundle package or version code is incorrect.");
            int count=0;
            foreach(var entry in xml.Root.Element("application").Elements("meta-data"))
                if((string)entry.Attribute(android+"name")==AppIdKey && (string)entry.Attribute(android+"value")==AppId)count++;
            if(count!=1)throw new BuildFailedException("Bundle is not safe to release: required AdMob application ID is missing or duplicated.");
        }
    }
}
