/*
using UnityEngine;

public class PaintDebugUI : MonoBehaviour
{
    public Paintable paintable;

    int paintedPixels;
    float timer;

    public float updateInterval = 0.5f; // 每 0.5 秒统计一次

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= updateInterval)
        {
            timer = 0f;
            paintedPixels = paintable.CalculatePaintedPixels();
        }
    }

    void OnGUI()
    {
        GUI.Label(
            new Rect(20, 20, 400, 30),
            $"Painted Pixels (P): {(int)paintedPixels / 10000}"
        );
    }
}
*/

using UnityEngine;

public class PaintDebugUI : MonoBehaviour
{
    public Paintable[] paintables;

    int paintedPixels;
    int totalPixels;
    float coverage;

    float timer;
    public float updateInterval = 0.5f;

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= updateInterval)
        {
            timer = 0f;
            Recalculate();
        }
    }

    void Recalculate()
    {
        paintedPixels = 0;
        totalPixels = 0;

        foreach (var p in paintables)
        {
            if (p == null) continue;

            paintedPixels += p.CalculatePaintedPixels();
            totalPixels += p.GetTotalPixels();
        }

        coverage = totalPixels > 0
            ? (float)paintedPixels / totalPixels
            : 0f;
    }

    void OnGUI()
    {
        GUI.Label(new Rect(20, 20, 400, 25),
            $"Painted Pixels : {paintedPixels / 10000}");

        GUI.Label(new Rect(20, 45, 400, 25),
            $"Coverage       : {(coverage * 100f):F1}%");
    }
}