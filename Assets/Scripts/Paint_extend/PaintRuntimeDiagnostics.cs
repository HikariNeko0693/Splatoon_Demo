using System.Collections.Generic;
using UnityEngine;

public struct PaintRenderTextureInfo
{
    public string ownerName;
    public string slotName;
    public string sizeLabel;
    public string formatLabel;
    public float estimatedMemoryMB;
    public bool isValid;
}

public struct PaintRuntimeDiagnosticsResult
{
    public int paintableCount;
    public int renderTextureCount;
    public float estimatedMemoryMB;
    public List<PaintRenderTextureInfo> renderTextures;
}

public static class PaintRuntimeDiagnostics
{
    public static PaintRuntimeDiagnosticsResult Collect(Paintable[] paintables)
    {
        PaintRuntimeDiagnosticsResult result = new PaintRuntimeDiagnosticsResult
        {
            renderTextures = new List<PaintRenderTextureInfo>()
        };

        if (paintables == null)
            return result;

        for (int i = 0; i < paintables.Length; i++)
        {
            Paintable paintable = paintables[i];
            if (paintable == null)
                continue;

            result.paintableCount++;

            AddRenderTexture(result.renderTextures, paintable, "Mask", paintable.getMask());
            AddRenderTexture(result.renderTextures, paintable, "UV", paintable.getUVIslands());
            AddRenderTexture(result.renderTextures, paintable, "Extend", paintable.getExtend());
            AddRenderTexture(result.renderTextures, paintable, "Support", paintable.getSupport());
        }

        result.renderTextureCount = result.renderTextures.Count;
        for (int i = 0; i < result.renderTextures.Count; i++)
            result.estimatedMemoryMB += result.renderTextures[i].estimatedMemoryMB;

        return result;
    }

    static void AddRenderTexture(List<PaintRenderTextureInfo> output, Paintable paintable, string slotName, RenderTexture renderTexture)
    {
        PaintRenderTextureInfo info = new PaintRenderTextureInfo
        {
            ownerName = paintable.gameObject.name,
            slotName = slotName
        };

        if (renderTexture == null)
        {
            info.sizeLabel = "Missing";
            info.formatLabel = "-";
            info.estimatedMemoryMB = 0f;
            info.isValid = false;
            output.Add(info);
            return;
        }

        info.sizeLabel = renderTexture.width + "x" + renderTexture.height;
        info.formatLabel = renderTexture.format.ToString();
        info.estimatedMemoryMB = EstimateMemoryMB(renderTexture);
        info.isValid = true;
        output.Add(info);
    }

    static float EstimateMemoryMB(RenderTexture renderTexture)
    {
        int bytesPerPixel = EstimateBytesPerPixel(renderTexture.format);
        long bytes = (long)renderTexture.width * renderTexture.height * bytesPerPixel;
        return bytes / (1024f * 1024f);
    }

    static int EstimateBytesPerPixel(RenderTextureFormat format)
    {
        switch (format)
        {
            case RenderTextureFormat.ARGB32:
            case RenderTextureFormat.Default:
            case RenderTextureFormat.DefaultHDR:
                return 4;
            case RenderTextureFormat.ARGBHalf:
                return 8;
            case RenderTextureFormat.ARGBFloat:
                return 16;
            case RenderTextureFormat.R8:
                return 1;
            case RenderTextureFormat.RHalf:
                return 2;
            case RenderTextureFormat.RFloat:
            case RenderTextureFormat.Depth:
                return 4;
            default:
                return 4;
        }
    }
}
