using System;
using System.Collections;
using TMPro;
using UnityEngine;

public class EButtonManager : MonoBehaviour
{
    // апи (публичные свойства, поля)
    public static EButtonManager Instance;
    // инспектор и апи (публичные свойства, поля)
    [Header("UI Reference")]
    public GameObject eButton;
    public TextMeshProUGUI textName;
    public TextMeshProUGUI textDescription;
    // приватные свойства
    private RobloxLikeCamera cam => RobloxLikeCamera.Instance;
    // приватные поля
    private bool pressed;
    private bool pressedOld;
    private bool EButtonIsVisible;

    // события связанные с системами юнити
    private void Awake()
    {
        Instance = this;
    }
    private void Update()
    {
        if (pressedOld)
        {
            InputManager.Instance.inputData.KeyCodeE = false;
            pressedOld = false;
        }
        if (pressed)
        {
            InputManager.Instance.inputData.KeyCodeE = true;
            pressed = false;
            pressedOld = true;
        }
    }
    // хуйня какаято для кнопок
    public void OnEButtonPressed()
    {
        if (InputManager.Instance.BottonOn)
        {
            pressed = true;
        }
    }
    // апи
    public void EButtonNew(string name, string description)
    {
        textName.text = name;
        textDescription.text = description;
        eButton.SetActive(true);
    }
    public void EButtonOff()
    {
        eButton.SetActive(false);
    }
    public void EButtonNewPos(Vector3 position)
    {
        var pos = cam.cam.WorldToScreenPoint(position);
        var EButtonIsVisableNow = pos.z >= 0;
        if (EButtonIsVisableNow)
        {
            eButton.transform.position = pos;
        }
        if (EButtonIsVisableNow != EButtonIsVisible)
        {
            EButtonIsVisible = EButtonIsVisableNow;
            eButton.SetActive(EButtonIsVisible);
        }
    }
}