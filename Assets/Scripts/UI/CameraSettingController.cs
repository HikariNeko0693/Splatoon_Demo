using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CameraSettingController : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] Slider sliderX;
    [SerializeField] Slider sliderY;
    [SerializeField] TMP_Text textXValue;
    [SerializeField] TMP_Text textYValue;
    [SerializeField] Button resetButton;

    void Start()
    {
        CameraSettings.Load();

        InitializeSliders();
        UpdateUI();
        RegisterEvents();
    }

    void InitializeSliders()
    {
        sliderX.minValue = CameraSettings.Min;
        sliderX.maxValue = CameraSettings.Max;
        sliderX.wholeNumbers = false;

        sliderY.minValue = CameraSettings.Min;
        sliderY.maxValue = CameraSettings.Max;
        sliderY.wholeNumbers = false;

        sliderX.value = CameraSettings.X;
        sliderY.value = CameraSettings.Y;
    }

    void RegisterEvents()
    {
        sliderX.onValueChanged.AddListener(OnXChanged);
        sliderY.onValueChanged.AddListener(OnYChanged);
        resetButton.onClick.AddListener(OnResetClicked);
    }

    void OnXChanged(float value)
    {
        CameraSettings.X = value;
        CameraSettings.Save();
        UpdateUI();
    }

    void OnYChanged(float value)
    {
        CameraSettings.Y = value;
        CameraSettings.Save();
        UpdateUI();
    }

    void OnResetClicked()
    {
        CameraSettings.ResetToDefault();

        sliderX.value = CameraSettings.X;
        sliderY.value = CameraSettings.Y;

        UpdateUI();
    }

    void UpdateUI()
    {
        textXValue.text = CameraSettings.X.ToString("F2");
        textYValue.text = CameraSettings.Y.ToString("F2");
    }
}
