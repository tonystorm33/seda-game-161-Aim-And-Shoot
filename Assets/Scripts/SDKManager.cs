using AnyThinkAds.Api;
//using Facebook.Unity;
using GameAnalyticsSDK;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Networking;

public class SDKManager : SingletonAutoMono<SDKManager>
{
    public bool IsInit = false;
    public static bool GAIsInit = false;
    public static UnityAction successCallback;
    bool isSuccessCallback, isPlayFail = false;
    public static bool isCanPlayAd = false;

    [HideInInspector] public float aimInterstitialAdTime = 30;
    [HideInInspector] public float InterstitialAdTime = 0;
    [HideInInspector] public float aimInterstitialAdTime_Interval = 60;
    private bool readyToShowInterstitialAd = false;
    public bool canShowShowInterstitialAd = false;
    private float interstitialAdTamp = 0;
    public static string appId = "h6899980b70fb4";
    public static string appKey = "a4f0a3260213a932be642356e6a5b884e";
    public static string mPlacementId_rewardvideo_all = "n6899981be11bc";
    public static string mPlacementId_interstitial_all = "n689998298339f";
    private bool isShowAd = false;

    public void ShowRewardAd(UnityAction act)
    {
#if UNITY_EDITOR
        act?.Invoke();
#endif
        successCallback -= successCallback;
        successCallback += act;
        if (ATRewardedAutoVideo.Instance.autoLoadRewardedVideoReadyForPlacementID(mPlacementId_rewardvideo_all))
            ATRewardedAutoVideo.Instance.showAutoAd(mPlacementId_rewardvideo_all);
        else
        {
            ToastManager.Show(Messages.NO_ADS);
        }
    }

    public void ShowInterstitialVideo(UnityAction act)
    {
        if (InterstitialAdTime > aimInterstitialAdTime && GameManager.instance.curLevel > 1)
        {
            GALogInterstitial("GALogInterstitial");
            bool isReady = ATInterstitialAutoAd.Instance.autoLoadInterstitialAdReadyForPlacementID(mPlacementId_interstitial_all);
            if (!isReady)
            {
                //ToastManager.Show(Messages.NO_ADS);
                act?.Invoke();
            }
            else
            {
                successCallback -= successCallback;
                successCallback += act;
                ATInterstitialAutoAd.Instance.showAutoAd(mPlacementId_interstitial_all);
                InterstitialAdTime = 0;
            }
        }
        else
        {
            act?.Invoke();
        }
    }
    private void Start()
    {
        if (!IsInit)
            Init();
        DontDestroyOnLoad(gameObject);
    }

    public void Init()
    {
        //设置开启Debug日志（强烈建议测试阶段开启，方便排查问题）
        //ATSDKAPI.setLogDebug(true);
        if (IsInit) return;
        GAInit();
        //FBInit();
        ////（可选配置）设置渠道的信息，开发者可以通过该渠道信息在后台来区分看各个渠道的广告数据
        ////注意：如果有使用initCustomMap()方法，必须在initCustomMap()方法之后调用此方法
        //ATSDKAPI.setChannel("unity3d_test_channel");

        ////（可选配置）设置子渠道的信息，开发者可以通过该渠道信息在后台来区分看各个渠道的子渠道广告数据
        ////注意：如果有使用initCustomMap()方法，必须在initCustomMap()方法之后调用此方法
        //ATSDKAPI.setSubChannel("unity3d_test_subchannel");

        //设置开启Debug日志（强烈建议测试阶段开启，方便排查问题）
        //ATSDKAPI.setLogDebug(true);
        GetGDPR();
        //（必须配置）SDK的初始化
        TopOnSdkInit();
        addAutoLoadAdPlacementID();
        addAutoLoadInterstitialAdPlacementID();

        IsInit = true;
    }


    private class GetLocationListener : ATGetUserLocationListener
    {
        public void didGetUserLocation(int location)
        {
            //Debug.Log("Developer callback didGetUserLocation(): " + location);
            if (location == ATSDKAPI.kATUserLocationInEU && ATSDKAPI.getGDPRLevel() == ATSDKAPI.UNKNOWN)
            {
                ATSDKAPI.showGDPRAuth();
            }
        }
    }

    private class GetDismissListener : ATConsentDismissListener
    {
        public void onConsentDismiss()
        {

        }
    }

    public static void GetGDPR()
    {
        ATSDKAPI.getUserLocation(new GetLocationListener());
    }

    public static void TopOnSdkInit()
    {
        ATSDKAPI.showGDPRConsentDialog(new GetDismissListener());
        ATSDKAPI.initSDK(appId, appKey);//Use your own app_id & app_key here
    }
    private void Update()
    {
        if (isSuccessCallback)
        {
            isSuccessCallback = false;

            if (null != successCallback)
            {
                successCallback.Invoke();
                successCallback -= successCallback;
            }
        }
        if (GameManager.instance != null)
        {
            if (GameManager.instance.curLevel > 1 && InterstitialAdTime < aimInterstitialAdTime)
            {
                InterstitialAdTime += Time.deltaTime;
            }
        }
        if (!readyToShowInterstitialAd && !isShowAd)
        {
            interstitialAdTamp += Time.deltaTime;
            if (interstitialAdTamp >= aimInterstitialAdTime_Interval)
            {
                interstitialAdTamp = 0;
                readyToShowInterstitialAd = true;
            }
        }
        if (canShowShowInterstitialAd && readyToShowInterstitialAd)
        {
            isShowAd = true;
            readyToShowInterstitialAd = false;
            ShowInterstitialVideo(() => {
                isShowAd = false;
                //Debug.LogError("ShowInterstitialAd");
            });
        }
    }
    public void addAutoLoadAdPlacementID()
    {
        ATRewardedAutoVideo.Instance.client.onAdLoadEvent += OnAdLoad;
        ATRewardedAutoVideo.Instance.client.onAdLoadFailureEvent += OnAdLoadFail;
        //ATRewardedAutoVideo.Instance.client.onAdVideoStartEvent += onAdVideoStartEvent;
        //ATRewardedAutoVideo.Instance.client.onAdVideoEndEvent += onAdVideoEndEvent;
        //ATRewardedAutoVideo.Instance.client.onAdVideoFailureEvent += onAdVideoPlayFail;
        //ATRewardedAutoVideo.Instance.client.onAdClickEvent += onAdClick;
        ATRewardedAutoVideo.Instance.client.onRewardEvent += OnReward;
        //ATRewardedAutoVideo.Instance.client.onAdVideoCloseEvent += onAdVideoClosedEvent;


        string[] jsonList = { mPlacementId_rewardvideo_all };
        ATRewardedAutoVideo.Instance.addAutoLoadAdPlacementID(jsonList);
    }
    public void addAutoLoadInterstitialAdPlacementID()
    {
        ATInterstitialAutoAd.Instance.client.onAdLoadEvent += OnAdInterstitialLoad;
        ATInterstitialAutoAd.Instance.client.onAdLoadFailureEvent += OnAdLoadInterstitialFail;
        //ATInterstitialAutoAd.Instance.client.onAdShowEvent += onShow;
        //ATInterstitialAutoAd.Instance.client.onAdClickEvent += onAdClick;
        ATInterstitialAutoAd.Instance.client.onAdCloseEvent += onAdClose;
        //ATInterstitialAutoAd.Instance.client.onAdShowFailureEvent += onAdShowFail;
        //ATInterstitialAutoAd.Instance.client.onAdVideoStartEvent += startVideoPlayback;
        //ATInterstitialAutoAd.Instance.client.onAdVideoEndEvent += EndVideoPlayback;
        //ATInterstitialAutoAd.Instance.client.onAdVideoFailureEvent += failVideoPlayback;

        string[] jsonList = { mPlacementId_interstitial_all };

        ATInterstitialAutoAd.Instance.addAutoLoadAdPlacementID(jsonList);
    }

    private void EndVideoPlayback(object sender, ATAdEventArgs e)
    {
        GALogInterstitialOnClick("GALogInterstitialOnClick");
        isSuccessCallback = true;
    }

    private void onAdClose(object sender, ATAdEventArgs e)
    {
        GALogInterstitialOnClick("GALogInterstitialOnClick");
        isSuccessCallback = true;
    }
    private void OnAdLoadInterstitialFail(object sender, ATAdErrorEventArgs e)
    {
        Debug.LogFormat("Developer callback onInterstitialAdLoadFail :{0} --erg.code:{1} --msg:{2}", e.placementId, e.errorCode, e.errorMessage);
    }

    private void OnAdInterstitialLoad(object sender, ATAdEventArgs e)
    {
        Debug.Log("Developer callback onInterstitialAdLoad :" + e.placementId);
    }

    private void OnReward(object sender, ATAdEventArgs e)
    {
        GALogRewardAdRewardReceived("GALogOnReward");
        isSuccessCallback = true;
    }

    private void OnAdLoadFail(object sender, ATAdErrorEventArgs e)
    {
        Debug.LogFormat("Ad loadFail ,placementId:{0}", e.placementId);
    }

    private void OnAdLoad(object sender, ATAdEventArgs e)
    {
        Debug.LogFormat("Ad is on loading ,placementId:{0}", e.placementId);
    }

    public void ClearSuccessCallback()
    {
        successCallback -= successCallback;
    }

    #region GameAnalyticsSDK

    /// <summary>
    /// 初始 GameAnalyticsSDK
    /// </summary>
    public static void GAInit()
    {
        GAIsInit = true;
        GameAnalytics.Initialize();
        //

    }
    public static void GALogRewardAdOnClick(string placement, string sdkName = "Topon")
    {
        GameAnalytics.NewAdEvent(GAAdAction.Clicked, GAAdType.RewardedVideo, sdkName, placement);
    }

    public static void GALogRewardAdRewardReceived(string placement, string sdkName = "Topon")
    {
        GameAnalytics.NewAdEvent(GAAdAction.RewardReceived, GAAdType.RewardedVideo, sdkName, placement);
    }

    public static void GALogInterstitial(string placement, string sdkName = "Topon")
    {
        GameAnalytics.NewAdEvent(GAAdAction.Show, GAAdType.Interstitial, sdkName, placement);
    }
    public static void GALogInterstitialOnClick(string placement, string sdkName = "Topon")
    {
        GameAnalytics.NewAdEvent(GAAdAction.Clicked, GAAdType.Interstitial, sdkName, placement);
    }


    public static void GALogComplete(string curLevel)
    {
        GameAnalytics.NewProgressionEvent(GAProgressionStatus.Complete, curLevel);
    }
    public static void GALogFail(string curLevel)
    {
        GameAnalytics.NewProgressionEvent(GAProgressionStatus.Fail, curLevel);
    }
    #endregion

    //public static void FBInit()
    //{
    //    if (!FB.IsInitialized)
    //    {
    //        FB.Init(InitCallback);
    //    }
    //    else
    //    {
    //        FB.ActivateApp();
    //    }

    //}

    //public static void InitCallback()
    //{
    //    if (FB.IsInitialized)
    //    {
    //        FB.ActivateApp();
    //        //禁用facebook的自动记录的事件，这是adjust内购需求，避免重复记录
    //        FB.Mobile.SetAutoLogAppEventsEnabled(false);
    //    }
    //    else
    //    {
    //        Debug.Log("Failed to Initialize the Facebook SDK");
    //    }
    //}
}