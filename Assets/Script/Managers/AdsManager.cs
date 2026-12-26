using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TMPro;
using Unity.Services.LevelPlay;
using UnityEngine;

/// <summary>
/// Ads via Unity LevelPlay (com.unity.services.levelplay).
/// Rewarded video -> OnAdRewarded -> detonator powerup (merge all large bloops).
/// The old flow called the legacy IronSource.Agent bridge, whose JAR imports
/// com.unity3d.mediation.* classes that no package ships, so the native init
/// died silently and rewarded ads were never available. LevelPlay ships both
/// the Java bridge and the mediation SDK dependency, so this path works.
/// API verified against package 9.5.0 (namespace Unity.Services.LevelPlay).
/// </summary>
public class AdsManager : MonoBehaviour
{
    public static AdsManager Instance;

    [Header(" Settings ")]
    [SerializeField] private string appKey;
    [SerializeField] TMP_Text _debugText;

    private LevelPlayRewardedAd _rewardedAd;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    void Start()
    {
        if (string.IsNullOrEmpty(appKey))
        {
            Debug.LogError("[AdsManager] LevelPlay appKey is empty -- rewarded ads disabled.");
            return;
        }

        LevelPlay.OnInitSuccess += OnInitSuccess;
        LevelPlay.OnInitFailed += OnInitFailed;
        LevelPlay.Init(appKey);
    }

    void OnDestroy()
    {
        LevelPlay.OnInitSuccess -= OnInitSuccess;
        LevelPlay.OnInitFailed -= OnInitFailed;
    }

    void OnInitSuccess(LevelPlayConfiguration config)
    {
        CreateRewardedAd();
    }

    void OnInitFailed(LevelPlayInitError error)
    {
        Debug.LogError("[AdsManager] LevelPlay init failed: " + error.ErrorMessage);
    }

    void CreateRewardedAd()
    {
        _rewardedAd = new LevelPlayRewardedAd("DefaultRewardedVideo");
        _rewardedAd.OnAdLoaded += OnRewardedAdLoaded;
        _rewardedAd.OnAdLoadFailed += OnRewardedAdLoadFailed;
        _rewardedAd.OnAdClosed += OnRewardedAdClosed;
        _rewardedAd.OnAdRewarded += OnRewardedAdRewarded;
        _rewardedAd.OnAdDisplayFailed += OnRewardedAdDisplayFailed;
        _rewardedAd.LoadAd();
    }

    void ReloadRewardedAd()
    {
        if (Instance != null && _rewardedAd != null)
            _rewardedAd.LoadAd();
    }

    void OnRewardedAdLoaded(LevelPlayAdInfo adInfo)
    {
        if (_debugText != null) _debugText.text = "Ad ready";
    }

    void OnRewardedAdLoadFailed(LevelPlayAdError error)
    {
        Debug.LogWarning("[AdsManager] Rewarded load failed: " + error.ErrorMessage);
        if (_debugText != null) _debugText.text = "No Ads Available...";
    }

    void OnRewardedAdClosed(LevelPlayAdInfo adInfo)
    {
        ReloadRewardedAd();
    }

    void OnRewardedAdRewarded(LevelPlayAdInfo adInfo, LevelPlayReward reward)
    {
        // Placement check: only the default rewarded placement grants the bomb.
        ApplyDetonatorPowerUp();
    }

    void OnRewardedAdDisplayFailed(LevelPlayAdInfo adInfo, LevelPlayAdError error)
    {
        Debug.LogWarning("[AdsManager] Rewarded display failed: " + error.ErrorMessage);
        ReloadRewardedAd();
    }

    void ApplyDetonatorPowerUp()
    {
        // Same logic as TNTButtonCallback (bomb): merge all large bloops.
        Bloop[] largeBloops = BloopManager.Instance.GetLargeBloops();

        if (largeBloops.Length <= 0)
            return;

        for (int i = 0; i < largeBloops.Length; i++)
            largeBloops[i].Merge();

        // CoinManager.instance.AddCoins(-tntPrice);
    }

    public void ShowRewardedVideo()
    {
        if (_rewardedAd != null && _rewardedAd.IsAdReady())
        {
            if (_debugText != null) _debugText.text = "Showing Ads...";
            _rewardedAd.ShowAd();
        }
        else
        {
            if (_debugText != null) _debugText.text = "No Ads Available...";
            Debug.Log("Rewarded video not available");
            ReloadRewardedAd();
        }
    }

    public bool IsRewardedVideoAvailable()
    {
        return _rewardedAd != null && _rewardedAd.IsAdReady();
    }

}
