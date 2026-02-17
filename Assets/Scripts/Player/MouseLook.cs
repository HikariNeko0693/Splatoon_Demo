using UnityEngine;

public class MouseLook : MonoBehaviour
{
    public Transform playerBody; // 玩家主体（用于左右转）
    public float mouseSensitivity = 100f;
    float xRotation = 0f;
    public float maxLookAngle = 89f;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked; // 锁定鼠标到游戏窗口
    }

    void Update()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        playerBody.Rotate(Vector3.up * mouseX); // 绕Y轴左右转（Yaw）

        xRotation -= mouseY; // 上下看是对摄像机本地旋转（Pitch）
        xRotation = Mathf.Clamp(xRotation, -maxLookAngle, maxLookAngle);
        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        if (Input.GetKeyDown(KeyCode.Escape)) // 可按 Esc 释放鼠标
        {
            Cursor.lockState = CursorLockMode.None;
        }
    }
}

