using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using GoogleMobileAds.Api;
using System;
using UnityEngine.SceneManagement;

public class Ads : MonoBehaviour
{
    private BannerView banner;
    private InterstitialAd interstitial;
    private RewardedAd rewardedAd, rewardedAdinLS;
    public static Ads Instance = null;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        MobileAds.Initialize(InitializationStatus => { });
        //RequestBanner();
    }

    public void RequestBanner()
    {
#if UNITY_ANDROID
        string adUnitId = "ca-app-pub-7436108291482034/5947895553";
#elif UNITY_IPHONE
            string adUnitId = "ca-app-pub-3940256099942544/2934735716";
#else
            string adUnitId = "unexpected_platform";
#endif
        AdSize adaptiveSize =
        AdSize.GetPortraitAnchoredAdaptiveBannerAdSizeWithWidth(AdSize.FullWidth);

        this.banner = new BannerView(adUnitId, adaptiveSize, AdPosition.Bottom);

        // Create an empty ad request.
        AdRequest request = new AdRequest.Builder().Build();

        // Load the banner with the request.
        this.banner.LoadAd(request);
    }

    public void DestroyBanner()
    {
        banner.Destroy();
    }

    public void RequestInterstitial()
    {
        if (Spawner.difficultyStep > 0)
        {
#if UNITY_ANDROID
            string adUnitId = "ca-app-pub-7436108291482034/4042404056";
#elif UNITY_IPHONE
        string adUnitId = "ca-app-pub-3940256099942544/4411468910";
#else
        string adUnitId = "unexpected_platform";
#endif
            // Initialize an InterstitialAd.
            this.interstitial = new InterstitialAd(adUnitId);
            // Create an empty ad request.
            AdRequest request = new AdRequest.Builder().Build();
            // Load the interstitial with the request.
            this.interstitial.LoadAd(request);

            // Called when an ad request has successfully loaded.
            this.interstitial.OnAdLoaded += Interstitial_OnAdLoaded;
        }
    }

    private void Interstitial_OnAdLoaded(object sender, System.EventArgs e)
    {
        interstitial.Show();
    }

    public void CreateAndLoadRewardedAd()
    {
#if UNITY_ANDROID
        string adUnitId = "ca-app-pub-7436108291482034/6351220230";
#elif UNITY_IPHONE
            string adUnitId = "ca-app-pub-3940256099942544/1712485313";
#else
            string adUnitId = "unexpected_platform";
#endif

        this.rewardedAd = new RewardedAd(adUnitId);

        this.rewardedAd.OnAdLoaded += RewardedAd_OnAdLoaded; 
        this.rewardedAd.OnUserEarnedReward += RewardedAd_OnUserEarnedReward;
        this.rewardedAd.OnAdClosed += RewardedAd_OnAdClosed;

        // Create an empty ad request.
        AdRequest request = new AdRequest.Builder().Build();
        // Load the rewarded ad with the request.
        this.rewardedAd.LoadAd(request);
    }

    private void RewardedAd_OnAdClosed(object sender, System.EventArgs e)
    {
        //after close thw ad
        AutoSelect.Instance.closeRewardAd();
    }

    private void RewardedAd_OnUserEarnedReward(object sender, Reward e)
    {
        //reward user
        AutoSelect.Instance.RewardsAfterVideo();
    }

    private void RewardedAd_OnAdLoaded(object sender, System.EventArgs e)
    {
        rewardedAd.Show();
    }

    public void CreateAndLoadRewardedAdinLS()
    {
#if UNITY_ANDROID
        string adUnitId = "ca-app-pub-7436108291482034/8478690123";
#elif UNITY_IPHONE
            string adUnitId = "ca-app-pub-3940256099942544/1712485313";
#else
            string adUnitId = "unexpected_platform";
#endif

        this.rewardedAdinLS = new RewardedAd(adUnitId);

        this.rewardedAdinLS.OnAdLoaded += RewardedAd_OnAdLoadedinLS; 
        this.rewardedAdinLS.OnUserEarnedReward += RewardedAd_OnUserEarnedRewardinLS;
        this.rewardedAdinLS.OnAdClosed += RewardedAd_OnAdClosedinLS;

        // Create an empty ad request.
        AdRequest request = new AdRequest.Builder().Build();
        // Load the rewarded ad with the request.
        this.rewardedAdinLS.LoadAd(request);
    }

    private void RewardedAd_OnAdClosedinLS(object sender, System.EventArgs e)
    {
        //after close thw ad
        SceneManager.LoadScene("EndlessMode");
    }

    private void RewardedAd_OnUserEarnedRewardinLS(object sender, Reward e)
    {
        //reward user
        LevelsGallery.multyLives = true;
    }

    private void RewardedAd_OnAdLoadedinLS(object sender, System.EventArgs e)
    {
        rewardedAdinLS.Show();
    }
}
