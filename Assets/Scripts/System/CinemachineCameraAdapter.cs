using UnityEngine;
using Cinemachine;

[RequireComponent(typeof(CinemachineFreeLook))]
public class CinemachineCameraAdapter : MonoBehaviour
{
    public CinemachineFreeLook freeLook; // Inspector 可拖
    // 记录初始基础速度以便按比例缩放
    float baseXSpeed = 300f;
    float baseYSpeed = 2f;

    void Awake()
    {
        if (freeLook == null) freeLook = GetComponent<CinemachineFreeLook>();
        // 记录当前默认值（避免硬编码）
        baseXSpeed = (freeLook != null) ? freeLook.m_XAxis.m_MaxSpeed : baseXSpeed;
        baseYSpeed = (freeLook != null) ? freeLook.m_YAxis.m_MaxSpeed : baseYSpeed;
    }

    void Start()
    {
        // 初次应用当前 Bridge 值（如果存在）
        ApplyBridgeValues();
    }

    void OnEnable()
    {
        // 若你有 CameraService，可以订阅 OnControllableAvailable，这里直接每帧更新或定时更新也行
        ApplyBridgeValues();
    }

    void Update()
    {
        // 小开销：每帧检查并应用 bridge 的值，确保切场景/动态变化也能立即生效
        if (CameraSettingsBridge.Instance != null)
            ApplyBridgeValues();
    }

    void ApplyBridgeValues()
    {
        if (freeLook == null || CameraSettingsBridge.Instance == null) return;
        float s = CameraSettingsBridge.Instance.mouseSensitivity;
        freeLook.m_XAxis.m_MaxSpeed = baseXSpeed * s;
        freeLook.m_YAxis.m_MaxSpeed = baseYSpeed * s;
        // 注意：m_YAxis 并没有统一的 invert 接口，多数情况下要在输入端反转 delta
        // 因此我们不在这里直接设置 invert（见下面 ShootingSystem 改动）
    }
}


