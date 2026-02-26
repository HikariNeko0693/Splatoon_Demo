using UnityEngine;

public static class CameraSettings
{
    public const float DefaultX = 1f;
    public const float DefaultY = 1f;

    public const float Min = 0.2f;
    public const float Max = 3f;

    public static float X = DefaultX;
    public static float Y = DefaultY;

    public static void Load()
    {
        X = PlayerPrefs.GetFloat("CameraX", DefaultX);
        Y = PlayerPrefs.GetFloat("CameraY", DefaultY);
    }

    public static void Save()
    {
        PlayerPrefs.SetFloat("CameraX", X);
        PlayerPrefs.SetFloat("CameraY", Y);
        PlayerPrefs.Save();
    }

    public static void ResetToDefault()
    {
        X = DefaultX;
        Y = DefaultY;
        Save();
    }
}
