using UnityEngine;
using UnityEngine.EventSystems;

public class LookPad : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    public float sensitivity = 0.15f;
    private bool onDragOld;
    private bool onDragNow;

    public void OnPointerDown(PointerEventData eventData)
    {
        if (!InputManager.Instance.BottonOn) return;

        InputManager.Instance.inputData.KeyCodeCamControl = true;
        OnDrag(eventData); // Чтобы не было задержки на первом кадре
    }
    public void OnDrag(PointerEventData eventData)
    {
        if (!InputManager.Instance.BottonOn) return;

        Vector2 delta = eventData.delta * sensitivity;
        InputManager.Instance.inputData.view = delta;
        onDragNow = true;
    }
    public void OnPointerUp(PointerEventData eventData)
    {
        if (!InputManager.Instance.BottonOn) return;

        InputManager.Instance.inputData.KeyCodeCamControl = false;
        InputManager.Instance.inputData.view = Vector2.zero;
    }
    public void Update()
    {
        if (onDragOld && !onDragNow)
        {
            InputManager.Instance.inputData.view = Vector2.zero;
        } 

        onDragOld = onDragNow;
        onDragNow = false;
    }
}