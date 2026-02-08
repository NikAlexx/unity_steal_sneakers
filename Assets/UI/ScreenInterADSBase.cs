using UnityEngine;
using TMPro;
using System;
using System.Collections;
using JetBrains.Annotations;

public class ScreenInterADSBase : MonoBehaviour
{
    public TextMeshProUGUI textTmer;
    public string formatTimer = "Реклама через {0}...";
    public int SecondStart = 3;
    public Action Open, Close, Error;


    public void OnEnable()
    {
        Open += OnOpen;
        Close += OnClose;
        Error += OnError;
        if(!InterstitialAdsManager.CanShowAds)
        {
            gameObject.SetActive(false);
            return;
        }
        StartCoroutine(StartTimer());
    }
    public void OnDisable()
    {
        Open -= OnOpen;
        Close -= OnClose;
        Error -= OnError;
    }
    public virtual void OnOpen()
    {

    }

    public virtual void OnClose()
    {
        gameObject.SetActive(false);
    }

    public virtual void OnError()
    {
        gameObject.SetActive(false);
    }
    public IEnumerator StartTimer()
    {
        var seconds = SecondStart;
        textTmer.text = string.Format(formatTimer, seconds);
        yield return new WaitForSeconds(1);
        while (seconds > 0)
        {
            seconds--;
            textTmer.text = string.Format(formatTimer, seconds);
            yield return new WaitForSeconds(1);
        }
        InterstitialAdsManager.Show(Open, Close, Error);
        yield return new WaitForSeconds(2);
        gameObject.SetActive(false);
    }
}
