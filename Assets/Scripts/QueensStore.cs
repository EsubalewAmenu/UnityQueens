using System;
using UnityEngine;

namespace Queens
{
    [Serializable]
    public sealed class QueensStore
    {
        public string iosAppId="",privacyPolicyUrl="",supportUrl="";
        public static QueensStore Load()
        {
            var asset=Resources.Load<TextAsset>("QueensStore");
            return asset==null?new QueensStore():JsonUtility.FromJson<QueensStore>(asset.text)??new QueensStore();
        }
        public static bool IsWebUrl(string value)=>Uri.TryCreate(value,UriKind.Absolute,out var uri)&&uri.Scheme==Uri.UriSchemeHttps;
        public static string IosUrl(string appId)=>!string.IsNullOrEmpty(appId)&&System.Text.RegularExpressions.Regex.IsMatch(appId,@"^\d+$")?"https://apps.apple.com/app/id"+appId:"";
    }
}
