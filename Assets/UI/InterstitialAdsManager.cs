using System;
using System.Collections;
using UnityEngine;
using YG;

public class InterstitialAdsManager : MonoBehaviour
{
    public static InterstitialAdsManager Instance;
    public float interval = 120f;
    public GameObject screenDisplay; 
    private event Action OnOpen;
    private event Action OnClose;
    private event Action OnError;
#if UNITY_EDITOR
    public static bool CanShowAds => !YG2.nowInterAdv;
#else
    public static bool CanShowAds => !YG2.nowInterAdv && YG2.isTimerAdvCompleted;
#endif
    void Awake()
    {
        if (Instance) return;
        Instance = this;
        StartCoroutine(ADSВDisplay());
        YG2.onOpenInterAdv += InvokeOpen;
        YG2.onCloseInterAdv += InvokeClose;
        YG2.onErrorInterAdv += InvokeError;
    }
    private void InvokeOpen() => OnOpen?.Invoke();
    private void InvokeClose() => OnClose?.Invoke();
    private void InvokeError() => OnError?.Invoke();

    private IEnumerator ADSВDisplay()
    {
        while (true)
        {
            yield return new WaitForSeconds(interval);
            while (!CanShowAds) yield return new WaitForSeconds(4);
            screenDisplay.SetActive(true);
            while (screenDisplay.activeSelf)
            {
                yield return null;
            }
        }

    }
    public static void Show(Action onOpen = null, Action onClose = null, Action onError = null)
    {
        if (!CanShowAds)
        {
            onError?.Invoke();
            return;
        }

        // Вот тут вся магия — мы просто меняем текущие подписчики на переданные
        Instance.OnOpen = onOpen;
        Instance.OnClose = onClose;
        Instance.OnError = onError;

        YG2.InterstitialAdvShow();
    }
}
