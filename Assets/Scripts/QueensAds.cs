using System;
using System.Collections.Concurrent;
using GoogleMobileAds.Api;
using GoogleMobileAds.Ump.Api;
using UnityEngine;

namespace Queens
{
    public enum RewardPlacement { Hint }
    /// <summary>One process-wide owner. Native callbacks are marshalled onto Unity's main thread.</summary>
    public sealed class QueensAds : MonoBehaviour
    {
        static QueensAds instance;
        public static QueensAds Instance { get { if(instance==null){var go=new GameObject("Queens Ads");instance=go.AddComponent<QueensAds>();if(Application.isPlaying)DontDestroyOnLoad(go);}return instance;} }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]static void ResetStatic()=>instance=null;
        readonly ConcurrentQueue<Action> callbacks=new ConcurrentQueue<Action>();
        QueensAdsConfig settings;BannerView banner;InterstitialAd interstitial;readonly RewardedAd[] rewards=new RewardedAd[1];
        readonly bool[] loadingReward=new bool[1];readonly float[] rewardRetry=new float[1],rewardLoaded=new float[1];
        bool initialized,sdkReady,initializing,loadingInterstitial,wantsBanner,bannerVisible,busy,oldAudioPause;
        float interstitialRetry,bannerRetry,interstitialLoaded,lastRewardAt=-999,consentRetry;
        int bannerWidth;float bannerPixels;
        public bool Busy=>busy;
        public int CurrentLevel {get;private set;}
        public double LastFullscreenAt {get;private set;} = -999;
        public int Credits=>QueensHintWallet.Credits;
        public float BannerPixels=>wantsBanner&&bannerVisible&&!busy?bannerPixels:0;
        public float BannerReservedPixels=>BannerPixels>0?BannerPixels+Mathf.Max(0,Screen.height-Screen.safeArea.yMax):0;
        public bool PrivacyRequired=>ConsentInformation.PrivacyOptionsRequirementStatus==PrivacyOptionsRequirementStatus.Required;
        public event Action Changed;
#if UNITY_EDITOR
        public bool SimulateUnavailable {get;set;}
        Action<bool> editorReward;Action editorClosed;bool editorInterstitial;
        public bool EditorRewardPending=>editorReward!=null;
#endif
        void Awake()
        {
            settings=QueensAdsConfig.Load();
#if UNITY_EDITOR
            initialized=sdkReady=true;
#endif
        }
        public void Enter(int level)
        {
            if(settings==null)settings=QueensAdsConfig.Load();
            CurrentLevel=level;SetBanner(QueensAdPolicy.Eligible(level));
#if !UNITY_EDITOR && (UNITY_ANDROID || UNITY_IOS)
            if(QueensAdPolicy.Eligible(level)&&!initialized&&!initializing)GatherConsent();
#endif
        }
        void Main(Action action)=>callbacks.Enqueue(action);
        void GatherConsent()
        {
            if(initializing)return;initializing=true;
            ConsentInformation.Update(new ConsentRequestParameters{TagForUnderAgeOfConsent=settings.underAgeOfConsent},error=>Main(()=>{
                if(error!=null){initializing=false;consentRetry=Time.unscaledTime+60;InitializeIfAllowed();return;}
                BeginFullScreen();ConsentForm.LoadAndShowConsentFormIfRequired(formError=>Main(()=>{EndFullScreen();initializing=false;consentRetry=Time.unscaledTime+60;InitializeIfAllowed();Changed?.Invoke();}));
            }));
        }
        void InitializeIfAllowed()
        {
            if(initialized||!ConsentInformation.CanRequestAds())return;
            MobileAds.SetRequestConfiguration(new RequestConfiguration{
                AgeRestrictedTreatment=settings.childDirected?AgeRestrictedTreatment.Child:settings.underAgeOfConsent?AgeRestrictedTreatment.Teen:AgeRestrictedTreatment.Unspecified,
                MaxAdContentRating=MaxAdContentRating.G});
            initialized=true;MobileAds.Initialize(status=>Main(()=>{if(status==null){initialized=false;return;}sdkReady=true;LoadInterstitial();LoadReward(0);RefreshBanner();}));
        }
        public void ShowPrivacyOptions(Action<string> done)
        {
            if(busy){done?.Invoke("Please close the current ad first.");return;}
            if(!PrivacyRequired){done?.Invoke("No privacy form is required right now.");return;}
            BeginFullScreen();ConsentForm.ShowPrivacyOptionsForm(error=>Main(()=>{
                banner?.Destroy();banner=null;bannerVisible=false;interstitial?.Destroy();interstitial=null;
                for(int i=0;i<1;i++){rewards[i]?.Destroy();rewards[i]=null;}
                initialized=sdkReady=false;EndFullScreen();InitializeIfAllowed();done?.Invoke(error==null?"Privacy choices updated.":"Privacy form is unavailable. Please try again.");
            }));
        }
        void Update()
        {
            while(callbacks.TryDequeue(out var action))action();
#if !UNITY_EDITOR && (UNITY_ANDROID || UNITY_IOS)
            if(!QueensAdPolicy.Eligible(CurrentLevel))return;
            if(!initialized){if(!initializing&&Time.unscaledTime>=consentRetry)GatherConsent();return;}
            if(!sdkReady||!ConsentInformation.CanRequestAds())return;
            if(interstitial!=null&&Time.unscaledTime-interstitialLoaded>3300){interstitial.Destroy();interstitial=null;}
            if(interstitial==null&&!loadingInterstitial&&Time.unscaledTime>=interstitialRetry)LoadInterstitial();
            for(int i=0;i<1;i++){if(rewards[i]!=null&&Time.unscaledTime-rewardLoaded[i]>3300){rewards[i].Destroy();rewards[i]=null;}if(rewards[i]==null&&!loadingReward[i]&&Time.unscaledTime>=rewardRetry[i])LoadReward(i);}
            if(wantsBanner&&!busy&&(banner==null||bannerWidth!=Screen.width)&&Time.unscaledTime>=bannerRetry)RefreshBanner();
#endif
        }
        public void SetBanner(bool visible){visible=visible&&QueensAdPolicy.Eligible(CurrentLevel);if(wantsBanner==visible)return;wantsBanner=visible;RefreshBanner();}
        void RefreshBanner()
        {
#if UNITY_EDITOR
            bannerVisible=wantsBanner;bannerPixels=Screen.height*.075f;Changed?.Invoke();return;
#else
            if(!wantsBanner||busy){banner?.Hide();bannerVisible=false;Changed?.Invoke();return;}
            if(!sdkReady||!ConsentInformation.CanRequestAds())return;
            if(banner!=null&&bannerWidth==Screen.width){banner.Show();bannerVisible=true;Changed?.Invoke();return;}
            banner?.Destroy();bannerWidth=Screen.width;
            var size=AdSize.GetCurrentOrientationAnchoredAdaptiveBannerAdSizeWithWidth(AdSize.FullWidth);
            banner=new BannerView(settings.Unit(0),size,AdPosition.Top);var current=banner;
            current.OnBannerAdLoaded+=()=>Main(()=>{if(banner!=current)return;bannerPixels=current.GetHeightInPixels();bannerVisible=wantsBanner&&!busy;if(!bannerVisible)current.Hide();Changed?.Invoke();});
            current.OnBannerAdLoadFailed+=error=>Main(()=>{if(banner!=current)return;current.Destroy();banner=null;bannerVisible=false;bannerRetry=Time.unscaledTime+60;Changed?.Invoke();});
            current.OnAdFullScreenContentOpened+=()=>Main(BeginFullScreen);
            current.OnAdFullScreenContentClosed+=()=>Main(EndFullScreen);
            current.LoadAd(new AdRequest());
#endif
        }
        void LoadInterstitial()
        {
            if(loadingInterstitial||!sdkReady||!ConsentInformation.CanRequestAds()||!QueensAdPolicy.Eligible(CurrentLevel))return;loadingInterstitial=true;
            InterstitialAd.Load(settings.Unit(1),new AdRequest(),(ad,error)=>Main(()=>{loadingInterstitial=false;interstitialRetry=Time.unscaledTime+60;if(error!=null||ad==null){ad?.Destroy();return;}interstitial=ad;interstitialLoaded=Time.unscaledTime;}));
        }
        void LoadReward(int slot)
        {
            if(loadingReward[slot]||!sdkReady||!ConsentInformation.CanRequestAds()||!QueensAdPolicy.Eligible(CurrentLevel))return;loadingReward[slot]=true;
            RewardedAd.Load(settings.Unit(2),new AdRequest(),(ad,error)=>Main(()=>{loadingReward[slot]=false;rewardRetry[slot]=Time.unscaledTime+60;if(error!=null||ad==null){ad?.Destroy();return;}rewards[slot]=ad;rewardLoaded[slot]=Time.unscaledTime;Changed?.Invoke();}));
        }
        public bool RewardReady(RewardPlacement placement)
        {
#if UNITY_EDITOR
            return QueensAdPolicy.Eligible(CurrentLevel)&&!busy&&!SimulateUnavailable;
#else
            return QueensAdPolicy.Eligible(CurrentLevel)&&!busy&&sdkReady&&ConsentInformation.CanRequestAds()&&rewards[(int)placement]!=null&&rewards[(int)placement].CanShowAd();
#endif
        }
        public bool ShowReward(RewardPlacement placement,Action<bool> done)
        {
            if(!RewardReady(placement))return false;
            bool granted=false,finished=false;
            Action grant=()=>{if(granted)return;granted=true;QueensHintWallet.GrantReward();Changed?.Invoke();};
            Action finish=()=>{if(finished)return;finished=true;lastRewardAt=Time.unscaledTime;LastFullscreenAt=Time.realtimeSinceStartupAsDouble;EndFullScreen();done?.Invoke(granted);};
            BeginFullScreen();
#if UNITY_EDITOR
            editorReward=earned=>{if(earned)grant();finish();};
#else
            int slot=(int)placement;var ad=rewards[slot];rewards[slot]=null;
            ad.OnAdFullScreenContentClosed+=()=>Main(()=>{finish();ad.Destroy();LoadReward(slot);});
            ad.OnAdFullScreenContentFailed+=error=>Main(()=>{finish();ad.Destroy();LoadReward(slot);});
            ad.Show(reward=>Main(grant));
#endif
            return true;
        }
        public void ShowCompletion(int level,Action closed)
        {
            if(level!=CurrentLevel||!QueensAdPolicy.CanShowCompletion(level,busy,true,Time.realtimeSinceStartupAsDouble,LastFullscreenAt,false)){closed?.Invoke();return;}
#if UNITY_EDITOR
            if(SimulateUnavailable){closed?.Invoke();return;}BeginFullScreen();editorInterstitial=true;editorClosed=()=>{LastFullscreenAt=Time.realtimeSinceStartupAsDouble;closed?.Invoke();};
#else
            if(!sdkReady||!ConsentInformation.CanRequestAds()||interstitial==null||!interstitial.CanShowAd()){closed?.Invoke();return;}
            var ad=interstitial;interstitial=null;bool finished=false;BeginFullScreen();
            Action finish=()=>{if(finished)return;finished=true;LastFullscreenAt=Time.realtimeSinceStartupAsDouble;EndFullScreen();ad.Destroy();LoadInterstitial();closed?.Invoke();};
            ad.OnAdFullScreenContentClosed+=()=>Main(finish);ad.OnAdFullScreenContentFailed+=error=>Main(finish);ad.Show();
#endif
        }
        void BeginFullScreen(){if(busy)return;busy=true;oldAudioPause=AudioListener.pause;AudioListener.pause=true;banner?.Hide();Changed?.Invoke();}
        void EndFullScreen(){busy=false;AudioListener.pause=oldAudioPause;RefreshBanner();Changed?.Invoke();}
#if UNITY_EDITOR
        public void FinishEditorAd(bool earned){var reward=editorReward;var closed=editorClosed;editorReward=null;editorClosed=null;editorInterstitial=false;if(reward!=null)reward(earned);else if(busy){EndFullScreen();closed?.Invoke();}}
        void OnGUI()
        {
            if(!busy)return;
            GUI.Box(new Rect(0,0,Screen.width,Screen.height),"");
            GUILayout.BeginArea(new Rect(Screen.width/2-220,Screen.height/2-110,440,220),GUI.skin.box);
            GUILayout.Label(editorInterstitial?"TEST INTERSTITIAL":"TEST REWARDED AD");GUILayout.Label("Editor simulation. No real ad impression or revenue.");
            if(editorReward!=null&&GUILayout.Button("Complete test ad and earn reward",GUILayout.Height(48)))FinishEditorAd(true);
            if(GUILayout.Button(editorInterstitial?"Close test ad":"Close without reward",GUILayout.Height(48)))FinishEditorAd(false);
            GUILayout.EndArea();
        }
#endif
        void OnDestroy(){banner?.Destroy();interstitial?.Destroy();foreach(var ad in rewards)ad?.Destroy();if(busy)AudioListener.pause=oldAudioPause;if(instance==this)instance=null;}
    }
}
