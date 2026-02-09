using UnityEngine;

public class Paintable : MonoBehaviour
{
    const int TEXTURE_SIZE = 1024;

    public float extendsIslandOffset = 1;

    RenderTexture extendIslandsRenderTexture;
    RenderTexture uvIslandsRenderTexture;
    RenderTexture maskRenderTexture;
    RenderTexture supportTexture;

    Renderer rend;

    int maskTextureID = Shader.PropertyToID("_MaskTexture");

    public RenderTexture getMask() => maskRenderTexture;
    public RenderTexture getUVIslands() => uvIslandsRenderTexture;
    public RenderTexture getExtend() => extendIslandsRenderTexture;
    public RenderTexture getSupport() => supportTexture;
    public Renderer getRenderer() => rend;

    // 新增：总像素数，用于覆盖率计算
    public int GetTotalPixels()
    {
        if (maskRenderTexture == null) return 0;
        return maskRenderTexture.width * maskRenderTexture.height;
    }

    void Start()
    {
        maskRenderTexture = new RenderTexture(TEXTURE_SIZE, TEXTURE_SIZE, 0);
        maskRenderTexture.filterMode = FilterMode.Bilinear;

        extendIslandsRenderTexture = new RenderTexture(TEXTURE_SIZE, TEXTURE_SIZE, 0);
        extendIslandsRenderTexture.filterMode = FilterMode.Bilinear;

        uvIslandsRenderTexture = new RenderTexture(TEXTURE_SIZE, TEXTURE_SIZE, 0);
        uvIslandsRenderTexture.filterMode = FilterMode.Bilinear;

        supportTexture = new RenderTexture(TEXTURE_SIZE, TEXTURE_SIZE, 0);
        supportTexture.filterMode = FilterMode.Bilinear;

        rend = GetComponent<Renderer>();
        rend.material.SetTexture(maskTextureID, extendIslandsRenderTexture);

        PaintManager.instance.initTextures(this);
    }

    void OnDisable()
    {
        maskRenderTexture.Release();
        uvIslandsRenderTexture.Release();
        extendIslandsRenderTexture.Release();
        supportTexture.Release();
    }

    /*
    // 新增：涂墨统计功能
    public int CalculatePaintedPixels(float threshold = 0.01f)
    {
        RenderTexture rt = maskRenderTexture;

        RenderTexture.active = rt;

        Texture2D tex = new Texture2D(
            rt.width,
            rt.height,
            TextureFormat.R8,
            false
        );

        tex.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0);
        tex.Apply();

        RenderTexture.active = null;

        Color[] pixels = tex.GetPixels();
        int painted = 0;

        for (int i = 0; i < pixels.Length; i++)
        {
            if (pixels[i].r > threshold)
                painted++;
        }

        Object.Destroy(tex);
        return painted;
    }
    */

    // 新增：已涂墨像素统计
    public int CalculatePaintedPixels(float threshold = 0.01f)
    {
        if (maskRenderTexture == null) return 0;

        RenderTexture rt = maskRenderTexture;
        RenderTexture prev = RenderTexture.active;

        RenderTexture.active = rt;

        Texture2D tex = new Texture2D(
            rt.width,
            rt.height,
            TextureFormat.R8,
            false
        );

        tex.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0);
        tex.Apply();

        RenderTexture.active = prev;

        Color[] pixels = tex.GetPixels();
        int painted = 0;

        for (int i = 0; i < pixels.Length; i++)
        {
            if (pixels[i].r > threshold)
                painted++;
        }

        Destroy(tex);
        return painted;
    }
}