using UnityEngine;
using UnityEngine.EventSystems;
//# Хуле тут такая конкретика мовмент хуяблядь контроль(MovementJoystickManager) это же пиздец зачем эта инфа в названии
public class Joystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    [Header("UI References")]
    public RectTransform background; // Объект джойстика (background Image)
    public RectTransform knob;       // Центральный "knob" Image

    private float joystickRadius; //# Кешируется только в старте => неуневирасльно
    private bool isTouching = false;

    void Start()
    {
        joystickRadius = background.sizeDelta.x * 0.5f; // Предполагаем, что background квадратный
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (!InputManager.Instance.BottonOn) return;
        isTouching = true;
        OnDrag(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!InputManager.Instance.BottonOn || !isTouching) return;
        //# Я писал для такой темы своё перобразование на основе ширины высоты экрана итп и скорее всгео это было сильно оптимизирвоание чем
        //# RectTransformUtility.ScreenPointToLocalPointInRectangle хотя бы по тому что всё можно кешировать без потерь
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(background, eventData.position, eventData.pressEventCamera, out Vector2 localPos))
        {
            Vector2 clamped = Vector2.ClampMagnitude(localPos, joystickRadius);
            if (knob != null)
                knob.localPosition = clamped;

            InputManager.Instance.inputData.control = clamped / joystickRadius;
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (!InputManager.Instance.BottonOn) return;

        isTouching = false;
        if (knob != null)
            knob.localPosition = Vector2.zero;

        InputManager.Instance.inputData.control = Vector2.zero;
    }
    /*** #Нахуйя? Не вижу ситуации когда это может чтото поменять в лучшую сторону, 
     *# но могут быть баги что джойстик всегда сбрасывает на 0 как будто он важный хуй какой то
    void Update()
    {
        if (InputManager.Instance.BottonOn && !isTouching)
            InputManager.Instance.inputData.control = Vector2.zero;
    }
    /***/
}
//# Если я кликну по джойстику вторым номерм, первым номером, 2мя пальцами, 5ю пальцами? этот код не подписывался на такое,
//# но при этом он не оптимизирован это никуда не годится, бесзмысленый код.