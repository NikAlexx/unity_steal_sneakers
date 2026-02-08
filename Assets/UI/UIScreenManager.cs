
using System;
using TMPro;
using UnityEngine;

public class UIScreenManager : MonoBehaviour
{
    /***/
    [Header("UI Reference")]
    public GameObject[] screenSpase = new GameObject[0];
    public bool bottonOn => SDKManager.instance.isMobile;

    private int stateOld = 0;

    void Start()
    {
        // Инициализируем состояние кнопок при старте
        UpdateMobileButtonsState(bottonOn ? 1 : 0);
    }

    // Метод для включения/выключения массива кнопок
    public void UpdateMobileButtonsState(int state)
    {
        screenSpase[stateOld].SetActive(false);
        screenSpase[state].SetActive(true);

        stateOld = state;
    }
    /***/
}
