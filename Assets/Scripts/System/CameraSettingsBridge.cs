using UnityEngine;

public class CameraSettingsBridge : MonoBehaviour
{
    public static CameraSettingsBridge Instance { get; private set; }

    [Range(0.1f, 5f)]
    public float mouseSensitivity = 1f;
    public bool invertY = false;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else Destroy(gameObject);
    }

    // SettingPanel µ÷ÓÃ
    public void SetMouseSensitivity(float s) { mouseSensitivity = Mathf.Clamp(s, 0.1f, 5f); }
    public void SetInvertY(bool inv) { invertY = inv; }
}
