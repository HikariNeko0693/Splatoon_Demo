using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class Level1Controller : MonoBehaviour
{
    [Header("Level Config")]
    public int levelID = 1;

    [Header("Paint Targets")]
    public Paintable[] paintables;

    [Header("Win Condition")]
    [Range(0f, 1f)]
    // 由于涂墨计算是包含整个uv，而场景内方块包含遮挡关系，因此为求简单处理直接测试涂满表面的涂墨率并设为最后涂满通关的目标值
    public float winThreshold = 0.55f;  

    public float checkInterval = 0.5f;

    [Header("Coverage Sampling")]
    public PaintCoverageSampleMode coverageSampleMode = PaintCoverageSampleMode.DownsampledReadback;
    public int downsampleResolution = 256;

    public static event Action<int> OnLevelCompleted;

    float timer;
    bool hasCompleted = false;
    float targetInkCoverage;
    PaintCoverageResult lastCoverageResult;

    void Start()
    {
        LevelConfig config = LevelConfigLoader.GetLevelConfig(levelID);
        if (config != null)
        {
            targetInkCoverage = config.targetInkCoverage;
            Debug.Log("[Level1Controller] Loaded LevelConfig: levelID=" + levelID + ", targetInkCoverage=" + targetInkCoverage);
        }
        else
        {
            targetInkCoverage = winThreshold;
            Debug.LogWarning("[Level1Controller] LevelConfig not found, fallback to winThreshold=" + winThreshold);
        }
    }

    void Update()
    {
        if (hasCompleted) return;

        // 覆盖率统计使用低频轮询，而不是每帧计算；
        // 这是因为底层统计涉及 RenderTexture 回读，频率过高会带来明显开销。
        timer += Time.deltaTime;
        if (timer >= checkInterval)
        {
            timer = 0f;
            CheckProgress();
        }
    }

    // 汇总关卡内所有 Paintable 的已涂像素和总像素，
    // 计算全局覆盖率，并在达到阈值时触发关卡完成事件。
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
