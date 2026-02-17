using UnityEngine;

public class Movement: MonoBehaviour
{
    // ShootingSystem 直接写入这个字段：input.blockRotationPlayer = Input.GetMouseButton(0);
    [Header("Adapter")]
    public bool blockRotationPlayer = false;

    [Range(0.01f, 1f)]
    public float desiredRotationSpeed = 0.1f;

    Transform cam;

    void Awake()
    {
        cam = Camera.main ? Camera.main.transform : null;
    }

    // ShootingSystem 调用：input.RotateToCamera(transform);
    public void RotateToCamera(Transform t)
    {
        if (!cam) cam = Camera.main ? Camera.main.transform : null;
        Vector3 fwd = cam ? cam.forward : t.forward;
        fwd.y = 0f;
        if (fwd.sqrMagnitude < 1e-6f) return;

        Quaternion target = Quaternion.LookRotation(fwd.normalized, Vector3.up);
        // 注意：Slerp 的第三个参数是“插值系数”，这里用一个平滑系数近似原实现
        t.rotation = Quaternion.Slerp(t.rotation, target, desiredRotationSpeed);
    }
}
