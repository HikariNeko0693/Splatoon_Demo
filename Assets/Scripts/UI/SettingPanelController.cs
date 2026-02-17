using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityTemplateProjects; // 确保能访问 SimpleCameraController

public class SettingPanelController : MonoBehaviour
{
    [Header("Sensitivity Settings")]
    public Slider mouseSensitivitySlider;
    public TextMeshProUGUI sensitivityValueText;

    [Header("Other Settings")]
    public Toggle invertYToggle;

    private SimpleCameraController cameraController; // 直接用具体类型

    private SettingsManager settingsMgr => SettingsManager.Instance;
    /*
    void Awake()
    {
        // 优先通过 Inspector（如果你手动拖了引用），否则查找场景中的 SimpleCameraController
        if (cameraController == null)
            cameraController = FindObjectOfType<SimpleCameraController>();

        if (cameraController == null)
            Debug.LogWarning("未找到 SimpleCameraController 实例，camera 设置将无法生效。");
    }

    void OnEnable()
    {
        // 先解绑，初始化，后绑定，防止初始化时触发回调
        if (mouseSensitivitySlider != null)
            mouseSensitivitySlider.onValueChanged.RemoveListener(OnMouseSensitivityChanged);
        if (invertYToggle != null)
            invertYToggle.onValueChanged.RemoveListener(OnInvertYChanged);

        InitializeUI();

        if (mouseSensitivitySlider != null)
            mouseSensitivitySlider.onValueChanged.AddListener(OnMouseSensitivityChanged);
        if (invertYToggle != null)
            invertYToggle.onValueChanged.AddListener(OnInvertYChanged);
    }

    void OnDisable()
    {
        // 解绑监听，保存设置
        if (mouseSensitivitySlider != null)
            mouseSensitivitySlider.onValueChanged.RemoveListener(OnMouseSensitivityChanged);
        if (invertYToggle != null)
            invertYToggle.onValueChanged.RemoveListener(OnInvertYChanged);

        SaveSettings();
    }

    void InitializeUI()
    {
        if (settingsMgr == null)
        {
            Debug.LogWarning("SettingsManager.Instance == null");
            return;
        }

        // slider 范围
        if (mouseSensitivitySlider != null)
        {
            mouseSensitivitySlider.minValue = 0.1f;
            mouseSensitivitySlider.maxValue = 5f;
            mouseSensitivitySlider.SetValueWithoutNotify(settingsMgr.currentSettings.mouseSensitivity);
            UpdateSensitivityText(settingsMgr.currentSettings.mouseSensitivity);
        }

        // toggle 初始化：优先使用 cameraController 的实时值，否则使用保存值
        if (invertYToggle != null)
        {
            bool invert = settingsMgr.currentSettings != null ? settingsMgr.currentSettings.invertY : false;
            if (cameraController != null) invert = cameraController.invertY;
            invertYToggle.SetIsOnWithoutNotify(invert);
        }

        // 立即应用保存的灵敏度到相机（如果找到相机）
        ApplySettingsToCamera();
    }

    public void OnMouseSensitivityChanged(float value)
    {
        CameraSettingsBridge.Instance?.SetMouseSensitivity(value);
        // 仍然更新 SettingsManager 存储
        SettingsManager.Instance.currentSettings.mouseSensitivity = value;
        UpdateSensitivityText(value);
    }

    public void OnInvertYChanged(bool isInverted)
    {
        CameraSettingsBridge.Instance?.SetInvertY(isInverted);
        SettingsManager.Instance.currentSettings.invertY = isInverted;
    }

    void UpdateSensitivityText(float value)
    {
        if (sensitivityValueText != null)
            sensitivityValueText.text = value.ToString("F1");


    void ApplySettingsToCamera()
    {
        if (cameraController == null || settingsMgr == null || settingsMgr.currentSettings == null) return;

        cameraController.SetMouseSensitivity(settingsMgr.currentSettings.mouseSensitivity);
    }

    public void SaveSettings()
    {
        if (settingsMgr != null)
        {
            settingsMgr.SaveSettings();
            Debug.Log("设置已保存");
        }
    }

    public void ResetToDefault()
    {
        if (settingsMgr == null) return;

        settingsMgr.currentSettings.mouseSensitivity = 1f;
        settingsMgr.currentSettings.invertY = false;

        if (mouseSensitivitySlider != null)
            mouseSensitivitySlider.SetValueWithoutNotify(1f);

        if (invertYToggle != null)
            invertYToggle.SetIsOnWithoutNotify(false);

        UpdateSensitivityText(1f);
        ApplySettingsToCamera();
        SaveSettings();
    }
*/
}
