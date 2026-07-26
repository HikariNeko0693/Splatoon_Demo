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

    [Header("Coverage Sampling")]
    public PaintCoverageSampleMode coverageSampleMode = PaintCoverageSampleMode.DownsampledReadback;
    public int downsampleResolution = 256;

    public static event Action<int> OnLevelCompleted;

    float timer;
    bool hasCompleted;
    float targetInkCoverage;
    PaintCoverageResult lastCoverageResult;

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
        lastCoverageResult = PaintCoverageSampler.Sample(paintables, 0.01f, coverageSampleMode, downsampleResolution);
        if (lastCoverageResult.totalPixels == 0) return;

        if (lastCoverageResult.coverage >= targetInkCoverage)
        {
            hasCompleted = true;
            OnLevelCompleted?.Invoke(levelID);
        }
    }
}
