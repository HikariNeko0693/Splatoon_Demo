using UnityEngine;

public class WeaponPreviewRotation : MonoBehaviour
{
    [Header("Target")]
    [Tooltip("需要旋转的物体（一般是武器或外层 Wrapper）")]
    public Transform target;

    [Header("Keyboard Rotation")]
    public float keyboardRotateSpeed = 120f; // 度/秒

    [Header("Mouse Rotation")]
    public bool enableMouseRotate = true;
    public float mouseRotateSpeed = 0.3f;

    private Vector3 lastMousePos;
    private bool isDragging = false;

    void Update()
    {
        if (target == null) return;

        HandleKeyboardRotate();
        if (enableMouseRotate)
            HandleMouseRotate();
    }

    // 键盘 Q/E 控制旋转
    private void HandleKeyboardRotate()
    {
        float rotateDir = 0f;

        if (Input.GetKey(KeyCode.Q))
            rotateDir = 1f;
        else if (Input.GetKey(KeyCode.E))
            rotateDir = -1f;

        if (rotateDir != 0f)
        {
            target.Rotate(Vector3.up, rotateDir * keyboardRotateSpeed * Time.deltaTime, Space.World);
        }
    }

    // 鼠标拖拽旋转（左键）
    private void HandleMouseRotate()
    {
        if (Input.GetMouseButtonDown(0))
        {
            isDragging = true;
            lastMousePos = Input.mousePosition;
        }

        if (Input.GetMouseButtonUp(0))
        {
            isDragging = false;
        }

        if (!isDragging)
            return;

        Vector3 delta = Input.mousePosition - lastMousePos;
        lastMousePos = Input.mousePosition;

        float rotateY = -delta.x * mouseRotateSpeed;
        target.Rotate(Vector3.up, rotateY, Space.World);
    }
}