using UnityEngine;

public class JumpButton : MonoBehaviour
{
    private bool pressed;
    private bool pressedOld;

    private void Update()
    {
        if (pressedOld)
        {
            InputManager.Instance.inputData.KeyCodeSpace = false;
            pressedOld = false;
        }
        if (pressed)
        {
            InputManager.Instance.inputData.KeyCodeSpace = true;
            pressed = false;
            pressedOld = true;
        }
    }

    public void Press()
    {
        if (InputManager.Instance.BottonOn)
        {
            pressed = true;
        }
    }
}