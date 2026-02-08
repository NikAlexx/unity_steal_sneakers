
using System;
using TMPro;
using UnityEngine;

public class InputManager : MonoBehaviour
{
    public static InputManager Instance;

    // Свойства для доступа из других скриптов
    public bool BottonOn => SDKManager.instance.isMobile;

    public InputData inputData;

    public event Action onClikKeyCodeE;
    public event Action onClikKeyCodeSpace;

    void Awake()
    {
        Instance = this;
    }

    void Update()
    {
        // 1. Логика ввода для ПК (если НЕ мобильный режим)
        if (!BottonOn)
        {
            // Vector2 control (WASD / Стрелки)
            inputData.control = new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"));

            // Vector2 viev (Мышь)
            inputData.view = new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y"));

            // KeyCodeE (Кнопка E)
            inputData.KeyCodeE = Input.GetKeyDown(KeyCode.E);
            if (inputData.KeyCodeE) onClikKeyCodeE?.Invoke();

            // KeyCodeSpace (Пробел)
            inputData.KeyCodeSpace = Input.GetKeyDown(KeyCode.Space);
            if (inputData.KeyCodeSpace) onClikKeyCodeSpace?.Invoke();

            // KeyCodeCamControl (ПКМ - Правая кнопка мыши)
            // Используем GetMouseButton(1), чтобы отслеживать удержание
            inputData.KeyCodeCamControl = Input.GetMouseButton(1);
            //if (InputData.KeyCodeCamControl) OnClikKeyCodeCamControl?.Invoke(); тут событие не нужно
        }
        else
        {
            if (inputData.KeyCodeE)
            {
                onClikKeyCodeE?.Invoke();
            }
            if (inputData.KeyCodeSpace)
            {
                onClikKeyCodeSpace?.Invoke();
            }
        }
    }
}

[System.Serializable]
public class InputData
{
    public Vector2 control;
    public Vector2 view;
    public bool KeyCodeE;
    public bool KeyCodeSpace;
    public bool KeyCodeCamControl;
}
