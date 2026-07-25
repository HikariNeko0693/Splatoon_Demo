using UnityEngine;
using UnityEngine.Rendering;

public class PaintManager : Singleton<PaintManager>{

    public Shader texturePaint;
    public Shader extendIslands;

    int prepareUVID = Shader.PropertyToID("_PrepareUV");
    int positionID = Shader.PropertyToID("_PainterPosition");
    int hardnessID = Shader.PropertyToID("_Hardness");
    int strengthID = Shader.PropertyToID("_Strength");
    int radiusID = Shader.PropertyToID("_Radius");
    int blendOpID = Shader.PropertyToID("_BlendOp");
    int colorID = Shader.PropertyToID("_PainterColor");
    int textureID = Shader.PropertyToID("_MainTex");
    int uvOffsetID = Shader.PropertyToID("_OffsetUV");
    int uvIslandsID = Shader.PropertyToID("_UVIslands");

    Material paintMaterial;
    Material extendMaterial;

    CommandBuffer command;

    public override void Awake(){
        base.Awake();
        
        paintMaterial = new Material(texturePaint);
        extendMaterial = new Material(extendIslands);
        command = new CommandBuffer();  // 把多步 GPU 操作打包执行
        command.name = "CommmandBuffer - " + gameObject.name;
    }

    // 初始化每个 Paintable 的 UV 岛纹理，预生成 UV 信息，供后续 extend shader 做边缘扩展使用
    public void initTextures(Paintable paintable){
        RenderTexture mask = paintable.getMask();
        RenderTexture uvIslands = paintable.getUVIslands();
        RenderTexture extend = paintable.getExtend();
        RenderTexture support = paintable.getSupport();
        Renderer rend = paintable.getRenderer();

        command.SetRenderTarget(mask);
        command.SetRenderTarget(extend);
        command.SetRenderTarget(support);

        paintMaterial.SetFloat(prepareUVID, 1);
        command.SetRenderTarget(uvIslands);
        command.DrawRenderer(rend, paintMaterial, 0);

        Graphics.ExecuteCommandBuffer(command);
        command.Clear();
    }

    // 一次完整的涂墨流程：
    // 1. 在 mask 上写入原始墨迹
    // 2. 拷贝到 support 作为辅助纹理
    // 3. 结合 UV 岛信息生成 extend，作为最终显示结果
    public void paint(Paintable paintable, Vector3 pos, float radius = 1f, float hardness = .5f, float strength = .5f, Color? color = null){
        RenderTexture mask = paintable.getMask();
        RenderTexture uvIslands = paintable.getUVIslands();
        RenderTexture extend = paintable.getExtend();
        RenderTexture support = paintable.getSupport();
        Renderer rend = paintable.getRenderer();

        /*
        Debug.Log(
            $"[Mask RT] {mask.width}x{mask.height}, " +
            $"format={mask.format}, " +
            $"graphicsFormat={mask.graphicsFormat}, " +
            $"depth={mask.depth}, " +
            $"filterMode={mask.filterMode}, " +
            $"wrapMode={mask.wrapMode}"
        );

        Debug.Log(
            $"[UVIslands RT] {uvIslands.width}x{uvIslands.height}, " +
            $"format={uvIslands.format}, " +
            $"graphicsFormat={uvIslands.graphicsFormat}, " +
            $"depth={uvIslands.depth}"
        );

        Debug.Log(
            $"[Extend RT] {extend.width}x{extend.height}, " +
            $"format={extend.format}, " +
            $"graphicsFormat={extend.graphicsFormat}, " +
            $"depth={extend.depth}"
        );

        Debug.Log(
            $"[Support RT] {support.width}x{support.height}, " +
            $"format={support.format}, " +
            $"graphicsFormat={support.graphicsFormat}, " +
            $"depth={support.depth}"
        );
        */

        paintMaterial.SetFloat(prepareUVID, 0);
        paintMaterial.SetVector(positionID, pos);
        paintMaterial.SetFloat(hardnessID, hardness);
        paintMaterial.SetFloat(strengthID, strength);
        paintMaterial.SetFloat(radiusID, radius);
        paintMaterial.SetTexture(textureID, support);
        paintMaterial.SetColor(colorID, color ?? Color.red);
        extendMaterial.SetFloat(uvOffsetID, paintable.extendsIslandOffset);
        extendMaterial.SetTexture(uvIslandsID, uvIslands);

        command.SetRenderTarget(mask);
        command.DrawRenderer(rend, paintMaterial, 0);

        command.SetRenderTarget(support);
        command.Blit(mask, support);

        command.SetRenderTarget(extend);
        command.Blit(mask, extend, extendMaterial);

        Graphics.ExecuteCommandBuffer(command);
        command.Clear();
    }

}
