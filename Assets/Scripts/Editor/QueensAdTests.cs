using System;
using System.IO;
using UnityEditor;
using UnityEngine;
namespace Queens.Editor
{
    public static class QueensAdTests
    {
        [MenuItem("Tools/Queens/Validate Ads")]
        public static void Run()
        {
            int checks=0;Action<bool,string> check=(ok,why)=>{checks++;if(!ok)throw new Exception(why);};
            bool existed=PlayerPrefs.HasKey(QueensHintWallet.Key);int original=QueensHintWallet.Credits;
            var ads=QueensAds.Instance;
            try
            {
                PlayerPrefs.SetInt(QueensHintWallet.Key,0);
                for(int level=0;level<5;level++)
                {
                    ads.Enter(level);check(!QueensAdPolicy.Eligible(level)&&ads.BannerReservedPixels==0,"No banner below Level 5 or on home.");
                    check(!ads.RewardReady(RewardPlacement.Hint),"No rewarded ad below Level 5.");
                    check(!QueensAdPolicy.CanShowCompletion(level,false,true,500,0,false),"No completion ad below Level 5.");
                    check(QueensHintWallet.TrySpend(level)&&QueensHintWallet.Credits==0,"Free early hints.");
                }
                ads.Enter(5);check(ads.BannerReservedPixels>0,"Banner begins at Level 5 in editor.");
                check(!QueensHintWallet.TrySpend(5),"No paid hint without credits.");
                check(QueensAdPolicy.CanShowCompletion(5,false,true,120,0,false),"Gap permits exactly 120 seconds.");
                check(!QueensAdPolicy.CanShowCompletion(5,false,true,119.9,0,false),"No ad before cooldown.");
                check(!QueensAdPolicy.CanShowCompletion(5,true,true,500,0,false),"No stacked fullscreen ads.");
                check(!QueensAdPolicy.CanShowCompletion(5,false,false,500,0,false),"No-fill never blocks completion.");
                check(!QueensAdPolicy.CanShowCompletion(5,false,true,500,0,true),"Duplicate completion does not show again.");
                ads.SimulateUnavailable=true;check(!ads.ShowReward(RewardPlacement.Hint,null),"Unavailable reward fails without credits.");
                ads.SimulateUnavailable=false;bool earned=false;
                check(ads.ShowReward(RewardPlacement.Hint,value=>earned=value),"Voluntary reward starts.");
                ads.FinishEditorAd(false);check(!earned&&QueensHintWallet.Credits==0,"Early close gives nothing.");
                check(ads.ShowReward(RewardPlacement.Hint,value=>earned=value),"Second reward starts.");
                ads.FinishEditorAd(true);ads.FinishEditorAd(true);
                check(earned&&QueensHintWallet.Credits==3,"Exactly 3 credits, even with duplicate finish.");
                check(QueensHintWallet.TrySpend(5)&&QueensHintWallet.Credits==2,"New hint spends one credit.");
                check(PlayerPrefs.GetInt(QueensHintWallet.Key)==2,"Balance persisted.");
                check(!QueensAdPolicy.CanShowCompletion(5,false,true,ads.LastFullscreenAt+119,ads.LastFullscreenAt,false),"Reward also starts fullscreen cooldown.");
                typeof(QueensAds).GetProperty("LastFullscreenAt").SetValue(ads,-999d);
                int closed=0;ads.ShowCompletion(4,()=>closed++);
                check(!ads.Busy&&closed==1,"Actual early-level completion bypasses ads.");
                ads.SimulateUnavailable=true;ads.ShowCompletion(5,()=>closed++);
                check(!ads.Busy&&closed==2,"Actual no-fill completes immediately.");
                ads.SimulateUnavailable=false;ads.ShowCompletion(5,()=>closed++);
                check(ads.Busy&&ads.BannerReservedPixels==0,"Completion displays fullscreen and hides banner.");
                ads.FinishEditorAd(false);ads.FinishEditorAd(false);
                check(!ads.Busy&&closed==3,"Interstitial close completes once and restores input.");
                ads.ShowCompletion(5,()=>closed++);
                check(!ads.Busy&&closed==4,"Actual immediate repeat is skipped by cooldown.");
                ads.Enter(1);check(ads.BannerReservedPixels==0,"Replay tutorial hides banner.");
                var config=QueensAdsConfig.Load();check(!config.useTestAds,"Android release ads enabled as requested.");
                check(config.ResolveUnit(0,false,false)=="ca-app-pub-8011674951494696/3447145123","Android production banner configured.");
                check(config.ResolveUnit(1,false,false)=="ca-app-pub-8011674951494696/3223783841","Android production interstitial configured.");
                check(config.ResolveUnit(2,false,false)=="ca-app-pub-8011674951494696/9593751078","Android production reward configured.");
                for(int p=0;p<3;p++)check(config.ResolveUnit(p,false,true).StartsWith("ca-app-pub-3940256099942544/"),"Development builds never use live units.");
                check(config.ResolveUnit(0,true,false).StartsWith("ca-app-pub-3940256099942544/"),"iOS remains on tests without production IDs.");
                for(int p=0;p<3;p++)check(config.Unit(p).StartsWith("ca-app-pub-3940256099942544/"),"Only Google test units selected.");
                File.WriteAllText("Docs/ad-validation-results.txt","PASS: "+checks+" ad checks. Level-5 eligibility, free early hints, 120-second gap, no-fill/cancellation, reward deduplication, persisted credits, and production/test ID routing validated in editor.\n");
            }
            finally
            {
                if(ads.Busy)ads.FinishEditorAd(false);ads.SimulateUnavailable=false;ads.Enter(0);
                if(existed)PlayerPrefs.SetInt(QueensHintWallet.Key,original);else PlayerPrefs.DeleteKey(QueensHintWallet.Key);PlayerPrefs.Save();
            }
        }
    }
}
