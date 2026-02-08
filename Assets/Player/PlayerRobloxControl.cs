using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(CapsuleCollider))]
public class RobloxLikeMovement : MonoBehaviour
{
    // === Настройки ===
    [Header("Движение")]
    public float maxSpeed = 16f;
    public float groundAcceleration = 80f;
    public float groundDeceleration = 100f;
    public float airAcceleration = 20f;
    public float airDeceleration = 3f;

    [Header("Прыжок")]
    public float jumpHeight = 7.2f;

    [Header("Проверка земли")]
    public float groundCheckDistance = 0.1f;
    public LayerMask groundLayer;

    [Header("Камера и визуал")]
    public Transform cameraTransform;
    public float maxRotationDegreesPerSecond = 720f; // Скорость поворота в градусах/сек. 540–900 — типичные значения для Roblox-like (быстро, но плавно)

    [Header("Анимация")]
    public Animator animator;
    public float speedFoff = 1f; // Твой коэффициент для подгонки под аниматор

    // === Приватные переменные ===
    private Rigidbody rb;
    private InputData input;
    private bool isGrounded;
    private float jumpVelocity;

    private Vector3 moveDirectionForRotation; // Направление, в которое сейчас нужно смотреть

    public static RobloxLikeMovement Instance;

    private void Awake()
    {
        Instance = this;
    }

    private void OnDestroy()
    {
        Instance = null;
    }

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        // Настройки Rigidbody
        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationY | RigidbodyConstraints.FreezeRotationZ;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;

        // Попытка найти камеру автоматически
        if (cameraTransform == null && RobloxLikeCamera.Instance != null)
            cameraTransform = RobloxLikeCamera.Instance.transform;

        jumpVelocity = Mathf.Sqrt(-2f * Physics.gravity.y * jumpHeight);
        InputManager.Instance.onClikKeyCodeSpace += OnJump;
    }

    private void OnJump()
    {
        if (isGrounded)
        {
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, jumpVelocity, rb.linearVelocity.z);
        }
    }

    void FixedUpdate()
    {
        if (cameraTransform == null)
        {
            if (RobloxLikeCamera.Instance != null)
                cameraTransform = RobloxLikeCamera.Instance.transform;
            return;
        }

        input = InputManager.Instance.inputData;
        Vector2 control = input.control;
        float inputMag = control.magnitude;

        // === Ground check ===
        Vector3 rayStart = transform.position + Vector3.up * 0.1f;
        isGrounded = Physics.Raycast(rayStart, Vector3.down, groundCheckDistance + 0.1f, groundLayer);

        // === Расчёт направления и целевой скорости ===
        moveDirectionForRotation = Vector3.zero;
        Vector3 targetVelocityFlat = Vector3.zero;

        if (inputMag > 0.01f)
        {
            // Проекция камеры на горизонталь
            Vector3 camForward = Vector3.ProjectOnPlane(cameraTransform.forward, Vector3.up);
            Vector3 camRight = Vector3.ProjectOnPlane(cameraTransform.right, Vector3.up);
            camForward.Normalize();
            camRight.Normalize();

            Vector3 wishedDir = camRight * control.x + camForward * control.y;

            if (wishedDir.sqrMagnitude > 0.001f)
            {
                moveDirectionForRotation = wishedDir.normalized;

                // Защита от диагонали быстрее (на случай если InputManager вдруг даст >1)
                float effectiveInputMag = Mathf.Min(1f, inputMag);
                targetVelocityFlat = moveDirectionForRotation * maxSpeed * effectiveInputMag;
            }
        }

        // === Ускорение/торможение ===
        Vector3 currentFlatVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);

        float usedAccel = isGrounded
            ? (inputMag > 0.01f ? groundAcceleration : groundDeceleration)
            : (inputMag > 0.01f ? airAcceleration : airDeceleration);

        Vector3 newFlatVelocity = Vector3.MoveTowards(currentFlatVelocity, targetVelocityFlat, usedAccel * Time.fixedDeltaTime);

        // === Применение ===
        rb.linearVelocity = new Vector3(newFlatVelocity.x, rb.linearVelocity.y, newFlatVelocity.z);
    }

    void Update()
    {
        if (animator == null) return;

        // === Плавный поворот с постоянной угловой скоростью (точно доходит до цели, без вечного "подползания") ===
        if (moveDirectionForRotation.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(moveDirectionForRotation, Vector3.up);
            float step = maxRotationDegreesPerSecond * Time.deltaTime;
            transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, step);
        }
        // Если ввода нет — поворот просто останавливается (персонаж остаётся смотреть в последнем направлении)

        // === Анимация скорости ===
        float horizontalSpeed = new Vector2(rb.linearVelocity.x, rb.linearVelocity.z).magnitude * speedFoff;
        animator.SetFloat("speed", horizontalSpeed);
    }

    // Gizmo для проверки земли
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawRay(transform.position + Vector3.up * 0.1f, Vector3.down * (groundCheckDistance + 0.1f));
    }
}