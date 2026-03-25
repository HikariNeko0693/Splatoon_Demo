using UnityEngine;

public class Paintable : MonoBehaviour
{
    const int TEXTURE_SIZE = 1024;

    public float extendsIslandOffset = 1;

    // maskRenderTexture: 原始涂墨遮罩，保存真实绘制结果，覆盖率统计基于它
    // uvIslandsRenderTexture: 物体 UV 岛信息，用于后续边缘扩展，减少 UV 缝
    // extendIslandsRenderTexture: 基于 mask + UV 岛扩展后的显示结果，材质实际显示它
    // supportTexture: 绘制过程中的辅助缓冲，避免直接对同一张 RT 读写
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

        // 显示层使用扩展后的纹理，而不是原始 mask；这样视觉上边缘更连续
        rend = GetComponent<Renderer>();
        rend.material.SetTexture(maskTextureID, extendIslandsRenderTexture);

        // 让管理器初始化 UV 数据，为后面的边缘扩展做准备
        PaintManager.instance.initTextures(this);
    }

    void OnDisable()
    {
        maskRenderTexture.Release();
        uvIslandsRenderTexture.Release();
        extendIslandsRenderTexture.Release();
        supportTexture.Release();
    }

    // 新增：已涂墨像素统计
    // 将 GPU 上的 mask RenderTexture 回读到 CPU，按阈值统计已涂墨像素数
    // ReadPixels 有同步开销，因此每0.5秒统计一次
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
