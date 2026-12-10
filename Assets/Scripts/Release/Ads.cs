using System;
using GoogleMobileAds.Api;
using GoogleMobileAds.Common;
using GoogleMobileAds.Ump.Api;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Ads : MonoBehaviour
{
#if UNITY_IOS
    const string RewardedId = "ca-app-pub-3940256099942544/1712485313";
    const string InterId    = "ca-app-pub-3940256099942544/4411468910";
    const string BannerId   = "ca-app-pub-3940256099942544/2934735716";
#else
    const string RewardedId = "ca-app-pub-3940256099942544/5224354917";
    const string InterId    = "ca-app-pub-3940256099942544/1033173712";
    const string BannerId   = "ca-app-pub-3940256099942544/6300978111";
#endif

    const float InterCooldown = 180f;

    public static Ads Instance { get; private set; }

    RewardedAd rewarded;
    InterstitialAd inter;
    BannerView banner;
    bool started;
    volatile bool consentDone;
    float lastFullScreenAd = 0f;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Create()
    {
        if (Instance != null) return;
        GameObject go = new GameObject("Ads");
        Instance = go.AddComponent<Ads>();
        DontDestroyOnLoad(go);
    }

    void Awake()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void Start()
    {
        AskConsent();
    }

    void AskConsent()
    {
#if UNITY_EDITOR
        consentDone = true;
        return;
#else
        ConsentInformation.Update(new ConsentRequestParameters(), (FormError updateError) =>
        {
            if (updateError != null) Debug.LogWarning("Ads: consent update error: " + updateError.Message);
            ConsentForm.LoadAndShowConsentFormIfRequired((FormError formError) =>
            {
                if (formError != null) Debug.LogWarning("Ads: consent form error: " + formError.Message);
                consentDone = true;
            });
        });
#endif
    }

    void Update()
    {
        if (consentDone && !started) TryStartAds();
    }

    void TryStartAds()
    {
#if !UNITY_EDITOR
        if (!ConsentInformation.CanRequestAds()) { Debug.LogWarning("Ads: no consent, no ads"); started = true; return; }
#endif
        started = true;
        Debug.Log("Ads: MobileAds.Initialize");
        MobileAds.Initialize((InitializationStatus status) =>
        {
            MobileAdsEventExecutor.ExecuteInUpdate(() =>
            {
                LoadRewarded();
                LoadInterstitial();
                UpdateBanner(SceneManager.GetActiveScene());
            });
        });
    }

    public bool PrivacyOptionsRequired =>
        ConsentInformation.PrivacyOptionsRequirementStatus == PrivacyOptionsRequirementStatus.Required;

    public void ShowPrivacyOptions()
    {
        ConsentForm.ShowPrivacyOptionsForm((FormError e) => { if (e != null) Debug.LogWarning(e.Message); });
    }

    void LoadRewarded()
    {
        if (rewarded != null) { rewarded.Destroy(); rewarded = null; }
        RewardedAd.Load(RewardedId, new AdRequest(), (RewardedAd ad, LoadAdError error) =>
        {
            if (error != null) { Debug.LogWarning("Rewarded not loaded: " + error); return; }
            rewarded = ad;
            Debug.Log("Ads: rewarded loaded");
            rewarded.OnAdFullScreenContentClosed += () => MobileAdsEventExecutor.ExecuteInUpdate(LoadRewarded);
        });
    }

    public bool RewardReady => rewarded != null && rewarded.CanShowAd();

    public void ShowRewarded(Action giveReward)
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
            if (error != null) { Debug.LogWarning("Interstitial not loaded: " + error); return; }
            inter = ad;
            Debug.Log("Ads: interstitial loaded");
            inter.OnAdFullScreenContentClosed += () => MobileAdsEventExecutor.ExecuteInUpdate(LoadInterstitial);
        });
    }

    public void ShowInterstitialBetweenLevels()
    {
        bool cooledDown = Time.realtimeSinceStartup - lastFullScreenAd >= InterCooldown;
        if (cooledDown && inter != null && inter.CanShowAd())
        {
            lastFullScreenAd = Time.realtimeSinceStartup;
            inter.Show();
        }
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (started) UpdateBanner(scene);
    }

    void UpdateBanner(Scene scene)
    {
        bool menuScene = scene.name == "MainMenu" || scene.name == "Win";
        if (menuScene)
        {
            if (banner == null)
            {
                banner = new BannerView(BannerId, AdSize.Banner, AdPosition.Top);
                banner.LoadAd(new AdRequest());
            }
        }
        else if (banner != null)
        {
            banner.Destroy();
            banner = null;
        }
    }
}
