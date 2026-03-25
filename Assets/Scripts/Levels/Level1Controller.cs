using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class Level1Controller : MonoBehaviour
{
    [Header("Paint Targets")]
    public Paintable[] paintables;

    [Header("Win Condition")]
    [Range(0f, 1f)]
    // 由于涂墨计算是包含整个uv，而场景内方块包含遮挡关系，因此为求简单处理直接测试涂满表面的涂墨率并设为最后涂满通关的目标值
    public float winThreshold = 0.55f;  

    public float checkInterval = 0.5f;

    public static event Action OnLevelCompleted;

    float timer;
    bool hasCompleted = false;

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
        int paintedPixels = 0;
        int totalPixels = 0;

        foreach (var p in paintables)
        {
            if (p == null) continue;

            paintedPixels += p.CalculatePaintedPixels();
            totalPixels += p.GetTotalPixels();
        }

        if (totalPixels == 0) return;

        float coverage = (float)paintedPixels / totalPixels;

        if (coverage >= winThreshold)
        {
            hasCompleted = true;
            OnLevelCompleted?.Invoke();
        }
    }
}
