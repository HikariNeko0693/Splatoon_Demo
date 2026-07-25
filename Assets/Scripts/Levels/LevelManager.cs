using UnityEngine;

public static class LevelManager
{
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
        int levelToLoad = Mathf.Max(UnlockedLevel, 1);
        LevelConfig config = GetLevelConfig(levelToLoad);

        if (config == null)
        {
            Debug.LogWarning("[LevelManager] No config found for UnlockedLevel = " + UnlockedLevel + ". Returning to lobby.");
            SceneLoader.Instance.SwitchScene("MixAndJam");
            return;
        }

        if (string.IsNullOrEmpty(config.sceneName))
        {
            Debug.LogError("[LevelManager] Empty sceneName in LevelConfig. levelID = " + config.levelID);
            return;
        }

        if (!Application.CanStreamedLevelBeLoaded(config.sceneName))
        {
            Debug.LogError("[LevelManager] Scene is not available in Build Settings. levelID = " + config.levelID + ", sceneName = " + config.sceneName);
            SceneLoader.Instance.SwitchScene("MixAndJam");
            return;
        }

        Debug.Log("[LevelManager] LoadCurrentLevel called, UnlockedLevel = " + UnlockedLevel + ", levelID = " + config.levelID + ", loading " + config.sceneName);

        SceneLoader.Instance.SwitchScene(config.sceneName);
    }

    public static void AdvanceLevel()
    {
        CompleteLevel(UnlockedLevel);
    }

    public static void CompleteLevel(int levelID)
    {
        LevelConfig config = GetLevelConfig(levelID);
        if (config == null)
        {
            Debug.LogWarning("[LevelManager] CompleteLevel skipped. Missing LevelConfig for levelID = " + levelID);
            return;
        }

        if (config.rewardCoin > 0)
        {
            SaveManager.Instance.AddMoney(config.rewardCoin);
        }

        int nextUnlockedLevel = config.nextLevelID > 0 ? config.nextLevelID : config.levelID + 1;
        if (nextUnlockedLevel > UnlockedLevel)
        {
            UnlockedLevel = nextUnlockedLevel;
        }
        else
        {
            SaveManager.Instance.Save();
        }

        Debug.Log("[LevelManager] CompleteLevel levelID = " + config.levelID
            + ", rewardCoin = " + config.rewardCoin
            + ", nextLevelID = " + config.nextLevelID
            + ", UnlockedLevel = " + UnlockedLevel);
    }

    public static bool IsAllCompleted()
    {
        return GetLevelConfig(Mathf.Max(UnlockedLevel, 1)) == null;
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

    public static LevelConfig GetCurrentLevelConfig()
    {
        return GetLevelConfig(Mathf.Max(UnlockedLevel, 1));
    }

    public static LevelConfig GetLevelConfig(int levelID)
    {
        return LevelConfigLoader.GetLevelConfig(levelID);
    }
}
