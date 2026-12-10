using System;
using GoogleMobileAds.Api;
using GoogleMobileAds.Common;
using GoogleMobileAds.Ump.Api;
using UnityEngine;
using UnityEngine.SceneManagement;

// Assignment 14-15, Part A: реклама AdMob.
// Rewarded  - игрок сам жмёт "+1 life (ad)" после смерти, жизнь только в reward callback.
// Interstitial - только между уровнями, не чаще 1 раза в 3 минуты.
// Banner    - только в меню и на экране победы, в уровнях его нет.
public class Ads : MonoBehaviour
{
    // ТОЛЬКО тестовые ID Google (начинаются с ca-app-pub-3940256099942544). Их можно нажимать.
#if UNITY_IOS
    const string RewardedId = "ca-app-pub-3940256099942544/1712485313";
    const string InterId    = "ca-app-pub-3940256099942544/4411468910";
    const string BannerId   = "ca-app-pub-3940256099942544/2934735716";
#else
    const string RewardedId = "ca-app-pub-3940256099942544/5224354917";
    const string InterId    = "ca-app-pub-3940256099942544/1033173712";
    const string BannerId   = "ca-app-pub-3940256099942544/6300978111";
#endif

    const float InterCooldown = 180f;   // с, 3 минуты между полноэкранными рекламами

    public static Ads Instance { get; private set; }

    RewardedAd rewarded;
    InterstitialAd inter;
    BannerView banner;
    bool started;                  // MobileAds.Initialize уже вызван
    float lastFullScreenAd = 0f;   // 0 = старт игры: первая межстраничная не раньше 3 минут игры

    // Как SaveManager: объект сам создаётся до первой сцены и живёт всю игру.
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

    // ---------- Согласие (UMP), каждый запуск, до любой рекламы ----------
    void AskConsent()
    {
        ConsentInformation.Update(new ConsentRequestParameters(), (FormError updateError) =>
        {
            if (updateError != null) { Debug.LogWarning("Consent: " + updateError.Message); return; }   // в этот запуск без рекламы
            ConsentForm.LoadAndShowConsentFormIfRequired((FormError formError) =>
            {
                MobileAdsEventExecutor.ExecuteInUpdate(TryStartAds);
            });
        });
    }

    void TryStartAds()
    {
        if (started || !ConsentInformation.CanRequestAds()) return;
        started = true;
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

    // Кнопка "Privacy options" в меню (нужна только игрокам из EEA/UK)
    public bool PrivacyOptionsRequired =>
        ConsentInformation.PrivacyOptionsRequirementStatus == PrivacyOptionsRequirementStatus.Required;

    public void ShowPrivacyOptions()
    {
        ConsentForm.ShowPrivacyOptionsForm((FormError e) => { if (e != null) Debug.LogWarning(e.Message); });
    }

    // ---------- Rewarded: +1 жизнь ----------
    void LoadRewarded()
    {
        if (rewarded != null) { rewarded.Destroy(); rewarded = null; }
        RewardedAd.Load(RewardedId, new AdRequest(), (RewardedAd ad, LoadAdError error) =>
        {
            if (error != null) { Debug.LogWarning("Rewarded not loaded: " + error); return; }
            rewarded = ad;
            rewarded.OnAdFullScreenContentClosed += () => MobileAdsEventExecutor.ExecuteInUpdate(LoadRewarded);   // сразу грузим следующую
        });
    }

    public bool RewardReady => rewarded != null && rewarded.CanShowAd();   // кнопка видна только тогда

    public void ShowRewarded(Action giveReward)
    {
        if (!RewardReady) return;
        lastFullScreenAd = Time.realtimeSinceStartup;
        rewarded.Show((Reward reward) =>
        {
            // ЕДИНСТВЕННОЕ место, где даём награду: игрок досмотрел до конца
            MobileAdsEventExecutor.ExecuteInUpdate(giveReward);
        });
    }

    // ---------- Interstitial: между уровнями ----------
    void LoadInterstitial()
    {
        if (inter != null) { inter.Destroy(); inter = null; }
        InterstitialAd.Load(InterId, new AdRequest(), (InterstitialAd ad, LoadAdError error) =>
        {
            if (error != null) { Debug.LogWarning("Interstitial not loaded: " + error); return; }
            inter = ad;
            inter.OnAdFullScreenContentClosed += () => MobileAdsEventExecutor.ExecuteInUpdate(LoadInterstitial);
        });
    }

    // Зовём ТОЛЬКО когда уровень пройден (естественная пауза), никогда посреди уровня
    public void ShowInterstitialBetweenLevels()
    {
        bool cooledDown = Time.realtimeSinceStartup - lastFullScreenAd >= InterCooldown;   // 3 мин с ЛЮБОЙ рекламы
        if (cooledDown && inter != null && inter.CanShowAd())
        {
            lastFullScreenAd = Time.realtimeSinceStartup;
            inter.Show();
        }
    }

    // ---------- Banner: только меню и победа ----------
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
            banner.Destroy();   // в уровне баннер не закрывает джойстик и HUD
            banner = null;
        }
    }
}
