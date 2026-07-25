using System;
using UnityEngine;

public class InkCoverageLevelController : MonoBehaviour
{
    [Header("Level Config")]
    public int levelID = 1;

    [Header("Paint Targets")]
    public Paintable[] paintables;

    [Header("Fallback Win Condition")]
    [Range(0f, 1f)]
    public float fallbackTargetInkCoverage = 0.5f;

    public float checkInterval = 0.5f;

    public static event Action<int> OnLevelCompleted;

    float timer;
    bool hasCompleted;
    float targetInkCoverage;

    void Start()
    {
        LevelConfig config = LevelConfigLoader.GetLevelConfig(levelID);
        if (config != null)
        {
            targetInkCoverage = config.targetInkCoverage;
            Debug.Log("[InkCoverageLevelController] Loaded LevelConfig: levelID=" + levelID + ", targetInkCoverage=" + targetInkCoverage);
        }
        else
        {
            targetInkCoverage = fallbackTargetInkCoverage;
            Debug.LogWarning("[InkCoverageLevelController] LevelConfig not found, fallback to targetInkCoverage=" + fallbackTargetInkCoverage);
        }
    }

    void Update()
    {
        if (hasCompleted) return;

        timer += Time.deltaTime;
        if (timer >= checkInterval)
        {
            timer = 0f;
            CheckProgress();
        }
    }

    void CheckProgress()
    {
        int paintedPixels = 0;
        int totalPixels = 0;

        foreach (Paintable paintable in paintables)
        {
            if (paintable == null) continue;

            paintedPixels += paintable.CalculatePaintedPixels();
            totalPixels += paintable.GetTotalPixels();
        }

        if (totalPixels == 0) return;

        float coverage = (float)paintedPixels / totalPixels;
        if (coverage >= targetInkCoverage)
        {
            hasCompleted = true;
            OnLevelCompleted?.Invoke(levelID);
        }
    }
}
