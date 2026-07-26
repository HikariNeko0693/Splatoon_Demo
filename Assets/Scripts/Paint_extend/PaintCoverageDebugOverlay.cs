using UnityEngine;

public class PaintCoverageDebugOverlay : MonoBehaviour
{
    public Paintable[] paintables;
    public float updateInterval = 0.5f;
    public PaintCoverageSampleMode coverageSampleMode = PaintCoverageSampleMode.DownsampledReadback;
    public int downsampleResolution = 256;
    public bool showOverlay = true;
    public bool showRenderTextureDetails = true;
    public int maxRenderTextureRows = 12;

    PaintCoverageResult lastResult;
    PaintRuntimeDiagnosticsResult diagnosticsResult;
    float timer;
    string[] displayLines = new string[20];
    int displayLineCount;

    void Update()
    {
        timer += Time.deltaTime;
        if (timer < updateInterval)
            return;

        timer = 0f;
        lastResult = PaintCoverageSampler.Sample(paintables, 0.01f, coverageSampleMode, downsampleResolution);
        diagnosticsResult = PaintRuntimeDiagnostics.Collect(paintables);
        RefreshLabels();
    }

    void OnGUI()
    {
        if (!showOverlay)
            return;

        const int width = 560;
        const int lineHeight = 22;
        int height = 18 + displayLineCount * lineHeight;
        Rect background = new Rect(16, 16, width, height);
        GUI.Box(background, GUIContent.none);

        for (int i = 0; i < displayLineCount; i++)
            GUI.Label(new Rect(28, 24 + i * lineHeight, width - 24, lineHeight), displayLines[i]);
    }

    void RefreshLabels()
    {
        displayLineCount = 0;

        AddLine("Paint Runtime Diagnostics");
        AddLine(string.Format("Sample Mode    : {0} ({1}x{2})", lastResult.sampleMode, lastResult.sampleWidth, lastResult.sampleHeight));
        AddLine(string.Format("Coverage       : {0:F1}% ({1} / {2})", lastResult.coverage * 100f, lastResult.paintedPixels, lastResult.totalPixels));
        AddLine(string.Format("Source Pixels  : {0}", lastResult.sourcePixels));
        AddLine(string.Format("Sample Cost    : {0:F2} ms / {1:F1}s", lastResult.elapsedMs, updateInterval));
        AddLine(string.Format("Paintables     : {0}", diagnosticsResult.paintableCount));
        AddLine(string.Format("Paint RTs      : {0} / {1:F2} MB estimated", diagnosticsResult.renderTextureCount, diagnosticsResult.estimatedMemoryMB));

        if (!showRenderTextureDetails || diagnosticsResult.renderTextures == null)
            return;

        AddLine("RT Details     : Owner | Slot | Size | Format | Memory");

        int rowCount = Mathf.Min(maxRenderTextureRows, diagnosticsResult.renderTextures.Count);
        for (int i = 0; i < rowCount; i++)
        {
            PaintRenderTextureInfo info = diagnosticsResult.renderTextures[i];
            AddLine(string.Format("{0} | {1} | {2} | {3} | {4:F2} MB",
                info.ownerName,
                info.slotName,
                info.sizeLabel,
                info.formatLabel,
                info.estimatedMemoryMB));
        }

        if (diagnosticsResult.renderTextures.Count > rowCount)
            AddLine(string.Format("... {0} more RT entries", diagnosticsResult.renderTextures.Count - rowCount));
    }

    void AddLine(string line)
    {
        if (displayLineCount >= displayLines.Length)
            return;

        displayLines[displayLineCount] = line;
        displayLineCount++;
    }
}
