using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections.Generic;
using System.Linq;
namespace Queens.Editor
{
    public static class QueensAdTests
    {
        static void ClickEditorButton(QueensAds ads,string name,Action<bool,string> check)
        {
            var button=UnityEngine.Object.FindObjectsByType<Button>(FindObjectsSortMode.None).Single(b=>b.name==name);
            var canvas=button.GetComponentInParent<Canvas>();
            check(canvas.renderMode==RenderMode.ScreenSpaceOverlay&&canvas.GetComponent<GraphicRaycaster>()!=null,
                "Editor ad uses touch-compatible Unity UI.");
            var events=new GameObject("Ad touch validation",typeof(EventSystem));
            var cameraObject=new GameObject("Ad validation camera",typeof(Camera));
            var camera=cameraObject.GetComponent<Camera>();
            var render=new RenderTexture(Screen.width,Screen.height,24);
            var raycaster=canvas.GetComponent<GraphicRaycaster>();
            try
            {
                // Batch-mode edit tests have no Game View render to assign graphic depths.
                // Render this same UI through a camera before testing its raycast and click.
                camera.targetTexture=render;camera.orthographic=true;camera.orthographicSize=Screen.height/2f;
                camera.transform.position=new Vector3(0,0,-10);canvas.renderMode=RenderMode.ScreenSpaceCamera;
                canvas.worldCamera=camera;canvas.planeDistance=1;Canvas.ForceUpdateCanvases();camera.Render();
                var system=events.GetComponent<EventSystem>();
                var pointer=new PointerEventData(system){pointerId=17,button=PointerEventData.InputButton.Left,
                    position=RectTransformUtility.WorldToScreenPoint(camera,button.transform.position)};
                var hits=new List<RaycastResult>();raycaster.Raycast(pointer,hits);
                check(hits.Count>0&&hits[0].gameObject==button.gameObject,"Ad button receives the topmost UI raycast. Position="+pointer.position+", canvas="+canvas.GetComponent<RectTransform>().rect+", depth="+button.GetComponent<Image>().depth+", graphics="+GraphicRegistry.GetRaycastableGraphicsForCanvas(canvas).Count+", hits="+string.Join(",",hits.Select(h=>h.gameObject.name)));
                ExecuteEvents.Execute(button.gameObject,pointer,ExecuteEvents.pointerDownHandler);
                ExecuteEvents.Execute(button.gameObject,pointer,ExecuteEvents.pointerUpHandler);
                ExecuteEvents.Execute(button.gameObject,pointer,ExecuteEvents.pointerClickHandler);
                check(!canvas.gameObject.activeSelf&&!ads.Busy,"UI click closes ad overlay and restores gameplay input.");
            }
            finally
            {
                canvas.renderMode=RenderMode.ScreenSpaceOverlay;canvas.worldCamera=null;
                camera.targetTexture=null;render.Release();UnityEngine.Object.DestroyImmediate(render);
                UnityEngine.Object.DestroyImmediate(cameraObject);UnityEngine.Object.DestroyImmediate(events);
            }
        }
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
                    ads.Enter(level);check(!QueensAdPolicy.Eligible(level)&&(level==0?ads.BannerReservedPixels==0:ads.BannerReservedPixels>0),"Home has no banner; playable levels show banners from Level 1.");
                    check(!ads.RewardReady(RewardPlacement.Hint),"No rewarded ad below Level 5.");
                    check(!QueensAdPolicy.CanShowCompletion(level,false,true,500,0,false),"No completion ad before Level 6.");
                    check(QueensHintWallet.TrySpend(level)&&QueensHintWallet.Credits==0,"Free early hints.");
                }
                ads.Enter(5);check(ads.BannerReservedPixels>0,"Banner remains visible at Level 5.");
                check(!QueensHintWallet.TrySpend(5),"No paid hint without credits.");
                check(QueensAdPolicy.CanShowCompletion(6,false,true,60,0,false),"Gap permits exactly 60 seconds.");
                check(!QueensAdPolicy.CanShowCompletion(6,false,true,59.9,0,false),"No ad before cooldown.");
                check(!QueensAdPolicy.CanShowCompletion(6,true,true,500,0,false),"No stacked fullscreen ads.");
                check(!QueensAdPolicy.CanShowCompletion(6,false,false,500,0,false),"No-fill never blocks completion.");
                check(!QueensAdPolicy.CanShowCompletion(6,false,true,500,0,true),"Duplicate completion does not show again.");
                ads.SimulateUnavailable=true;check(!ads.ShowReward(RewardPlacement.Hint,null),"Unavailable reward fails without credits.");
                ads.SimulateUnavailable=false;bool earned=false;
                check(ads.ShowReward(RewardPlacement.Hint,value=>earned=value),"Voluntary reward starts.");
                ClickEditorButton(ads,"Close test ad button",check);check(!earned&&QueensHintWallet.Credits==0,"Early close gives nothing.");
                check(ads.ShowReward(RewardPlacement.Hint,value=>earned=value),"Second reward starts.");
                ClickEditorButton(ads,"Complete test ad and earn reward button",check);ads.FinishEditorAd(true);
                check(earned&&QueensHintWallet.Credits==3,"Exactly 3 credits, even with duplicate finish.");
                check(QueensHintWallet.TrySpend(5)&&QueensHintWallet.Credits==2,"New hint spends one credit.");
                check(PlayerPrefs.GetInt(QueensHintWallet.Key)==2,"Balance persisted.");
                check(!QueensAdPolicy.CanShowCompletion(6,false,true,ads.LastFullscreenAt+59,ads.LastFullscreenAt,false),"Reward also starts fullscreen cooldown.");
                typeof(QueensAds).GetProperty("LastFullscreenAt").SetValue(ads,-999d);
                int closed=0;ads.ShowCompletion(5,()=>closed++);
                check(!ads.Busy&&closed==1,"Actual early-level completion bypasses ads.");
                ads.Enter(6);ads.SimulateUnavailable=true;ads.ShowCompletion(6,()=>closed++);
                check(!ads.Busy&&closed==2,"Actual no-fill completes immediately.");
                ads.SimulateUnavailable=false;ads.ShowCompletion(6,()=>closed++);
                check(ads.Busy&&ads.BannerReservedPixels==0,"Completion displays fullscreen and hides banner.");
                ClickEditorButton(ads,"Close test ad button",check);ads.FinishEditorAd(false);
                check(!ads.Busy&&closed==3,"Interstitial UI close completes once and restores input.");
                ads.ShowCompletion(6,()=>closed++);
                check(!ads.Busy&&closed==4,"Actual immediate repeat is skipped by cooldown.");
                ads.Enter(1);check(ads.BannerReservedPixels>0,"Replay tutorial keeps its banner.");
                ads.Enter(0);check(ads.BannerReservedPixels==0,"Home hides banners.");
                var config=QueensAdsConfig.Load();check(!config.useTestAds,"Android release ads enabled as requested.");
                check(config.ResolveUnit(0,false,false)=="ca-app-pub-8011674951494696/3447145123","Android production banner configured.");
                check(config.ResolveUnit(1,false,false)=="ca-app-pub-8011674951494696/3223783841","Android production interstitial configured.");
                check(config.ResolveUnit(2,false,false)=="ca-app-pub-8011674951494696/9593751078","Android production reward configured.");
                for(int p=0;p<3;p++)check(config.ResolveUnit(p,false,true).StartsWith("ca-app-pub-3940256099942544/"),"Development builds never use live units.");
                check(config.ResolveUnit(0,true,false)==(config.iosUseTestAds?"ca-app-pub-3940256099942544/2435281174":config.iosBanner),"iOS release respects its configured production/test mode.");
                for(int p=0;p<3;p++)check(config.Unit(p).StartsWith("ca-app-pub-3940256099942544/"),"Only Google test units selected.");
                File.WriteAllText("Docs/ad-validation-results.txt","PASS: "+checks+" ad checks. Simulator-compatible UI button raycasts/clicks, level-1 banners, level-6 completion eligibility, level-5 rewards, free early hints, 60-second gap, no-fill/cancellation, reward deduplication, persisted credits, and production/test ID routing validated in editor.\n");
            }
            finally
            {
                if(ads.Busy)ads.FinishEditorAd(false);ads.SimulateUnavailable=false;ads.Enter(0);
                if(existed)PlayerPrefs.SetInt(QueensHintWallet.Key,original);else PlayerPrefs.DeleteKey(QueensHintWallet.Key);PlayerPrefs.Save();
            }
        }
    }
}
