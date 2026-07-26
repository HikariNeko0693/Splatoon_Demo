using System.Collections.Generic;
using System.Diagnostics;
using Unity.Collections;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum PaintCoverageSampleMode
{
    FullResolutionReadback,
    DownsampledReadback
}

public struct PaintCoverageResult
{
    public int paintedPixels;
    public int totalPixels;
    public int sourcePixels;
    public int paintableCount;
    public int sampleWidth;
    public int sampleHeight;
    public float coverage;
    public float elapsedMs;
    public PaintCoverageSampleMode sampleMode;
}

public static class PaintCoverageSampler
{
    const float DefaultThreshold = 0.01f;
    const int DefaultDownsampleResolution = 256;

    static readonly ProfilerMarker SampleMarker = new ProfilerMarker("PaintCoverageSampler.Sample");
    static readonly Dictionary<RenderTexture, CachedReadbackResources> CachedResources = new Dictionary<RenderTexture, CachedReadbackResources>();
    static readonly Stopwatch Stopwatch = new Stopwatch();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Initialize()
    {
        SceneManager.sceneUnloaded -= OnSceneUnloaded;
        SceneManager.sceneUnloaded += OnSceneUnloaded;
        ClearCache();
    }

    public static PaintCoverageResult Sample(
        Paintable[] paintables,
        float threshold = DefaultThreshold,
        PaintCoverageSampleMode sampleMode = PaintCoverageSampleMode.DownsampledReadback,
        int downsampleResolution = DefaultDownsampleResolution)
    {
        PaintCoverageResult result = new PaintCoverageResult
        {
            sampleMode = sampleMode
        };

        if (paintables == null || paintables.Length == 0)
            return result;

        downsampleResolution = Mathf.Max(1, downsampleResolution);

        using (SampleMarker.Auto())
        {
            Stopwatch.Restart();

            for (int i = 0; i < paintables.Length; i++)
            {
                Paintable paintable = paintables[i];
                if (paintable == null) continue;

                RenderTexture mask = paintable.getMask();
                if (mask == null) continue;

                result.paintableCount++;
                result.sourcePixels += mask.width * mask.height;
                result.paintedPixels += CountPaintedPixels(mask, threshold, sampleMode, downsampleResolution, out int sampledPixels, out int sampleWidth, out int sampleHeight);
                result.totalPixels += sampledPixels;
                result.sampleWidth = Mathf.Max(result.sampleWidth, sampleWidth);
                result.sampleHeight = Mathf.Max(result.sampleHeight, sampleHeight);
            }

            Stopwatch.Stop();
        }

        result.coverage = result.totalPixels > 0
            ? (float)result.paintedPixels / result.totalPixels
            : 0f;
        result.elapsedMs = (float)Stopwatch.Elapsed.TotalMilliseconds;

        return result;
    }

    public static void ClearCache()
    {
        foreach (CachedReadbackResources resources in CachedResources.Values)
        {
            resources.Release();
        }

        CachedResources.Clear();
    }

    static void OnSceneUnloaded(Scene scene)
    {
        ClearCache();
    }

    static int CountPaintedPixels(
        RenderTexture renderTexture,
        float threshold,
        PaintCoverageSampleMode sampleMode,
        int downsampleResolution,
        out int sampledPixels,
        out int sampleWidth,
        out int sampleHeight)
    {
        RenderTexture source = GetSamplingSource(renderTexture, sampleMode, downsampleResolution);
        Texture2D readback = GetReadbackTexture(renderTexture, source.width, source.height);
        RenderTexture previous = RenderTexture.active;

        try
        {
            RenderTexture.active = source;
            readback.ReadPixels(new Rect(0, 0, source.width, source.height), 0, 0, false);
            readback.Apply(false, false);
        }
        finally
        {
            RenderTexture.active = previous;
        }

        sampleWidth = source.width;
        sampleHeight = source.height;
        sampledPixels = source.width * source.height;

        byte thresholdByte = (byte)Mathf.Clamp(Mathf.RoundToInt(threshold * 255f), 0, 255);
        NativeArray<byte> pixels = readback.GetRawTextureData<byte>();
        int paintedPixels = 0;

        for (int i = 0; i < pixels.Length; i++)
        {
            if (pixels[i] > thresholdByte)
                paintedPixels++;
        }

        return paintedPixels;
    }

    static RenderTexture GetSamplingSource(RenderTexture renderTexture, PaintCoverageSampleMode sampleMode, int downsampleResolution)
    {
        if (sampleMode == PaintCoverageSampleMode.FullResolutionReadback)
            return renderTexture;

        int width = Mathf.Min(downsampleResolution, renderTexture.width);
        int height = Mathf.Min(downsampleResolution, renderTexture.height);
        CachedReadbackResources resources = GetResources(renderTexture);
        RenderTexture downsampleTexture = resources.GetDownsampleTexture(width, height);
        Graphics.Blit(renderTexture, downsampleTexture);

        return downsampleTexture;
    }

    static Texture2D GetReadbackTexture(RenderTexture renderTexture, int width, int height)
    {
        CachedReadbackResources resources = GetResources(renderTexture);
        return resources.GetReadbackTexture(width, height);
    }

    static CachedReadbackResources GetResources(RenderTexture renderTexture)
    {
        if (CachedResources.TryGetValue(renderTexture, out CachedReadbackResources resources))
            return resources;

        resources = new CachedReadbackResources();
        CachedResources[renderTexture] = resources;
        return resources;
    }

    class CachedReadbackResources
    {
        Texture2D readbackTexture;
        RenderTexture downsampleTexture;

        public Texture2D GetReadbackTexture(int width, int height)
        {
            if (readbackTexture != null && readbackTexture.width == width && readbackTexture.height == height)
                return readbackTexture;

            if (readbackTexture != null)
                Object.Destroy(readbackTexture);

            readbackTexture = new Texture2D(width, height, TextureFormat.R8, false, false);
            readbackTexture.hideFlags = HideFlags.HideAndDontSave;
            return readbackTexture;
        }

        public RenderTexture GetDownsampleTexture(int width, int height)
        {
            if (downsampleTexture != null && downsampleTexture.width == width && downsampleTexture.height == height)
                return downsampleTexture;

            if (downsampleTexture != null)
            {
                downsampleTexture.Release();
                Object.Destroy(downsampleTexture);
            }

            downsampleTexture = new RenderTexture(width, height, 0, RenderTextureFormat.ARGB32);
            downsampleTexture.filterMode = FilterMode.Bilinear;
            downsampleTexture.hideFlags = HideFlags.HideAndDontSave;
            downsampleTexture.Create();
            return downsampleTexture;
        }

        public void Release()
        {
            if (readbackTexture != null)
                Object.Destroy(readbackTexture);

            if (downsampleTexture != null)
            {
                downsampleTexture.Release();
                Object.Destroy(downsampleTexture);
            }

            readbackTexture = null;
            downsampleTexture = null;
        }
    }
}
