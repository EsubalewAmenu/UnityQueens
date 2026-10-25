using System;
using UnityEngine;

namespace Queens
{
    public static class QueensAdPolicy
    {
        public const int FirstAdLevel=5; // Rewarded hints retain their existing threshold.
        public const int FirstBannerLevel=1;
        public const int FirstCompletionLevel=6;
        public const int RewardCredits=3;
        public const double InterstitialGapSeconds=60;
        public static bool Eligible(int level)=>level>=FirstAdLevel;
        public static bool BannerEligible(int level)=>level>=FirstBannerLevel;
        public static bool CompletionEligible(int level)=>level>=FirstCompletionLevel;
        public static bool CanShowCompletion(int level,bool busy,bool available,double now,double lastFullscreen,bool alreadyHandled)
            =>CompletionEligible(level)&&!busy&&available&&!alreadyHandled&&now-lastFullscreen>=InterstitialGapSeconds;
    }
    public static class QueensHintWallet
    {
        public const string Key="Queens.Ads.HintCredits";
        public static int Credits=>Mathf.Max(0,PlayerPrefs.GetInt(Key,0));
        public static bool TrySpend(int level)
        {
            if(!QueensAdPolicy.Eligible(level))return true;
            if(Credits==0)return false;
            PlayerPrefs.SetInt(Key,Credits-1);PlayerPrefs.Save();return true;
        }
        public static void GrantReward(){PlayerPrefs.SetInt(Key,Credits+QueensAdPolicy.RewardCredits);PlayerPrefs.Save();}
    }
    [Serializable]
    public sealed class QueensAdsConfig
    {
        public bool useTestAds=true,iosUseTestAds=true,underAgeOfConsent,childDirected;
        public string androidBanner,androidInterstitial,androidRewarded,iosBanner,iosInterstitial,iosRewarded;
        public static QueensAdsConfig Load()
        {
            var file=Resources.Load<TextAsset>("QueensAds");return file==null?new QueensAdsConfig():JsonUtility.FromJson<QueensAdsConfig>(file.text);
        }
        public string Unit(int placement)
        {
#if UNITY_IOS
            bool ios=true;
#else
            bool ios=false;
#endif
            bool development=Debug.isDebugBuild;
#if UNITY_EDITOR
            development=true;
#endif
            return ResolveUnit(placement,ios,development);
        }
        public string ResolveUnit(int placement,bool ios,bool development)
        {
            if(placement<0||placement>2)throw new ArgumentOutOfRangeException(nameof(placement));
            bool test=(ios?iosUseTestAds:useTestAds)||development;
            if(test)return ios?
                (placement==0?"ca-app-pub-3940256099942544/2435281174":placement==1?"ca-app-pub-3940256099942544/4411468910":"ca-app-pub-3940256099942544/1712485313"):
                (placement==0?"ca-app-pub-3940256099942544/9214589741":placement==1?"ca-app-pub-3940256099942544/1033173712":"ca-app-pub-3940256099942544/5224354917");
            return ios?(placement==0?iosBanner:placement==1?iosInterstitial:iosRewarded):
                (placement==0?androidBanner:placement==1?androidInterstitial:androidRewarded);
        }
    }
}
