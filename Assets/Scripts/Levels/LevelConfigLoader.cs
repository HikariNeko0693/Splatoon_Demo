using System.Collections.Generic;
using UnityEngine;

public static class LevelConfigLoader
{
    private const string ConfigResourcePath = "Configs/levels";

    private static LevelConfigDatabase database;

    public static LevelConfig GetLevelConfig(int levelID)
    {
        EnsureLoaded();

        if (database == null || database.levels == null)
            return null;

        foreach (LevelConfig config in database.levels)
        {
            if (config != null && config.levelID == levelID)
                return config;
        }

        return null;
    }

    public static bool HasLevel(int levelID)
    {
        return GetLevelConfig(levelID) != null;
    }

    public static IReadOnlyList<LevelConfig> GetAllLevels()
    {
        EnsureLoaded();

        if (database == null || database.levels == null)
            return new List<LevelConfig>();

        return database.levels;
    }

    public static void Reload()
    {
        database = null;
        EnsureLoaded();
    }

    private static void EnsureLoaded()
    {
        if (database != null)
            return;

        TextAsset jsonAsset = Resources.Load<TextAsset>(ConfigResourcePath);
        if (jsonAsset == null)
        {
            Debug.LogError("[LevelConfigLoader] Missing config: Resources/" + ConfigResourcePath + ".json");
            database = new LevelConfigDatabase();
            return;
        }

        database = JsonUtility.FromJson<LevelConfigDatabase>(jsonAsset.text);
        if (database == null)
        {
            Debug.LogError("[LevelConfigLoader] Failed to parse level config JSON.");
            database = new LevelConfigDatabase();
            return;
        }

        if (database.levels == null)
            database.levels = new List<LevelConfig>();

        Debug.Log("[LevelConfigLoader] Loaded " + database.levels.Count + " level configs.");
    }
}
