using GoogleMobileAds.Api;
using GoogleMobileAds.Common;
using UnityEngine;

public class Ads : MonoBehaviour
{
    public static Ads I;

#if UNITY_ANDROID
    const string RewardedId = "ca-app-pub-3940256099942544/5224354917";
    const string InterId    = "ca-app-pub-3940256099942544/1033173712";
    const string BannerId   = "ca-app-pub-3940256099942544/6300978111";
#else
    const string RewardedId = "ca-app-pub-3940256099942544/1712485313";
    const string InterId    = "ca-app-pub-3940256099942544/4411468910";
    const string BannerId   = "ca-app-pub-3940256099942544/2934735716";
#endif

    const float InterCooldown = 180f;  

    RewardedAd rewarded;
    InterstitialAd inter;
    BannerView banner;
    float lastFullScreenAd = -999f;     
    bool initialized;
    bool bannerWanted;                 

    void Awake()
    {
        if (I != null) { Destroy(gameObject); return; }
        I = this;
        DontDestroyOnLoad(gameObject);

        if (!RewardedId.StartsWith("ca-app-pub-3940256099942544"))
            Debug.LogError("REAL ad unit ID in a dev build!");
    }

    public void Init()
    {
        if (initialized) return;
        initialized = true;
        MobileAds.Initialize((InitializationStatus status) =>
        {
            MobileAdsEventExecutor.ExecuteInUpdate(() =>
            {
                LoadRewarded();
                LoadInterstitial();
                if (bannerWanted) ShowBanner();
            });
        });
    }

    void LoadRewarded()
    {
        if (rewarded != null) { rewarded.Destroy(); rewarded = null; }
        RewardedAd.Load(RewardedId, new AdRequest(), (RewardedAd ad, LoadAdError error) =>
        {
            if (error != null) { Debug.LogWarning("Rewarded not loaded: " + error); return; }
            rewarded = ad;
            rewarded.OnAdFullScreenContentClosed += LoadRewarded;  
        });
    }

    public bool RewardReady => rewarded != null && rewarded.CanShowAd();  

    public void ShowRewarded(System.Action giveReward)
    {
        if (!RewardReady) return;
        lastFullScreenAd = Time.realtimeSinceStartup;
        rewarded.Show((Reward reward) =>
        {
            MobileAdsEventExecutor.ExecuteInUpdate(giveReward);
        });
    }

    void LoadInterstitial()
    {
        if (inter != null) { inter.Destroy(); inter = null; }
        InterstitialAd.Load(InterId, new AdRequest(), (InterstitialAd ad, LoadAdError error) =>
        {
            if (error != null) return;
            inter = ad;
            inter.OnAdFullScreenContentClosed += LoadInterstitial;
        });
    }

    public void ShowInterstitialIfAllowed()
    {
        bool cooledDown = Time.realtimeSinceStartup - lastFullScreenAd >= InterCooldown;
        if (cooledDown && inter != null && inter.CanShowAd())
        {
            lastFullScreenAd = Time.realtimeSinceStartup;
            inter.Show();
        }
    }

    public void ShowBanner()
    {
        bannerWanted = true;
        if (!initialized || banner != null) return;
        banner = new BannerView(BannerId, AdSize.Banner, AdPosition.Bottom);
        banner.LoadAd(new AdRequest());
    }

    public void HideBanner()
    {
        bannerWanted = false;
        if (banner != null) { banner.Destroy(); banner = null; }
    }
}