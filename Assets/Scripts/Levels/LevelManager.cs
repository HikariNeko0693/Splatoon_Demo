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

        Debug.Log("[LevelManager] LoadCurrentLevel called, UnlockedLevel = " + UnlockedLevel + ", loading " + levelScenes[levelToLoad - 1]);

        string sceneName = levelScenes[levelToLoad - 1];

        SceneLoader.Instance.SwitchScene(sceneName);
    }

    public static void AdvanceLevel()
    {
        Debug.Log("[LevelManager] Before AdvanceLevel, UnlockedLevel = " + UnlockedLevel);

        if (UnlockedLevel < MaxLevel)
        {
            UnlockedLevel++;
            Debug.Log("[LevelManager] After AdvanceLevel, UnlockedLevel = " + UnlockedLevel);
            SaveManager.Instance.Save();
        }
        else
        {
            Debug.Log("[LevelManager] Already at MaxLevel, nothing to advance.");
        }
    }

    public static bool IsAllCompleted()
    {
        return UnlockedLevel > MaxLevel;
    }

    public static void ResetProgress()
    {
        SaveManager.Instance.CurrentData.unlockedLevel = 1;
        SaveManager.Instance.Save();

        Debug.Log("[LevelManager] Progress reset. Current UnlockedLevel = " + GetCurrentLevelNumber());
    }

    public static int GetCurrentLevelNumber()
    {
        return UnlockedLevel;
    }
}
