using System.Collections;
using UnityEngine;

public class RobloxLikeCamera : MonoBehaviour
{
    [Header("База")]
    public Transform target;                    // Folov (персонаж)
    public float distance = 8f;                 // Базовая дистанция (как твой dist)
    public float height = 2f;                   // Высота фокуса над персонажем (голова)
    public float downwardTilt = 20f;            // Фиксированный наклон вниз (твой 'a')
    public LayerMask clipLayerMask;             // Маска для raycast

    [Header("Поворот мыши")]
    public float mouseSensitivity = 3f;         // Чувствительность (как speedMouse, но настраивай)
    public float pitchLimitDown = 30f;          // Макс. наклон вниз (градусы, вместо 59)
    public float pitchLimitUp = 80f;            // Макс. наклон вверх (вместо 59, чтобы почти вверх)

    [Header("Клиппинг")]
    public float clipMargin = 0.1f;             // Отступ от стены
    public float speedDUp = 10f;                // Скорость возврата дистанции (медленнее)
    public float speedDDown = 30f;              // Скорость приближения при стене (быстрее)

    // Приватные 
    private float yCamNow = 0f;
    private float xCamNow = 20f;                // Стартовый pitch = downwardTilt
    private float dCamNow = 8f;
    private float dCamTarget = 8f;

    private InputData input;
    private Vector3 offset;
    private Vector3 dir;

    // life loop
    public static RobloxLikeCamera Instance;
    public Camera cam;

    private void Awake()
    {
        Instance = this;
        dCamNow = distance;
        dCamTarget = distance;
        cam = gameObject.GetComponent<Camera>();

        // Старт за спиной персонажа
        ResetBehind();

        StartCoroutine(ReyCaster());
    }
    private void OnDestroy()
    {
        Instance = null;
    }

    void LateUpdate()
    {
        if (target == null)
        {
            target = RobloxLikeMovement.Instance.transform;
            if (target) ResetBehind();
            else return;
        }

        float clipSpeed = (dCamTarget >= dCamNow ? speedDUp : float.MaxValue);
        dCamNow = Mathf.Lerp(dCamNow, dCamTarget, Time.deltaTime * clipSpeed);
        dCamNow = Mathf.Max(dCamNow, 0.00001f); // Мин. дистанция

        offset = dir * dCamNow;

        Vector3 focusPos = target.position + Vector3.up * height;

        transform.position = focusPos + offset;
        transform.rotation = Quaternion.LookRotation(-offset);
    }

    private IEnumerator ReyCaster()
    {
        RaycastHit hit;
        while (true)
        {
            if (target == null)
            {
                yield return null;
                continue;
            }

            input = InputManager.Instance.inputData;

            if (input.KeyCodeCamControl)
            {
                float mouseX = input.view.x * mouseSensitivity;
                float mouseY = input.view.y * mouseSensitivity;

                if (xCamNow > 180f) xCamNow -= 360f;

                xCamNow -= mouseY;

                xCamNow = xCamNow < -pitchLimitDown ? -pitchLimitDown : xCamNow;
                xCamNow = xCamNow > pitchLimitUp ? pitchLimitUp : xCamNow;

                if (xCamNow < 0f) xCamNow += 360f;

                yCamNow += mouseX;
                yCamNow %= 360f;
                if (yCamNow < 0f) yCamNow += 360f;
            }

            dir = Quaternion.Euler(xCamNow, yCamNow, 0f) *
                        Quaternion.Euler(downwardTilt, 0f, 0f) *
                        Vector3.back;


            Vector3 focusPos = target.position + (Vector3.up * height);
            bool hasHit = Physics.SphereCast(
                focusPos,  // лёгкий offset от старта, чтобы не внутри
                0.1f,  // радиус — подбери (маленький, чтобы не цеплял лишнее)
                dir,
                out hit,
                distance * 2f,
                clipLayerMask);

            Debug.DrawRay(focusPos, dir * distance * 2f, Color.red, 0.3f);


            float dOk = hasHit ? hit.distance : distance;
            if (dOk < distance) dCamTarget =  Mathf.Max(dOk - clipMargin, 0.0001f); 
            else dCamTarget = distance;


            yield return null;
        }
    }

    // Сброс за спину 
    public void ResetBehind()
    {
        if (target != null)
        {
            yCamNow = target.eulerAngles.y % 360f;
            if (yCamNow < 0f) yCamNow += 360f;
            xCamNow = downwardTilt;
            if (xCamNow < 0f) xCamNow += 360f;
            dCamTarget = distance;
            dCamNow = distance;

            dir = Quaternion.Euler(xCamNow, yCamNow, 0f) *
                        Quaternion.Euler(downwardTilt, 0f, 0f) *
                        Vector3.back;
        }
    }
}