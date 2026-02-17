using UnityEngine;
using UnityEngine.EventSystems;

public class GunPreviewManager : MonoBehaviour,
    IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [Header("References")]
    public Transform displayAnchor;      // 模型父节点
    public Camera previewCamera;         // 预览相机（可选，仅用于层检查）
    public string previewLayerName = "ShopPreview";

    [Header("Rotate Settings")]
    public float dragRotateSpeed = 0.2f; // 鼠标拖拽灵敏度
    public float keyRotateSpeed = 90f;   // Q/E 每秒旋转角度
    public bool allowVerticalDrag = false;

    GameObject currentModel;
    int previewLayer = -1;

    // 拖拽状态
    bool dragging = false;
    Vector2 dragStartPointer;
    Vector3 dragStartEuler;

    void Awake()
    {
        if (displayAnchor == null)
            Debug.LogError("[GunPreview] displayAnchor 未绑定");

        previewLayer = LayerMask.NameToLayer(previewLayerName);
        if (previewLayer == -1)
        {
            Debug.LogWarning($"[GunPreview] Layer '{previewLayerName}' 未找到");
        }
    }

    void Update()
    {
        if (!enabled) return;

        // 确保有模型
        if (currentModel == null)
        {
            if (displayAnchor != null && displayAnchor.childCount > 0)
            {
                currentModel = displayAnchor.GetChild(0).gameObject;
            }
            else
            {
                return;
            }
        }

        // 键盘旋转（世界 Y 轴）
        float dir = 0f;
        if (Input.GetKey(KeyCode.Q)) dir = -1f;
        if (Input.GetKey(KeyCode.E)) dir = 1f;

        if (Mathf.Abs(dir) > 0.01f && displayAnchor != null)
        {
            displayAnchor.Rotate(
                Vector3.up,
                dir * keyRotateSpeed * Time.deltaTime,
                Space.World
            );
        }
    }

    #region Drag

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (displayAnchor == null) return;

        dragging = true;
        dragStartPointer = eventData.position;
        dragStartEuler = displayAnchor.eulerAngles;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!dragging || displayAnchor == null) return;

        Vector2 delta = eventData.position - dragStartPointer;

        float yaw = delta.x * dragRotateSpeed;
        float pitch = allowVerticalDrag ? -delta.y * dragRotateSpeed : 0f;

        displayAnchor.eulerAngles =
            dragStartEuler + new Vector3(pitch, yaw, 0f);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        dragging = false;
    }

    #endregion

    #region Model Control

    public void ShowModel(GameObject prefab)
    {
        ClearCurrentModel();
        if (prefab == null) return;

        currentModel = Instantiate(prefab, displayAnchor, false);

        currentModel.transform.localPosition = Vector3.zero;
        currentModel.transform.localRotation = Quaternion.identity;
        currentModel.transform.localScale = Vector3.one;

        if (previewLayer != -1)
            SetLayerRecursively(currentModel, previewLayer);

        // 相机层检查（仅提示）
        if (previewCamera != null && previewLayer != -1)
        {
            if ((previewCamera.cullingMask & (1 << previewLayer)) == 0)
            {
                Debug.LogWarning(
                    "[GunPreview] previewCamera 未渲染 ShopPreview Layer"
                );
            }
        }
    }

    public void ClearCurrentModel()
    {
        if (currentModel != null)
        {
            Destroy(currentModel);
            currentModel = null;
        }
    }

    void SetLayerRecursively(GameObject go, int layer)
    {
        go.layer = layer;
        foreach (Transform t in go.transform)
        {
            if (t != null)
                SetLayerRecursively(t.gameObject, layer);
        }
    }

    #endregion
}