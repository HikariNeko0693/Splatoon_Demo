using UnityEngine;

public static class LevelManager
{
    static string[] levelScenes = { "Level1", "Level2" };

    static int MaxLevel => levelScenes.Length;

    static int UnlockedLevel
    {
        get => SaveManager.Instance.CurrentData.unlockedLevel;
        set
        {
            SaveManager.Instance.CurrentData.unlockedLevel = value;
            SaveManager.Instance.Save();
        }
    }

    public static void LoadCurrentLevel()
    {
        int levelToLoad = Mathf.Clamp(UnlockedLevel, 1, MaxLevel);

        string sceneName = levelScenes[levelToLoad - 1];

        SceneLoader.Instance.SwitchScene(sceneName);
    }

    public static void AdvanceLevel()
    {
        if (UnlockedLevel <= MaxLevel)
        {
            UnlockedLevel++;
        }
    }

    public static bool IsAllCompleted()
    {
        return UnlockedLevel > MaxLevel;
    }

    public static void ResetProgress()
    {
        UnlockedLevel = 1;
    }

    public static int GetCurrentLevelNumber()
    {
        return UnlockedLevel;
    }
}
