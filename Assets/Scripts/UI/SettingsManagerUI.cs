using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SettingsManagerUI : MonoBehaviour
{
    public GameSettings currentSettings = new GameSettings();

    void Awake()
    {
        LoadSettings();
    }

    public void SaveSettings()
    {
        // 简单实现，实际可以改用PlayerPrefs
        Debug.Log("设置已保存: " + currentSettings.mouseSensitivity);
    }

    public void LoadSettings()
    {
        // 简单实现
        Debug.Log("设置已加载");
    }
}
