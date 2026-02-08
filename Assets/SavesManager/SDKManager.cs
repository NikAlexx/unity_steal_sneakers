
using System;
using UnityEngine;
using YG;

public class SDKManager : MonoBehaviour
{
    public static SDKManager instance;
    public CollectionEntityFull rootCollection;
    public bool isMobile => YG2.envir.isMobile;
    public Action OnReward;
    public bool rewAdsInOpen;
    public void Awake()
    {
        instance = this;
        SaveManager.Initialize();
    }
    public void RewardOne(Action OnReward)
    {
        YG2.RewardedAdvShow("_", OnReward);
    }
    public void InterstitialAdvShow()
    {
        YG2.InterstitialAdvShow();
    }
}