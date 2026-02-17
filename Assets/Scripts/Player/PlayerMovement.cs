using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(CapsuleCollider))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Move (camera-relative)")]
    [SerializeField] public float moveSpeed = 5.5f;   // 地面最高水平速度
    [SerializeField] public float rotationSpeed = 12f;
    [SerializeField] public bool faceCameraForward = true; // 角色始终朝向相机正前

    [Header("Air Control")]
    [SerializeField] public float airMaxSpeed = 4.5f;
    [SerializeField] public float airAcceleration = 20f;
    [SerializeField] public float airDeceleration = 10f;

    [Header("Jump & Gravity")]
    [SerializeField] public float jumpHeight = 2.4f;
    [SerializeField] public float extraGravity = 14f;

    [Header("Ground Check")]
    [SerializeField] public float groundCheckRadius = 0.25f;
    [SerializeField] public float groundCheckOffset = 0.1f;
    [SerializeField] public float maxSlopeAngle = 55f;
    [SerializeField] public LayerMask groundMask = ~0;

    [Header("Step Offset (optional)")]
    [SerializeField] public float maxStepHeight = 0.3f;
    [SerializeField] public float stepCheckDistance = 0.28f;

    [Header("Animator")]
    public Animator animator;           // 需含：MoveX(float)、MoveY(float)、isMoving(bool)、Jump/JumpAir/JumpEnd(trigger)

    // --- runtime ---
    Rigidbody rb;
    CapsuleCollider capsule;
    Transform cam;
    bool isGrounded, wasGroundedLastFrame;
    Vector3 groundNormal = Vector3.up;
    Vector3 inputWorld;                 // 世界系输入（相机相对）
    float MinGroundDot => Mathf.Cos(maxSlopeAngle * Mathf.Deg2Rad);

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        capsule = GetComponent<CapsuleCollider>();
        cam = Camera.main ? Camera.main.transform : null;

        rb.constraints = RigidbodyConstraints.FreezeRotation;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;

        if (!animator) animator = GetComponentInChildren<Animator>();
        if (animator) animator.applyRootMotion = false; // 关键：动画不驱动位移
    }

    void Update()
    {
        // ------- 输入（相机相对） -------
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        Vector3 camF = Vector3.forward, camR = Vector3.right;
        if (cam)
        {
            camF = cam.forward; camF.y = 0; camF.Normalize();
            camR = cam.right; camR.y = 0; camR.Normalize();
        }

        // 世界系移动向量
        inputWorld = (camF * v + camR * h);
        if (inputWorld.sqrMagnitude > 1f) inputWorld.Normalize();

        // Animator 参数：直接把输入映射到 MoveX/MoveY（与 2D BlendTree 对齐）
        if (animator)
        {
            bool moving = Mathf.Abs(h) > 0.01f || Mathf.Abs(v) > 0.01f;
            animator.SetBool("isMoving", moving);
            animator.SetFloat("MoveX", h);
            animator.SetFloat("MoveY", v);

            // 新增：驱动你的 Locomotion BlendTree 所需的 Blend
            // 取输入向量模长（0..1），并做阻尼以防抖
            float blend = Mathf.Clamp01(new Vector2(h, v).magnitude);
            animator.SetFloat("Blend", blend, 0.15f, Time.deltaTime); // 0.15f 为阻尼时间，可按手感调
        }

        // 角色朝向
        if (faceCameraForward && (Mathf.Abs(h) > 0.01f || Mathf.Abs(v) > 0.01f))
        {
            if (camF.sqrMagnitude > 0.0001f)
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(camF, Vector3.up), rotationSpeed * Time.deltaTime);
        }
        else if (inputWorld.sqrMagnitude > 0.0001f)
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(inputWorld, Vector3.up), rotationSpeed * Time.deltaTime);
        }

        // 起跳（物理），触发 JumpStart
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            float jy = Mathf.Sqrt(jumpHeight * 2f * (Physics.gravity.magnitude + extraGravity));
            Vector3 v0 = rb.velocity; v0.y = 0f; rb.velocity = v0; // 保留水平，清竖直
            rb.AddForce(Vector3.up * jy, ForceMode.VelocityChange);

            if (animator)
            {
                animator.ResetTrigger("JumpAir");
                animator.ResetTrigger("JumpEnd");
                animator.SetTrigger("Jump"); // 进入 JumpStart
            }
        }

        // 状态触发：离地→Air，落地→End
        if (!isGrounded && wasGroundedLastFrame && animator) animator.SetTrigger("JumpAir");
        if (isGrounded && !wasGroundedLastFrame && animator) animator.SetTrigger("JumpEnd");

        wasGroundedLastFrame = isGrounded;
    }

    void FixedUpdate()
    {
        UpdateGroundInfo();

        // 目标水平速度
        Vector3 wish = inputWorld;
        if (isGrounded) wish = Vector3.ProjectOnPlane(wish, groundNormal);

        if (isGrounded)
        {
            // 地面：直接贴目标速度
            Vector3 targetXZ = wish * moveSpeed;
            Vector3 v = rb.velocity;
            v.x = targetXZ.x;
            v.z = targetXZ.z;
            rb.velocity = v;

            TryStepOffset(); // 可跨小台阶
        }
        else
        {
            // 空中：有上限、有加减速度
            ApplyAirControl(wish);
        }

        // 额外重力（只加在 y）
        rb.AddForce(Vector3.down * extraGravity, ForceMode.Acceleration);
    }

    // 空中操控
    void ApplyAirControl(Vector3 wishDir)
    {
        Vector3 v = rb.velocity;
        Vector2 vXZ = new Vector2(v.x, v.z);
        Vector2 wish = new Vector2(wishDir.x, wishDir.z);

        if (wish.sqrMagnitude > 1e-6f)
        {
            Vector2 n = wish.normalized;
            float along = Vector2.Dot(vXZ, n);
            float maxSpd = airMaxSpeed;

            // 沿目标方向加速
            along = Mathf.MoveTowards(along, maxSpd, airAcceleration * Time.fixedDeltaTime);
            Vector2 alongVec = n * along;

            // 垂直于目标方向的分量做阻尼，便于转向
            Vector2 side = vXZ - Vector2.Dot(vXZ, n) * n;
            side = Vector2.MoveTowards(side, Vector2.zero, airDeceleration * Time.fixedDeltaTime);

            Vector2 newXZ = alongVec + side;
            v.x = newXZ.x; v.z = newXZ.y;
        }
        else
        {
            // 松键：缓慢衰减
            v.x = Mathf.MoveTowards(v.x, 0f, airDeceleration * Time.fixedDeltaTime);
            v.z = Mathf.MoveTowards(v.z, 0f, airDeceleration * Time.fixedDeltaTime);
        }

        rb.velocity = v;
    }

    // 地面检测（只把“足够平”的面当地面）
    void UpdateGroundInfo()
    {
        float radius = Mathf.Max(0.01f, capsule.radius * 0.95f);
        Vector3 origin = transform.position + Vector3.up * (radius + 0.02f);
        float castDist = groundCheckOffset + 0.2f;

        if (Physics.SphereCast(origin, radius, Vector3.down, out RaycastHit hit, castDist, groundMask, QueryTriggerInteraction.Ignore))
        {
            groundNormal = hit.normal;
            isGrounded = hit.normal.y >= MinGroundDot;
        }
        else
        {
            groundNormal = Vector3.up;
            isGrounded = false;
        }
    }

    // 简易 StepOffset（仅地面时）
    void TryStepOffset()
    {
        if (inputWorld.sqrMagnitude < 1e-4f) return;

        Vector3 fwd = inputWorld.normalized;
        Vector3 feet = transform.position + Vector3.up * (capsule.radius + 0.02f);

        if (Physics.SphereCast(feet, capsule.radius * 0.95f, fwd, out _, stepCheckDistance, groundMask, QueryTriggerInteraction.Ignore))
        {
            Vector3 high = feet + Vector3.up * maxStepHeight;
            if (!Physics.SphereCast(high, capsule.radius * 0.9f, fwd, out _, stepCheckDistance, groundMask, QueryTriggerInteraction.Ignore))
            {
                rb.position += Vector3.up * (maxStepHeight + 0.02f);
            }
        }
    }
}



