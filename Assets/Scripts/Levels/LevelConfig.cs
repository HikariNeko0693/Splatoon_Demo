using System;
using System.Collections.Generic;

[Serializable]
public class LevelConfig
{
    public int levelID;
    public string sceneName;
    public float targetInkCoverage;
    public int rewardCoin;
    public int nextLevelID;
}

[Serializable]
public class LevelConfigDatabase
{
    public List<LevelConfig> levels = new List<LevelConfig>();
}
