using System;
using System.IO;
using UnityEngine;

namespace Queens.Editor
{
    public static class QueensIosValidation
    {
        public static void Run()
        {
            int checks=0;Action<bool,string> check=(ok,message)=>{checks++;if(!ok)throw new Exception(message);};
            check(QueensStore.IosUrl("1234567890")=="https://apps.apple.com/app/id1234567890","Numeric iOS ID resolves to Apple.");
            foreach(var invalid in new[]{"","REPLACE_ME","https://play.google.com","12/../34"})
                check(QueensStore.IosUrl(invalid)=="","Unconfigured/malformed app ID must not share a broken store link.");
            var config=QueensAdsConfig.Load();
            check(config.ResolveUnit(0,true,true).EndsWith("/2435281174"),"iOS development banner uses Apple's Google test unit.");
            check(config.ResolveUnit(1,true,true).EndsWith("/4411468910"),"iOS development interstitial uses iOS test unit.");
            check(config.ResolveUnit(2,true,true).EndsWith("/1712485313"),"iOS development reward uses iOS test unit.");
            check(!QueensStore.IsWebUrl("javascript:alert(1)")&&!QueensStore.IsWebUrl("http://example.com"),"Public policy/support links require HTTPS.");
#if UNITY_IOS
            check(!QueensShare.Text(8).Contains("play.google.com"),"iOS sharing must never send players to Google Play.");
#endif
            Directory.CreateDirectory("Docs");
            File.WriteAllText("Docs/ios-validation.txt","PASS: "+checks+" iOS configuration, sharing and ad-unit checks. Native device permission, share-sheet, notification and ad checks still required.\n");
        }
    }
}
