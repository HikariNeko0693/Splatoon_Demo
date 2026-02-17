using UnityEngine;

public class PaintableSurface : MonoBehaviour
{
    public RenderTexture maskRT;
    public RenderTexture tempRT;
    public Material painterMat;

    void Start()
    {
        ClearMask();
        PaintAtUV(new Vector2(0.5f, 0.5f), 0.1f); // ²âÊÔ
    }

    public void ClearMask()
    {
        RenderTexture.active = maskRT;
        GL.Clear(false, true, Color.black);
        RenderTexture.active = null;

        RenderTexture.active = tempRT;
        GL.Clear(false, true, Color.black);
        RenderTexture.active = null;
    }

    public void PaintAtUV(Vector2 uv, float radius)
    {
        painterMat.SetVector("_PaintUV", uv);
        painterMat.SetFloat("_Radius", radius);

        //maskRT ¡ú tempRT£¨»­£©
        Graphics.Blit(maskRT, tempRT, painterMat);

        //tempRT ¡ú maskRT£¨¿½»Ø£©
        Graphics.Blit(tempRT, maskRT);
    }
}