using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using System.Collections;

public class SwitchBase : MonoBehaviour, IPointerClickHandler
{
    [Header("References")]
    [SerializeField] private Image backgroundImage;
    [SerializeField] private Image knobImage;

    [Header("Sprites")]
    [SerializeField] private Sprite backgroundOffSprite;
    [SerializeField] private Sprite backgroundOnSprite;
    [SerializeField] private Sprite knobOffSprite;
    [SerializeField] private Sprite knobOnSprite;

    [Header("Settings")]
    [SerializeField] private bool editorPreviewState = false;
    [SerializeField] public bool startOn = false;
    [SerializeField] private float padding = 5f;
    [SerializeField] private float animationDuration = 0.2f;
    [SerializeField] private AnimationCurve moveCurve = default;

    [Header("Events")]
    public UnityEvent onValueTrue = new UnityEvent();
    public UnityEvent onValueFalse = new UnityEvent();

    private bool isOn;
    private Vector2 offPosition;
    private Vector2 onPosition;
    private RectTransform backgroundRect;
    private RectTransform knobRect;

#if UNITY_EDITOR
    private void Reset()
    {
        Image[] images = GetComponentsInChildren<Image>(true);
        if (images.Length > 0 && backgroundImage == null) backgroundImage = images[0];
        if (images.Length > 1 && knobImage == null) knobImage = images[1];

        moveCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
        animationDuration = 0.2f;
        padding = 5f;
    }

    private void OnValidate()
    {
        CacheRectTransforms();
        CalculatePositions();

        UpdateVisuals(editorPreviewState);

        if (knobRect != null)
            knobRect.anchoredPosition = editorPreviewState ? onPosition : offPosition;
    }
#endif

    private void Start()
    {
        CacheRectTransforms();
        CalculatePositions();

        isOn = startOn;
        UpdateVisuals(isOn);
        SetKnobPositionInstant();
        InvokeEvents();
    }

    private void CacheRectTransforms()
    {
        if (backgroundImage != null && backgroundRect == null)
            backgroundRect = backgroundImage.rectTransform;

        if (knobImage != null && knobRect == null)
            knobRect = knobImage.rectTransform;
    }

    private void CalculatePositions()
    {
        if (backgroundRect == null || knobRect == null) return;

        float bgWidth = backgroundRect.rect.width;
        float knobWidth = knobRect.rect.width;

        float maxMove = (bgWidth - knobWidth) / 2f - padding;

        offPosition = new Vector2(-maxMove, 0f);
        onPosition = new Vector2(maxMove, 0f);
    }

    private void UpdateVisuals(bool state)
    {
        if (backgroundImage != null)
            backgroundImage.sprite = state ? backgroundOnSprite : backgroundOffSprite;

        if (knobImage != null)
            knobImage.sprite = state ? knobOnSprite : knobOffSprite;
    }

    private void SetKnobPositionInstant()
    {
        if (knobRect != null)
            knobRect.anchoredPosition = isOn ? onPosition : offPosition;
    }

    private void InvokeEvents()
    {
        if (isOn) onValueTrue.Invoke();
        else onValueFalse.Invoke();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        Toggle();
    }

    public void Toggle()
    {
        SetIsOn(!isOn);
    }

    public void SetIsOn(bool value)
    {
        if (isOn == value) return;

        isOn = value;

        UpdateVisuals(isOn);
        InvokeEvents();

        if (knobRect != null)
            StartCoroutine(AnimateKnob());
        else
            SetKnobPositionInstant();
    }

    private IEnumerator AnimateKnob()
    {
        Vector2 startPos = knobRect.anchoredPosition;
        Vector2 targetPos = isOn ? onPosition : offPosition;

        float elapsed = 0f;

        while (elapsed < animationDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / animationDuration);
            knobRect.anchoredPosition = Vector2.Lerp(startPos, targetPos, moveCurve.Evaluate(t));
            yield return null;
        }

        knobRect.anchoredPosition = targetPos;
    }
}